# Mede processador e memória com o programa aberto. Ex.: medir.ps1 -quem "Leon+Thor" -tam Pequeno -seg 40
param([string]$codigo = "$(Split-Path $PSScriptRoot)\codigo", [string]$pasta = "$env:TEMP\medir-shimejis", [string]$quem = 'Homem de Ferro+Leon+Mahito', [string]$tam = 'Pequeno', [int]$seg = 40)
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"; $c = "$pasta\cod"; [void](New-Item -ItemType Directory -Force $c); Copy-Item "$codigo\*.cs", "$codigo\encontros.txt" $c -Force
$m = "$c\MeusShimejis.cs"; [IO.File]::WriteAllText($m, [IO.File]::ReadAllText($m).Replace('new Mutex(true, "MeusShimejis"', 'new Mutex(true, "Medir' + $tam + '"'))
$refs = 'WPF\PresentationCore','WPF\PresentationFramework','WPF\WindowsBase','WPF\UIAutomationClient','WPF\UIAutomationTypes','System.Xaml' | ForEach-Object { "/r:$net\$_.dll" }
& "$net\csc.exe" /nologo /codepage:65001 /optimize /target:winexe "/out:$pasta\Medir.exe" $refs "$c\*.cs" "/resource:$c\encontros.txt,encontros.txt"; if ($LASTEXITCODE) { throw 'nao compilou' }
$n = $quem.Split('+'); [IO.File]::WriteAllText("$pasta\preferencias.txt", "900|500|50|$($n[0])|$tam|passeia|5|15|4|emenda|$($n[1..9] -join ';')", [Text.Encoding]::UTF8)
$p = Start-Process "$pasta\Medir.exe" -PassThru; [double]$pico = 0; [double]$antes = 0; $serie = @()
for ($i = 0; $i -lt $seg; $i++) { Start-Sleep 1; if ($p.HasExited) { "FECHOU SOZINHO codigo $($p.ExitCode)"; return }; $p.Refresh(); $t = $p.TotalProcessorTime.TotalSeconds; $serie += [Math]::Round($t - $antes, 1); $pico = [Math]::Max($pico, $t - $antes); $antes = $t }
"$quem $tam : vivo, CPU {0:0.0}s em {1}s, pior segundo {2:0.00}s, memoria {3:0} MB; por segundo: {4}" -f $antes, $seg, $pico, ($p.WorkingSet64/1MB), ($serie -join ' ')
Stop-Process -Id $p.Id
