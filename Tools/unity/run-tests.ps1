<#
.SYNOPSIS
  Runs the Unity tests in a separate, windowless Unity, so the editor you work in stays responsive
  (docs/UNITY_PROJECT.md, section 4.1).

.DESCRIPTION
  Unity cannot open one project twice, so the tests run in a copy of the project next to it (by default
  ..\CubeHaul3D-testrun): Assets, Packages and ProjectSettings are mirrored into it before each run; its Library is kept
  between runs, so only the first run imports everything. The results are written as NUnit XML and summed up at the end.

  The copy is mirrored from the files on disk: save your scenes and assets first.

.PARAMETER Platform
  EditMode (default) or PlayMode.

.PARAMETER Quick
  Leaves out the per-level cases in the Content category (cube-hunt's ten levels and each theme's first and last
  still run every per-level check): a few minutes instead of an hour.

.PARAMETER Filter
  Optional: only the tests whose full name matches (Unity's -testFilter, a regular expression), e.g. "DifficultyTests".

.PARAMETER UnityPath
  The Unity.exe to use. By default the Unity Hub's editor of the version in ProjectSettings\ProjectVersion.txt.

.PARAMETER CopyPath
  Where the copy of the project lives. By default ..\CubeHaul3D-testrun next to the project.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Tools\unity\run-tests.ps1 -Quick
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Tools\unity\run-tests.ps1 -Platform PlayMode
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Tools\unity\run-tests.ps1 -Filter DifficultyTests
#>
param(
    [ValidateSet('EditMode', 'PlayMode')] [string] $Platform = 'EditMode',
    [switch] $Quick,
    [string] $Filter = '',
    [string] $UnityPath = '',
    [string] $CopyPath = ''
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
if (-not $CopyPath) { $CopyPath = Join-Path (Split-Path $project -Parent) ((Split-Path $project -Leaf) + '-testrun') }

if (-not $UnityPath) {
    $versionLine = Get-Content (Join-Path $project 'ProjectSettings\ProjectVersion.txt') | Where-Object { $_ -like 'm_EditorVersion:*' } | Select-Object -First 1
    $version = ($versionLine -split ':', 2)[1].Trim()
    $UnityPath = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
}
if (-not (Test-Path $UnityPath)) { throw "Unity not found at $UnityPath (pass -UnityPath)" }

Write-Host "Mirroring the project into $CopyPath ..."
New-Item -ItemType Directory -Force -Path $CopyPath | Out-Null
foreach ($dir in 'Assets', 'Packages', 'ProjectSettings', 'LevelSources', 'LevelFormat', 'docs') {
    $from = Join-Path $project $dir
    if (Test-Path $from) {
        robocopy $from (Join-Path $CopyPath $dir) /MIR /NFL /NDL /NJH /NJS /NP | Out-Null
        if ($LASTEXITCODE -ge 8) { throw "robocopy failed for $dir ($LASTEXITCODE)" }
    }
}

$results = Join-Path $CopyPath "TestResults-$Platform.xml"
$log = Join-Path $CopyPath "TestLog-$Platform.txt"
Remove-Item $results -ErrorAction SilentlyContinue
$arguments = @('-batchmode', '-projectPath', "`"$CopyPath`"", '-runTests', '-testPlatform', $Platform,
               '-testResults', "`"$results`"", '-logFile', "`"$log`"")
if ($Platform -eq 'EditMode') { $arguments = @('-nographics') + $arguments }
if ($Quick) { $arguments += @('-testCategory', '"!Content"') }
if ($Filter) { $arguments += @('-testFilter', "`"$Filter`"") }

Write-Host "Running the $Platform tests$(if ($Quick) { ' (quick: no Content category)' }) ... (log: $log)"
$watch = [Diagnostics.Stopwatch]::StartNew()
$process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -PassThru -Wait -NoNewWindow
$watch.Stop()

if (-not (Test-Path $results)) { throw "Unity wrote no results (exit code $($process.ExitCode)); see $log" }
[xml] $xml = Get-Content $results
$run = $xml.'test-run'
Write-Host ("{0} tests: {1} passed, {2} failed, {3} skipped in {4:mm\:ss}" -f $run.total, $run.passed, $run.failed, $run.skipped, $watch.Elapsed)
$failed = $xml.SelectNodes("//test-case[@result='Failed']")
foreach ($case in $failed) {
    Write-Host ("FAILED {0}" -f $case.fullname) -ForegroundColor Red
    $message = $case.failure.message.'#cdata-section'
    if ($message) { Write-Host ("  " + ($message.Trim() -split "`n")[0]) }
}
Write-Host "Results: $results"
exit $(if ($run.failed -gt 0) { 1 } else { 0 })
