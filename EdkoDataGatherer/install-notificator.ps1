
$InstallDir = ""
$ExePath = Join-Path $InstallDir "EdkoDataGatherer.exe"

$TaskName = "EdkoDataGatherer"

if (-not (Test-Path $ExePath)) {
    throw "Application not found: $ExePath"
}

# Run Monday and Thursday at 10:00 local Windows time
$Trigger = New-ScheduledTaskTrigger `
    -Weekly `
    -DaysOfWeek Monday, Thursday `
    -At "10:00"

# Execute the application directly (WinExe)
$Action = New-ScheduledTaskAction `
    -Execute $ExePath `
    -WorkingDirectory $InstallDir

# Run in the currently logged-in user's session
$Principal = New-ScheduledTaskPrincipal `
    -UserId "$env:USERDOMAIN\$env:USERNAME" `
    -LogonType Interactive `
    -RunLevel Limited

# Wake the computer and run missed tasks
$Settings = New-ScheduledTaskSettingsSet `
    -WakeToRun `
    -StartWhenAvailable `
    -AllowStartIfOnBatteries `
    -DontStopIfGoingOnBatteries `
    -MultipleInstances IgnoreNew

Register-ScheduledTask `
    -TaskName $TaskName `
    -Action $Action `
    -Trigger $Trigger `
    -Principal $Principal `
    -Settings $Settings `
    -Description "Checks EdkoDataGatherer Lotto jackpot and displays Windows notification." `
    -Force

Write-Host ""
Write-Host "EdkoDataGatherer Monitor scheduled successfully!"
Write-Host "Schedule: Monday and Thursday at 10:00"
Write-Host "Install directory: $InstallDir"
