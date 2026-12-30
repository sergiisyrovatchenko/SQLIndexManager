using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests {

  // What the tests share: the settings in memory, the forms on an STA thread, the main window
  [TestClass]
  public static class Probe {

    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    // The settings of the process are never read from a file nor saved to one
    [AssemblyInitialize]
    public static void Start(TestContext context) => Settings.IgnoreFileSetting = true;

    // A server on this computer, by its address. silent: it takes the connection and never answers
    public static void WithServer(bool silent, Action<string> test) => WithServer(silent, (server, listener) => test(server));

    public static void WithServer(bool silent, Action<string, TcpListener> test) {
      TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
      listener.Start();
      try {
        if (!silent)
          Task.Run(() => { while (true) listener.AcceptTcpClient().Close(); }); // Until it is stopped
        test($"127.0.0.1,{((IPEndPoint)listener.LocalEndpoint).Port}", listener);
      }
      finally {
        listener.Stop();
      }
    }

    // Default options, one server, no layout. The window is not maximized: a small one is drawn sooner
    public static void ResetSettings() {
      Settings.Options = new Options();
      Settings.Hosts.Clear();
      Settings.Hosts.Add(new RecentHost { Server = "TEST" });
      foreach (string grid in new[] { "indexes", "databases", "databases.objects", "databases.indexes", "databases.files", "databases.table.indexes", "databases.partitions", "databases.columns" })
        Settings.Store.Set($"grid.{grid}", "");
      Settings.Store.Set("win.state", "Normal");
      Settings.Store.Set("win.bounds", "0,0,1200,700");
    }

    // An empty folder for the files of a test, deleted with them
    public static void InFolder(Action<string> test) {
      string folder = Path.Combine(Path.GetTempPath(), $"SQLIndexManager.AutoTests.{Guid.NewGuid():N}");
      Directory.CreateDirectory(folder);
      try {
        test(folder);
      }
      finally {
        Directory.Delete(folder, true);
      }
    }

    private static readonly BlockingCollection<Action> _uiWork = new BlockingCollection<Action>();
    private static readonly Lazy<Thread> _uiThread = new Lazy<Thread>(StartUiThread);
    private static Exception _failure;

    // The one UI thread of the tests, as the application has one: DevExpress keeps the skin per thread
    private static Thread StartUiThread() {
      Thread thread = new Thread(() => {
        Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
        // Kept for good: the end of a message loop (a dialog's) would take the context away, and an await would go on elsewhere
        WindowsFormsSynchronizationContext.AutoInstall = false;
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        Application.ThreadException += (s, e) => _failure = _failure ?? e.Exception;
        Program.ApplyLook();
        foreach (Action work in _uiWork.GetConsumingEnumerable())
          work();
      }) { IsBackground = true, Name = "UI" };
      thread.SetApartmentState(ApartmentState.STA);
      thread.Start();
      return thread;
    }

    // Runs WinForms work on the UI thread and rethrows its exception
    public static void OnStaThread(Action work) {
      Assert.IsTrue(_uiThread.Value.IsAlive);
      using (ManualResetEvent done = new ManualResetEvent(false)) {
        _uiWork.Add(() => {
          _failure = null;
          try {
            work();
            Application.DoEvents();
          }
          catch (Exception ex) {
            _failure = _failure ?? ex;
          }
          done.Set();
        });
        done.WaitOne();
      }

      Exception failure = _failure;
      if (failure is UnitTestAssertException) ExceptionDispatchInfo.Capture(failure).Throw();
      if (failure != null) throw new InvalidOperationException(failure.Message, failure);
    }

    // The main window on screen, closed after the test as by the user
    public static void WithWindow(Action<MainBox> test) {
      using (MainBox form = new MainBox()) {
        form.Ask = (text, yes, no) => throw new AssertFailedException($"Not to be asked: {text}");
        form.Show();
        Application.DoEvents();
        test(form);
        form.Close();
        Assert.IsFalse(form.Visible, "the window closes");
      }
    }

    // A tab of a server in it, nothing asked of the server
    public static void WithTab(Action<ServerView, GridView> test) => WithWindow(form => {
      ServerView tab = form.Open(Server("TEST"));
      Application.DoEvents();
      test(tab, Field<GridView>(tab, "view"));
    });

    public static RecentHost Server(string name) => new RecentHost {
      Server = name, IsUserConnection = true, Databases = new List<string> { "db" }, ServerInfo = new ServerInfo(name, "RTM", "", "Developer Edition", "16.0.1000", false)
    };

    // Runs the messages until the condition is met, 10 s at most
    public static bool WaitFor(Func<bool> condition) {
      DateTime end = DateTime.UtcNow.AddSeconds(10);
      while (!condition()) {
        if (DateTime.UtcNow > end) return false;
        Application.DoEvents();
        Thread.Sleep(10);
      }
      return true;
    }

    public static T Field<T>(object owner, string name) => (T)owner.GetType().GetField(name, Any).GetValue(owner);

    public static T StaticField<T>(Type type, string name) => (T)type.GetField(name, Any).GetValue(null);

    public static object Call(object owner, string name, params object[] args) => owner.GetType().GetMethod(name, Any).Invoke(owner, args);

    public static IEnumerable<Control> AllControls(Control parent) =>
      parent.Controls.Cast<Control>().SelectMany(_ => new[] { _ }.Concat(AllControls(_)));

  }

}
