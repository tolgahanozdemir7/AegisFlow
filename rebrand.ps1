$ErrorActionPreference = "Stop"

$workspace = "c:\Users\Lenovo\Downloads\SentimentGuard-master\SentimentGuard-master"
cd $workspace

$searchStr = "SentimentGuard"
$replaceStr = "AegisFlow"

$searchPrefix = "SG_"
$replacePrefix = "AF_"

$searchPrefixLower = "sg-"
$replacePrefixLower = "af-"

# 1. Update File Contents (Namespaces, strings, config keys)
Write-Host "Updating file contents..."
$excludeDirs = @(".git", ".vs", "bin", "obj", "node_modules", "dist", ".venv", "venv", "__pycache__", ".idea")

Get-ChildItem -Path $workspace -Recurse -File | 
    Where-Object { 
        $path = $_.FullName
        $exclude = $false
        foreach ($dir in $excludeDirs) {
            if ($path -match "\\$dir\\") { $exclude = $true; break }
        }
        -not $exclude
    } | ForEach-Object {
        $filePath = $_.FullName
        
        # Don't try to read/write binaries or our script
        if ($filePath -match "\.(dll|exe|png|jpg|pdf|zip|sqlite|ps1)$") { return }

        try {
            $content = Get-Content -Path $filePath -Raw
            if ([string]::IsNullOrEmpty($content)) { return }

            $changed = $false
            
            if ($content -match "SentimentGuard") {
                $content = $content -replace "SentimentGuard", "AegisFlow"
                $content = $content -replace "sentimentguard", "aegisflow"
                $changed = $true
            }
            if ($content -match "SG_") {
                $content = $content -replace "SG_", "AF_"
                $changed = $true
            }
            if ($content -match "sg-") {
                $content = $content -replace "sg-backend", "af-backend"
                $content = $content -replace "sg-mongo", "af-mongo"
                $content = $content -replace "sg-worker", "af-worker"
                $content = $content -replace "sg-web", "af-web"
                $changed = $true
            }

            if ($changed) {
                Set-Content -Path $filePath -Value $content -NoNewline
                Write-Host "Updated content: $($filePath)"
            }
        } catch {
            Write-Host "Skipped: $($filePath) - $($_.Exception.Message)"
        }
    }

# 2. Rename Directories
Write-Host "Renaming directories..."
$dirs = Get-ChildItem -Path $workspace -Recurse -Directory | 
    Where-Object { $_.Name -like "*SentimentGuard*" } |
    Sort-Object -Property @{Expression={$_.FullName.Length}; Descending=$true}

foreach ($dir in $dirs) {
    $newName = $dir.Name -replace "SentimentGuard", "AegisFlow"
    Rename-Item -Path $dir.FullName -NewName $newName
    Write-Host "Renamed dir: $($dir.FullName) -> $newName"
}

# 3. Rename Files
Write-Host "Renaming files..."
$files = Get-ChildItem -Path $workspace -Recurse -File | 
    Where-Object { $_.Name -like "*SentimentGuard*" }

foreach ($file in $files) {
    $newName = $file.Name -replace "SentimentGuard", "AegisFlow"
    Rename-Item -Path $file.FullName -NewName $newName
    Write-Host "Renamed file: $($file.FullName) -> $newName"
}

Write-Host "Rebranding complete."
