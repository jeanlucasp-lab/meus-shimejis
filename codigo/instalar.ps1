# Instala ou atualiza o Meus Shimejis neste usuário do Windows, sem pedir administrador. Com -Remover, desinstala; com -SemAbrir, não abre no fim.
param([switch]$Remover, [switch]$SemAbrir, [string]$Origem = "$(Split-Path $PSScriptRoot)\MeusShimejis.exe")
$ErrorActionPreference = 'Stop'
$destino = "$env:LOCALAPPDATA\Programs\Meus Shimejis"
$exe = "$destino\MeusShimejis.exe"
$atalho = "$([Environment]::GetFolderPath('Programs'))\Meus Shimejis.lnk"
$registro = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MeusShimejis'

Get-Process MeusShimejis -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe } | ForEach-Object { Stop-Process $_; [void]$_.WaitForExit(5000) }

if ($Remover) {
    'MeusShimejis.exe', 'MeusShimejis.exe.antigo', 'MeusShimejis.exe.novo', 'atualizacao.txt', 'preferencias.txt', 'sites.txt', 'vistas.txt', 'instalar.ps1' | ForEach-Object { "$destino\$_" } | Where-Object { Test-Path $_ } | Remove-Item
    if (Test-Path $atalho) { Remove-Item $atalho }
    if (Test-Path $registro) { Remove-Item $registro }
    if (-not (Get-ChildItem $destino -ErrorAction SilentlyContinue)) { Remove-Item $destino -ErrorAction SilentlyContinue }
    'Meus Shimejis desinstalado.'
    return
}

$projeto = Split-Path $PSScriptRoot
[void](New-Item -ItemType Directory -Force $destino)
Copy-Item $Origem $exe -Force
Copy-Item "$PSScriptRoot\instalar.ps1" $destino -Force
foreach ($ajuste in 'preferencias.txt', 'sites.txt') { # numa atualização, valem os ajustes de quem já usa
    if ((Test-Path "$projeto\$ajuste") -and -not (Test-Path "$destino\$ajuste")) { Copy-Item "$projeto\$ajuste" $destino }
}

$a = (New-Object -ComObject WScript.Shell).CreateShortcut($atalho)
$a.TargetPath = $exe; $a.WorkingDirectory = $destino; $a.Description = 'Personagens na tela e tempo de foco'
$a.Save()

[void](New-Item $registro -Force)
Set-ItemProperty $registro DisplayName 'Meus Shimejis'
Set-ItemProperty $registro DisplayIcon $exe
Set-ItemProperty $registro InstallLocation $destino
Set-ItemProperty $registro UninstallString "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$destino\instalar.ps1`" -Remover"
Set-ItemProperty $registro NoModify 1 -Type DWord
Set-ItemProperty $registro NoRepair 1 -Type DWord

if (-not $SemAbrir) { explorer.exe $exe } # aberto pelo Windows, continua na tela depois que esta janela fecha
"Meus Shimejis instalado em $destino"
