# SQL Index Manager

This tool lets you quickly find out the status of your indexes and discover which databases need maintenance.   
You can do maintenance through the UI, or generate a T-SQL script to run in SSMS.

## Key Features

* An incredibly fast describe engine
* Multiple databases scanning
* Advice on rebuilding or reorganizing
* Analysis of fragmentation results
* Configurable fragmentation thresholds
* One-click maintenance
* Command-line automation
* Automatic T-SQL script generation
* Columnstore maintenance support
* Statistics maintenance
* Collecting missing indexes
* Detect duplicate indexes
* Drop or disable unused indexes
* Index rebuild with compression options
* Support for any editions of SQL Server 2008+ and Azure
* And a lot of other improvements :)

## Screenshots

![SQL Index Manager](https://habrastorage.org/webt/kp/51/5j/kp515jeoogbtnlvrtsmtjbhnr20.png)
![SQL Index Manager](https://habrastorage.org/webt/4r/3b/3y/4r3b3ygwapb7isvmir6vaeimuhw.png)
![SQL Index Manager](https://habrastorage.org/webt/cg/-q/ya/cg-qyao9faekhlogcddlur3qp_a.png)

## How scanning works

* The goal is to find fragmented indexes with as few queries and disk reads as possible
* Two things make scans slow: a separate query for every partition, and reading fragmentation of indexes that are not needed anyway
* Only one query per database lists the indexes with their sizes
* Empty partitions, excluded schemas and tables, unwanted index types, and indexes that are too small or too large are filtered out on the server
* The same query reads properties, usage and statistics of the indexes, and the fragmentation of the small ones
* Larger indexes are read one by one afterwards, so progress is visible and the scan can be stopped at any time
* So, a database with tens of thousands of small partitions is scanned with one query instead of tens of thousands
* Columnstore indexes take one query per table

## Requirements

* Windows 10/11 x64 and .NET Framework 4.8 (or later)
* Visual Studio 2022/2026, DevExpress WinForms v25.2.8
* DevExpress itself does not need to be installed: the build takes its packages from nuget.org
* DevExpress license key in `%AppData%\DevExpress\DevExpress_License.txt`, without it the app is built as a trial

## License

Free to use, modify and share, including for commercial purposes, under the GNU General Public License v3.0.
If you distribute a modified version or a program based on this code, its source has to be available under the same license.

See [LICENSE](LICENSE) for details.
