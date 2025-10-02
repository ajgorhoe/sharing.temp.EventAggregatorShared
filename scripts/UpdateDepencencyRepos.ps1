
# Clones or updates the depencencies repositories for EventAggregator.
Write-Host "`n`nCloning / updating EXTENDED dependency repositories of EventAggregator ..."

# Get the script directory such that relative paths can be resolved:
$scriptPath = $MyInvocation.MyCommand.Path
$scriptDir = Split-Path $scriptPath -Parent
$scriptFilename = [System.IO.Path]::GetFileName($scriptPath)

Write-Host "Script directory: $scriptDir"

Write-Host "`nUpdating dependencies of EventAggregator:`n"

Write-Host "`nUpdating IGLibCore:"
& $(Join-Path $scriptDir "UpdateRepo_IGLibCore.ps1")


Write-Host "  ... updating dependencies complete.`n`n"

