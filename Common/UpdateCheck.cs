using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SQLIndexManager {

  [Serializable]
  public class UpdateInfo {

    [XmlAttribute]
    public string Version { get; set; }

    [XmlAttribute]
    public string Url { get; set; }

    [XmlAttribute]
    public DateTime Checked { get; set; }

  }

  public static class UpdateCheck {

    public const string Repository = "sergiisyrovatchenko/SQLIndexManager";
    public const string LatestUrl = "https://api.github.com/repos/" + Repository + "/releases/latest";
    public static readonly TimeSpan Interval = TimeSpan.FromHours(12);

    public sealed class Release {
      public Version Version;
      public string Url;
    }

    public static Task<Release> Available { get; private set; } = Task.FromResult<Release>(null);

    public static void Start() {
      Available = Find(Settings.Update, Current, DateTime.UtcNow, LatestUrl);
    }

    public static Version Current => Normalize(typeof(UpdateCheck).Assembly.GetName().Version);

    public static async Task<Release> Find(UpdateInfo info, Version current, DateTime nowUtc, string url) {
      Release known = new Release { Version = VersionOf(info.Version), Url = info.Url };

      if (nowUtc - info.Checked >= Interval || info.Checked > nowUtc) {
        Release latest = await Task.Run(() => Fetch(url, current));
        if (latest != null) {
          known = latest;
          info.Version = latest.Version.ToString();
          info.Url = latest.Url;
          info.Checked = nowUtc;
        }
      }

      return known.Version != null && known.Version > current && IsReleasePage(known.Url) ? known : null;
    }

    public static Release Fetch(string url, Version current) {
      try {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.UserAgent = $"SQLIndexManager/{current}";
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

    private static Version Normalize(Version v) => new Version(v.Major, v.Minor, Math.Max(0, v.Build), Math.Max(0, v.Revision));

    public static bool IsReleasePage(string url) =>
      url != null && url.StartsWith($"https://github.com/{Repository}/", StringComparison.OrdinalIgnoreCase);

  }

}
