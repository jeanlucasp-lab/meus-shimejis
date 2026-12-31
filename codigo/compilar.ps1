# Monta o MeusShimejis.exe com o compilador que já vem no Windows e confere a regra dos sites e o texto das interações.
$ErrorActionPreference = 'Stop'
$exe = Join-Path (Split-Path $PSScriptRoot) 'MeusShimejis.exe'
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs = 'WPF\PresentationCore','WPF\PresentationFramework','WPF\WindowsBase','WPF\UIAutomationClient','WPF\UIAutomationTypes','System.Xaml' | ForEach-Object { "/r:$net\$_.dll" }
# O número da versão é a hora em que foi montada (UTC): a mais nova é sempre maior. É por ele que o programa instalado sabe que precisa se atualizar.
# Quem baixou o ZIP pode montar dias depois, com o código já velho: fica como 0.0.0.0 e recebe a publicada logo que abre.
$numero = if (Test-Path "$(Split-Path $PSScriptRoot)\.git") { [DateTime]::UtcNow.ToString('yyyy.MMdd.HHmm.ss') } else { '0.0.0.0' }
$versao = Join-Path ([IO.Path]::GetTempPath()) "shimejis-versao-$PID.cs"
"[assembly: System.Reflection.AssemblyVersion(""$numero"")]" | Set-Content $versao -Encoding ascii
& "$net\csc.exe" /nologo /codepage:65001 /optimize /target:winexe "/out:$exe" "/win32icon:$(Split-Path $PSScriptRoot)\icone\icone.ico" $refs "$PSScriptRoot\*.cs" $versao "/resource:$PSScriptRoot\encontros.txt,encontros.txt" "/resource:$PSScriptRoot\instalar.ps1,instalar.ps1"
Remove-Item $versao
if ($LASTEXITCODE) { throw 'Não compilou. Se o programa estiver aberto, feche e tente de novo.' }

$programa = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe))
$erros = $programa.GetType('Roteiro')::Conferir()
if ($erros) { throw "Arrume o encontros.txt:`n$($erros -join "`n")" }

$quem = $programa.GetType('Personagem')::Todos
$titulos = Get-ChildItem "$(Split-Path $PSScriptRoot)\personagens\*.md" | ForEach-Object { Get-Content $_.FullName -Encoding UTF8 -TotalCount 1 }
foreach ($p in $quem) { if (-not ($titulos | Where-Object { $_.StartsWith("# $($p.Nome)") })) { throw "Falta o arquivo de $($p.Nome) em personagens" } }
# cada arquivo de personalidade tem a relação com todos os outros
foreach ($a in Get-ChildItem "$(Split-Path $PSScriptRoot)\personagens\*.md") {
    $texto = Get-Content $a.FullName -Encoding UTF8 -Raw
    foreach ($p in $quem) { if (-not $texto.StartsWith("# $($p.Nome)") -and -not $texto.Contains("- **$($p.Nome):**")) { throw "Falta a relação com $($p.Nome) em personagens\$($a.Name)" } }
}
$n = $quem.Count # cada um também se encontra com o igual, de outro universo

$app = $programa.GetType('MeusShimejis')
$sites = [string[]]('# x', '', 'instagram.com', 'x.com', 'https://www.youtube.com/shorts/')
$casos = @(
    @('https://www.instagram.com/reels/', $true), @('instagram.com', $true), @('m.instagram.com/p/1', $true), @('X.com/home', $true),
    @('youtube.com/shorts/abc', $true), @('youtube.com/watch?v=aula', $false), @('notx.com', $false), @('netflix.com', $false),
    @('google.com/search?q=instagram.com', $false), @('instagram.com.br', $false), @('', $false)
)
foreach ($c in $casos) {
    $achou = [bool]$app::Bloqueado($c[0], $sites)
    if ($achou -ne $c[1]) { throw "Regra dos sites errada para '$($c[0])': deu $achou" }
}
"Pronto: MeusShimejis.exe criado, interações de $($n * ($n + 1) / 2) duplas e $($n * ($n + 1) * ($n + 2) / 6) trios e $($casos.Count) endereços conferidos."
