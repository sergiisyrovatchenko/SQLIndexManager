using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.Core {

  // The work of a scan or a fix by itself: its options, its messages, its end
  [TestClass]
  public class JobTests {

    [TestInitialize]
    public void Reset() => Options.Default = new Options();

    [TestMethod]
    public void TheWork_HasTheOptionsItBeganWith() {
      Options.Default = new Options { MaxDop = 1 };
      Options options = new Options { MaxDop = 5 };
      Job job = new Job(new Host { Server = "A", Databases = { "db" } }, options);
      options.MaxDop = 9;

      string seen = job.Run(_ => $"{Options.Current.MaxDop} {Job.Current == job}").Result;
      Assert.AreEqual("5 True", seen);
      Assert.AreEqual(1, Options.Default.MaxDop, "outside of it nothing has changed");
      Assert.IsNull(Job.Current);
    }

    [TestMethod]
    public void ItsMessages_AreItsOwn() {
      Output.AddCaption("window");
      Job a = new Job(new Host { Server = "A", Databases = { "db" } }, new Options()), b = new Job(new Host { Server = "B", Databases = { "db" } }, new Options());
      Task.WaitAll(a.Run(_ => { Output.AddCaption("a"); return 0; }), b.Run(_ => { Output.AddCaption("b"); return 0; }));
      Assert.AreEqual("a b window", $"{a.Caption} {b.Caption} {Output.Caption}");
    }

    [TestMethod]
    public void Stop_ReturnsWhenTheWorkHasEnded() {
      Job job = new Job(new Host { Server = "A", Databases = { "db" } }, new Options());
      bool ended = false;
      job.Run(_ => {
        while (!job.IsStopping) Thread.Sleep(5);
        Thread.Sleep(100);
        return ended = true;
      });
      job.Stop().Wait(5000);
      Assert.IsTrue(ended);

      ConnectionList connections = null;
      try {
        new Job(new Host { Server = "A", Databases = { "db" } }, new Options()).Run<int>(_ => { connections = _; throw new InvalidOperationException(); }).Wait();
      }
      catch (AggregateException) { }
      Assert.ThrowsException<InvalidOperationException>(() => connections.Get("db"), "its connections are closed however it ends");
    }

    // Scan and Fix of a script are on its thread, Stop comes from another. The server never answers
    [TestMethod]
    public void Stop_EndsTheWorkOfAScript() => Probe.WithServer(true, (server, listener) => {
      Job job = new Job(new Host { Server = server, Databases = { "db" }, ConnectTimeout = 60 }, new Options());
      bool ended = false;
      Thread script = new Thread(() => {
        try {
          job.Scan();
        }
        catch (OperationCanceledException) { }
        ended = true;
      }) { IsBackground = true };
      script.Start();
      Assert.IsTrue(SpinWait.SpinUntil(listener.Pending, 5000));
      Assert.IsTrue(job.Stop().Wait(5000), "the opening is not waited for");
      Assert.IsTrue(script.Join(1000) && ended);
    });

    // Ctrl+C of PowerShell is not heard inside of Scan and Fix: the Async ones return at once. The server never answers
    [TestMethod]
    public void AScript_CanStopWhatItHasBegun() => Probe.WithServer(true, (server, listener) => {
      Job Of() => new Job(new Host { Server = server, Databases = { "db" }, ConnectTimeout = 60 }, new Options());
      Job scan = Of(), fix = Of();
      fix.Host.ServerInfo = new ServerInfo("STOPPED", "RTM", "", "Developer Edition", "16.0.1000", false);
      Index index = JobTests.Of("S");
      Task scanning = scan.ScanAsync(), fixing = fix.FixAsync(index);
      Assert.IsTrue(SpinWait.SpinUntil(() => listener.Pending() && index.Progress == FixStatus.Running, 5000));
      Assert.IsFalse(scanning.IsCompleted || fixing.IsCompleted);
      Assert.IsTrue(Task.WaitAll(new[] { scan.Stop(), fix.Stop() }, 5000));
      Assert.IsTrue(scanning.IsCompleted && fixing.IsCompleted);
      Assert.AreEqual("Stopped 0 0", $"{index.Progress} {fix.Status.Fixed} {fix.Status.Errors}");
    });

    // Fixes an index of the table in a job of its own. Its database is not there: once begun, it fails at once
    private static Job Fix(Index index, string server, out Task ended) {
      Host host = new Host { Server = server, ServerInfo = new ServerInfo("SRV", "RTM", "", "Developer Edition", "16.0.1000", false) };
      Job job = new Job(host, new Options());
      ended = job.Run(connections => {
        IndexFixer.Fix(host, connections, new List<Index> { index }, new ProgressStatus());
        return 0;
      });
      return job;
    }

    private static Index Of(string table, string index = "IX") => new Index { DatabaseName = "db", SchemaName = "dbo", ObjectName = table, IndexName = index, Progress = FixStatus.Waiting };

    [TestMethod]
    public void ATableInUse_IsWaitedFor() {
      Host other = new Host { Server = "another name", ServerInfo = new ServerInfo("SRV", "RTM", "", "Developer Edition", "16.0.1000", false) };
      string busy = BusyTables.KeyOf(other, Of("T", "PK"));
      Assert.IsTrue(BusyTables.Take(busy, Assert.Fail));
      Index waits = Of("t"), goes = Of("T2");
      Task waiting, going;
      try {
        Job job = Fix(waits, "localhost", out waiting);
        Fix(goes, "localhost", out going);
        Assert.IsTrue(going.Wait(5000), "another table is not in the way");
        Assert.IsTrue(SpinWait.SpinUntil(() => job.Caption.Length > 0, 5000));
        Assert.AreEqual("Waiting for [db].[dbo].[t] in use by another tab", job.Caption);
        Assert.IsTrue(job.IsWaiting);
        Assert.IsFalse(waiting.Wait(150));
        Assert.AreEqual("Waiting Failed", $"{waits.Progress} {goes.Progress}", "not begun");
      }
      finally {
        BusyTables.Release(busy);
      }
      Assert.IsTrue(waiting.Wait(5000));
      Assert.AreEqual(FixStatus.Failed, waits.Progress, "begun when the table is free");
      Assert.IsTrue(BusyTables.Take(busy, Assert.Fail), "a failed one lets go of it too");
      BusyTables.Release(busy);
    }

    [TestMethod]
    public void AWaitingJob_CanBeStopped() {
      Index index = Of("T");
      string busy = BusyTables.KeyOf(new Host { Server = "SRV" }, index);
      Assert.IsTrue(BusyTables.Take(busy, Assert.Fail));
      try {
        Job job = Fix(index, "localhost", out Task waiting);
        Assert.IsTrue(SpinWait.SpinUntil(() => job.Caption.StartsWith("Waiting for"), 5000));
        Assert.IsTrue(job.Stop().Wait(5000) && waiting.IsCompleted);
        Assert.AreEqual(FixStatus.Waiting, index.Progress, "never begun");
        Assert.IsFalse(job.IsWaiting);
      }
      finally {
        BusyTables.Release(busy);
      }
    }

    [TestMethod]
    public void ASession_AsAScript() {
      SessionState session = new SessionState { SessionId = 61, Query = "ALTER INDEX" };
      Assert.AreEqual("-- Session 61\nALTER INDEX", session.ToScript(1500));
      session.BlockedBy = 60;
      session.WaitType = "LCK_M_S";
      session.WaitsSinceUtc = DateTime.UtcNow.AddSeconds(-3.5);
      session.BlockingStatus = "sleeping";
      session.BlockingLogin = "sa";
      session.BlockingQuery = new string('x', 5000);
      Assert.AreEqual($"-- Session 61 waits 00:00:03 (LCK_M_S)\nALTER INDEX\n\n-- Blocked by session 60: sleeping, its last query, sa\n{new string('x', 1500)}\n...", session.ToScript(1500));
      session.BlockingQuery = null;
      StringAssert.EndsWith(session.ToScript(1500), "\n-- its query is not known");

      session = new SessionState { SessionId = 61, Query = "ALTER INDEX", Blocks = 3, BlockedSession = 70, BlockedSinceUtc = DateTime.UtcNow.AddSeconds(-7.5), BlockedLogin = "app", BlockedQuery = "SELECT" };
      Assert.AreEqual("-- Session 61\nALTER INDEX\n\n-- Blocks 3 sessions, session 70 for 00:00:07: app\nSELECT", session.ToScript(1500));
      Assert.AreEqual("blocks 3 sessions", session.BlockText);
      session.BlockedBy = 60;
      session.Blocks = 1;
      Assert.AreEqual("blocked by session 60, blocks 1 session", session.BlockText);
      Assert.IsNull(new SessionState().BlockText);
    }

    // A block is told to the log by the job itself, when the command it held up has ended
    [TestMethod]
    public void ABlock_IsToldWhenTheCommandEnds() {
      List<string> told = new List<string>();
      void Listen(LogEntry entry) { if (entry.Server == "blocked") told.Add($"{Thread.CurrentThread.ManagedThreadId} {entry.Message}|{entry.Details}"); }
      Job job = new Job(new Host { Server = "blocked" }, new Options());
      Output.Written += Listen;
      try {
        int thread = job.Run(_ => {
          using (System.Data.SqlClient.SqlCommand command = new System.Data.SqlClient.SqlCommand()) {
            job.Watch(command);
            job.Tell(new SessionState { SessionId = 61, Query = "ALTER", WaitType = "LCK_M_S", WaitsSinceUtc = DateTime.UtcNow.AddSeconds(-65.5), BlockedBy = 60, BlockingStatus = "sleeping", BlockingLogin = "sa", BlockingHost = "PC", BlockingProgram = "SSMS", BlockingQuery = "INSERT" });
            job.Tell(new SessionState { SessionId = 61, Query = "ALTER" });
            Assert.IsNotNull(job.Session);
            Assert.AreEqual(0, told.Count);
          }
          job.Tell(new SessionState { SessionId = 61 }); // The answer comes when the command has just ended
          Assert.IsNull(job.Session, "it is of no command any more");
          job.Tell(null);
          using (System.Data.SqlClient.SqlCommand next = new System.Data.SqlClient.SqlCommand())
            job.Watch(next);
          return Thread.CurrentThread.ManagedThreadId;
        }).Result;
        Assert.AreEqual($"{thread} Session 61: blocked by session 60|-- Session 61 waits 00:01:05 (LCK_M_S)\nALTER\n\n-- Blocked by session 60: sleeping, its last query, sa, PC, SSMS\nINSERT", string.Join("+", told));
        Assert.IsNull(job.Session);
        Assert.AreEqual("", job.Caption, "it is not what is being done");
      }
      finally {
        Output.Written -= Listen;
      }
    }

    // The first time it is begun again after a pause, the second time it is an error that says whom it blocked
    [TestMethod]
    public void AFixThatBlocksOthers_GivesWay() {
      TimeSpan pause = IndexFixer.BlockingPause, within = Job.GiveWayWithin;
      IndexFixer.BlockingPause = TimeSpan.FromMilliseconds(10);
      try {
        // waits: for how many seconds others have waited at each attempt
        string Fix(params int[] waits) {
          Index index = Of("T");
          Job job = new Job(new Host { Server = "way" }, new Options());
          int attempt = 0;
          job.Run(_ => IndexFixer.FixGivingWay(index, System.Diagnostics.Stopwatch.StartNew(), () => {
            using (System.Data.SqlClient.SqlCommand command = new System.Data.SqlClient.SqlCommand()) {
              job.Watch(command);
              int seconds = waits[attempt++];
              job.Tell(new SessionState { SessionId = 61, Blocks = 2, BlockedSession = 70, BlockedSinceUtc = DateTime.UtcNow.AddSeconds(-seconds - 0.5), BlockedLogin = "app", BlockedHost = "PC" }, command);
              index.Error = seconds >= 10 ? "Operation cancelled by user." : null;
            }
            return "";
          })).Wait();
          return $"{attempt} {index.Error}";
        }

        Assert.AreEqual("1 ", Fix(9), "not for long");
        Assert.AreEqual("2 ", Fix(12, 3), "they have gone through");
        Assert.AreEqual("2 Skipped: it blocked others twice for more than 10 seconds. The last time: 2 sessions, session 70 for 00:00:12 (app, PC)", Fix(11, 12));

        Job.GiveWayWithin = TimeSpan.Zero;
        StringAssert.StartsWith(Fix(12), "1 ", "one that has run for long is not given up");
      }
      finally {
        IndexFixer.BlockingPause = pause;
        Job.GiveWayWithin = within;
      }
    }

    // One for all the jobs of a server, gone with the last of them
    [TestMethod]
    public void TheMonitor_LivesWhileAJobWorks() {
      System.Collections.ICollection monitors = Probe.StaticField<System.Collections.ICollection>(typeof(SessionMonitor), "Monitors");
      Assert.IsTrue(SpinWait.SpinUntil(() => monitors.Count == 0, 5000));
      using (ManualResetEvent done = new ManualResetEvent(false)) {
        Task<int> Work(string server) {
          Host host = new Host { Server = server, ServerInfo = new ServerInfo("SRV", "RTM", "", "Developer Edition", "16.0.1000", false) };
          return new Job(host, new Options()).Run(_ => { SessionMonitor.Begin(host); done.WaitOne(5000); return 0; });
        }
        Task[] work = { Work("localhost"), Work("127.0.0.1") };
        Assert.IsTrue(SpinWait.SpinUntil(() => monitors.Count > 0, 5000));
        Thread.Sleep(100);
        Assert.AreEqual(1, monitors.Count, "the same server by two names");
        done.Set();
        Task.WaitAll(work);
      }
      Assert.IsTrue(SpinWait.SpinUntil(() => monitors.Count == 0, 5000), "its thread ends");
    }

    [TestMethod]
    public void AFix_GoesOnWhereItWasLeft() {
      Host host = new Host { Server = "SRV", ServerInfo = new ServerInfo("SRV", "RTM", "", "Developer Edition", "16.0.1000", false) };
      List<Index> indexes = new List<Index> { Of("P1"), Of("P2"), Of("P3") };
      ProgressStatus ps = new ProgressStatus { Fixed = 1, Indexes = 1 };
      using (ConnectionList connections = new ConnectionList(host))
        IndexFixer.Fix(host, connections, indexes, ps);
      Assert.AreEqual("Waiting Failed Failed", string.Join(" ", indexes.ConvertAll(_ => _.Progress)));
      Assert.AreEqual("3 3 2", $"{ps.Fixed} {ps.Indexes} {ps.Errors}");
    }

    // Nothing is wrong with the indexes: the first one is begun again later, the others are not touched
    [TestMethod]
    public void TheServerThatIsGone_IsNotAFailureOfTheIndexes() => Probe.WithServer(false, server => {
      Host host = new Host {
        Server = server, Databases = { "db" },
        ServerInfo = new ServerInfo("GONE", "RTM", "", "Developer Edition", "16.0.1000", false)
      };
      List<Index> indexes = new List<Index> { Of("G1"), Of("G2") };
      ProgressStatus ps = new ProgressStatus();
      Task work = new Job(host, new Options()).Run(connections => { IndexFixer.Fix(host, connections, indexes, ps); return 0; });
      Exception error = Assert.ThrowsException<AggregateException>(() => work.Wait(20000)).InnerException;
      Assert.IsInstanceOfType(error, typeof(ConnectionLostException));
      Assert.AreEqual($"Stopped Waiting: The connection to {host.Server} is lost", $"{indexes[0].Progress} {indexes[1].Progress}: {indexes[0].Error}");
      Assert.AreEqual("0 0 0", $"{ps.Fixed} {ps.Indexes} {ps.Errors}");

      List<Index> scanned = new List<Index>();
      host.Databases.Add("other");
      Task scan = new Job(host, new Options()).Run(connections => { IndexScanner.Scan(host, connections, scanned, ps); return 0; });
      Assert.ThrowsException<AggregateException>(() => scan.Wait(20000));
      Assert.AreEqual(0, ps.DatabasesDone, "the other databases are not waited for");
    });

    // KILL goes by it: it never reaches the session of another tab
    [TestMethod]
    public void EveryJob_HasItsOwnNameOnTheServer() {
      Host host = new Host { Server = "S" };
      string Name() => new System.Data.SqlClient.SqlConnectionStringBuilder(Connection.GetConnectionString(host, null)).ApplicationName;
      Job first = new Job(host, new Options()), second = new Job(host, new Options());
      Assert.AreEqual(first.ApplicationName, first.Run(_ => Name()).Result);
      Assert.AreEqual(second.ApplicationName, second.Run(_ => Name()).Result);
      Assert.AreNotEqual(first.ApplicationName, second.ApplicationName);
      Assert.AreEqual(Connection.ApplicationName, Name(), "outside of a job");
    }

    // The server takes the connection and never answers
    [TestMethod]
    public void AnIndexCutShort_IsNotDone() => Probe.WithServer(true, server => {
      Host host = new Host {
        Server = server, Databases = { "db" }, ConnectTimeout = 60,
        ServerInfo = new ServerInfo("SILENT", "RTM", "", "Developer Edition", "16.0.1000", false)
      };
      List<Index> indexes = new List<Index> { Of("S1"), Of("S2") };
      ProgressStatus ps = new ProgressStatus();
      Job job = new Job(host, new Options());
      Task work = job.Run(connections => { IndexFixer.Fix(host, connections, indexes, ps); return 0; });
      Assert.IsTrue(SpinWait.SpinUntil(() => indexes[0].Progress == FixStatus.Running, 5000));
      Assert.IsTrue(job.Stop(TimeSpan.FromSeconds(1)).Wait(5000) && work.IsCompleted, "the opening is not waited for");
      Assert.AreEqual("Stopped Waiting", $"{indexes[0].Progress} {indexes[1].Progress}", "no other one is begun");
      Assert.AreEqual("Stopped before it was begun", indexes[0].Error, "the connection was still being opened");
      Assert.AreEqual("0 0 0", $"{ps.Fixed} {ps.Indexes} {ps.Errors}", "it is not counted");
    });

  }

}
