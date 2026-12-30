using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SQLIndexManager.AutoTests.Core {

  // The library of the application, used without its windows, from PowerShell
  [TestClass]
  public class CoreTests {

    private static readonly ServerInfo Server = new ServerInfo("S", "RTM", "", "Developer Edition", "16.0.1000", false);

    [TestInitialize]
    public void Reset() => Options.Default = new Options();

    [TestMethod]
    public void TheCore_KnowsNoWindows() {
      string[] references = typeof(IndexScanner).Assembly.GetReferencedAssemblies().Select(_ => _.Name).ToArray();
      Assert.AreEqual("SQLIndexManager.Core", typeof(IndexScanner).Assembly.GetName().Name);
      Assert.AreEqual("", string.Join("|", references.Where(_ => _.StartsWith("DevExpress") || _ == "System.Windows.Forms" || _ == "System.Drawing" || _ == "System.Security" || _.StartsWith("Presentation"))));
    }

    // From the clock of the server to ours. In the same time zone nothing is changed, whatever the season of the date
    [TestMethod]
    public void TheDates_AreInOurTime() {
      int ours = (int)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalMinutes;
      DateTime summer = new DateTime(2026, 7, 1, 12, 0, 0), winter = new DateTime(2026, 1, 1, 12, 0, 0);
      string Of(int? offset) {
        ServerInfo server = new ServerInfo("S", "RTM", "", "Developer Edition", "16.0.1000", false, offset);
        return string.Join(" ", new[] { summer, winter }.Select(_ => (server.ToLocal(_) - _).TotalMinutes));
      }
      Assert.AreEqual("0 0", Of(ours));
      Assert.AreEqual("0 0", Of(null), "not known");
      Assert.AreEqual("0 0", Of(ours + 1), "its two clocks were read apart");
      Assert.AreEqual("180 180", Of(ours - 180), "it is behind");
      Assert.AreEqual("-330 -330", Of(ours + 330), "it is ahead by five hours and a half");
      Assert.IsNull(new ServerInfo("S", "RTM", "", "", "16.0.1000", false, 0).ToLocal((DateTime?)null));
    }

    // Without them it is still known when the statistics were updated
    [TestMethod]
    public void TheFullStatistics_AreReadOnlyWhereTheyCanBe() {
      string Of(bool isFullStats) => QueryEngine.GetIndexesQuery(new Options(), Server, false, isFullStats);
      Assert.AreEqual("True False", $"{Of(true).Contains("dm_db_stats_properties")} {Of(false).Contains("dm_db_stats_properties")}");
      Assert.IsTrue(Of(false).Contains("STATS_DATE(") && Of(false).Contains("[no_recompute]"));
    }

    // Those chosen go by their ids, a thousand rows at once, in place of the names of the options
    [TestMethod]
    public void TheChosenIndexes_AreReadByTheirIds() {
      Options options = new Options { IncludeObject = new List<string> { "T" } };
      string Of(params IndexKey[] chosen) => QueryEngine.GetIndexesQuery(options, Server, false, true, chosen).Replace("\r\n", "\n");
      string query = Of(new IndexKey { ObjectId = 5, IndexId = 0 }, new IndexKey { ObjectId = 7, IndexId = 2, PartitionNumber = 3 }, new IndexKey { ObjectId = 5, IndexId = 0 });
      StringAssert.Contains(query, "VALUES (5, 0, NULL)\n       , (7, 2, 3)\n) t", "each once");
      Assert.IsFalse(query.Contains("#IncludeList") || query.Contains("OBJECT_ID(N'T')"));
      Assert.IsTrue(QueryEngine.GetIndexesQuery(options, Server, false, true).Contains("#IncludeList"));

      query = Of(Enumerable.Range(1, 2500).Select(_ => new IndexKey { ObjectId = _, IndexId = 1 }).ToArray());
      Assert.AreEqual("3 2500", $"{query.Split(new[] { "INSERT INTO #Chosen" }, StringSplitOptions.None).Length - 1} {query.Split(new[] { ", 1, NULL)" }, StringSplitOptions.None).Length - 1}");
    }

    // Each condition counts only when it is switched on
    [TestMethod]
    public void GoodStatistics_AreLeftOut() {
      string Shown(Options options) {
        options.SkipOperation = IndexOp.UPDATE_STATISTICS_FULL;
        options.MinIndexSize = 0;
        Options.Default = options;
        Index Ix(string name, int hours, double sampled) => new Index {
          IndexName = name, IndexType = IndexType.NONCLUSTERED, Fragmentation = 1, IndexColumns = name, IndexStats = DateTime.Now.AddHours(-hours), StatsSampled = sampled
        };
        return string.Join(" ", IndexRules.FindFragmented(new[] { Ix("old", 90, 10), Ix("new", 1, 10), Ix("sampled", 90, 99) }).Select(_ => _.IndexName).OrderBy(_ => _));
      }

      Assert.AreEqual("new old sampled", Shown(new Options()));
      Assert.AreEqual("old sampled", Shown(new Options { StatsIgnoreHoursEnabled = true }));
      Assert.AreEqual("new old", Shown(new Options { StatsIgnoreSampledPercentEnabled = true }));
      Assert.AreEqual("old", Shown(new Options { StatsIgnoreHoursEnabled = true, StatsIgnoreSampledPercentEnabled = true }));
    }

    [TestMethod]
    public void TheOperations_AreThoseOfTheIndex() {
      string Of(Index index) => string.Join(" ", index.GetOperations(Server));
      Assert.AreEqual("CREATE_INDEX SKIP", Of(new Index { IndexType = IndexType.MISSING_INDEX }));
      Assert.AreEqual("REBUILD DROP_TABLE TRUNCATE_TABLE SKIP", Of(new Index { IndexType = IndexType.HEAP, IsTable = true }));
      Assert.AreEqual("REBUILD REBUILD_NONE REBUILD_PAGE REORGANIZE SKIP", Of(new Index { IndexType = IndexType.CLUSTERED, IsPartitioned = true, IsAllowCompression = true, IsAllowReorganize = true, DataCompression = DataCompression.ROW }));
      Assert.AreEqual("REBUILD REBUILD_COLUMNSTORE_ARCHIVE REORGANIZE REORGANIZE_COMPRESS_ALL_ROW_GROUPS SKIP", Of(new Index { IndexType = IndexType.CLUSTERED_COLUMNSTORE, DataCompression = DataCompression.COLUMNSTORE }));
    }

    [TestMethod]
    public void TheScript_GoesDatabaseByDatabase() {
      Index Ix(string database, string table) => new Index { DatabaseName = database, SchemaName = "dbo", ObjectName = table, IndexName = "I", IndexType = IndexType.CLUSTERED, FixType = IndexOp.DISABLE_INDEX };
      string script = FixScript.Of(new[] { Ix("b", "T2"), Ix("a", "T"), Ix("b", "T1") }, Server);
      string[] lines = script.Split('\n').Select(_ => _.Trim()).Where(_ => _.StartsWith("USE") || _.StartsWith("ALTER")).ToArray();
      Assert.AreEqual("USE [b]|ALTER INDEX [I] ON [dbo].[T1] DISABLE;|ALTER INDEX [I] ON [dbo].[T2] DISABLE;|USE [a]|ALTER INDEX [I] ON [dbo].[T] DISABLE;", string.Join("|", lines));
    }

    // The script says what it does in a text of its own: a quote of a name would end it
    [TestMethod]
    public void AQuoteInAName_DoesNotBreakTheScript() {
      Index index = new Index { DatabaseName = "db", SchemaName = "dbo", ObjectName = "O'Neil", IndexName = "I'X", IndexType = IndexType.CLUSTERED, FixType = IndexOp.DISABLE_INDEX, PagesCount = 1 };
      string script = FixScript.Of(new[] { index }, Server);
      StringAssert.Contains(script, "RAISERROR(N'db | dbo.ONeil | IX | 8 KB', 0, 1) WITH NOWAIT");
      StringAssert.Contains(script, "ALTER INDEX [I'X] ON [dbo].[O'Neil] DISABLE;", "the names themselves stay");
      index.IsPartitioned = true;
      index.PartitionNumber = 3;
      Assert.AreEqual("db | dbo.ONeil | IX [ 3 ] | 8 KB", index.ToString());
      Host one = new Host { Databases = { "db" } }, two = new Host { Databases = { "db", "other" } };
      Assert.AreEqual("[db].[dbo].[O'Neil].[I'X]|[dbo].[O'Neil].[I'X]", $"{index.NameIn(two)}|{index.NameIn(one)}");
      index.IndexName = null;
      Assert.AreEqual("[db].[dbo].[O'Neil]|[dbo].[O'Neil]", $"{index.NameIn(two)}|{index.NameIn(one)}", "a heap");
    }

    [TestMethod]
    public void ADatabaseThatIsGone_IsLeftOut_AsAnError() {
      ProgressStatus ps = new ProgressStatus { Databases = 1 };
      List<Index> scanned = new List<Index>();
      using (ConnectionList connections = new ConnectionList(new Host { Server = "S" }))
        IndexScanner.Scan(new Host { Server = "S", ServerInfo = Server, Databases = { "gone" } }, connections, scanned, ps);
      Assert.AreEqual("0 1 1", $"{scanned.Count} {ps.Errors} {ps.DatabasesDone}");
    }

    [TestMethod]
    public void AnIndexOfADatabaseThatIsGone_IsAnError() {
      Index index = new Index { DatabaseName = "gone", ObjectName = "T", PagesCount = 10 };
      ProgressStatus ps = new ProgressStatus();
      using (ConnectionList connections = new ConnectionList(new Host { Server = "S" }))
        IndexFixer.Fix(new Host { Server = "S", ServerInfo = Server }, connections, new List<Index> { index }, ps);
      Assert.AreEqual("Failed 1 1 Database gone is not available", $"{index.Progress} {ps.Fixed} {ps.Errors} {index.Error}");
    }

    // The settings come as they are typed by hand
    [TestMethod]
    public void TheSettings_AreJson() {
      Job job = new Job(@"{ ""server"": ""PC\\SQL"", ""Databases"": [""a"", ""b""], ""AuthType"": ""sql"", ""User"": ""u"", ""Password"": ""p\""\u0416"", ""ConnectTimeout"": null,
                            ""Options"": { ""SecondThreshold"": 40, ""Online"": true, ""ScanMode"": ""SAMPLED"", ""IncludeSchemas"": ""dbo"" } }");
      Assert.AreEqual(@"PC\SQL a,b Sql u p""\u0416 True", $"{job.Host.Server} {string.Join(",", job.Host.Databases)} {job.Host.AuthType} {job.Host.User} {job.Host.Password.Replace("\u0416", "\\u0416")} {job.Host.TrustCertificate}");
      Assert.AreEqual("15 40 True SAMPLED dbo", $"{job.Options.FirstThreshold} {job.Options.SecondThreshold} {job.Options.Online} {job.Options.ScanMode} {string.Join(",", job.Options.IncludeSchemas)}");

      string Error(string json) => Assert.ThrowsException<ArgumentException>(() => new Job(json)).Message;
      Assert.AreEqual("Server is not told", Assert.ThrowsException<ArgumentException>(() => new Job("{}").Scan()).Message, "it may be told later, in Host");
      Assert.AreEqual("a//b", new Job("// one\n{ \"Server\": \"a//b\" // it's \"two\"\n } // three").Host.Server, "comments");
      StringAssert.StartsWith(Error("{ server"), "The settings are not JSON");
      Assert.AreEqual("Unknown setting \"Treshold\"", Error(@"{ ""Server"": ""S"", ""Options"": { ""Treshold"": 1 } }"));
      Assert.AreEqual("MaxDop: 999 is not allowed", Error(@"{ ""Server"": ""S"", ""Options"": { ""MaxDop"": 999 } }"));
      Assert.AreEqual("MaxDop: a number expected, not many", Error(@"{ ""Server"": ""S"", ""Options"": { ""MaxDop"": ""many"" } }"));
      Assert.AreEqual("ScanMode: LIMITED, SAMPLED, DETAILED expected, not FAST", Error(@"{ ""Server"": ""S"", ""Options"": { ""ScanMode"": ""FAST"" } }"));
    }

    // A hashtable of PowerShell has no order, and some values are checked against others
    [TestMethod]
    public void TheSettings_ComeInAnyOrder() {
      string Read(string options) {
        Options o = new Job($@"{{ ""Options"": {{ {options} }}, ""Server"": ""S"" }}").Options;
        return $"{o.FirstThreshold} {o.SecondThreshold} {o.MinIndexSize} {o.PreDescribeSize}";
      }

      Assert.AreEqual("5 10 0 4", Read(@"""FirstThreshold"": 5, ""SecondThreshold"": 10, ""MinIndexSize"": 0, ""PreDescribeSize"": 4"));
      Assert.AreEqual("5 10 0 4", Read(@"""PreDescribeSize"": 4, ""SecondThreshold"": 10, ""MinIndexSize"": 0, ""FirstThreshold"": 5"));
    }

    // The driver of PowerShell 7 does not know it: a method that names it cannot run there, whatever the server
    [TestMethod]
    public void Entra_IsNamedInAMethodOfItsOwn() {
      System.Reflection.MethodInfo entra = typeof(Connection).GetMethod("SetEntra", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
      Assert.IsTrue(entra.MethodImplementationFlags.HasFlag(System.Reflection.MethodImplAttributes.NoInlining));
    }

    // As the application has it
    private sealed class KnownHost : Host {
      public bool RememberPassword { get; set; }
    }

    // What the application hands over is all there: the server, the options, none of what only the application knows
    [TestMethod]
    public void TheSettings_GoThroughJsonWhole() {
      Host host = new KnownHost { Server = "S", Databases = { "db" }, ServerInfo = Server, AuthType = AuthTypes.Sql, User = "u", Password = "p\t\"", RememberPassword = true };
      Options options = new Options { FirstThreshold = 40, SecondThreshold = 41, MinIndexSize = 200, PreDescribeSize = 201, FillFactor = 80, NoRecompute = NoRecompute.ON, ExcludeObject = new List<string> { "a", "%b%" }, ScanHeap = false };

      string json = Job.ToJson(host, options);
      Job job = new Job(json);
      Assert.AreEqual(json, Job.ToJson(job.Host, job.Options));
      Assert.AreEqual("S u p\t\" db 40 41 200 201 80 ON a,%b% False", $"{job.Host.Server} {job.Host.User} {job.Host.Password} {job.Host.Databases.Single()} {job.Options.FirstThreshold} {job.Options.SecondThreshold} {job.Options.MinIndexSize} {job.Options.PreDescribeSize} {job.Options.FillFactor} {job.Options.NoRecompute} {string.Join(",", job.Options.ExcludeObject)} {job.Options.ScanHeap}");
      Assert.IsFalse(json.Contains("Remember") || json.Contains("ServerInfo"), json);
    }

    [TestMethod]
    public void AServerThatIsNotThere_IsAnError() => Probe.WithServer(false, server => {
      Job job = new Job(new Host { Server = server, Databases = { "db" } }, new Options());
      Assert.ThrowsException<System.Data.SqlClient.SqlException>(() => job.Scan());
      Assert.IsNull(Job.Current, "the thread is not left in the job");
    });

    // Nothing to read is not "nothing to fix"
    [TestMethod]
    public void AScanWithoutDatabases_IsAnError() {
      Job job = new Job(@"{ ""Server"": ""S"" }");
      Assert.AreEqual("Databases are not told", Assert.ThrowsException<ArgumentException>(() => job.Scan()).Message);
    }

    [TestMethod]
    public void AFix_TellsHowItWent() {
      Job job = new Job(@"{ ""Server"": ""S"" }");
      job.Host.ServerInfo = Server;
      Assert.AreEqual("0 0", $"{job.Status.Percent} {job.Status.Errors}", "nothing was begun");
      Index Ix(IndexOp op) => new Index { DatabaseName = "gone", SchemaName = "dbo", ObjectName = "T", IndexName = "I", IndexType = IndexType.CLUSTERED, FixType = op };
      job.Fix(Ix(IndexOp.REBUILD), Ix(IndexOp.SKIP), null, Ix(IndexOp.REORGANIZE));
      Assert.AreEqual("2 2 2 100", $"{job.Status.IndexesTotal} {job.Status.Fixed} {job.Status.Errors} {job.Status.Percent}");

      // A filter of PowerShell that has found nothing
      job.Fix(null);
      Assert.AreEqual("0 0", $"{job.Status.IndexesTotal} {job.Status.Errors}", "of the last one");
      Assert.AreEqual("", job.GetScript(null));
    }

    private static string[] DefaultSettings() =>
      System.IO.File.ReadAllLines(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(CoreTests).Assembly.Location), "SQLIndexManager.Core.json"));

    // What SQLIndexManager.Core.json says is allowed is allowed, and nothing else
    [TestMethod]
    public void TheCommentsOfTheSettings_AreTrue() {
      bool IsAllowed(string name, string value) {
        // Of two settings that are checked against each other, the other one out of the way
        string other = name == "SecondThreshold" ? @"""FirstThreshold"": 1, " : name == "PreDescribeSize" ? @"""MinIndexSize"": 0, " : "";
        try {
          return new Job($@"{{ ""Server"": ""S"", ""Options"": {{ {other}""{name}"": {value} }} }}") != null;
        }
        catch (ArgumentException) {
          return false;
        }
      }

      int ranges = 0, lists = 0;
      foreach (string line in DefaultSettings()) {
        System.Text.RegularExpressions.Match setting = System.Text.RegularExpressions.Regex.Match(line, @"""(\w+)"": (.+?),? *(// (.+))?$");
        string name = setting.Groups[1].Value, value = setting.Groups[2].Value, comment = setting.Groups[4].Value;
        if (!setting.Success || name == "Options") continue;
        if (value == "true" || value == "false") {
          Assert.AreEqual("", comment, name);
          continue;
        }

        System.Text.RegularExpressions.Match range = System.Text.RegularExpressions.Regex.Match(comment, @"^(\d+)\.\.(\d+)");
        if (range.Success) {
          ranges++;
          int from = int.Parse(range.Groups[1].Value), to = int.Parse(range.Groups[2].Value);
          Assert.AreEqual("False True True False", string.Join(" ", new[] { from - 1, from, to, to + 1 }.Select(_ => IsAllowed(name, _.ToString()))), name);
        }
        else if (value.StartsWith("\"")) {
          lists++;
          Type type = typeof(Options).GetProperty(name)?.PropertyType ?? typeof(Options).GetField(name).FieldType;
          Assert.AreEqual(string.Join(" ", Enum.GetNames(type).Where(_ => IsAllowed(name, $"\"{_}\"")).OrderBy(_ => _)), string.Join(" ", comment.Split(';')[0].Split(',').Select(_ => _.Trim()).OrderBy(_ => _)), name);
        }
        else
          StringAssert.StartsWith(comment, "[", name);
      }
      Assert.AreEqual("13 7", $"{ranges} {lists}");
    }

    // SQLIndexManager.Maintenance.ps1 beside the library: what it gives the Core. The server hangs up.
    // One PowerShell for all the cases: it takes longer to start than they do
    [TestMethod]
    public void TheScript_GivesSettingsTheCoreTakes() => Probe.WithServer(false, address => Probe.InFolder(files => {
      string script = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(CoreTests).Assembly.Location), "SQLIndexManager.Maintenance.ps1");
      string server = $"-Server '{address}' -Database a";
      Host host = new Host { Server = address, Databases = { "a" } };
      Host other = new Host { Server = $"tcp:{address}", Databases = { "b" }, AuthType = AuthTypes.EntraIntegrated, Encrypt = true, TrustCertificate = false, MultiSubnet = true };
      Options options = new Options {
        FirstOperation = IndexOp.UPDATE_STATISTICS_FULL, FirstThreshold = 5, SecondThreshold = 10, MinIndexSize = 1, PreDescribeSize = 2, MaxIndexSize = 600, SortInTempDb = false, LobCompaction = false, ScanHeap = false,
        IgnorePermissions = false, IgnoreReadOnlyFL = false, StatsIgnoreHoursEnabled = true, StatsIgnoreHours = 3, StatsIgnoreSampledPercent = 7, IncludeObject = new List<string> { "Order%" }, ExcludeSchemas = new List<string> { "a, b" }
      };
      string With(string setting) => $"{{ \"Options\": {{ {setting} }} }}";

      // json (null: the default file), parameters, what it says (null: whatever), what the job is given (null: there is none)
      (string Json, string Parameters, string Said, string Given)[] cases = {
        (null, "-Server S", "Databases are not told", null),
        (null, $"{server} -Log '{System.IO.Path.Combine(files, "a.log")}'", "SqlException", Job.ToJson(host, new Options())),
        (Job.ToJson(other, options), "", "SqlException", Job.ToJson(other, options)), // The defaults of the parameters do not go before it
        (Job.ToJson(other, options), server + " -AuthType Windows -Encrypt:$false -ReadOnlyIntent", null, // A parameter does
          Job.ToJson(new Host { Server = address, Databases = { "a" }, TrustCertificate = false, MultiSubnet = true, ReadOnlyIntent = true }, options)),
        (With("\"MaxDop\": 999"), server, "MaxDop: 999 is not allowed", null),
        (With("\"Treshold\": 1"), server, "Unknown setting", null),
        (With("\"StatsIgnoreHoursEnabled\": true, \"StatsIgnoreHours\": 48"), server, "in the last 48 h are left alone", Job.ToJson(host, new Options { StatsIgnoreHoursEnabled = true, StatsIgnoreHours = 48 })),
        (With("\"ExcludeObject\": [\"x//y\", \"Log*\"] // masks\n"), server, null, Job.ToJson(host, new Options { ExcludeObject = new List<string> { "x//y", "Log%" } }))
      };

      string File(string name, int i) => System.IO.Path.Combine(files, $"{name}{i}.json");
      string all = System.IO.Path.Combine(files, "all.ps1");
      System.IO.File.WriteAllLines(all, cases.Select((_, i) => {
        if (_.Json != null)
          System.IO.File.WriteAllText(File("settings", i), _.Json);
        return $"& {{ $job = $null; try {{ . '{script}' {_.Parameters}{(_.Json == null ? "" : $" -Json '{File("settings", i)}'")} }} catch {{ $_.Exception.GetType().Name + ' ' + $_.Exception.Message }}; " +
               $"if ($job) {{ [IO.File]::WriteAllText('{File("given", i)}', [SQLIndexManager.Job]::ToJson($job.Host, $job.Options)) }} }}; '<next>'";
      }));

      string[] said;
      using (System.Diagnostics.Process process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("powershell.exe", $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{all}\"") {
        UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true
      }))
        said = process.StandardOutput.ReadToEnd().Split(new[] { "<next>" }, StringSplitOptions.None);

      for (int i = 0; i < cases.Length; i++) {
        StringAssert.Contains(said[i], cases[i].Said ?? "", $"case {i}");
        if (cases[i].Given != null)
          Assert.AreEqual(cases[i].Given, System.IO.File.ReadAllText(File("given", i)), $"case {i}: {said[i]}");
      }

      string[] log = System.IO.File.ReadAllLines(System.IO.Path.Combine(files, "a.log"));
      StringAssert.EndsWith(log[0], $" - [{address}] Databases: a");
      StringAssert.Contains(log[1], " - Failed: ", "why it has ended");
    }));

    // SQLIndexManager.Core.json has every setting, with the defaults of the application
    [TestMethod]
    public void TheSettingsOfTheScript_AreComplete() =>
      Assert.AreEqual(Job.ToJson(new Options()).Replace("\r", ""), string.Join("\n", DefaultSettings().Select(_ => System.Text.RegularExpressions.Regex.Replace(_, " *//.*", ""))).Trim());

    [TestMethod]
    public void WhatIsDone_IsToldToWhoListens() {
      List<string> told = new List<string>();
      void Listen(LogEntry entry) { if (entry.Server == "listen") told.Add($"{entry.Message}/{entry.Details}"); }
      Output.Written += Listen;
      try {
        new Job(new Host { Server = "listen" }, new Options()).Run(_ => { Output.Add("done", "sql", 1500); return 0; }).Wait();
      }
      finally {
        Output.Written -= Listen;
      }
      Assert.AreEqual("Elapsed time: 00:00:01:500. done/sql", string.Join("|", told));
    }

    [TestMethod]
    public void TheSizes_AreChecked() {
      Options options = new Options { PreDescribeSize = 9999 };
      Assert.AreEqual(128, options.PreDescribeSize, "out of its range");
      options.MinIndexSize = 200;
      Assert.AreEqual("200 201", $"{options.MinIndexSize} {options.PreDescribeSize}");
      options.PreDescribeSize = 256;
      Assert.AreEqual(256, options.PreDescribeSize);
    }

  }

}
