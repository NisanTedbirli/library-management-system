# Kütüphane Yönetim Sistemi — Publish Script
# Kullanım: powershell -ExecutionPolicy Bypass -File publish.ps1

$version = Get-Date -Format "yyyy-MM-dd"
$outputDir = "releases\$version"

Write-Host "=== Yayınlama başlıyor ($version) ===" -ForegroundColor Cyan

# Testleri çalıştır
Write-Host "`n[1/3] Testler çalıştırılıyor..." -ForegroundColor Yellow
dotnet test LibraryManagementSystem.Tests --no-build -q
if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Testler geçmedi! Yayınlama iptal edildi." -ForegroundColor Red
    exit 1
}
Write-Host "Testler geçti." -ForegroundColor Green

# Build
Write-Host "`n[2/3] Release build alınıyor..." -ForegroundColor Yellow
dotnet build -c Release -q
if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Build başarısız!" -ForegroundColor Red
    exit 1
}

# Publish
Write-Host "`n[3/3] Yayınlanıyor -> $outputDir" -ForegroundColor Yellow
dotnet publish LibraryManagementSystem.WPF\LibraryManagementSystem.WPF.csproj `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -o $outputDir `
    /p:PublishSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true `
    -q

if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Publish başarısız!" -ForegroundColor Red
    exit 1
}

Write-Host "`n=== Yayınlama tamamlandı ===" -ForegroundColor Green
Write-Host "Konum: $((Resolve-Path $outputDir).Path)" -ForegroundColor Cyan
Write-Host "Dosyalar:"
Get-ChildItem $outputDir | Select-Object Name, @{N='Boyut';E={[math]::Round($_.Length/1MB,1)}} | Format-Table
