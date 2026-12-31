# Meus Shimejis: arquivo base do projeto

Leia este arquivo antes de mexer em qualquer coisa. O [README](README.md) explica como usar o programa; as ideias para depois estão em [PENDENCIAS](PENDENCIAS.md). **Pediram um personagem novo? Leia e siga a [REGRA](REGRA.md) antes de começar.** As medidas, os campos e o histórico estão no [GUIA-DE-PERSONAGENS](GUIA-DE-PERSONAGENS.md).

## A regra mais importante

**Cada personagem tem a sua própria personalidade, fiel a quem ele é na história de origem.** O Homem de Ferro voa, é engenheiro, cria sistemas e responde como o Tony. Isso vale para tudo: fala, gesto, jeito de andar, objeto, reação e relação com os outros.

1. Antes de escrever uma fala, cena ou reação, leia o arquivo do personagem na pasta `personagens/`.
2. Teste: se a fala servir igual para outro personagem, ela não está boa.
3. Quando surgir algo novo sobre ele, acrescente no arquivo dele. A personalidade cresce com o projeto. Personagem novo atualiza o arquivo de **todos** os outros: cada um tem uma linha para cada um, e o `compilar.ps1` acusa a que faltar.
4. Em interação, leia o arquivo de todos os envolvidos e use a seção "Com os outros".

## Personagens

| Personagem | Em poucas palavras | Voa? |
|---|---|---|
| [Tony Stark](personagens/tony-stark.md) | a mesma pessoa, sem a armadura: inventor, insone, mais sincero | não |
| [Homem de Ferro](personagens/homem-de-ferro.md) | a mesma pessoa, de armadura: engenheiro, irônico, vaidoso | jatos |
| [Capitão América](personagens/capitao-america.md) | líder, correto, teimoso | não |
| [Thor](personagens/thor.md) | grandioso, barulhento, generoso | martelo |
| [Leon](personagens/leon.md) | calmo, seco, protetor | não |
| [Johnny Silverhand](personagens/johnny-silverhand.md) | rebelde, provocador, sincero | não |
| [Harry Potter](personagens/harry-potter.md) | corajoso, leal, impulsivo | vassoura |
| [Meliodas](personagens/meliodas.md) | sorridente, tranquilo, muito forte | não |
| [Satoru Gojo](personagens/satoru-gojo.md) | o mais forte, folgado, debochado | flutua |
| [Mahito](personagens/mahito.md) | curioso, infantil, inquietante | não |
| [Sam](personagens/sam.md) | doce, atenta, já viveu este dia | não |
| [Billie Eilish](personagens/billie-eilish.md) | tranquila, irônica, cara de sono | não |
| [Ashley](personagens/ashley.md) | medrosa e corajosa, falante, útil com o lampião | não |
| [Olivia Rodrigo](personagens/olivia-rodrigo.md) | dramática, sincera, ri de si mesma | não |
| [1155 do ET](personagens/1155-do-et.md) | empolgado com sucata, otimista, ri de si mesmo | não |
| [Ana Jords](personagens/ana-jords.md) | calma, direta, leva hábito a sério e admite quando cai na distração | não |

O Tony e o Homem de Ferro são **um personagem só, com duas formas**. O Hawk (com o Meliodas) e o robô Dum-E (com o Tony) aparecem só nas cenas deles.

## O que é

Programa de Windows em que personagens vivem na tela: andam, voam, escalam, sobem nas janelas e fazem cenas. Também é um pomodoro: no foco, o principal vai para a mesinha, conta o tempo e fecha sites que distraem. Código aberto, feito por fã e sem fins comerciais.

## O que já funciona

- 15 personagens, até 3 na tela, em três tamanhos.
- Pomodoro com pausas, rodadas e lista de sites bloqueados.
- Cenas de cada um, carinho, arrastar e arremessar.
- Interações: cada dupla e cada trio tem 5 conversas, 5 físicas padrão e 5 físicas originais. As 105 duplas de pessoas diferentes têm falas próprias, e as 14 com o Tony têm um jogo para cada forma dele; os 455 trios são montados com partes de cada personagem, e cinco deles têm também cenas exclusivas. O que já passou fica em `vistas.txt`.
- Bordões: cada um tem duas frases icônicas que viram conversa, e todos os outros reagem do seu jeito. As outras frases famosas ele solta sozinho, andando pela tela.
- Multiverso: o mesmo personagem pode aparecer repetido. Cada um tem 10 interações com ele mesmo, e o Tony tem 10 com o Homem de Ferro.
- Menu do botão direito completo em todos. Personagem e armadura mudam quem foi clicado; o resto vale para o programa todo. Tirar da tela só existe na companhia.
- Menu Meus trios: a pessoa monta e guarda até cinco trios e chama cada um com um clique.
- Rotina própria: cada um tem a sua porcentagem para cada gesto. A Billie dorme muito e quase nunca escala; o Homem de Ferro voa; o Leon faz ronda.
- Pego com o mouse, cada um fica pendurado por uma peça dele (a capa do Thor, o cachecol do Harry, o rabo de cabelo do Mahito), com pose e falas próprias. Reage se for sacudido e se ninguém soltar, e o cabelo balança junto.
- Cada um reage do seu jeito ao ser jogado: no ar, ao chegar no chão e na fala. Quem voa flutua antes de bater.
- Reações ao dia: das 23h às 5h boceja e manda dormir; a cada três focos no dia comemora; se você pula a pausa, reclama.
- Em cima de uma caixa de janela, acompanha a página quando ela rola: cada um se desequilibra e se firma do seu jeito, e cai se a caixa sumir.
- Jogado em cima de outro, os dois fazem uma cena curta: cada um recebe do seu jeito.
- O Tony veste e tira a armadura: fica de 18 a 28 minutos como Tony e de 12 a 20 como Homem de Ferro, ou troca na hora pelo menu.
- O Gojo alterna entre três visuais: com a venda, sem nada e de óculos.
- Instalação silenciosa e atualização automática: o `MeusShimejis.exe` baixado se instala no primeiro clique, sem janela, e fica no Menu Iniciar. Depois busca versão nova de hora em hora; com o app fechado nada roda, e com ele aberto a versão nova entra num momento calmo (fora de foco, pausa, cena ou arraste), sem o personagem sumir. Dá para desligar no menu.
- Balão de fala escuro e meio transparente, acima da cabeça, com uma linha por vez.
- Símbolos de emoção na cabeça: veia de raiva, galo com estrelas, gota, risquinhos de surpresa e brilhos.
- Cada um anda e corre do seu jeito, com velocidade própria (`Andar`, na ficha).
- Os olhos se mexem antes da cabeça e seguem quem fala, quem passa, o caminho e o mouse. Sem nada para ver, cada um olha do seu jeito (`Olhada` e `Demora`, na ficha).
- Encontro de verdade: a cena só começa quando eles se cruzam correndo, e nem todo cruzamento vira cena. Ninguém é puxado até o lugar.
- Movimento com peso: sombra no chão, arrancada e freada, virada passando de frente, passo que acompanha o deslocamento, impacto com quique e poeira, e respiração em ritmo próprio.

## Decisões já tomadas

- Tony e Homem de Ferro: mesma pessoa e mesmo shimeji. As falas podem se parecer, mas as interações físicas são diferentes. De armadura, ele tem o poder da máquina: voa e solta raio. Sem ela, age como um ser humano normal, com a tecnologia dele.
- Todos falam português. **Cantor, qualquer um, só usa inglês quando a fala é o próprio trabalho dele:** nome de música, nome de disco ou a palavra que marcou uma música, como o "Duh." da Billie. Nunca trecho de letra.
- Nenhuma interação padrão ou aviso do foco sai com texto genérico: cada um tem a sua versão, nos blocos `= voz Fulano` no fim de `encontros.txt`.
- **As falas são de gente falando** (pedido de 31/12/2026): gíria, interrupção e mania de cada um, sem frase de manual. A linha "Gírias e manias" da ficha manda.
- O desenho é chibi e o padrão é um só para todos: a fofura das imagens do Leon com a atitude das do Gojo (olho grande, contorno marrom, sombra chapada). O realismo vem do movimento e da luz, não da proporção do corpo.
- O olho do Homem de Ferro é só branco, sem nada escuro dentro. A forma muda com o humor.
- A luz vem da frente e de cima, igual para todos. A sombra é a própria cor, mais funda, e só o metal reflete em faixas (`Iluminar`, em `Personagens.cs`).
- O código é aberto, com a licença MIT. Os personagens são desenhos de fã e ficam fora da licença: não vender. O [AVISO](AVISO.md) diz de quem é cada um; personagem novo entra nele.
- Nenhuma imagem, som ou logotipo de fora entra no repositório. Tudo é desenhado no código.
- Nada de letra de música, romance ou conteúdo sexual. Citar com carinho o amor que o personagem já tem na história dele pode, como o Meliodas com a Elizabeth (pedido de 31/12/2026). A Billie, a Olivia, o 1155 do ET e a Ana Jords são pessoas reais: só tom amigável, sem inventar fato da vida deles. A Ana não vende nada nem promete dinheiro.
- Por enquanto, interação nova é só entre os personagens. A única com quem usa o programa é a reação ao ser pego com o mouse, pedida em 31/12/2026. As outras ideias de interação com quem usa o programa ficam em [PENDENCIAS](PENDENCIAS.md), para depois.
- O programa não guarda o que é digitado. A internet serve só para buscar versão nova no GitHub, pedido de 31/12/2026: nada é enviado.
- **A comunidade participa pelos formulários em `.github/ISSUE_TEMPLATE` e pela aba Discussions.** Sugestão é ponto de partida: frase e fato são conferidos na fonte antes de virar fala, e o personagem segue a [REGRA](REGRA.md) inteira.
- **O que entra na `main` e muda o programa chega sozinho a todo mundo que instalou.** Só mescle o que passou em todos os testes, e leia inteiro o código de quem contribui antes de aceitar.
- Para acompanhar a rolagem, ele compara a imagem da caixa em que o personagem está, só na memória e só nesse momento. Nada é guardado, e nenhum texto é lido.

## Documentar sempre

Toda mudança atualiza os documentos **no mesmo envio** (pedido de 31/12/2026). Texto velho é defeito, igual a programa quebrado.

| Mudou | Atualize |
|---|---|
| qualquer coisa em `codigo/` | [GUIA-DE-PERSONAGENS](GUIA-DE-PERSONAGENS.md): a parte que mudou e uma linha no histórico |
| algo que quem usa percebe | [CHANGELOG](CHANGELOG.md), em linguagem simples; a primeira parte dele vira o texto da página de download |
| personagem novo | tabela, quantidade e frase em inglês do [README](README.md); tabela e números daqui; contas do GUIA e da [REGRA](REGRA.md); [AVISO](AVISO.md); `personagens.png` |
| desenho de um personagem | `personagens.png` (`fotos.exe retrato personagens.png`) e, se ele aparece lá, `interacoes.gif` |
| item de menu | a tabela "Como usar" do README |
| arquivo novo em `codigo/` | a lista "Como mexer", abaixo |
| fala ou desenho de quem **já está no site** | o [site](https://meus-shimejis.github.io), que tem o próprio [repositório](https://github.com/meus-shimejis/meus-shimejis.github.io). Personagem novo não entra nele (pedido de 31/12/2026) |
| ideia pronta | [PENDENCIAS](PENDENCIAS.md): passe para "Já feito" |

`ferramentas/documentos.ps1` confere nomes, contas, menu, arquivos, links, histórico, a foto da turma e, no computador que tem a pasta do site ao lado, as falas de quem já está nele. Ele roda também no GitHub: **enquanto algo estiver velho, nenhuma versão é publicada.** O que ele não sabe conferir, como o sentido de um texto, continua sendo leitura: releia o que fala do que você mudou.

A pessoa dona do projeto quer acrescentar mais personagens no futuro, e eles devem nascer com a mesma qualidade dos atuais.

## Como mexer

- Programa em C# 5 e WPF, com o compilador que já vem no Windows. Nada para instalar.
- `codigo/Fichas.cs`: aparência, falas soltas e bronca de cada um.
- `codigo/Cenas.cs`: cenas de um personagem só.
- `codigo/Rotinas.cs`: a porcentagem de cada gesto de cada um e o que diz quando vai dormir.
- `codigo/Pegadas.cs`: por qual peça cada um é pego com o mouse, e o que diz.
- `codigo/Quedas.cs`: o que cada um faz e diz quando é jogado.
- `codigo/Batidas.cs`: como cada um recebe quem é jogado em cima dele.
- `codigo/Rolagem.cs`: o que cada um faz quando a página rola embaixo dele, e como a caixa é acompanhada.
- `codigo/Dias.cs`: bocejo da noite, comemoração dos focos, pausa pulada e a troca de armadura do Tony.
- `codigo/encontros.txt`: falas das interações. O começo do arquivo explica o formato.
- `codigo/Encontros.cs`: movimentos das interações.
- `codigo/Boneco.cs`: poses, peso, sombra e desenho.
- `codigo/Cabelo.cs`: cabelo em mechas soltas, de quem tem o cabelo comprido, no queixo ou preso, e o movimento das pontas de quem tem o cabelo curto.
- `codigo/Atualizacao.cs`: busca e troca de versão. Quem publica é o `.github/workflows/publicar.yml`.
- `codigo/Instalar.cs`: o exe baixado se instala sozinho no primeiro clique, chamando o `instalar.ps1` escondido.
- `codigo/Personagens.cs`: o que forma um personagem, o rosto, o cabelo e a luz.
- `codigo/Objetos.cs`: armas, objetos e roupas desenhadas.
- `codigo/MeusShimejis.cs`: janela, passeio, física, menu e pomodoro.

Depois de mudar:

1. Rode `codigo/compilar.ps1`. Ele monta o programa e confere todas as falas, inclusive se falta a voz de alguém.
2. Rode `ferramentas/montar.ps1` e `ferramentas/documentos.ps1`. O segundo diz o que ficou desatualizado nos documentos.
3. Rode `codigo/instalar.ps1`. Ele fecha o programa aberto, atualiza e abre de novo (com `-SemAbrir`, deixa fechado). O relógio de foco recomeça.
4. No GitHub, cada mudança vai em um ramo próprio, com pull request mesclado na `main`.

Toda edição termina instalada e mesclada, sem perguntar antes (pedido de 30/12/2026). Só não instale nem envie o que falhou nos testes.
