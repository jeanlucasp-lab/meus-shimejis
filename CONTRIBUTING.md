# Como contribuir

Correções, ideias e personagens novos são bem-vindos. O programa e os textos são em português.

## Antes de começar

1. Leia o [PROJETO](PROJETO.md): tem as regras e as decisões.
2. Mudança grande ou personagem novo? Abra uma issue antes, para combinar.
3. Precisa só do Windows 10 ou 11. O compilador já vem com ele.

## Passo a passo

1. Faça um fork e crie um ramo para a sua mudança.
2. Depois de mexer, rode o `compilar.ps1`. Ele monta o programa e acusa fala, voz ou arquivo que faltar.
3. Mexeu em desenho ou movimento? Monte a [ferramenta de fotos](GUIA-DE-PERSONAGENS.md#ferramenta-de-fotos), rode os testes da parte que mudou e ponha uma foto de antes e outra de depois no pull request.
4. Atualize os documentos. A tabela em "Documentar sempre", no [PROJETO](PROJETO.md), diz quais, e o `ferramentas/documentos.ps1` acusa o que faltou.
5. Abra o pull request. O GitHub roda o `compilar.ps1` e o `documentos.ps1` sozinho. Mudança aceita que mexe no programa vira versão nova e chega a quem já instalou.

## Personagem novo

Siga a [REGRA](REGRA.md) na ordem. Ele precisa de desenho, personalidade própria e interações com todos os outros, então é um trabalho grande.

## O que não entra

- Imagem, som, fonte ou logotipo de outra pessoa ou empresa. Todo desenho é feito no código deste projeto.
- Letra de música, romance ou conteúdo sexual.
- Fato inventado sobre pessoa real.
- Uso de internet fora da busca de versão nova, ou qualquer coisa que guarde o que a pessoa digita ou lê.
- Biblioteca para instalar.

Ao enviar uma mudança, você concorda que ela seja publicada com a [licença MIT](LICENSE).
