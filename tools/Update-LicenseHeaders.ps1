# Update license headers in all .cs files to MIT
 
[CmdletBinding()]
param(
    [string]$Root = (Split-Path -Parent $MyInvocation.MyCommand.Path),
    [switch]$Check
)
 
Set-Location (Resolve-Path $Root)
 
$newHeader = @'
/*
 * SmartHopper Provider SDK
 * Copyright (c) {year} Marc Roca Musach + SmartHopper Community
 *
 * Licensed under the MIT License. See LICENSE in the repository root
 * for license information.
 */
'@

$currentYear = (Get-Date).Year
$initialYear = 2024

if ($currentYear -eq $initialYear) {
    $yearRange = "$initialYear"
}
else {
    $yearRange = "$initialYear-$currentYear"
}

$newHeader = $newHeader.Replace('{year}', $yearRange)
 
function Remove-ExistingHeader {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Text
    )
 
    # Normalize: remove BOM if present.
    $t = $Text -replace '^[\uFEFF]', ''
 
    # Strip leading whitespace.
    $t = $t.TrimStart("`r", "`n", " ", "`t")
 
    # Case 1: Block comment header at the very beginning.
    if ($t -match '^/\*') {
        $endIdx = $t.IndexOf('*/')
        if ($endIdx -ge 0) {
            $after = $t.Substring($endIdx + 2)
            return $after.TrimStart("`r", "`n", " ", "`t")
        }

        return $t
    }
 
    # Case 2: Line comment header (// ...), possibly with blank lines between.
    if ($t -match '^//') {
        $lines = $t -split "`r?`n"
        $idx = 0
        while ($idx -lt $lines.Length) {
            $line = $lines[$idx]
            if ($line -match '^\s*//') {
                $idx++
                continue
            }
 
            if ($line -match '^\s*$') {
                # Allow blank lines inside the header.
                $idx++
                continue
            }
 
            break
        }
 
        $remaining = $lines[$idx..($lines.Length - 1)] -join "`r`n"
        return $remaining.TrimStart("`r", "`n")
    }
 
    return $t
}
 
$csprojHeader = @'
<!--
  SmartHopper Provider SDK
  Copyright (c) {year} Marc Roca Musach + SmartHopper Community

  Licensed under the MIT License. See LICENSE in the repository root
  for license information.
-->
'@

$csprojHeader = $csprojHeader.Replace('{year}', $yearRange)

function Remove-ExistingCsprojHeader {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Text
    )

    # Normalize: remove BOM if present
    $t = $Text -replace '^[\uFEFF]', ''
    
    # Strip leading whitespace
    $t = $t.TrimStart("`r", "`n", " ", "`t")
    
    # Remove XML comment header at the beginning
    if ($t -match '^<!--') {
        $endIdx = $t.IndexOf('-->')
        if ($endIdx -ge 0) {
            $after = $t.Substring($endIdx + 3)
            return $after.TrimStart("`r", "`n", " ", "`t")
        }
        return $t
    }
    
    return $t
}

$changedCount = 0
 
Get-ChildItem -Path "..\src", "..\tests" -Recurse -Filter *.cs | ForEach-Object {
    try {
        $path = $_.FullName
 
        # Skip auto-generated files like Resources.Designer.cs
        if ($_.Name -match '\.Designer\.cs$') {
            Write-Host "Skipping auto-generated file: $path" -ForegroundColor Gray
            return
        }
 
        # Read as UTF-8 text (handles BOM correctly)
        $content = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
 
        $body = Remove-ExistingHeader -Text $content
        $normalized = ($newHeader + "`r`n`r`n" + $body.TrimStart("`r", "`n"))
 
        # Normalize line endings for comparison to avoid false positives
        $normalizedForComparison = $normalized -replace "\r\n", "`n"
        $originalForComparison = ($content -replace '^[\uFEFF]', '') -replace "\r?\n", "`n"
        $isDifferent = $normalizedForComparison -ne $originalForComparison
        if ($isDifferent) {
            $changedCount++
        }

        if (-not $Check) {
            [System.IO.File]::WriteAllText($path, $normalized, [System.Text.Encoding]::UTF8)
            if ($isDifferent) {
                Write-Host "Header normalized: $path"
            }
        }
    }
    catch {
        Write-Host "Error updating $($_.FullName): $_" -ForegroundColor Red
        if ($Check) {
            exit 2
        }
    }
}
 
Get-ChildItem -Path "..\src", "..\tests", "..\samples" -Recurse -Filter *.csproj -ErrorAction SilentlyContinue | ForEach-Object {
    try {
        $path = $_.FullName

        # Read as UTF-8 text (handles BOM correctly)
        $content = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)

        $body = Remove-ExistingCsprojHeader -Text $content
        $normalized = ($csprojHeader + "`r`n" + $body.TrimStart("`r", "`n"))

        # Normalize line endings for comparison to avoid false positives
        $normalizedForComparison = $normalized -replace "\r\n", "`n"
        $originalForComparison = ($content -replace '^[\uFEFF]', '') -replace "\r?\n", "`n"
        $isDifferent = $normalizedForComparison -ne $originalForComparison
        if ($isDifferent) {
            $changedCount++
        }

        if (-not $Check) {
            [System.IO.File]::WriteAllText($path, $normalized, [System.Text.Encoding]::UTF8)
            if ($isDifferent) {
                Write-Host "Header normalized: $path"
            }
        }
    }
    catch {
        Write-Host "Error updating $($_.FullName): $_" -ForegroundColor Red
        if ($Check) {
            exit 2
        }
    }
}

if ($Check) {
    if ($changedCount -gt 0) {
        Write-Host "Header normalization required in $changedCount file(s)." -ForegroundColor Yellow
        exit 1
    }
 
    Write-Host "All headers already normalized." -ForegroundColor Green
    exit 0
}
 
Write-Host "All license headers updated to MIT. Updated $changedCount file(s)."
