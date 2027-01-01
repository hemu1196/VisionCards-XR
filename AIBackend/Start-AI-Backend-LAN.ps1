# VisionCards XR — One-Click LAN AI Tutor Backend Launcher (for Quest 3 Standalone)
# Automatically detects the active Wi-Fi IPv4 address so Quest 3 never assumes localhost.
# Optional generative LLM credentials are read ONLY from your local PowerShell environment
# (never hardcoded or committed to Git).

$ErrorActionPreference = "Stop"
$wifiIp = (Get-NetIPAddress -AddressFamily IPv4 |
    Where-Object { $_.InterfaceAlias -match "Wi-Fi|Wireless" -and $_.IPAddress -notlike "169.254.*" } |
    Select-Object -First 1 -ExpandProperty IPAddress)
if (-not $wifiIp) { $wifiIp = "127.0.0.1" }

$env:VCXR_AI_HOST = "0.0.0.0"
if (-not $env:VCXR_AI_PORT) { $env:VCXR_AI_PORT = "8088" }

Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host " VisionCards XR — AI Tutor Backend (LAN Mode)" -ForegroundColor Cyan
Write-Host " Quest 3 Settings Endpoint : http://${wifiIp}:$($env:VCXR_AI_PORT)/ask" -ForegroundColor Green
Write-Host " Local Health Check        : http://127.0.0.1:$($env:VCXR_AI_PORT)/health" -ForegroundColor Yellow
if ($env:VCXR_LLM_PROVIDER -and $env:VCXR_LLM_API_KEY) {
    Write-Host " LLM Provider Active       : $($env:VCXR_LLM_PROVIDER) (generative_llm)" -ForegroundColor Green
} else {
    Write-Host " LLM Provider Active       : NONE -> verified offline local_retrieval mode" -ForegroundColor Yellow
    Write-Host " Tip: set `$env:VCXR_LLM_PROVIDER='gemini' and `$env:VCXR_LLM_API_KEY='...' locally." -ForegroundColor DarkGray
}
Write-Host "==============================================================" -ForegroundColor Cyan

python "$PSScriptRoot\server.py"
