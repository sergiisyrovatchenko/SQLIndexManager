<#
.SYNOPSIS
  Index and statistics maintenance with SQLIndexManager.Core.dll.

.DESCRIPTION
  Scans the databases one by one and fixes what it finds, by the settings in SQLIndexManager.Core.json.
  Shows progress and blocking sessions. Ctrl+C stops the running command on the server.
  Exit code: 0, or 1 if anything failed.

.PARAMETER Json
  Settings: a file or JSON text (the Copy button in Settings). Comments (//) are allowed.
.PARAMETER Server
  Server name. Default: local.
.PARAMETER Database
  Database names: a, b or "a,b".
.PARAMETER AuthType
  Default: Windows, or Sql with -Credential.
.PARAMETER Credential
  Login and password.
.PARAMETER CheckCertificate
  Verify the server certificate.
.PARAMETER Log
  File to append a detailed log to: T-SQL, errors, blocking queries.
.PARAMETER ProgressSeconds
  How often to show progress. 0: never.
.PARAMETER WhatIf
  Show T-SQL only, change nothing.

.EXAMPLE
  .\SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database Sales, Warehouse -WhatIf
.EXAMPLE
  .\SQLIndexManager.Maintenance.ps1 -Server SQL01 -Database Sales -Json '{ "Options": { "Online": true } }'
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [string]$Json = 'SQLIndexManager.Core.json',
    [string]$Server = '.',
    [string[]]$Database = @(),
    [ValidateSet('Windows', 'Sql', 'EntraPassword', 'EntraIntegrated')][string]$AuthType = 'Windows',
    [pscredential]$Credential = $null,
    [switch]$Encrypt = $false,
    [switch]$CheckCertificate = $false,
    [switch]$MultiSubnet = $false,
    [switch]$ReadOnlyIntent = $false,
    [string]$Log = '',
    [ValidateRange(0, 3600)][int]$ProgressSeconds = 5
)

$ErrorActionPreference = 'Stop'
$given = $PSBoundParameters
Unblock-File "$PSScriptRoot\SQLIndexManager.Core.dll" -WhatIf:$false
Add-Type -Path "$PSScriptRoot\SQLIndexManager.Core.dll"

# --- Log
# Messages come from another thread, where a script block cannot run: they are queued here and written by Write-Log
$queue = New-Object 'Collections.Concurrent.ConcurrentQueue[SQLIndexManager.LogEntry]'
$listener = [Delegate]::CreateDelegate([Action[SQLIndexManager.LogEntry]], $queue, 'Enqueue')
if ($Log) {
    $Log = $PSCmdlet.GetUnresolvedProviderPathFromPSPath($Log)
    [IO.File]::AppendAllText($Log, '') # Fails now, not after the work
    [SQLIndexManager.Output]::add_Written($listener)
}

function Write-Log {
    $entry = $null
    $text = while ($queue.TryDequeue([ref]$entry)) {
        "$($entry.Time.ToString('yyyy-MM-dd HH:mm:ss.fff')) - $(if ($entry.Server) { "[$($entry.Server)] " })$($entry.Message)"
        if ($entry.Details) { $entry.Details }
    }
    if ($text) { [IO.File]::AppendAllLines($Log, [string[]]$text) }
}

function Stop-Log {
    [SQLIndexManager.Output]::remove_Written($listener)
    Write-Log
}

trap {
    [SQLIndexManager.Output]::Log("Failed: $($_.Exception.Message)", $null, $null)
    Stop-Log
    break
}

# --- Settings
if (-not $given.ContainsKey('Json')) { $Json = Join-Path $PSScriptRoot $Json }
if ($Json -notmatch '^\s*(\{|//.*\n)') { $Json = Get-Content -LiteralPath $Json -Raw -Encoding UTF8 }
$job = [SQLIndexManager.Job]::new($Json)
$options = $job.Options
foreach ($name in 'IncludeObject', 'ExcludeObject') { $options.$name = [string[]]@($options.$name -replace '\*', '%') }

# Parameters override JSON
foreach ($name in 'Server', 'AuthType', 'Encrypt', 'MultiSubnet', 'ReadOnlyIntent') {
    if ($given.ContainsKey($name)) { $job.Host.$name = Get-Variable $name -ValueOnly }
}
if (-not $job.Host.Server) { $job.Host.Server = $Server }
if ($CheckCertificate) { $job.Host.TrustCertificate = $false }
if ($Credential) {
    if (-not $given.ContainsKey('AuthType')) { $job.Host.AuthType = 'Sql' }
    $job.Host.User = $Credential.UserName
    $job.Host.Password = $Credential.GetNetworkCredential().Password
}

# powershell -File passes a list as one string
$names = if ($Database) { $Database -split '\s*,\s*' } else { $job.Host.Databases }
$names = @($names | Where-Object { $_ } | Select-Object -Unique)
if (-not $names) { throw 'Databases are not told: -Database, or "Databases" in -Json' }

# --- Output
# 42%  20 / 1901  Sales | dbo.Orders | PK_Orders | 1.20 GB, 00:00:15, left 00:12:30, blocked by ...
function Format-Progress {
    $status = $job.Status
    $text = '  {0,3}%  {1}  {2}, {3:hh\:mm\:ss}' -f $status.Percent, $status.IndexesText, $job.Caption, $job.OperationTime
    $left = $status.GetTimeLeft($job.Index.PagesCount, $job.OperationTime)
    if ($left) { $text += ', left {0:hh\:mm\:ss}' -f $left }
    $s = $job.Session
    if ($s.BlockedBy) { $text += ', blocked by session {0} for {1:hh\:mm\:ss} ({2}, {3}, {4})' -f $s.BlockedBy, $s.Waits, $s.BlockingLogin, $s.BlockingHost, $s.BlockingProgram }
    if ($s.Blocks) { $text += ', blocks {0} for {1:hh\:mm\:ss} (session {2}, {3}, {4}, {5})' -f $s.BlocksText, $s.BlockedWaits, $s.BlockedSession, $s.BlockedLogin, $s.BlockedHost, $s.BlockedProgram }
    $text
}

# Sampled rows for statistics, fragmentation and size for the rest
function Format-State($index) {
    if ($index.FixType -notlike 'UPDATE_STATISTICS*') { '{0:0}% {1}' -f $index.Fragmentation, [SQLIndexManager.Utils]::FormatPages($index.PagesCount) }
    elseif ($null -eq $index.StatsSampled) { 'never' }
    else { '{0:0}% sampled' -f $index.StatsSampled }
}

function Write-Done($index, $before, $number, $count) {
    $name = "$($index.SchemaName).$($index.ObjectName).$($index.IndexName)$(if ($index.IsPartitioned) { " [$($index.PartitionNumber)]" })"
    $line = '  {0,3}%  {1} / {2}  {3,-6} {4,7:n1} s  {5,-24} {6,14} -> {7,-14} {8}' -f [math]::Floor($number * 100 / $count), "$number".PadLeft("$count".Length), $count,
        $index.Progress, ($index.Duration / 1000), $index.FixType, $before, (Format-State $index), $name
    if ($index.Error) { Write-Host "$line`n         $($index.Error)" -ForegroundColor Red } else { Write-Host $line -ForegroundColor Gray }
}

# Waits for a scan or a fix and shows progress; Ctrl+C stops it on the server
function Wait-Work($task, $indexes) {
    $before = @($indexes | ForEach-Object { Format-State $_ })
    $done = 0
    $said = Get-Date
    try {
        do {
            $ended = [Threading.Tasks.Task]::WaitAny(@($task), 200) -eq 0
            while ($indexes -and $done -lt $job.Status.Fixed) {
                Write-Done $indexes[$done] $before[$done] ($done + 1) $indexes.Count
                $done++
                $said = Get-Date
            }
            Write-Log
            if (-not $ended -and $ProgressSeconds -and ((Get-Date) - $said).TotalSeconds -ge $ProgressSeconds) {
                Write-Host (Format-Progress) -ForegroundColor DarkCyan
                $said = Get-Date
            }
        } until ($ended)
    }
    finally {
        if (-not $task.IsCompleted) {
            $job.Stop().Wait()
            Stop-Log
        }
    }
    if ($task.IsFaulted) { throw $task.Exception.InnerException }
}

# --- Maintenance
[SQLIndexManager.Output]::Log("Databases: $($names -join ', ')", $null, $job.Host.Server)
Write-Host "$($job.Host.Server), $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), databases: $($names -join ', ')"
Write-Host "Below $($options.FirstThreshold)%: $($options.SkipOperation), from $($options.FirstThreshold)%: $($options.FirstOperation), from $($options.SecondThreshold)%: $($options.SecondOperation)"
if ($options.StatsIgnoreHoursEnabled) { Write-Host "Statistics updated in the last $($options.StatsIgnoreHours) h are left alone" }
if ($options.StatsIgnoreSampledPercentEnabled) { Write-Host "Statistics made of more than $($options.StatsIgnoreSampledPercent)% of the rows are left alone" }

$summary = foreach ($name in $names) {
    $job.Host.Databases = [string[]]$name
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $scan = $job.ScanAsync()
    Wait-Work $scan
    $errors = $job.Status.Errors
    $indexes = @($scan.Result | Where-Object FixType -ne 'SKIP')

    Write-Host "`n${name}: $($indexes.Count) to do, $($scan.Result.Count - $indexes.Count) to skip$(if ($errors) { ", errors: $errors (the database or an index could not be read)" })"
    if ($indexes -and $WhatIfPreference) {
        Write-Host $job.GetScript($indexes)
    }
    elseif ($indexes) {
        Wait-Work $job.FixAsync($indexes) $indexes
        $errors += $job.Status.Errors
    }

    [pscustomobject]@{
        Database = $name
        Found    = $indexes.Count
        Done     = @($indexes | Where-Object Progress -eq 'Done').Count
        Errors   = $errors
        Seconds  = [math]::Round($watch.Elapsed.TotalSeconds, 1)
    }
}

Stop-Log
$summary | Format-Table -AutoSize
if ($summary | Where-Object Errors) { exit 1 }
