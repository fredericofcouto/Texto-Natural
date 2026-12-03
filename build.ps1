# Compila o Texto Natural e roda as verificações locais (sem chamar APIs).
# Uso:  powershell -ExecutionPolicy Bypass -File .\build.ps1
# Saída: pasta build\ (não substitui o executável distribuído na raiz).
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$out = Join-Path $root 'build'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "Compilador C# do .NET Framework 4 não encontrado em $csc" }

New-Item -ItemType Directory -Force $out | Out-Null
$refs = '/r:System.dll', '/r:System.Core.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll',
        '/r:System.Net.Http.dll', '/r:System.Security.dll', '/r:System.Web.Extensions.dll'
$app = 'Nuvem.cs', 'Provedores.cs', 'Revisao.cs', 'Estilo.cs', 'Laboratorio.cs', 'AssemblyInfo.cs' | ForEach-Object { Join-Path $root $_ }

# The version lives only in AssemblyInfo.cs; the window title and the file name follow it.
$info = Get-Content (Join-Path $root 'AssemblyInfo.cs') -Raw -Encoding UTF8
if ($info -notmatch 'AssemblyInformationalVersion\("([^"]+)"\)') { throw 'Versão não encontrada em AssemblyInfo.cs' }
$version = $Matches[1]
$exe = Join-Path $out "Texto Natural $version.exe"

Write-Host "Compilando aplicativo $version..."
& $csc /nologo /utf8output /codepage:65001 /optimize+ /target:winexe /main:CloudForm "/out:$exe" $refs $app
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o aplicativo.' }

Write-Host 'Compilando testes...'
& $csc /nologo /utf8output /codepage:65001 /target:exe /main:RevisionTests "/out:$out\TestesRevisao.exe" $refs $app (Join-Path $root 'TestesRevisao.cs')
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar os testes.' }

Copy-Item (Join-Path $root 'corpus-editorial.json') $out -Force
Push-Location $out
try {
    & .\TestesRevisao.exe
    $code = $LASTEXITCODE
    Get-Content .\resultado-testes-refinos.txt -Encoding UTF8
} finally { Pop-Location }
if ($code -ne 0) { throw 'Testes falharam.' }
Write-Host "OK: $exe"
