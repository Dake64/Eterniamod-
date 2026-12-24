$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$localizationPaths = @(
    (Join-Path $repoRoot "en-US.hjson")
)

foreach ($path in $localizationPaths) {
    $content = Get-Content -Raw $path

    foreach ($item in @("WeakCurse", "BloodCurse")) {
        if ($content -notmatch "(?ms)\b$([regex]::Escape($item)):\s*\{[^}]*DisplayName:") {
            throw "$path should localize $item DisplayName."
        }

        if ($content -notmatch "(?ms)\b$([regex]::Escape($item)):\s*\{[^}]*Tooltip:\s*[^`"`r`n][^`r`n]*") {
            throw "$path should give $item a non-empty Tooltip explaining its curse tradeoff."
        }
    }

    $starterExpectations = @{
        "TrainingBlade" = "Momentum"
        "ApprenticeWand" = "Charge"
        "TrainingBow" = "Focus"
        "TrainingWhip" = "Bond"
    }

    # On any line of the tooltip: it may be one line or a block.
    foreach ($entry in $starterExpectations.GetEnumerator()) {
        if ($content -notmatch "(?ms)\b$([regex]::Escape($entry.Key)):\s*\{[^}]*Tooltip:[^}]*$([regex]::Escape($entry.Value))") {
            throw "$path should explain that $($entry.Key) builds $($entry.Value)."
        }
    }
}

Write-Host "Localization content source smoke test passed."
