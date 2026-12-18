# SQL Index Manager

This tool lets you quickly find out the status of your indexes and discover which databases need maintenance.   
You can do maintenance through the UI, or generate a T-SQL script to run in SSMS.

[SQL Index Manager – Wiki Page](https://github.com/sergiisyrovatchenko/SQLIndexManager/wiki)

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

## Latest Version

You can download .zip file with the latest build of the master branch from [Releases](https://github.com/sergeysyrovatchenko/SQLIndexManager/releases)

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

Only `SQLIndexManager.exe`, built from this repository by [GitHub Actions](.github/workflows/build-and-sign.yml), is signed. The DevExpress libraries shipped next to it are signed by their vendor.

Team roles:

* Committers and reviewers: [Sergii Syrovatchenko](https://github.com/sergiisyrovatchenko)
* Approvers: [Sergii Syrovatchenko](https://github.com/sergiisyrovatchenko)

### Privacy policy

Apart from the update check below, this program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it: it connects only to the SQL Server instances you specify. At most once every 12 hours it asks the GitHub API (`api.github.com`) for the latest release of this repository to show an update notice; the request contains no data other than the program version. Settings, layout and log files are kept locally next to the executable.

## Screenshots

![SQL Index Manager](https://habrastorage.org/webt/kp/51/5j/kp515jeoogbtnlvrtsmtjbhnr20.png)
![SQL Index Manager](https://habrastorage.org/webt/4r/3b/3y/4r3b3ygwapb7isvmir6vaeimuhw.png)
![SQL Index Manager](https://habrastorage.org/webt/cg/-q/ya/cg-qyao9faekhlogcddlur3qp_a.png)

## Code signing & privacy policy

Free code signing provided by [SignPath.io](https://about.signpath.io) with certificate by [SignPath Foundation](https://signpath.org).

Only `SQLIndexManager.exe` is signed and built from this repository by [GitHub Actions](.github/workflows/build-and-sign.yml).

Apart from the update check below, this application will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it: it connects only to the SQL Server instances you specify. At most once every 12 hours it asks the GitHub API for the latest release of this repository to show an update notice; the request contains no data other than the program version. Settings, layout and log files are kept locally next to the executable.