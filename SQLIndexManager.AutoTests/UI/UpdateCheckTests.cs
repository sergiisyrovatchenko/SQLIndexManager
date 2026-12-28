using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.UI {

  // UpdateCheck against a server on this machine that answers like GitHub: nothing leaves the computer
  [TestClass]
  public class UpdateCheckTests {

    private static readonly Version Current = new Version(1, 1, 0, 24);
    private static readonly DateTime Now = new DateTime(2026, 12, 27, 9, 0, 0, DateTimeKind.Utc);
    private const string Page = "https://github.com/" + UpdateCheck.Repository + "/releases/tag/1.1.0.25";

    private static string Answer(string tag) => $"{{\"html_url\":\"{Page}\",\"author\":{{\"html_url\":\"https://github.com/someone\"}},\"tag_name\":\"{tag}\"}}";

    [TestMethod]
    public void TheTag_IsTheVersion() {
      Assert.AreEqual(new Version(1, 0, 0, 72), UpdateCheck.VersionOf("v1.0.0.72-beta"));
      Assert.AreEqual(new Version(1, 2, 0, 0), UpdateCheck.VersionOf("1.2"));
      Assert.AreEqual(new Version(1, 0, 0, 0), UpdateCheck.VersionOf("1"));
      Assert.AreEqual(new Version(1, 1, 24, 0), UpdateCheck.VersionOf("1.1.24"));
      Assert.IsTrue(UpdateCheck.VersionOf("1.1.24") > UpdateCheck.VersionOf("1.1.0.24"), "three parts are newer than the four before them");
      Assert.IsTrue(UpdateCheck.VersionOf("1.1.25") > UpdateCheck.VersionOf("1.1.24"));
      Assert.IsNull(UpdateCheck.VersionOf("latest"));
      Assert.IsNull(UpdateCheck.VersionOf(null));
    }

    [TestMethod]
    public void OnlyAPageOfTheRepository_IsOpened() {
      Assert.IsTrue(UpdateCheck.IsReleasePage(Page));
      Assert.IsFalse(UpdateCheck.IsReleasePage("https://github.com/someone"));
      Assert.IsFalse(UpdateCheck.IsReleasePage("file:///C:/Windows/notepad.exe"));
      Assert.IsFalse(UpdateCheck.IsReleasePage(null));
    }

    [TestMethod]
    public void ANewerRelease_IsAskedForOncePerInterval() => Probe.InFolder(folder => {
      string file = Path.Combine(folder, "a.settings");
      using (FakeGitHub server = new FakeGitHub(Answer("1.1.0.25"))) {
        UpdateCheck.Release found = UpdateCheck.Find(new UserSettings(file), Current, Now, server.Url).Result;
        Assert.AreEqual($"1.1.0.25 {Page}", $"{found.Version} {found.Url}");

        // The next start: the answer is in the file
        found = UpdateCheck.Find(new UserSettings(file), Current, Now.AddHours(11), server.Url).Result;
        Assert.AreEqual($"1.1.0.25 {Page}", $"{found.Version} {found.Url}");
        Assert.AreEqual(1, server.Requests, "not asked again within the interval");

        Assert.IsNull(UpdateCheck.Find(new UserSettings(file), new Version(1, 1, 0, 25), Now.AddHours(13), server.Url).Result, "the same version is no news");
        Assert.AreEqual(2, server.Requests, "asked again after the interval");

        UpdateCheck.Find(new UserSettings(file), Current, Now.AddDays(-9), server.Url).Wait();
        Assert.AreEqual(3, server.Requests, "asked again when the clock was put back");
      }
    });

    [TestMethod]
    public void WithoutAnAnswer_NothingIsOffered_AndTheNextStartAsksAgain() {
      using (FakeGitHub server = new FakeGitHub("not json")) {
        UserSettings settings = new UserSettings();
        Assert.IsNull(UpdateCheck.Find(settings, Current, Now, server.Url).Result);
        Assert.AreEqual("", settings.Get("update.checked"));
        UpdateCheck.Find(settings, Current, Now, server.Url).Wait();
        Assert.AreEqual(2, server.Requests);
      }
    }

    private sealed class FakeGitHub : IDisposable {

      private readonly TcpListener _listener = new TcpListener(IPAddress.Loopback, 0);
      private int _requests;

      public int Requests => Volatile.Read(ref _requests);
      public string Url => $"http://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}/latest";

      public FakeGitHub(string body) {
        _listener.Start();
        Task.Run(() => {
          try {
            while (true) {
              using (TcpClient client = _listener.AcceptTcpClient())
              using (NetworkStream stream = client.GetStream()) {
                StreamReader reader = new StreamReader(stream);
                while (!string.IsNullOrEmpty(reader.ReadLine())) { }
                Interlocked.Increment(ref _requests);
                byte[] answer = Encoding.UTF8.GetBytes($"HTTP/1.1 200 OK\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}");
                stream.Write(answer, 0, answer.Length);
              }
            }
          }
          catch (SocketException) { } // Stopped
          catch (ObjectDisposedException) { }
        });
      }

      public void Dispose() => _listener.Stop();

    }

  }

}
