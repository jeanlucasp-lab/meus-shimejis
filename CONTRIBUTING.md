# Como contribuir

Correções, ideias e personagens novos são bem-vindos. O programa e os textos são em português.

## Não sei programar. Posso ajudar?

Pode, e muito. O que faz um personagem ser legal é o jeito dele, e disso quem entende é o fã.

| Quero | Faço |
|---|---|
| Pedir um personagem novo | Preencho [Sugerir um personagem](../../issues/new?template=personagem.yml) |
| Escrever uma fala ou uma cena, ou dar uma ideia | Preencho [Dar uma ideia ou escrever uma fala](../../issues/new?template=ideia.yml) |
| Avisar que algo deu errado | Preencho [Relatar um problema](../../issues/new?template=problema.yml) |
| Tirar dúvida, mostrar um print, conversar | Escrevo na aba [Discussions](../../discussions) |
| Apoiar a ideia de outra pessoa | Abro a [lista](../../issues) e deixo um 👍 nela |

Como funciona:

1. Crie uma [conta grátis no GitHub](https://github.com/signup). Tudo o que você escrever aqui é público.
2. Abra um dos formulários da tabela, responda às perguntas e clique em **Create** (ou **Submit new issue**).
3. A resposta aparece na mesma página, e o GitHub avisa você. A ideia aceita vira parte do programa e chega sozinha a quem já instalou.

Nem toda ideia entra, e pode demorar: o projeto é feito por fã, no tempo livre. Veja também [o que não entra](#o-que-não-entra).

## Sei programar ou desenhar

O resto desta página é para quem vai mexer no código.

### Antes de começar

1. Leia o [PROJETO](PROJETO.md): tem as regras e as decisões.
2. Mudança grande ou personagem novo? Preencha antes o formulário, para combinar.
3. Precisa só do Windows 10 ou 11. O compilador já vem com ele.

### Passo a passo

1. Faça um fork e crie um ramo para a sua mudança.
2. Depois de mexer, rode o `compilar.ps1`. Ele monta o programa e acusa fala, voz ou arquivo que faltar.
3. Mexeu em desenho ou movimento? Monte a [ferramenta de fotos](GUIA-DE-PERSONAGENS.md#ferramenta-de-fotos), rode os testes da parte que mudou e ponha uma foto de antes e outra de depois no pull request.
4. Atualize os documentos. A tabela em "Documentar sempre", no [PROJETO](PROJETO.md), diz quais, e o `ferramentas/documentos.ps1` acusa o que faltou.
5. Abra o pull request. O GitHub roda o `compilar.ps1` e o `documentos.ps1` sozinho. Mudança aceita que mexe no programa vira versão nova e chega a quem já instalou.

### Personagem novo

Siga a [REGRA](REGRA.md) na ordem. Ele precisa de desenho, personalidade própria e interações com todos os outros, então é um trabalho grande.

## O que não entra

- Imagem, som, fonte ou logotipo de outra pessoa ou empresa. Todo desenho é feito no código deste projeto.
- Letra de música, romance ou conteúdo sexual.
- Fato inventado sobre pessoa real.
- Uso de internet fora da busca de versão nova, ou qualquer coisa que guarde o que a pessoa digita ou lê.
- Biblioteca para instalar.

Ao enviar uma ideia, uma fala ou uma mudança, você concorda que ela seja publicada com a [licença MIT](LICENSE).
