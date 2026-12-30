# SQL Index Manager

This tool lets you quickly find out the status of your indexes and discover which databases need maintenance.

You can do maintenance through the UI, automate it with PowerShell or generate a T-SQL script to run in SSMS.

## Latest Version

You can download .zip file with the latest build of the master branch from [Releases](https://github.com/sergiisyrovatchenko/SQLIndexManager/releases)

## Key Features

* Dive deep into your databases, tables and indexes
* Incredibly fast describe scan of multiple databases
* Maintenance of several servers at once, each in its own tab
* Advice on rebuilding or reorganizing with configurable thresholds
* Smart maintenance mode that reduces blocking
* Analysis of fragmentation results
* PowerShell automation with the same settings as in the UI
* Flexible index rebuild: compression, ONLINE, fill factor and more
* Statistics and columnstore maintenance support
* Automatic T-SQL script generation
* Missing indexes with ready-to-run scripts
* Detect unused, duplicate and overlapping indexes
* Filters by schema, table, index type and size
* Support for all editions of SQL Server 2008 R2 through 2025 and Azure SQL
* DevExpress-based UI with a fully customizable layout

## Screenshots

![SQL Index Manager - Databases](Tools/Images/sql_index_manager_databases.png)

![SQL Index Manager - Indexes](Tools/Images/sql_index_manager_indexes.png)

![SQL Index Manager - Maintenance](Tools/Images/sql_index_manager_maintenance.png)

![SQL Index Manager - Progress](Tools/Images/sql_index_manager_progress.png)

![SQL Index Manager - Settings](Tools/Images/sql_index_manager_settings.png)

## How scanning works

* The goal is to find fragmented indexes with as few queries and disk reads as possible
* Two things make scans slow: a separate query for every partition, and reading fragmentation of indexes that are not needed anyway
* Only one query per database lists the indexes with their sizes
* Empty partitions, excluded schemas and tables, unwanted index types, and indexes that are too small or too large are filtered out on the server
* The same query reads properties, usage and statistics of the indexes, and the fragmentation of the small ones
* Larger indexes are read one by one afterwards, so progress is visible and the scan can be stopped at any time
* So, a database with tens of thousands of small partitions is scanned with one query instead of tens of thousands
* Columnstore indexes take one query per table

## How blocking is reduced

* While a command runs, its session is checked every 3 seconds: who blocks it and whom it blocks
* If others wait for a freshly started command for more than 10 seconds, it is cancelled to let them go first
* After a 10-second pause it is tried once more, and if it blocks others again, the index is skipped with an error that says who was waiting
* A command that has been running for more than 30 seconds is not cancelled this way, because there may be too much work to roll back
* Tabs are synchronized: the application never processes the same table in parallel, the second tab waits until the first one is done with it
* Needs `VIEW SERVER STATE` permission to see who blocks the maintenance and whom it blocks
* The query of the blocking session and of the longest waiting one is written to the log

## Automation with PowerShell 

Script `SQLIndexManager.Maintenance.ps1` does the same maintenance without the UI, for example from Task Scheduler or SQL Server Agent.
It needs only `SQLIndexManager.Core.dll` and `SQLIndexManager.Core.json` with the settings beside it. 

By default the settings are taken from `SQLIndexManager.Core.json` beside the script. With `-Json` this file is not read.

The script shows progress and blocking sessions. `Ctrl+C` also stops the command running on the server.

The exit code is 0 on success and 1 if anything failed.

```powershell
# Show T-SQL only, change nothing
.\SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database Sales, Warehouse -WhatIf

# Run the maintenance and write a log
.\SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database Sales, Warehouse -Log maintenance.log

# Use other settings: JSON text (the Copy button in Settings) or a file
.\SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database Sales -Json '{
  "Options": { "Online": true, "SecondThreshold": 40 }
}'

# From Task Scheduler or SQL Server Agent
powershell -ep Bypass -File SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database "Sales,HR"
```

You can also call `SQLIndexManager.Core.dll` from your own scripts:

```powershell
Unblock-File .\SQLIndexManager.Core.dll
Add-Type -Path .\SQLIndexManager.Core.dll

$job = [SQLIndexManager.Job]::new('{
  "Server": "SQL01", "Databases": [ "Sales" ],
  "Options": { "Online": true }
}')
$indexes = $job.Scan()

$job.GetScript($indexes) # T-SQL only
$job.Fix($indexes)       # Maintenance
```

## Tests

* `SQLIndexManager.AutoTests\Core`: T-SQL generation, settings, jobs and the PowerShell script, no UI
* `SQLIndexManager.AutoTests\UI`: tabs, grids, dialogs, settings and the application itself
* `Tools\RunCoreTests.cmd`: build and run tests only for Core
* `Tools\RunUITests.cmd`: build and run tests only for UI
* The tests don't need SQL Server to run

## Requirements

* Windows 10/11 x64 and .NET Framework 4.8 (or later)
* Visual Studio 2022/2026, DevExpress WinForms v25.2.8
* DevExpress itself does not need to be installed: the build takes its packages from nuget.org
* DevExpress license key in `%AppData%\DevExpress\DevExpress_License.txt`, without it the app is built as a trial
* Run `DevExpress.NGen.cmd` once as administrator to make the application start faster

## Upgrading from 1.0.x

The settings format has changed. To keep your connections, saved passwords and options:

* Put `ConvertSettings.ps1` next to your old `SQLIndexManager.cfg`
* Copy the created `SQLIndexManager.UI.settings` to the folder of the new version

## Future plans

* Index build progress in percent, estimated from the live execution plan
* Better ways to minimize blocking during maintenance
* Support for RESUMABLE index operations

## Code signing

Free code signing provided by [SignPath.io](https://about.signpath.io) with certificate by [SignPath Foundation](https://signpath.org).
Only `SQLIndexManager.UI.exe` and `SQLIndexManager.Core.dll` are signed and built from this repository by [GitHub Actions](.github/workflows/build-and-sign.yml).

## Privacy policy

Apart from the update check below, this program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

It connects only to the SQL Server instances you specify, and to Microsoft if you sign in with Entra.
Error reports are never sent automatically: Report issue only opens a pre-filled GitHub issue in the browser.

Update check: at most once every 12 hours the app asks the GitHub API for the latest release, sending nothing but its version.
The PowerShell script never does.

Settings, recent connections and logs are kept next to the executable, or in `%LocalAppData%\SQLIndexManager` if that folder is read-only.
Passwords are saved only if you ask, encrypted for your Windows account.

## License

Free to use, modify and share, including for commercial purposes, under the GNU General Public License v3.0.
If you distribute a modified version or a program based on this code, its source has to be available under the same license.

See [LICENSE](LICENSE) for details.
