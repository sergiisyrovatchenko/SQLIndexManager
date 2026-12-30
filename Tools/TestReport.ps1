<#
.SYNOPSIS
  Builds and runs the tests, then writes a report: the failed ones grouped by cause, the time of every test

.DESCRIPTION
  powershell -NoProfile -ExecutionPolicy Bypass -File Tools\TestReport.ps1 [-Core | -UI] [-NoBuild] [-Open]
  Exit code: the number of failed tests
#>
[CmdletBinding()]
param(
    [switch]$NoBuild, # Use the tests already in Bin\Tests
    [switch]$Core,    # Only the tests of SQLIndexManager.Core
    [switch]$UI,      # Only the tests of the windows and settings
    [switch]$Open,    # Open the report in the browser
    [string]$Trx,     # Report on this .trx file, run nothing
    [string]$Out      # The report file, TestResults\test-report.html by default
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $root
$results = Join-Path $root 'TestResults'
if (-not $Out) { $Out = Join-Path $results 'test-report.html' }
New-Item -ItemType Directory -Force $results | Out-Null

# ---------------------------------------------------------------- run the tests (unless a trx was given)
if (-not $Trx) {
    $vs = 'C:\Program Files\Microsoft Visual Studio\18\Community'   # Visual Studio 2026; vswhere below picks the newest installed
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        # SSMS registers itself as a Visual Studio install too, with MSBuild but no test runner: skipped
        $found = @(& $vswhere -products * -prerelease -sort -property installationPath 2>$null | Where-Object {
            $_ -and (Test-Path (Join-Path $_.Trim() 'MSBuild\Current\Bin\MSBuild.exe')) -and
            (Test-Path (Join-Path $_.Trim() 'Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe')) })
        if ($found.Count -gt 0) { $vs = $found[0].Trim() }
    }
    $msbuild = Join-Path $vs 'MSBuild\Current\Bin\MSBuild.exe'
    $vstest = Get-ChildItem (Join-Path $vs 'Common7\IDE') -Recurse -Filter 'vstest.console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $vstest) { throw "vstest.console.exe not found under $vs" }

    if (-not $NoBuild) {
        Write-Host 'Building ...' -ForegroundColor Cyan
        & $msbuild (Join-Path $root 'SQLIndexManager.sln') -restore -p:Configuration=Debug '-p:Platform=Any CPU' -m -v:m -nologo | Out-Host
        if ($LASTEXITCODE -ne 0) { throw 'The build failed; there is nothing to test.' }
    }
    $bin = Join-Path $root 'Bin\Tests'
    $dll = Join-Path $bin 'SQLIndexManager.AutoTests.dll'
    if (-not (Test-Path $dll)) { throw "$dll not found; run without -NoBuild." }
    # Two processes side by side: within one, the tests of the windows wait for each other. DatabasesTests takes as long as all the
    # others together, a new class goes to these by itself
    $coreTests = 'FullyQualifiedName~SQLIndexManager.AutoTests.Core.'
    $uiTests = 'FullyQualifiedName~SQLIndexManager.AutoTests.UI.'
    $databases = $uiTests + 'DatabasesTests'
    $others = "($uiTests&FullyQualifiedName!~.DatabasesTests)"
    $filters = @(if ($Core -and -not $UI) { $coreTests } elseif ($UI -and -not $Core) { $databases, $others } else { "$databases|$coreTests", $others })

    Write-Host 'Running the tests ...' -ForegroundColor Cyan
    $Trx = Join-Path $results 'tests.trx'
    if (Test-Path $Trx) { Remove-Item $Trx -Force }
    $runs = @(for ($i = 0; $i -lt $filters.Count; $i++) {
        $file = Join-Path $results "tests$i.trx"
        $log = Join-Path $results "tests$i.log"
        Remove-Item $file, $log -Force -ErrorAction SilentlyContinue
        $vsArgs = @($dll, "/TestAdapterPath:$bin", '/Platform:x64', "/Logger:trx;LogFileName=tests$i.trx", "/ResultsDirectory:$results", "/TestCaseFilter:$($filters[$i])") | ForEach-Object { "`"$_`"" }
        [pscustomobject]@{ Trx = $file; Log = $log; Process = Start-Process $vstest.FullName $vsArgs -NoNewWindow -PassThru -RedirectStandardOutput $log }
    })
    $runs.Process | Wait-Process

    # Into one trx; a run that wrote none has not run its tests: that is not a success
    foreach ($run in $runs) {
        if (-not (Test-Path $run.Trx)) { throw "No test results: $($run.Trx) was not written.`n$(Get-Content $run.Log -Raw)" }
    }
    [xml]$all = Get-Content -LiteralPath $runs[0].Trx -Encoding UTF8
    foreach ($run in ($runs | Select-Object -Skip 1)) {
        [xml]$part = Get-Content -LiteralPath $run.Trx -Encoding UTF8
        foreach ($list in 'Results', 'TestDefinitions', 'TestEntries') {
            foreach ($node in @($part.TestRun.$list.ChildNodes)) { [void]$all.TestRun.SelectSingleNode("*[local-name()='$list']").AppendChild($all.ImportNode($node, $true)) }
        }
        foreach ($count in $part.TestRun.ResultSummary.Counters.Attributes) {
            $sum = $all.TestRun.ResultSummary.Counters.Attributes[$count.Name]
            $sum.Value = [string]([int]$sum.Value + [int]$count.Value)
        }
        if ($part.TestRun.ResultSummary.outcome -eq 'Failed') { $all.TestRun.ResultSummary.outcome = 'Failed' }
        $times = $all.TestRun.Times; $other = $part.TestRun.Times
        if ([DateTimeOffset]::Parse($other.start) -lt [DateTimeOffset]::Parse($times.start)) { $times.start = $other.start }
        if ([DateTimeOffset]::Parse($other.finish) -gt [DateTimeOffset]::Parse($times.finish)) { $times.finish = $other.finish }
    }
    $all.Save($Trx)
    Remove-Item @($runs.Trx + $runs.Log) -Force -ErrorAction SilentlyContinue
    # The trx logger leaves an empty Deploy_<user> <time> folder per run
    Get-ChildItem $results -Directory -Filter 'Deploy_*' | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
}
if (-not (Test-Path $Trx)) { throw "No test results: $Trx was not written." }

# ---------------------------------------------------------------- read the trx
[xml]$doc = Get-Content -LiteralPath $Trx -Encoding UTF8
$ns = New-Object System.Xml.XmlNamespaceManager($doc.NameTable)
$ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')

$classOf = @{}
foreach ($u in $doc.SelectNodes('//t:TestDefinitions/t:UnitTest', $ns)) {
    $m = $u.SelectSingleNode('t:TestMethod', $ns)
    if ($m) { $classOf[$u.id] = ($m.className -split ',')[0] -replace '^.*\.', '' }
}

function Get-Cause([string]$message) {
    if ($message -match "Could not find file '([^']+)'") {
        return @{ Key = "File not found: $(Split-Path $Matches[1] -Leaf)"; Kind = 'file'
                  Hint = "A file the test reads is missing: $($Matches[1])" }
    }
    if ($message -match 'threw exception:\s*([\w\.]+)') {
        return @{ Key = "Exception: $($Matches[1] -replace '^.*\.', '')"; Kind = 'exception'
                  Hint = 'The test did not reach its checks: the code under test (or the test itself) threw. Start from the first line of the stack trace.' }
    }
    if ($message -match '^\s*(Assert|CollectionAssert|StringAssert)\.\w+ failed') {
        return @{ Key = 'Assertion failed'; Kind = 'assertion'
                  Hint = 'The code ran and gave another result than the test expects: either a regression in the product or an expectation that is out of date.' }
    }
    return @{ Key = 'Other'; Kind = 'other'; Hint = 'Not recognised by Tools\TestReport.ps1 (Get-Cause); read the message.' }
}

# A duration for people: 87 ms, 4.2 s, 1 min 05 s
function Dur([double]$ms) {
    $inv = [Globalization.CultureInfo]::InvariantCulture   # A point, whatever the machine's culture
    if ($ms -lt 1000) { return [string]::Format($inv, '{0:0} ms', $ms) }
    if ($ms -lt 60000) { return [string]::Format($inv, '{0:0.0} s', $ms / 1000) }
    return [string]::Format($inv, '{0} min {1:00} s', [math]::Floor($ms / 60000), [math]::Floor(($ms % 60000) / 1000))
}

$tests = New-Object System.Collections.Generic.List[object]
foreach ($r in $doc.SelectNodes('//t:Results/t:UnitTestResult', $ns)) {
    $ms = 0.0
    if ($r.duration) { try { $ms = [TimeSpan]::Parse($r.duration, [Globalization.CultureInfo]::InvariantCulture).TotalMilliseconds } catch { $ms = 0.0 } }
    $msgNode = $r.SelectSingleNode('t:Output/t:ErrorInfo/t:Message', $ns)
    $stackNode = $r.SelectSingleNode('t:Output/t:ErrorInfo/t:StackTrace', $ns)
    $message = ''; if ($msgNode) { $message = $msgNode.InnerText.Trim() }
    $stack = ''; if ($stackNode) { $stack = $stackNode.InnerText }
    $where = ''
    foreach ($line in ($stack -split "`n")) {
        if ($line -match ' in (.+SQLIndexManager\.AutoTests\\.+\.cs):line (\d+)' -and $line -notmatch 'Probe\.cs') { $where = (($Matches[1] -replace [regex]::Escape($root + '\'), '') + ':' + $Matches[2]); break }
    }
    $class = $classOf[$r.testId]; if (-not $class) { $class = '(unknown)' }
    $passed = $r.outcome -eq 'Passed'
    $skipped = $r.outcome -eq 'Inconclusive' -or $r.outcome -eq 'NotExecuted'
    $cause = $null
    if (-not $passed -and -not $skipped) {
        $cause = Get-Cause $message
        if ($cause.Key -eq 'Assertion failed') { $cause.Key = "Assertion failed in $class" }
    }
    $tests.Add([pscustomobject]@{ Name = $r.testName; Class = $class; Passed = $passed; Skipped = $skipped; Outcome = $r.outcome; Message = $message; Where = $where; Cause = $cause; Ms = $ms })
}

# Time: the sum of the tests' own durations, and the wall clock of the run (start of the run to its end: discovery,
# and the start of the test host are in the second figure only)
$sumMs = ($tests | Measure-Object Ms -Sum).Sum; if (-not $sumMs) { $sumMs = 0.0 }
$wallMs = $null
$times = $doc.SelectSingleNode('//t:Times', $ns)
if ($times -and $times.start -and $times.finish) { try { $wallMs = ([DateTimeOffset]::Parse($times.finish) - [DateTimeOffset]::Parse($times.start)).TotalMilliseconds } catch { $wallMs = $null } }
$wallText = ''; if ($wallMs -ne $null) { $wallText = Dur $wallMs }

$total = $tests.Count
$failed = @($tests | Where-Object { -not $_.Passed -and -not $_.Skipped })
$skippedTests = @($tests | Where-Object { $_.Skipped })
$passedCount = $total - $failed.Count - $skippedTests.Count
$causes = @($failed | Group-Object { $_.Cause.Key } | Sort-Object @{ Expression = 'Count'; Descending = $true }, Name)

# ---------------------------------------------------------------- console
Write-Host ''
Write-Host ("{0} tests: {1} passed, {2} failed, {3} skipped" -f $total, $passedCount, $failed.Count, $skippedTests.Count) -ForegroundColor $(if ($failed.Count) { 'Red' } else { 'Green' })
Write-Host ("time: {0} in the tests{1}" -f (Dur $sumMs), $(if ($wallText) { ", $wallText for the whole run" } else { '' }))
foreach ($t in ($tests | Sort-Object Ms -Descending | Select-Object -First 5)) { Write-Host ("  {0,9}  {1}.{2}" -f (Dur $t.Ms), $t.Class, $t.Name) -ForegroundColor DarkGray }
foreach ($c in $causes) { Write-Host ("  {0,3}  {1}" -f $c.Count, $c.Name) }
foreach ($g in ($skippedTests | Group-Object { (($_.Message -replace '\s+', ' ').Trim() -replace '^(.{110}).+$', '$1...') })) { Write-Host ("  {0,3}  skipped: {1}" -f $g.Count, $g.Name) -ForegroundColor Yellow }

# ---------------------------------------------------------------- html
function Enc([string]$s) { return [System.Net.WebUtility]::HtmlEncode($s) }
function Short([string]$s, [int]$max) { $one = ($s -replace '\s+', ' ').Trim(); if ($one.Length -gt $max) { return $one.Substring(0, $max) + '...' } return $one }

$sb = New-Object System.Text.StringBuilder
[void]$sb.Append(@'
<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Test report</title>
<style>
:root { --surface:#fcfcfb; --panel:#ffffff; --ink:#0b0b0b; --ink2:#52514e; --muted:#898781; --grid:#e1e0d9; --bar:#2a78d6; --good:#0ca30c; --critical:#d03b3b; }
@media (prefers-color-scheme: dark) { :root { --surface:#1a1a19; --panel:#222220; --ink:#f0efec; --ink2:#c3c2b7; --grid:#2c2c2a; --bar:#3987e5; } }
* { box-sizing: border-box; }
body { margin:0; padding:24px 16px 48px; background:var(--surface); color:var(--ink); font:14px/1.45 "Segoe UI", system-ui, sans-serif; }
main { max-width:980px; margin:0 auto; }
h1 { font-size:22px; margin:0 0 16px; } h2 { font-size:16px; margin:32px 0 10px; }
.sub { color:var(--ink2); margin:0 0 20px; }
.tiles { display:flex; gap:12px; flex-wrap:wrap; }
.tile { background:var(--panel); border:1px solid var(--grid); border-radius:8px; padding:12px 16px; min-width:150px; }
.tile b { display:block; font-size:28px; font-weight:600; line-height:1.2; }
.tile span { color:var(--ink2); }
.dot { display:inline-block; width:10px; height:10px; border-radius:50%; margin-right:6px; }
.rows { display:grid; grid-template-columns:minmax(180px, 38%) 1fr; gap:6px 12px; align-items:center; }
.rows .label { overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
.rows a { color:inherit; text-decoration:none; } .rows a:hover { text-decoration:underline; }
.track { display:flex; align-items:center; gap:8px; }
.bar { height:14px; background:var(--bar); border-radius:0 4px 4px 0; min-width:3px; }
.count { font-variant-numeric:tabular-nums; }
details { background:var(--panel); border:1px solid var(--grid); border-radius:8px; margin:0 0 10px; }
summary { padding:10px 14px; cursor:pointer; font-weight:600; }
summary small { font-weight:400; color:var(--ink2); margin-left:6px; }
.hint { margin:0; padding:0 14px 10px; color:var(--ink2); }
.scroll { overflow-x:auto; }
table { border-collapse:collapse; width:100%; }
th, td { text-align:left; padding:6px 14px; border-top:1px solid var(--grid); vertical-align:top; }
th { color:var(--ink2); font-weight:600; white-space:nowrap; }
td.num, th.num { text-align:right; font-variant-numeric:tabular-nums; }
.nw { white-space:nowrap; }
tr.grp { cursor:pointer; } tr.grp:hover td { background:color-mix(in srgb, var(--grid) 35%, transparent); }
.tw { border:0; background:none; color:var(--ink2); font-size:13px; line-height:1; padding:0 6px 0 0; cursor:pointer; display:inline-block; width:20px; text-align:left; }
.tw::before { content:'\25B8'; } .tw[aria-expanded='true']::before { content:'\25BE'; }
tr.sub td { border-top:1px dashed var(--grid); color:var(--ink2); padding-top:4px; padding-bottom:4px; }
td.subname { padding-left:38px; overflow-wrap:anywhere; }
.why { font-family:Consolas, monospace; font-size:12px; color:var(--ink2); margin-top:2px; }
.all { float:right; font-weight:400; } .all button { border:1px solid var(--grid); background:none; color:var(--ink2); border-radius:4px; padding:1px 8px; margin-left:6px; font:inherit; font-size:12px; cursor:pointer; }
td.msg { font-family:Consolas, monospace; font-size:12.5px; min-width:340px; overflow-wrap:anywhere; }
td.loc { white-space:nowrap; color:var(--ink2); font-family:Consolas, monospace; font-size:12.5px; }
.split { display:flex; gap:2px; height:10px; min-width:120px; }
.split i { display:block; height:100%; border-radius:2px; }
.ok { color:var(--ink2); }
#tip { position:fixed; pointer-events:none; background:var(--ink); color:var(--surface); padding:4px 8px; border-radius:4px; font-size:12px; display:none; z-index:9; max-width:360px; }
</style></head><body><main>
'@)

$stamp = (Get-Date).ToString('yyyy-MM-dd HH:mm')
[void]$sb.Append("<h1>Unit tests</h1>")
[void]$sb.Append("<div class='tiles'><div class='tile'><b>$total</b><span>tests</span></div>")
[void]$sb.Append("<div class='tile'><b>$passedCount</b><span><i class='dot' style='background:var(--good)'></i>&#10003; passed</span></div>")
[void]$sb.Append("<div class='tile'><b>$($failed.Count)</b><span><i class='dot' style='background:var(--critical)'></i>&#10007; failed</span></div>")
[void]$sb.Append("<div class='tile'><b>$($skippedTests.Count)</b><span>skipped</span></div>")
$wallNote = ''; if ($wallText) { $wallNote = ", $wallText for the whole run" }
[void]$sb.Append("<div class='tile'><b>$(Dur $sumMs)</b><span>in the tests$wallNote</span></div></div>")

if ($failed.Count -eq 0) {
    [void]$sb.Append("<h2>Nothing fails</h2><p class='sub'>$passedCount of $total tests passed, $($skippedTests.Count) skipped.</p>")
} else {
    $max = ($causes | Measure-Object Count -Maximum).Maximum
    [void]$sb.Append("<h2>Failed tests by cause</h2><div class='rows'>")
    $i = 0
    foreach ($c in $causes) {
        $i++
        $pct = [math]::Round(100.0 * $c.Count / $max, 1)
        $share = [math]::Round(100.0 * $c.Count / $failed.Count)
        $tip = Enc ("{0}: {1} of {2} failed tests ({3}%)" -f $c.Name, $c.Count, $failed.Count, $share)
        [void]$sb.Append("<div class='label' title='$(Enc $c.Name)'><a href='#cause$i'>$(Enc $c.Name)</a></div>")
        [void]$sb.Append("<div class='track' data-tip='$tip'><div class='bar' style='width:calc(($pct%) * 0.88)'></div><span class='count'>$($c.Count)</span></div>")
    }
    [void]$sb.Append("</div><h2>Causes in detail</h2>")
    $i = 0
    foreach ($c in $causes) {
        $i++
        $openAttr = ''; if ($i -eq 1) { $openAttr = ' open' }
        $word = 'tests'; if ($c.Count -eq 1) { $word = 'test' }
        [void]$sb.Append("<details id='cause$i'$openAttr><summary>$(Enc $c.Name)<small>$($c.Count) $word</small></summary>")
        [void]$sb.Append("<p class='hint'>$(Enc $c.Group[0].Cause.Hint)</p><div class='scroll'><table><tr><th>Test</th><th class='num'>Time</th><th>Message</th><th>Where</th></tr>")
        foreach ($t in ($c.Group | Sort-Object Class, Name)) {
            [void]$sb.Append("<tr><td>$(Enc $t.Class).<wbr>$(Enc $t.Name)</td><td class='num nw'>$(Dur $t.Ms)</td><td class='msg'>$(Enc (Short $t.Message 400))</td><td class='loc'>$(Enc $t.Where)</td></tr>")
        }
        [void]$sb.Append("</table></div></details>")
    }
}

if ($skippedTests.Count -gt 0) {
    [void]$sb.Append("<h2>Skipped tests</h2><details open><summary>Could not run here<small>$($skippedTests.Count) tests</small></summary><div class='scroll'><table><tr><th>Test</th><th>Why</th></tr>")
    foreach ($t in ($skippedTests | Sort-Object Class, Name)) { [void]$sb.Append("<tr><td>$(Enc $t.Class).<wbr>$(Enc $t.Name)</td><td class='msg'>$(Enc (Short $t.Message 400))</td></tr>") }
    [void]$sb.Append("</table></div></details>")
}
$gi = 0
[void]$sb.Append("<h2>By test class</h2><details open><summary>All classes<small>$total tests; a class opens the list of its tests</small><span class='all'><button type='button' id='openAll'>Expand all</button><button type='button' id='closeAll'>Collapse all</button></span></summary><div class='scroll'><table><tr><th>Class</th><th class='num'>Tests</th><th class='num'>Passed</th><th class='num'>Failed</th><th>Passed / failed</th><th class='num'>Time</th></tr>")
foreach ($g in ($tests | Group-Object Class | Sort-Object @{ Expression = { ($_.Group | Measure-Object Ms -Sum).Sum }; Descending = $true }, Name)) {
    $f = @($g.Group | Where-Object { -not $_.Passed -and -not $_.Skipped }).Count
    $p = @($g.Group | Where-Object { $_.Passed }).Count
    $bar = "<div class='split' data-tip='$(Enc $g.Name): $p passed, $f failed'>"
    if ($p -gt 0) { $bar += "<i style='flex:$p;background:var(--good)'></i>" }
    if ($f -gt 0) { $bar += "<i style='flex:$f;background:var(--critical)'></i>" }
    $bar += '</div>'
    $fText = "$f"; if ($f -eq 0) { $fText = "<span class='ok'>0</span>" }
    # The class row opens the list of its tests (the slowest first, a bar per test on the scale of the class's slowest);
    # a class with a failed test starts open
    $gi++
    $expanded = 'false'; $hiddenAttr = ' hidden'
    if ($f -gt 0) { $expanded = 'true'; $hiddenAttr = '' }
    [void]$sb.Append("<tr class='grp' data-group='g$gi'><td><button type='button' class='tw' aria-expanded='$expanded' aria-label='Tests of $(Enc $g.Name)'></button>$(Enc $g.Name)</td><td class='num'>$($g.Count)</td><td class='num'>$p</td><td class='num'>$fText</td><td>$bar</td><td class='num nw'>$(Dur (($g.Group | Measure-Object Ms -Sum).Sum))</td></tr>")
    $classMax = ($g.Group | Measure-Object Ms -Maximum).Maximum; if (-not $classMax -or $classMax -le 0) { $classMax = 1.0 }
    foreach ($t in ($g.Group | Sort-Object @{ Expression = 'Ms'; Descending = $true }, Name)) {
        $result = '&#10003; passed'; if ($t.Skipped) { $result = 'skipped' } elseif (-not $t.Passed) { $result = '&#10007; failed' }
        $width = [math]::Round(100.0 * $t.Ms / $classMax, 1).ToString([Globalization.CultureInfo]::InvariantCulture)
        $tipText = Enc ("{0}: {1}" -f $t.Name, (Dur $t.Ms))
        $why = ''; if (-not $t.Passed -and $t.Message) { $why = "<div class='why'>$(Enc (Short $t.Message 300))</div>" }
        [void]$sb.Append("<tr class='sub g$gi'$hiddenAttr><td class='subname'>$(Enc $t.Name)$why</td><td colspan='3' class='num nw'>$result</td><td><div class='track' data-tip='$tipText'><div class='bar' style='width:$width%'></div></div></td><td class='num nw'>$(Dur $t.Ms)</td></tr>")
    }
}
[void]$sb.Append("<tr><td><b>Total</b></td><td class='num'><b>$total</b></td><td class='num'><b>$passedCount</b></td><td class='num'><b>$($failed.Count)</b></td><td></td><td class='num nw'><b>$(Dur $sumMs)</b></td></tr>")
[void]$sb.Append("</table></div></details>")
[void]$sb.Append(@'
<div id="tip"></div>
<script>
(function () {
  var tip = document.getElementById('tip');
  document.addEventListener('mousemove', function (e) {
    var el = e.target.closest ? e.target.closest('[data-tip]') : null;
    if (!el) { tip.style.display = 'none'; return; }
    tip.textContent = el.getAttribute('data-tip');
    tip.style.display = 'block';
    var x = Math.min(e.clientX + 12, window.innerWidth - tip.offsetWidth - 8);
    tip.style.left = Math.max(8, x) + 'px';
    tip.style.top = (e.clientY + 16) + 'px';
  });
  // a class row opens / closes the rows of its tests
  function setGroup(row, open) {
    var rows = document.querySelectorAll('tr.sub.' + row.getAttribute('data-group'));
    for (var i = 0; i < rows.length; i++) rows[i].hidden = !open;
    row.querySelector('.tw').setAttribute('aria-expanded', open ? 'true' : 'false');
  }
  document.addEventListener('click', function (e) {
    var row = e.target.closest ? e.target.closest('tr.grp') : null;
    if (row) setGroup(row, row.querySelector('.tw').getAttribute('aria-expanded') !== 'true');
  });
  function setAll(open) { return function (e) { e.preventDefault(); var g = document.querySelectorAll('tr.grp'); for (var i = 0; i < g.length; i++) setGroup(g[i], open); }; }
  document.getElementById('openAll').addEventListener('click', setAll(true));
  document.getElementById('closeAll').addEventListener('click', setAll(false));
  // a cause opened from its bar
  window.addEventListener('hashchange', function () {
    var d = document.getElementById(location.hash.slice(1));
    if (d && d.tagName === 'DETAILS') d.open = true;
  });
})();
</script>
</main></body></html>
'@)

[System.IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
Write-Host ''
Write-Host "Report: $Out"
if ($Open) { Start-Process $Out }
exit $failed.Count
