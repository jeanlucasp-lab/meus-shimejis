# Escreve o texto da página de download: como instalar e a parte mais nova do CHANGELOG.md. Usado pelo publicar.yml.
$partes = [regex]::Split([IO.File]::ReadAllText("$(Split-Path $PSScriptRoot)\CHANGELOG.md"), '(?m)^## ')
"**Para instalar, baixe o ``MeusShimejis.exe`` aqui embaixo e dê dois cliques.** Se o Windows mostrar uma tela azul, clique em **Mais informações > Executar assim mesmo**. Quem já tem o programa recebe esta versão sozinho."
''
"## O que há de novo: $($partes[1].Trim())"
''
'O `versao.txt` é usado pelo programa para se atualizar; não precisa baixar.'
