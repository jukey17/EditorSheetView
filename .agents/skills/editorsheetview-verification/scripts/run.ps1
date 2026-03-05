param(
    [string]$UnityPath = $env:UNITY_EDITOR_PATH,
    [string]$ProjectPath,
    [string]$TestPlatform = "EditMode",
    [string]$TestFilter,
    [string]$ResultsPath,
    [string]$LogPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$repoRoot = $null

try {
    $repoRoot = (& git -C $scriptDir rev-parse --show-toplevel 2>$null)
} catch {
    $repoRoot = $null
}

if (-not $repoRoot) {
    $repoRoot = Resolve-Path (Join-Path $scriptDir "..\\..\\..\\..")
}

if ($ProjectPath) {
    $repoRoot = Resolve-Path $ProjectPath
}

function Get-ProjectUnityVersion {
    param(
        [Parameter(Mandatory = $true)][string]$RootPath
    )

    $projectVersionFile = Join-Path $RootPath "ProjectSettings\\ProjectVersion.txt"
    if (-not (Test-Path $projectVersionFile)) {
        throw "editorsheetview-verification: ProjectVersion.txt was not found at $projectVersionFile."
    }

    $versionLine = Get-Content $projectVersionFile | Where-Object { $_ -match '^m_EditorVersion:\s*(.+)$' } | Select-Object -First 1
    if (-not $versionLine) {
        throw "editorsheetview-verification: m_EditorVersion was not found in $projectVersionFile."
    }

    return $versionLine.Split(':', 2)[1].Trim()
}

function Get-UnityHubInstallRoots {
    $roots = [System.Collections.Generic.List[string]]::new()

    $secondaryInstallPathFile = Join-Path $env:APPDATA "UnityHub\\secondaryInstallPath.json"
    if (Test-Path $secondaryInstallPathFile) {
        try {
            $secondaryInstallPath = (Get-Content -Raw $secondaryInstallPathFile | ConvertFrom-Json)
            if ($secondaryInstallPath -is [string] -and -not [string]::IsNullOrWhiteSpace($secondaryInstallPath)) {
                $roots.Add($secondaryInstallPath)
            }
        } catch {
        }
    }

    foreach ($defaultRoot in @(
        "C:\\Program Files\\Unity\\Hub\\Editor",
        "C:\\Program Files\\Unity Hub\\Editor"
    )) {
        $roots.Add($defaultRoot)
    }

    return $roots | Select-Object -Unique
}

function Resolve-UnityEditorPath {
    param(
        [Parameter(Mandatory = $true)][string]$RootPath,
        [string]$ExplicitUnityPath
    )

    if ($ExplicitUnityPath) {
        return $ExplicitUnityPath
    }

    $unityVersion = Get-ProjectUnityVersion -RootPath $RootPath
    foreach ($installRoot in Get-UnityHubInstallRoots) {
        $candidatePath = Join-Path $installRoot "$unityVersion\\Editor\\Unity.exe"
        if (Test-Path $candidatePath) {
            return $candidatePath
        }
    }

    throw "editorsheetview-verification: Unity editor for version $unityVersion could not be resolved from Unity Hub install paths. Set UNITY_EDITOR_PATH or pass -UnityPath."
}

function ConvertTo-ProcessArgumentString {
    param(
        [Parameter(Mandatory = $true)][string[]]$Arguments
    )

    $escapedArguments = foreach ($argument in $Arguments) {
        if ($argument -match '[\s"]') {
            '"' + $argument.Replace('"', '\"') + '"'
        } else {
            $argument
        }
    }

    return ($escapedArguments -join ' ')
}

$UnityPath = Resolve-UnityEditorPath -RootPath $repoRoot -ExplicitUnityPath $UnityPath

if (-not (Test-Path $UnityPath)) {
    throw "editorsheetview-verification: Unity executable was not found at $UnityPath."
}

if (-not $ResultsPath) {
    $resultsDir = "TestResults"
    New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot $resultsDir) | Out-Null
    $ResultsPath = Join-Path $resultsDir "$TestPlatform-results.xml"
}

if (-not $LogPath) {
    $logDir = "Temp\\Codex\\TestResults"
    New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot $logDir) | Out-Null
    $LogPath = Join-Path $logDir "$TestPlatform-unity.log"
}

$arguments = @(
    "-batchmode",
    "-nographics",
    "-projectPath", $repoRoot,
    "-runTests",
    "-testPlatform", $TestPlatform,
    "-testResults", $ResultsPath,
    "-logFile", $LogPath
)

if ($TestFilter) {
    $arguments += @("-testFilter", $TestFilter)
}

Write-Host "Running Unity tests with editor: $UnityPath"
Write-Host "Project path: $repoRoot"
Write-Host "Test platform: $TestPlatform"
Write-Host "Results path: $ResultsPath"
Write-Host "Log path: $LogPath"
if ($TestFilter) {
    Write-Host "Test filter: $TestFilter"
}

$processStartInfo = [System.Diagnostics.ProcessStartInfo]::new()
$processStartInfo.FileName = $UnityPath
$processStartInfo.UseShellExecute = $false
$processStartInfo.WorkingDirectory = $repoRoot
$processStartInfo.Arguments = ConvertTo-ProcessArgumentString -Arguments $arguments

$process = [System.Diagnostics.Process]::Start($processStartInfo)
$process.WaitForExit()

if ($process.ExitCode -ne 0) {
    throw "editorsheetview-verification: Unity test run failed with exit code $($process.ExitCode). See $LogPath for details."
}

if (-not (Test-Path $ResultsPath)) {
    throw "editorsheetview-verification: Unity exited successfully but test results were not created at $ResultsPath. See $LogPath for details."
}

Write-Host "editorsheetview-verification: test results written to $ResultsPath"
