# Monta a ferramenta de fotos. Como usar: GUIA-DE-PERSONAGENS.md
param([string]$codigo = "$(Split-Path $PSScriptRoot)\codigo", [string]$saida = "$PSScriptRoot\fotos.exe")
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs = 'WPF\PresentationCore','WPF\PresentationFramework','WPF\WindowsBase','WPF\UIAutomationClient','WPF\UIAutomationTypes','System.Xaml' | ForEach-Object { "/r:$net\$_.dll" }
& "$net\csc.exe" /nologo /codepage:65001 /optimize /target:exe /main:Fotos "/out:$saida" $refs "$codigo\*.cs" "$PSScriptRoot\Fotos.cs" "/resource:$codigo\encontros.txt,encontros.txt"
if ($LASTEXITCODE) { throw 'Não compilou.' }
