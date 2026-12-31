# Meus Shimejis

![Os personagens](personagens.png)

Seus personagens favoritos vivem na tela: andam, voam, escalam e fazem cenas. Cada um é fiel ao original no jeito de falar, se mexer e reagir — e eles interagem entre si: conversam, brigam e armam cenas juntos, em dupla e em trio.

No foco, o escolhido digita junto com você, marca o tempo de estudo e, se você abre Instagram, TikTok e afins, atira alguma coisa no X e fecha a aba.

*Desktop pets with a built-in pomodoro timer for Windows, in Brazilian Portuguese. Plain C# and WPF, no dependencies: it builds with the compiler that ships with Windows. Unofficial, non-commercial fan project.*

- **cada um com personalidade própria**, fiel ao original: o Thor é grandioso, o Gojo é debochado, a Billie tem cara de sono
- **eles interagem entre si:** mais de mil conversas e cenas, em dupla e em trio, e reagem aos bordões uns dos outros
- 13 personagens, até três na tela, em três tamanhos
- pomodoro com pausas e bloqueio de sites que distraem
- sem anúncio e sem guardar nada do que você digita; a internet serve só para buscar versão nova
- depois de instalado, atualiza sozinho

## Requisitos do computador

| | Mínimo (1 personagem) | Recomendado (3 personagens) |
|---|---|---|
| Windows | 10 ou 11, de 64 bits | 10 ou 11, de 64 bits |
| Processador | 2 núcleos, 1,6 GHz | 4 núcleos, 2 GHz ou mais |
| Memória | 4 GB no computador | 8 GB no computador |
| Espaço em disco | 10 MB | 10 MB |
| Placa de vídeo | qualquer uma: o programa não usa | qualquer uma |
| Internet | só para baixar e atualizar | só para baixar e atualizar |

O que ele gasta de verdade, medido num notebook com Intel Core i5 de 13ª geração:

| Na tela | Processador | Memória |
|---|---|---|
| 1 personagem, tamanho Pequeno | 1% a 2% | 90 MB |
| 3 personagens, tamanho Pequeno | 2% a 3% | 105 MB |
| 3 personagens de cabelo comprido, tamanho Grande | 5% | 120 MB |

O mínimo é uma estimativa a partir dessas medidas; ainda não foi testado num computador fraco. Se o seu ficar lento, use um personagem só, no tamanho Pequeno. Com vídeo ou jogo em tela cheia, eles somem e quase param de gastar.

## Como instalar

Precisa do Windows 10 ou 11. Há dois jeitos.

### O jeito fácil (recomendado)

1. Baixe o `MeusShimejis.exe` na [última versão](../../releases/latest).
2. Dê dois cliques.

Pronto: o personagem aparece, o programa fica no Menu Iniciar e passa a se atualizar sozinho. Não abre janela nenhuma, não precisa instalar mais nada nem ser administrador.

Na primeira vez, o Windows pode mostrar uma tela azul (SmartScreen) dizendo que não conhece o programa, porque ele não é assinado. Clique em **Mais informações > Executar assim mesmo**. Isso acontece só nessa primeira vez.

Para tirar: **Configurações do Windows > Aplicativos > Meus Shimejis**.

### Montando do código (para mexer no programa)

1. Clique em **Code > Download ZIP**, no alto desta página, e extraia a pasta.
2. Abra a pasta extraída, clique com o botão direito num espaço vazio e escolha **Abrir no Terminal**.
3. Monte e instale:

```powershell
powershell -ExecutionPolicy Bypass -File codigo\compilar.ps1
powershell -ExecutionPolicy Bypass -File codigo\instalar.ps1
```

### Atualização automática

Instalou uma vez, não precisa voltar aqui. Uns 20 segundos depois de abrir, e de hora em hora, ele procura versão nova nas [publicações](../../releases) deste projeto, baixa e confere se o arquivo chegou inteiro.

- **Com o programa fechado, nada acontece:** ele não roda sozinho, não baixa nada e nunca abre na sua frente. A busca só existe com o programa aberto.
- **Com o programa aberto**, a troca acontece num momento calmo — fora de um foco, de uma pausa, de uma cena ou de um arraste. A versão nova aparece no lugar da antiga, sem o personagem sumir e sem roubar o foco de onde você está. Os seus ajustes continuam iguais.
- **Sem internet**, tudo funciona igual; ele só tenta de novo a cada 5 minutos. O último erro fica em `atualizacao.txt`, na pasta do programa, e a versão anterior fica guardada como `MeusShimejis.exe.antigo`.

Para desligar, clique com o botão direito e desmarque **Atualizar sozinho**. **Desligue também se você mudou as falas ou o código:** a versão nova apagaria a sua mudança.

## Como usar

| Quero | Faço |
|---|---|
| Abrir | Pesquiso "Meus Shimejis" no Menu Iniciar |
| Começar o foco | Botão direito > Começar foco (o relógio aparece na mesinha) |
| Pausar | Clico no relógio |
| Mudar foco, pausas e rodadas | Botão direito > Pomodoro |
| Pular a pausa | Botão direito > Pular a pausa (aparece durante a pausa) |
| Trocar o personagem | Botão direito nele > Personagem |
| Pôr ou tirar a armadura do Tony | Espero, ou botão direito > Vestir a armadura / Tirar a armadura |
| Ter até três na tela | Botão direito > Companhia, e escolho um ou dois (somem durante o foco e voltam na pausa) |
| Tirar um da companhia | Botão direito nele > Tirar da tela |
| Ver uma interação entre eles | Espero, ou botão direito > Interagir agora |
| Mudar o tamanho | Botão direito > Tamanho |
| Mudar de lugar | Arrasto: cada um fica pendurado por uma peça da roupa (dá para sacudir e arremessar) |
| Ver uma fala | Clico rápido nele |
| Ver uma cena | Clico rápido duas vezes |
| Deixar quieto na mesinha | Botão direito > Passear pela tela |
| Fazer carinho | Clico no personagem e seguro |
| Escolher os sites | Botão direito > Sites bloqueados, um por linha, e salvo |
| Parar de atualizar sozinho | Botão direito > Atualizar sozinho |
| Fechar | Botão direito > Fechar |
| Desinstalar | Configurações do Windows > Aplicativos > Meus Shimejis (apaga também os ajustes) |

O menu do botão direito é o mesmo em todos. **Personagem** e a armadura mudam aquele em que você clicou; o resto, inclusive Fechar, vale para o programa todo. O personagem principal é o que fica na mesinha durante o foco; só ele não tem **Tirar da tela**.

O pomodoro alterna foco e pausa sozinho e, depois de algumas rodadas, dá uma pausa longa. Na pausa, os sites ficam liberados. Para usar só o foco, escolha Pausa curta > Sem pausa.

O programa conta quantos focos você completa no dia, mesmo se for fechado, e o personagem comemora de três em três. O dia vira às 5 da manhã.

A aba só é fechada com o relógio de foco rodando. Fechou sem querer? **Ctrl+Shift+T** traz a aba de volta.

## As interações

Com dois ou três na tela, eles correm uns na direção dos outros e se cruzam no chão. Às vezes param e fazem uma cena; nas outras, só passam um pelo outro. Em **Interagir agora**, eles correm até se encontrar e a cena acontece sempre. Cada dupla e cada trio tem 15, e nenhuma se repete até passarem todas:

- 5 conversas.
- 5 interações físicas padrão, que valem para qualquer grupo, como a briga na nuvem de fumaça.
- 5 interações físicas originais do grupo.

O Tony Stark e o Homem de Ferro são a mesma pessoa: ele passa um bom tempo de cada jeito e troca sozinho. Cada forma tem as suas 15 interações com cada um.

Você pode repetir o mesmo personagem, como dois Thors: cada um veio de um universo. Em **Companhia**, clique nele de novo; para tirar, use **Tirar**. Cada um tem 5 conversas e 5 físicas próprias para quando encontra ele mesmo.

Cada um também tem duas frases famosas que viram conversa, e os outros reagem. As duplas têm falas escritas uma por uma. Nos trios, cada personagem comanda cenas suas e os outros dois reagem do jeito deles. O programa lembra o que já passou, mesmo depois de fechado.

### Meus trios

Clique com o botão direito em qualquer personagem e abra **Meus trios**. Em **Montar um trio**, clique em três personagens (pode repetir o mesmo): eles aparecem na hora e o trio fica guardado. Depois, é só clicar no nome dele. Cabem cinco; para trocar, use **Apagar um trio**.

Estes cinco trios têm também cenas que só acontecem com eles:

- Homem de Ferro, Capitão América e Thor
- Capitão América, Leon e Johnny Silverhand
- Thor, Meliodas e Satoru Gojo
- Harry Potter, Satoru Gojo e Mahito
- Johnny Silverhand, Sam, Billie Eilish e Olivia Rodrigo

O principal só participa com "Passear pela tela" ligado. Arrastar alguém, começar o foco ou abrir um vídeo em tela cheia interrompe a cena.

Você também pode jogar um em cima do outro: solte acima de alguém que esteja no chão da tela, e os dois reagem.

Para mudar uma fala, edite `codigo/encontros.txt` (o começo do arquivo explica como), rode o `compilar.ps1` e depois o `instalar.ps1`. Antes, desligue **Atualizar sozinho**, senão a próxima versão apaga a sua mudança.

## Solução de problemas

- **Na primeira vez, o Windows mostra uma tela azul ("não conhecemos este programa").** É o SmartScreen, porque o programa não é assinado. Clique em **Mais informações > Executar assim mesmo**. Acontece só nessa primeira vez; as atualizações não passam por isso.
- **Dei dois cliques e não apareceu nada.** Ele se instala sem janela e abre sozinho. Se não aparecer, procure "Meus Shimejis" no Menu Iniciar. Só roda uma cópia por vez: se já estava aberto, não abre outra.
- **O antivírus reclamou ou apagou o arquivo.** Por não ser assinado, alguns antivírus desconfiam. Libere o `MeusShimejis.exe` ou tire-o da quarentena. O código é aberto: dá para conferir tudo aqui ou montar você mesmo.
- **Não está atualizando sozinho.** Precisa de internet. Veja se **Atualizar sozinho** está marcado (botão direito no personagem). O último erro fica em `atualizacao.txt`, na pasta do programa.
- **Quero tirar do computador.** **Configurações do Windows > Aplicativos > Meus Shimejis**.

## O que tem na pasta

- `MeusShimejis.exe`: o programa montado. O instalado é uma cópia dele, em `%LOCALAPPDATA%\Programs\Meus Shimejis`.
- `sites.txt` e `preferencias.txt`: criados pelo programa, ao lado dele. Guardam os sites, o seu personagem, tamanho e lugar, quantos focos você fez no dia e os seus trios e se ele atualiza sozinho.
- `vistas.txt`: as cenas que já passaram. Pode apagar para começar de novo.
- `codigo/`: `MeusShimejis.cs` (funcionamento), `Fichas.cs` (cada personagem: cores, corpo, pose e rosto), `Cenas.cs` (cenas e falas de um só), `Pegadas.cs` (reação de cada um ao ser pego com o mouse), `Quedas.cs` (ao ser jogado), `Batidas.cs` (quando cai em cima de outro), `Dias.cs` (sono, comemoração e pausa pulada), `Encontros.cs` (movimentos das interações), `encontros.txt` (falas das interações), `Atualizacao.cs` (busca de versão nova), `Instalar.cs` (instala no primeiro clique), `Objetos.cs` (armas e objetos), `Personagens.cs` (rosto e cabelo), `Boneco.cs` (poses e movimento), `compilar.ps1`, que monta o programa de novo, e `instalar.ps1`, que instala ou atualiza neste PC (rode depois do `compilar.ps1`).
- `CHANGELOG.md`: o que mudou em cada versão, para quem usa. `GUIA-DE-PERSONAGENS.md`: como criar um personagem do zero e o histórico técnico, detalhado. `ferramentas/` tira fotos do programa para conferir o desenho.
- `PROJETO.md`: o arquivo base, com as regras e decisões do projeto. `personagens/` tem a personalidade de cada um e `PENDENCIAS.md` tem as ideias para depois.
- `CONTRIBUTING.md`: como contribuir. `AVISO.md`: de quem são os personagens. `LICENSE`: a licença. `.github/`: a conferência automática do GitHub.
- `icone/`: o ícone.
- `personagens.png`: foto de todos os personagens.

## Bom saber

- Ele voa até as janelas abertas, pousa em cima e pula de uma para outra. Maximizada ou encostada no alto da tela não serve de piso.
- Caixas, painéis e botões largos da janela da frente também servem de piso. O programa não lê o texto deles.
- Se você rolar a página com ele em cima, ele se equilibra e vai junto. Se a caixa sumir, ele cai. Para isso, o programa compara a imagem daquela caixa, só na memória: nada é guardado nem enviado.
- A guarda de sites foi feita para Edge, Chrome, Brave, Opera e Vivaldi.
- O Gojo puxa a venda para o pescoço quando fica sério ou encantado, e depois põe de volta.
- A Ashley e o Leon aparecem nas cenas um do outro. Se os dois já estiverem na tela, essas cenas esperam.
- Num vídeo ou jogo em tela cheia, ele some e volta depois.
- Ele percebe que uma tecla foi apertada para mexer a mão. Não guarda nem envia o que você digita.
- A internet é usada só para procurar e baixar versão nova do GitHub. O programa não manda nada sobre você; o GitHub vê o que qualquer site vê, como o seu endereço de internet.

## Contribuir

Veja o [CONTRIBUTING](CONTRIBUTING.md). Para criar um personagem, siga a [REGRA](REGRA.md) e o [guia](GUIA-DE-PERSONAGENS.md).

## Licença

O código é aberto, com a [licença MIT](LICENSE). Os personagens são homenagens de fã, sem ligação com os donos das obras nem com as pessoas retratadas, e **não** fazem parte da licença: não venda nada com eles. Os detalhes estão no [AVISO](AVISO.md).
