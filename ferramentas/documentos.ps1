# Confere se os documentos acompanharam o programa: nomes, números, menu, arquivos, foto da turma, links e histórico.
# Rode depois do compilar.ps1 e do montar.ps1. No GitHub, roda sozinho, e nenhuma versão é publicada enquanto algo estiver velho.
param([string]$Desde = 'main') # compara com este ponto para saber o que mudou
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot
$faltas = New-Object Collections.ArrayList
function Falta([string]$texto) { [void]$faltas.Add($texto) }
$doc = @{}
foreach ($d in Get-ChildItem "$raiz\*.md") { $doc[$d.BaseName] = [IO.File]::ReadAllText($d.FullName) }
function Exige([string]$onde, [string]$texto, [string]$porque) { if (-not $doc[$onde].Contains($texto)) { Falta "$onde.md: falta '$texto' ($porque)" } }

# personagens: nomes e números
$tipo = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$raiz\MeusShimejis.exe")).GetType('Personagem')
$n = $tipo::Todos.Count; $p = $tipo::Pessoas.Count
foreach ($q in $tipo::Todos) {
    Exige 'README' "**$($q.Nome)**" 'tabela de personagens'
    Exige 'PROJETO' "| [$($q.Nome)](personagens/" 'tabela de personagens'
    Exige 'AVISO' $q.Nome 'de quem é'
}
Exige 'README' "$p personagens" 'quantidade'
Exige 'PROJETO' "$p personagens" 'quantidade'
Exige 'PROJETO' "As $($p * ($p - 1) / 2) duplas" 'quantidade'
Exige 'PROJETO' "os $($p * ($p - 1) * ($p - 2) / 6) trios" 'quantidade'
Exige 'GUIA-DE-PERSONAGENS' "São $p pessoas" 'quantidade'
Exige 'GUIA-DE-PERSONAGENS' "pede $($n + 1) duplas novas, contando ela com ela mesma ($(10 * ($n + 1)) interações), e $(4 * $n) reações: $(2 * $n) às cenas comandadas e $(2 * $n) aos bordões" 'conta do próximo personagem'
Exige 'REGRA' "Com $n, são $(10 * $n + 10) interações e $(8 * $n) reações" 'conta do próximo personagem'

# todo item do menu está explicado no README, e todo arquivo do código está no PROJETO
$janela = [IO.File]::ReadAllText("$raiz\codigo\MeusShimejis.cs")
foreach ($m in [regex]::Matches($janela, '(?:Item|Grupo|Turmas|Opcoes)\((?:cheio \? )?"([^"]+)"')) {
    $item = ($m.Groups[1].Value -split '[:(]|\.\.\.')[0].Trim()
    if ($doc['README'].IndexOf($item, [StringComparison]::OrdinalIgnoreCase) -lt 0) { Falta "README.md: o item de menu '$item' não está explicado" }
}
foreach ($c in Get-ChildItem "$raiz\codigo\*.cs") { Exige 'PROJETO' "codigo/$($c.Name)" 'lista de arquivos' }

# links para arquivos daqui
foreach ($d in $doc.Keys) {
    foreach ($m in [regex]::Matches($doc[$d], '\]\((?!https?:|\.\./|#)([^)#\s]+)')) { if (-not (Test-Path "$raiz\$($m.Groups[1].Value)")) { Falta "$d.md: o link para $($m.Groups[1].Value) não existe" } }
}

# site, quando a pasta dele está ao lado desta: os mesmos nomes, falas e números. No GitHub, onde ela não existe, não confere.
$site = Join-Path (Split-Path $raiz) 'meus-shimejis-site'
if (Test-Path "$site\dados.js") {
    $dados = [IO.File]::ReadAllText("$site\dados.js"); $pagina = [IO.File]::ReadAllText("$site\index.html")
    foreach ($q in $tipo::Todos) {
        if (-not $dados.Contains("""n"":""$($q.Nome)""")) { Falta "site: falta $($q.Nome)" }
        foreach ($f in $q.Falas) { if (-not $dados.Contains($f.Replace('"', '\"'))) { Falta "site: a fala '$f' de $($q.Nome) mudou" } }
    }
    $conta = "$($p * ($p - 1) / 2) duplas e $($p * ($p - 1) * ($p - 2) / 6) trios"
    if (-not $pagina.Contains($conta)) { Falta "site: falta '$conta'" }
}

# foto da turma igual ao desenho de hoje
$foto = & "$PSScriptRoot\fotos.exe" retrato-confere "$raiz\personagens.png"
if ($LASTEXITCODE) { Falta ($foto -join ' ') }

# mudou o programa? então mudou o guia, e o que a pessoa percebe vai no CHANGELOG
$mudou = @(git -C $raiz diff --name-only $Desde)
if ($LASTEXITCODE) { throw "Não achei '$Desde' no git." }
if ($mudou -match '^codigo/') {
    if ($mudou -notcontains 'GUIA-DE-PERSONAGENS.md') { Falta 'GUIA-DE-PERSONAGENS.md: o programa mudou e o histórico não' }
    if ($mudou -notcontains 'CHANGELOG.md') { 'Lembrete: o programa mudou e o CHANGELOG.md não. Se quem usa percebe a mudança, falta uma linha lá.' }
}

if ($faltas.Count) { throw "Documentos desatualizados:`n$($faltas -join "`n")" }
"Documentos em dia: $n nomes, contas, menu, arquivos, links e foto conferidos."
