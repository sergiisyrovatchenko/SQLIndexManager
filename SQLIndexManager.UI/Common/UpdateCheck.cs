using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;

namespace SQLIndexManager {

  // Asks GitHub for a newer release, at most once per Interval; without an answer the next start asks again
  public static class UpdateCheck {

    public const string Repository = "sergiisyrovatchenko/SQLIndexManager";
    public const string LatestUrl = "https://api.github.com/repos/" + Repository + "/releases/latest";
    public static readonly TimeSpan Interval = TimeSpan.FromHours(12);

    public sealed class Release {
      public Version Version;
      public string Url;
    }

    // A newer release, or null (none, not asked, no answer)
    public static Task<Release> Available { get; private set; } = Task.FromResult<Release>(null);

    // Once per process, on the UI thread (the settings are read and written there)
    public static void Start() {
      Available = Find(Settings.Store, Current, DateTime.UtcNow, LatestUrl);
    }

    public static Version Current => Normalize(typeof(UpdateCheck).Assembly.GetName().Version);

    public static async Task<Release> Find(UserSettings settings, Version current, DateTime nowUtc, string url) {
      Release known = new Release { Version = VersionOf(settings.Get("update.version")), Url = settings.Get("update.url") };
      DateTime checkedAt = DateTime.TryParse(settings.Get("update.checked"), CultureInfo.InvariantCulture,
                                             DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out DateTime at) ? at : DateTime.MinValue;

      if (nowUtc - checkedAt >= Interval || checkedAt > nowUtc) {
        Release latest = await Task.Run(() => Fetch(url, current));
        if (latest != null) {
          known = latest;
          settings.Set("update.version", latest.Version.ToString());
          settings.Set("update.url", latest.Url);
          settings.Set("update.checked", nowUtc.ToString("o", CultureInfo.InvariantCulture));
          settings.Save();
        }
      }

      return known.Version != null && known.Version > current && IsReleasePage(known.Url) ? known : null;
    }

    public static Release Fetch(string url, Version current) {
      try {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.UserAgent = $"SQLIndexManager/{current.ToString(3)}";
        request.Accept = "application/vnd.github+json";
        request.Timeout = request.ReadWriteTimeout = 10000;

        using (WebResponse response = request.GetResponse())
        using (Stream body = response.GetResponseStream()) {
          return Read(body);
        }
      }
      catch (Exception ex) when (ex is WebException || ex is IOException || ex is SerializationException || ex is NotSupportedException || ex is UriFormatException) {
        return null;
      }
    }

    [DataContract]
    private sealed class GitHubRelease {
      [DataMember(Name = "tag_name")] public string TagName { get; set; }
      [DataMember(Name = "html_url")] public string HtmlUrl { get; set; }
    }

    public static Release Read(Stream json) {
      GitHubRelease release = (GitHubRelease)new DataContractJsonSerializer(typeof(GitHubRelease)).ReadObject(json);
      Version version = VersionOf(release?.TagName);
      return version == null ? null : new Release { Version = version, Url = release.HtmlUrl };
    }

    // "1.1.24", "v1.1.24", "1.1.24-beta"; the releases before 1.1.24 have four parts and differ in the last: "1.0.0.72"
    public static Version VersionOf(string tag) {
      tag = (tag ?? string.Empty).Trim();
      if (tag.StartsWith("v", StringComparison.OrdinalIgnoreCase))
        tag = tag.Substring(1);

      int cut = tag.IndexOfAny(new[] { '-', '+', ' ' });
      if (cut >= 0)
        tag = tag.Substring(0, cut);

      if (tag.IndexOf('.') < 0)
        tag += ".0";

      return Version.TryParse(tag, out Version v) ? Normalize(v) : null;
    }

    // A missing part is 0: 1.0 and 1.0.0.0 are the same version
    private static Version Normalize(Version v) => new Version(v.Major, v.Minor, Math.Max(0, v.Build), Math.Max(0, v.Revision));

    // Only a page of this repository is opened: what the settings or the answer hold is never run as is
    public static bool IsReleasePage(string url) =>
      url != null && url.StartsWith($"https://github.com/{Repository}/", StringComparison.OrdinalIgnoreCase);

  }

}
