
$TaskName = "EdkoDataGatherer"

Unregister-ScheduledTask `
    -TaskName $TaskName `
    -Confirm:$false `
    -ErrorAction SilentlyContinue

Write-Host "EdkoDataGatherer scheduled task removed."
