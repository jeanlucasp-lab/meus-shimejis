# Guia de personagens

Este arquivo ensina a criar um personagem do zero com a mesma qualidade dos outros e guarda o histórico do que mudou no projeto.

**Regra:** toda mudança atualiza este arquivo no mesmo envio. Se mudou o jeito de desenhar, andar, falar ou interagir, corrija a parte do guia e acrescente uma linha no [histórico](#histórico).

Leia antes o [PROJETO](PROJETO.md), que tem as regras e as decisões, e a [REGRA](REGRA.md), que diz a ordem das etapas e onde parar para aprovação.

## O que um personagem completo tem

| Parte | Onde fica | Quanto |
|---|---|---|
| Personalidade | `personagens/nome.md` | 1 arquivo |
| Corpo, cores, cabelo, rosto e roupa | `codigo/Fichas.cs` | 1 ficha |
| Jeito de andar e de olhar | `Andar`, `Olhada` e `Demora` na ficha | 1 de cada |
| Falas soltas e bronca | `Falas` e `Bronca` na ficha | 8 ou mais, e 1 |
| Objeto na mão e o que atira no site | `Objeto`, `Arremesso` ou `Raio`; desenho em `codigo/Objetos.cs` | 1 ou mais |
| Cenas sozinho | `codigo/Cenas.cs` | 3 a 5 |
| Porcentagem de cada gesto e fala de sono | `codigo/Rotinas.cs` | 1 rotina, com 2 falas |
| Ao ser pego com o mouse | `codigo/Pegadas.cs` | 1 peça, 1 pose e 7 falas |
| Reação ao ser jogado | `codigo/Quedas.cs` | 1, com 3 falas |
| Como recebe quem cai em cima | `codigo/Batidas.cs` | 1 cena, 2 falas gerais, 3 a 5 para quem tem história com ele e 4 de quando é ele que cai |
| Quando a página rola embaixo dele | `codigo/Rolagem.cs` | 1 desequilíbrio, 1 jeito de se firmar e 2 falas |
| Reações ao dia | `codigo/Dias.cs` | 2 cenas curtas, com 2 falas cada, e 2 reclamações |
| Interação com cada um dos outros | blocos `= A + B` em `codigo/encontros.txt` | 5 conversas e 5 físicas por dupla |
| Interação com ele mesmo | bloco `= A + A` em `codigo/encontros.txt` | 5 conversas e 5 físicas |
| Quando há dois iguais no trio | `= eco Nome` e `= vendo Nome` em `codigo/encontros.txt` | 5 e 3 |
| Cenas que ele comanda em trio | bloco `= comanda Nome` | 2, com a reação de todos os outros |
| Reação às cenas comandadas pelos outros | nos blocos `= comanda` de cada um | 2 por personagem |
| Bordões dele | bloco `= bordão Nome` em `codigo/encontros.txt` | 2, com a reação de todos |
| Reação aos bordões dos outros | nos blocos `= bordão` de cada um | 2 por personagem |
| Resposta às perguntas dos trios | abaixo de cada linha `?` | 15 |
| Voz nas falas que todos usam | bloco `= voz Nome` | 59 |

São 15 pessoas, e uma delas tem duas formas. A próxima pede 17 duplas novas, contando ela com ela mesma (170 interações), e 64 reações: 32 às cenas comandadas e 32 aos bordões. É a parte mais longa, e é ela que dá vida a ele.

## Passo a passo

### 1. Personalidade primeiro

Pesquise a história de origem e escreva `personagens/nome.md` antes de desenhar. Use as mesmas seções dos outros: Quem é, O que sabe e o que consegue, Personalidade, Como fala, Frases icônicas, Como anda, Com os outros, Como reage, Para desenvolver. O título começa com o nome usado na ficha.

- Diga o que ele **nunca** faz. Isso evita fala genérica.
- Escreva a relação com cada personagem que já existe e acrescente a volta no arquivo do outro.
- Pessoa real: só tom amigável, sem inventar fato. Sem letra de música, romance ou conteúdo sexual.
- Teste de toda fala: se servir igual para outro personagem, ela não está boa.

### 2. Ficha: corpo, rosto e roupa

**O padrão de desenho é um só.** A fofura vem das imagens do Leon e a atitude, das do Gojo. Rosto, olho, bochecha, contorno, sombra, mãos e sapatos já saem prontos do modelo comum (`Personagens.cs` e `Boneco.cs`): a ficha só escolhe cabelo, cores, roupa e jeito. Para mudar o padrão, mude o modelo, nunca um personagem sozinho.

- Olho grande, íris escura em cima e clara embaixo, cílio grosso só em cima e sobrancelha fina. Quem é durão, como o Thor e o Capitão, usa `Olhao` menor que 1, `Sobrancelha` maior e pouco `Corado`.
- Rosto redondo de bochecha cheia, corpo pequeno e perna curta (`Perna` perto de 1).
- Cor lisa com sombra chapada, que sai sozinha da forma (`Borda`). Dobra de roupa é um recorte escuro, não um risco.
- Com foto em vez de desenho, tire dela só cabelo, cores e roupa, e desenhe no padrão.
- Referência fraca serve para a roupa; o traço é sempre o nosso. Foi assim com o Thor.

Copie a ficha de quem tem o corpo mais parecido e troque tudo o que identifica. O personagem olha sempre para a **esquerda**; o programa espelha sozinho.

**Medidas:** a cabeça vai de x = 71 a 174, com o queixo em y = 199. Olhos em x = 91 (longe) e 134 (perto), y = 157. A roupa tem origem no quadril, e para cima é negativo. O chão fica em y = 290.

- **Corpo:** `Largo`, `Alto`, `Perna`, `Grosso` e `FormaTronco` (`TroncoForte`, `TroncoLargo`, `TroncoMoca` ou o comum). O Thor tem `Largo` 1,36; o Harry, 0,9. A silhueta deve dizer quem é, mesmo sem cor.
- **Parado:** `Pose` pode ser peito, cintura, quadril, alerta, cruza, junta, nuca, bolso, tomba, abraca, larga, explica, aconchega, atras, examina ou pondera. Prefira uma que ninguém usa ou crie outra em `Descansar`, no `Boneco.cs`. Mãos atrás da cabeça usam sempre `MaosNaNuca`: o braço é curto, e só a dobra do cotovelo aparece de cada lado do rosto.
- **Rosto:** `Palpebra`, `OlhoAlto`, `OlhoCai`, `Testa`, `SobrancelhaPerto`, `Labio`, `Corado`, `Iris` e `Mulher` (cílios). Pálpebra baixa cansa o olhar; testa positiva deixa sério; negativa deixa doce. Quem não tem olho comum usa `Olhar`, como o Homem de Ferro.
- **Cabelo:** `Franja` na frente e `Tras` atrás, cada um com `Riscos` (fios), `Sombras` e `Luzes`. Os fios seguem o caimento da mecha. O cabelo balança sozinho.
- **Roupa:** `Roupa` no tronco e `NoBraco`, `NoAntebraco`, `NaCoxa`, `NaCanela` nos ossos. Costura, bolso, dobra, fivela: dois ou três detalhes por parte. O que vai nas costas fica em `Costas`; se for pano, `Capa = true`. Saia ou vestido preenche também `Saia` (cor) e `NaSaia` (estampa), para sentar sem a barra sobrar embaixo.
- **Traço:** contorno de 2,7 a 3, detalhe de 1 a 1,8, na cor de `Traco`. Um símbolo pequeno precisa ser reconhecido no tamanho Pequeno: a asa do Capitão parecia a letra F e foi refeita.

**Letra na roupa.** O personagem vira inteiro quando olha para a direita, e o que está escrito vira junto. Quando `Virado` for verdadeiro, desenhe a letra espelhada, como no colete do Leon e na camiseta do Johnny.

**Cabelo a partir de uma imagem.** Trace por cima dela, em vez de desenhar de olho: encaixe a imagem na medida da cabeça do jogo (olhos em 91,157 e 134,157), ponha uma grade por cima, anote cada ponta e cada vão e só então ligue os pontos. Poucos fios, saindo dos vãos entre as mechas; muitos fios paralelos deixam o cabelo estranho.

**Cabelo em mechas soltas.** É o jeito mais realista, e o `Cabelo.cs` cuida do movimento. Usam: Thor, Johnny, Mahito, Sam, Billie, Ashley, Olivia, 1155 do ET, que tem boné (`Elmo`), e Ana Jords, que tem fone (`Elmo` também). Personagem novo de cabelo comprido, no queixo ou preso já nasce assim. Cabelo curto ou espetado (Leon, Harry, Meliodas, Gojo e Tony) fica sem `Mechas`: a mecha precisa cair para se mexer bem. Para eles vale o **cabelo em pontas**, logo abaixo.

1. `Tras` fica só com a base parada, do tamanho da cabeça e **cobrindo os dois lados**: se um lado fica vazio, aparece fundo quando a mecha levanta. O comprimento são as mechas.
2. `Mechas` tem uma linha por mecha: `Meio` são os pontos por onde passa o meio dela, da raiz à ponta e **sempre descendo**; `Largura` vai de 13 a 26; `Atras = true` passa por trás do corpo; `Peso` maior balança mais devagar.
3. Raiz sempre dentro do contorno da cabeça. O alto da `Franja` não se mexe e some aos poucos em cima das mechas, entre `TopoDe` e `TopoAte`. Use 92 e 114, com a raiz das mechas da frente acima de y = 88: assim não sobra névoa na testa nem raiz aparecendo.
4. Para um cabelo comprido, 9 mechas atrás e 9 na frente; no queixo, 7 e 7. A de fora precisa cobrir a lateral da cabeça desde o alto. Cada uma ganha sozinha dois fios finos nas beiradas. Vizinhas se cobrem um pouco, senão aparece vão.
5. Confira com `cabelo pasta "Nome" 1`: ela anda, corre, freia, vira e cai, em 342 fotos. Olhe uma a cada quatro.

| Campo da mecha | Para que serve | Exemplo |
|---|---|---|
| `Testa`, `Firme` | franja: cai por cima do rosto e balança menos. Fina (`Largura` 7) para não tampar os olhos | Mahito |
| `Junto` | presa com a de cima, como em um rabo de cavalo | Mahito |
| `Ponta` | o que fica amarrado no fim dela | Mahito |
| `Cor` | mecha de outra cor | Billie |
| `Elmo` (na ficha) | o que está por cima do cabelo é duro e não some | Thor |

O que faz parecer cabelo: a raiz segue a cabeça e a ponta chega por último; o vento da corrida leva tudo para trás; vizinhas balançam quase juntas; nenhuma junta entorta muito mais que a de cima; a da frente escorre rente ao rosto. As mechas são só preenchimento, sem contorno nem recorte, para o quadro ficar leve.

**Para não parecer peruca.** O cabelo nunca se levanta desde o alto da cabeça. Até a altura da orelha ele fica preso no couro cabeludo, e só dali para baixo se solta (`livre`, em `Cabelo.cs`). Cada mecha pega um pouco mais ou menos de vento (`Vento`), senão todas sobem juntas como uma asa. Confira sempre a queda, com o comando `cabelo`: é onde o defeito aparece.

**Cabelo em pontas.** Quem não tem `Mechas` ganha sozinho o movimento das pontas (`Pontas`, em `Cabelo.cs`), sem nada para preencher na ficha. O programa acha cada ponta no contorno de `Franja`, `FranjaSolta` e `Tras`: canto para fora é ponta, canto para dentro é vão. A raiz não sai do lugar; cada ponta treme, inclina com o vento e volta no seu tempo, no máximo 18 graus. Para funcionar bem, desenhe o contorno com curvas (`C`) e use reta (`L`) só onde o cabelo passa por trás da cabeça: ali nada se mexe.

**Mais de um visual.** O Gojo é o exemplo: `FranjaSolta` é o segundo cabelo, `Visual` (em `Boneco.cs`) diz a versão, e a mão leva o acessório. Na foto, a versão é o quarto número: `Parado:0:3:2`.

### 3. Luz e sombra

Cabelo, rosto, tronco, braços, pernas e sapatos já saem com volume, sem fazer nada. A luz vem da frente e de cima, e a sombra é a própria cor, mais funda.

- Metal: `Metal = true` reflete em faixas.
- Peça grande desenhada à parte (capa, criatura, forma alternativa) precisa de `t.Banho(Geometry.Parse(forma), Luz(cor))` antes do contorno. Na pele, use `Luz(SombraDaPele, 0.5)`.
- Mãos, orelhas e objetos continuam com cor lisa.
- Forma alternativa do personagem (como `Criatura`, em `Cenas.cs`): peça uma imagem de referência antes de desenhar e mostre a foto antes de instalar. Mantenha as cores e um traço que identifica o personagem.

### Símbolos de emoção

Saem sozinhos da expressão, com um pulinho, e valem para todos (`Simbolo`, em `Objetos.cs`): veia vermelha na raiva, galo com estrelas quando fica tonto de uma batida, gota no susto, risquinhos na surpresa e brilhos no encanto. Não aparecem na mania de cada um, que já tem o próprio efeito.

### 4. Jeito de andar

`Andar = new Andar { ... }` na ficha. Comece pela personalidade e escreva em uma frase como ele anda; depois ache os números.

| Campo | O que muda | Padrão |
|---|---|---|
| `Ritmo` | velocidade | 100 |
| `Passo`, `Levanta` | abertura da passada e altura do pé | 17 e 9 |
| `Tronco`, `Cabeca` | positivo joga o peito para trás e ergue o queixo | -4 e 0 |
| `Baixo`, `Sobe` | joelhos dobrados e quique do corpo | 0 e 2,5 |
| `Ginga`, `Mole` | balanço de um lado para o outro e atraso da cabeça e dos braços | 0 |
| `Bracos`, `MaoAlta` | balanço e altura das mãos | 17 e 0 |
| `Aceno`, `Vigia`, `Pisa` | balanço do queixo, olhar de ronda e força da pisada | 1,8, 0 e 0 |

Os que já existem:

| Personagem | Como anda | Velocidade |
|---|---|---|
| Homem de Ferro | confiante, peito aberto e queixo erguido | 112 |
| Tony Stark | solto e ligeiro, mexendo as mãos | 108 |
| Capitão América | quase uma marcha: joelho alto e corpo reto | 106 |
| Thor | pesado, balança os ombros e o corpo sente a pisada | 82 |
| Leon | em ronda: abaixado, passo curto, mãos prontas | 90 |
| Johnny Silverhand | gingado de palco, batendo a cabeça no ritmo | 95 |
| Harry Potter | apressado, o corpo chega antes dos pés | 118 |
| Meliodas | saltitante, com as mãos na nuca | 100 |
| Satoru Gojo | folgado, passo longo e mão no bolso | 88 |
| Mahito | mole: a cabeça e os braços chegam depois | 86 |
| Sam | leve, passo curto, sem pressa | 80 |
| Billie Eilish | arrasta o pé, ombro caído | 66 |
| Ashley | passinho apressado, mãos perto do lenço, olhando em volta | 104 |
| Olivia Rodrigo | bota pesada, cabeça marcando o ritmo | 98 |
| 1155 do ET | solto e apressado, como quem esqueceu uma peça na outra mesa | 110 |
| Ana Jords | reto e constante, com a cabeça parada | 102 |

A corrida usa os mesmos números, mais suaves.

### Jeito de olhar

Os olhos já seguem sozinhos quem fala, o caminho, o livro, quem passa perto e o mouse. A cabeça vai atrás, e o corpo vira por último. O que é de cada um é para onde ele olha quando **não há nada para ver**:

- `Olhada = new Rect(x, y, largura, altura)`: a área por onde os olhos passeiam, de -1 a 1. Negativo é esquerda e para cima.
- `Demora`: segundos em cada ponto. O Leon troca a cada 1,3; o Mahito encara por 6.

| Personagem | Para onde olha |
|---|---|
| Homem de Ferro | analisa tudo em volta, como quem já está medindo |
| Tony Stark | pula de uma coisa para outra, vendo o que daria para melhorar |
| Capitão América | firme, no horizonte |
| Thor | para o alto, procurando o céu |
| Leon | rápido, de um canto para o outro |
| Johnny Silverhand | por cima dos óculos, com pouco caso |
| Harry Potter | inquieto, para todo lado |
| Meliodas | distraído, nas nuvens |
| Satoru Gojo | sem pressa; já viu tudo |
| Mahito | encara você, parado por tempo demais |
| Sam | calma, repara nos detalhes |
| Billie Eilish | para baixo, no mundo dela |
| Ashley | confere todos os cantos, depressa |
| Olivia Rodrigo | para cima e para o lado, procurando a rima |
| 1155 do ET | para baixo e para os lados, procurando parafuso |
| Ana Jords | firme para a frente, quase sem desviar |

Quem tem olho próprio (`Olhar`) desenha em três camadas, conforme `t.Camada`: 0 é o fundo do olho e a boca, 1 é a íris, deslocada por `t.Mira`, e 2 são os cílios e o que fica por cima. Olho sem íris, como o do Homem de Ferro, é desenhado só na camada 0. Se esquecer, o olho sai desenhado três vezes.

### O que ele prefere fazer

Sozinho, cada um sorteia o próximo gesto com as próprias porcentagens (`Rotinas.cs`). Pense no que ele faria o dia todo e no que quase nunca faria: a Billie dorme e deita, e escalar é a última opção dela.

| Personagem | Anda | Corre | Engatinha | Atrás do mouse | Gesto | Cena | Senta | Lê | Deita | Dorme | Voa | Pula | Escala |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Homem de Ferro | 14 | 3 | 0 | 3 | 12 | 18 | 3 | 5 | 0 | 1 | 32 | 4 | 5 |
| Capitão América | 22 | 20 | 2 | 3 | 13 | 15 | 4 | 8 | 0 | 1 | 0 | 6 | 6 |
| Thor | 18 | 4 | 0 | 4 | 18 | 20 | 4 | 1 | 2 | 3 | 20 | 3 | 3 |
| Leon | 30 | 8 | 10 | 3 | 14 | 13 | 4 | 4 | 0 | 1 | 0 | 6 | 7 |
| Johnny Silverhand | 18 | 3 | 0 | 2 | 27 | 18 | 12 | 2 | 7 | 4 | 0 | 4 | 3 |
| Harry Potter | 12 | 10 | 3 | 12 | 10 | 14 | 4 | 6 | 1 | 2 | 20 | 3 | 3 |
| Meliodas | 22 | 5 | 1 | 4 | 14 | 18 | 9 | 1 | 10 | 6 | 0 | 6 | 4 |
| Satoru Gojo | 16 | 1 | 0 | 3 | 11 | 19 | 10 | 3 | 9 | 5 | 19 | 3 | 1 |
| Mahito | 12 | 8 | 15 | 10 | 12 | 18 | 2 | 8 | 2 | 1 | 0 | 6 | 6 |
| Sam | 26 | 3 | 1 | 3 | 10 | 16 | 14 | 14 | 6 | 3 | 0 | 2 | 2 |
| Billie Eilish | 14 | 1 | 1 | 1 | 14 | 13 | 11 | 3 | 16 | 24 | 0 | 1 | 1 |
| Tony Stark | 28 | 5 | 2 | 3 | 18 | 20 | 5 | 12 | 0 | 1 | 0 | 3 | 3 |
| Ashley | 20 | 14 | 12 | 8 | 10 | 17 | 7 | 5 | 2 | 2 | 0 | 2 | 1 |
| Olivia Rodrigo | 20 | 6 | 1 | 3 | 24 | 20 | 9 | 8 | 4 | 2 | 0 | 2 | 1 |
| 1155 do ET | 18 | 7 | 6 | 4 | 22 | 20 | 9 | 3 | 3 | 2 | 0 | 4 | 2 |
| Ana Jords | 26 | 1 | 1 | 1 | 20 | 20 | 12 | 12 | 1 | 2 | 0 | 1 | 3 |

- A soma tem que dar 100. O `compilar.ps1` acusa quem não tem rotina, soma errada e quem voa sem poder voar.
- A porcentagem é de **escolhas**, não de tempo: dormir dura de 15 a 30 segundos, e correr, uns 2.
- Entre um gesto e outro, ele fica parado de 2 a 7 segundos. Encontros, bocejo da noite e troca de roupa vêm antes do sorteio.
- Em cima de uma janela, escalar e correr atrás do mouse viram pular para outra ou descer.
- `Sono` são as falas de quando vai dormir: duas, no jeito dele. A Billie tem seis, porque dorme muito mais.

### 5. Objeto, mania e voo

- `Mania` é o gesto dele: come, bebe, canta, toca, ergue, aponta ou mira. `Objeto` é o que segura; `Efeito`, o que aparece em volta.
- `Arremesso` é o que ele atira na aba do site bloqueado; `Raio` é a cor, para quem não atira nada. `Volta = true` faz o objeto retornar.
- Só voa quem voa na história: `Voo` é jato, martelo, vassoura ou flutua. Quem voa flutua antes de bater no chão, sem precisar de mais nada.

### Ao ser pego com o mouse

Fica em `codigo/Pegadas.cs`, um bloco `Pegada` para cada um. A pose de cada `Jeito` está em `Boneco.Pendurar`.

| Campo | O que é |
|---|---|
| `Jeito` | a pose de braços e pernas. Personagem novo ganha uma só dele |
| `Onde` | o ponto que fica embaixo da seta, com ele olhando para a esquerda e sem girar |
| `Torto`, `Solta` | quantos graus ele pende parado; quanto balança (1 é solto, 0.4 é quase firme) |
| `Pano`, `De`, `Ate` | cor da peça esticada e de que parte do tronco ela sai. Sem `Pano`, a seta segura direto o acessório |
| `Fita`, `Alca`, `Sobra`, `Listra` | tira listrada, como cachecol; alça; quanto pano cai do outro lado da seta |
| `NaMao`, `PorCima` | a peça sai da mão, como manga; passa na frente do rosto e do cabelo |
| `Leva` | quanto o que está nas costas sobe com o puxão, como escudo e espada |
| `Objeto` | o que ele segura enquanto isso |
| `Cara`, `CaraSacode`, `CaraDemora` | rosto ao ser pego, ao ser sacudido e quando ninguém solta |
| `Pegou`, `Sacudiu`, `Demorou` | 3, 2 e 2 falas, de até 60 letras |

- **Escolha da peça:** a que os fãs reconhecem primeiro e que dê para puxar. Não repita a de outro se houver opção.
- **Ponto livre:** a peça tem que aparecer. Se o cabelo cobrir, afaste `Onde` da cabeça. No Homem de Ferro, a seta fica em cima do capacete.
- **Cabelo preso:** para pegar pelo cabelo, como o Mahito, marque `Puxa = true` na mecha, na ficha.
- **Cabelo solto:** sente a velocidade do mouse sozinho. Não precisa configurar.
- **Sacudida:** quatro idas e voltas rápidas. **Demora:** ele comenta com 7 e com 19 segundos, e depois se cala.
- Na mesinha, arrastar só muda a mesa de lugar.

Veja com `fotos.exe pegar saida.png 1 0 5` (os cinco primeiros: parado, balançando para os dois lados, sacudido e virado; a seta marca o ponto) e confira com `fotos.exe puxar`.

### Ao ser jogado

Cada um tem uma `Queda` em `Quedas.cs`. Pense no que ele faria na história, não em como alguém cai. A reação só aparece em queda de verdade: soltar de perto do chão continua simples.

| Campo | O que é |
|---|---|
| `NoAr` | pose, rosto e objeto enquanto cai |
| `Chao` | os passos da chegada, como numa cena. A fala sai no último. Vazio para quem voa, que fala lá do alto |
| `Falas` | 3, em rodízio |
| `Quiques`, `Volta` | quantas vezes quica e com que força |
| `Teto` | velocidade máxima, para quem desce devagar, como a Billie |
| `Amassa` | quanto o corpo sente o chão; 1 é o normal, o Meliodas usa 0,3 |

Luz que cresce muito usa `t.Clarao(x, y, raio, cor, Boneco.Janela)` em vez de `t.Brilho`: ela para na borda da janela, em vez de ser cortada em linha reta. Numa interação, é `Cenario.Janela`.

No passo, `Esconde` é a altura abaixo da qual o corpo não aparece, para quem está dentro de alguma coisa, como o carro da Olivia; junto dele, `Encolhe` diminui o corpo, porque a cabeça do modelo é grande e um carro na medida dela não cabe na janela. `Anda` leva para a frente (negativo, para trás) e `Rola` gira o corpo, como na cambalhota do Leon. As poses ficam em `Manha`, no `Boneco.cs`: escudo, enrola, gelatina, folga, senta, casaco e estrela.

| Personagem | Ao ser jogado |
|---|---|
| Homem de Ferro | liga os jatos e finge que era um teste |
| Tony Stark | faz a conta da queda no ar e erra por dois centímetros |
| Capitão América | quica em cima do escudo |
| Thor | ergue a mão e chama o martelo |
| Leon | rola e levanta com a lanterna |
| Johnny Silverhand | pose de show e guitarra |
| Harry Potter | susto, e a vassoura chega a tempo |
| Meliodas | mãos na nuca, cai de pé sorrindo |
| Satoru Gojo | flutua desde o começo |
| Mahito | vira gelatina e volta |
| Sam | já trouxe a almofada |
| Billie Eilish | o moletom vira paraquedas |
| Ashley | grita, cai e confere se o lampião quebrou |
| Olivia Rodrigo | grita no megafone, abre um buraco no palco e termina o refrão |
| 1155 do ET | abraça a placa de vídeo, cai e confere se ela ainda gira |
| Ana Jords | cai abraçada no planner e risca a queda da lista |

### Quando um cai em cima do outro

Cada um tem uma `Batida` em `Batidas.cs`. Quem recebe comanda a cena; quem cai mantém a pose dele no ar até encostar.

| Campo | O que é |
|---|---|
| `Recebe` | 2 falas que servem para qualquer um que caia |
| `Para` | falas para quem tem história com ele; use a seção "Com os outros" do arquivo dele |
| `Segura` | `true` se segura quem cai; decide se o outro agradece ou reclama |
| `Salvo`, `NoChao` | 2 falas de cada, para quando é **ele** que cai |
| `Atos` | a cena. Ele fica no meio (0); quem cai é o 1, começa com `Vem` e termina à direita, perto de 120 |

Fala com até 60 letras. Acrescente uma linha sobre isso também no `Para` dos personagens que já existem.

| Personagem | Como recebe |
|---|---|
| Homem de Ferro | sobe e pega no ar |
| Tony Stark | o Dum-E pega no ar e depois usa o extintor sem precisar |
| Capitão América | apara no escudo |
| Thor | ergue como um troféu |
| Leon | desvia e oferece erva |
| Johnny Silverhand | cai junto e discute |
| Harry Potter | para com um feitiço |
| Meliodas | vira banquinho e nem repara |
| Satoru Gojo | o infinito segura, depois solta |
| Mahito | vira cama elástica |
| Sam | já tinha posto a almofada |
| Billie Eilish | não se mexe e dá nota 4 |
| Ashley | corre de braços para cima, segura, e os dois acabam sentados |
| Olivia Rodrigo | os dois caem, e ela cola um adesivo na testa de quem caiu |
| 1155 do ET | estava testando um PC, que trava e pega fogo |
| Ana Jords | está dentro da caverna, e quem cai bate na pedra |

### Quando a página rola embaixo dele

Ele pode subir em caixas e painéis de uma janela. Se a página rola, ele perde o equilíbrio, se firma e vai junto; se a caixa passa do limite da área que rola, ele cai. Cada um tem uma `Rolagem` em `Rolagem.cs`.

| Campo | O que é |
|---|---|
| `Abala` | o susto, por 0,8 segundo |
| `Segue` | como ele se firma enquanto a página rola, e até 0,7 segundo depois |
| `Falas` | 2 falas; sai uma, no máximo a cada 40 segundos |

`Bal(rosto, gesto)` monta o caso simples. Gestos: `balanca` (braços girando), `firma` (pernas abertas), `surfa`, `agarra` (abaixado, segurando a beirada) e `umpe` (num pé só).

**Como ele acompanha.** O navegador só informa a posição nova de uma caixa a cada meio segundo. Por isso o `Seguidor` compara a imagem da própria caixa entre um quadro e outro para saber quanto ela andou, e usa a posição do navegador só para corrigir quando tudo para. A imagem fica na memória até o quadro seguinte: nada é guardado e nenhum texto é lido. Isso só acontece enquanto há alguém em cima de uma caixa.

| Personagem | Como se firma |
|---|---|
| Homem de Ferro | um jato em cada mão |
| Tony Stark | surfa, sem jato |
| Capitão América | abaixado no escudo |
| Thor | surfa, rindo |
| Leon | abaixado, segura na beirada |
| Johnny Silverhand | continua o solo |
| Harry Potter | pernas abertas, assustado |
| Meliodas | num pé só |
| Satoru Gojo | flutua |
| Mahito | vira gelatina |
| Sam | senta na almofada |
| Billie Eilish | senta |
| Ashley | se agarra, gritando |
| Olivia Rodrigo | canta no megafone |
| 1155 do ET | segura o boné, contra o "vento" |
| Ana Jords | se firma e conta quantos posts passaram |

### Reações ao dia

Cada um tem um `Dia` em `Dias.cs`. São momentos raros, então precisam ter a cara dele.

| Campo | O que é |
|---|---|
| `Noite`, `Boa` | cena de sono e 2 falas que mandam dormir. Das 23h às 5h, no máximo a cada 8 minutos |
| `Festa`, `Focos` | comemoração e 2 falas; `{0}` é quantos focos já foram. A cada três no dia |
| `Pulou`, `CaraPulou` | reclamação da primeira pausa pulada, a das seguintes e o rosto |

A função `P(pose, rosto, segundos, gesto, objeto, frente, fundo)` monta cada passo; a fala sai no último, que precisa durar uns 4 segundos. O rosto `Boceja` serve para todos. Efeitos prontos: `Fogos`, `Confete`, `Lumos`, `Placa`, `Coracoes`, `Estrelinhas`, `Holofotes` e `Trovao`.

| Personagem | De noite | Três focos | Pausa pulada |
|---|---|---|---|
| Homem de Ferro | café | fogos | "isso é defeito meu" |
| Tony Stark | acende o reator de abajur | troféu de luz | "conheço esse defeito, é de fábrica" |
| Capitão América | cobre a boca, toque de recolher | ergue o escudo | conselho de soldado |
| Thor | bocejo com trovão | caneca e banquete | guerreiro também senta |
| Leon | café e vigia | cumprimento discreto | aviso seco |
| Johnny Silverhand | sentado, a noite é dele | guitarra | provoca o patrão |
| Harry Potter | Lumos | fogos da varinha | compara com a Hermione |
| Meliodas | deita, a taverna fechou | rodada da casa | oferece água |
| Satoru Gojo | nega o sono | dança e mochi | libera, debochado |
| Mahito | entorta de tanto bocejar | dança com confete | quer ver você esticar |
| Sam | pede para deixar para amanhã | dá uma rosa | a pausa não volta |
| Billie Eilish | deita ali mesmo | placa com nota 10 | estranha, calma |
| Ashley | deixa o lampião aceso e fica de vigia | ergue o lampião, com confete | "até eu paro para respirar" |
| Olivia Rodrigo | abre o diário | berra no megafone, com confete | promete uma música brava |
| 1155 do ET | desliga o PC direito | ergue a placa de vídeo, com confete | "o chip é você" |
| Ana Jords | joga o celular para longe | a lista com os três vistos, com confete | "a pausa também é item da lista" |

### 6. Cenas sozinho

De 3 a 5 cenas em `Cenas.cs`, com as piadas mais conhecidas dele. Cada `Passo` tem pose, rosto, fala e duração. Faça pelo menos uma com objeto ou efeito só dele.

### 7. Falas e interações

O formato está no começo de `codigo/encontros.txt`. Leia o arquivo de personalidade dos dois antes de escrever cada dupla.

- As 5 conversas mostram a **relação** dos dois, não só o jeito de um.
- As 5 físicas usam o que eles sabem fazer. As coreografias prontas estão no dicionário de `Encontros.cs`; crie uma nova quando nenhuma servir.
- As duas cenas que ele comanda em trio não podem repetir as de outro personagem nem as padrão (fumaca, totem, trem, bobinho, domino).
- Fala com até 95 letras. Cada um precisa também da sua versão das 15 perguntas dos trios, no bloco `= voz Nome`. A pergunta muda de jeito, mas as respostas dos outros precisam continuar servindo.

**Como uma cena começa.** Ela nasce de um encontro, em `MeusShimejis.cs`:

- `IrAte`: alguém vê outro da turma e corre na direção dele. Em metade das vezes, o outro também vem.
- `Cruzar`: quando se cruzam no chão, 6 em cada 10 vezes param e fazem uma cena. Nas outras, e nos 12 a 30 segundos depois de uma cena, só se atravessam.
- `Buscar`: no menu, ou quando falta o terceiro, cada um corre até o seu lugar com as próprias pernas. Quem chega antes espera. Quem está numa janela desce direto até o chão, sem parar nas outras (`Descer`).

**Ninguém desliza parado.** Dentro da cena, quem precisa mudar de lugar vai andando ou correndo sozinho (`IrAndando`, em `Encontros.cs`). Ao criar uma coreografia, basta dizer onde ele termina. O `conferir` acusa quem deslizar.

**Multiverso: o mesmo personagem repetido.** Dois ou três iguais podem estar na tela, cada um vindo de um universo:

- O bloco `= A + A` tem 5 conversas e 5 físicas. Os dois são ele, então nenhum estranha o jeito do outro: a graça é concordar demais, competir ou descobrir uma diferença pequena.
- Duas coreografias são só disso: `portal` (abrem uma porta e saem trocados) e `sincronia` (fazem tudo igual até baterem a testa). As outras três são do que ele sabe fazer.
- No trio com dois iguais, entram também cenas dessa dupla, e o terceiro comenta com uma fala de `= vendo Nome`. Só servem as coreografias da lista `ServeParaTrio`, em `Encontros.cs`.
- Quando os dois iguais dariam a mesma resposta, o segundo usa uma fala de `= eco Nome`.
- Em `= comanda Nome`, ele também precisa de uma reação para ele mesmo.

**Coreografias do Tony sem armadura.** Servem para dupla e trio, e quem comanda é ele:

| Coreografia | O que acontece |
|---|---|
| `holograma` | um projeto de luz no meio; alguém encosta, desmonta tudo, e ele junta de novo |
| `oficina` + objeto | conserta a coisa do outro, fica ótima, e o Dum-E chega com o extintor |
| `manopla` | uma luva da armadura, sem o resto: quem atira é quem voa para trás |

**Coreografias da Ashley.** Servem para dupla e trio:

| Coreografia | O que acontece |
|---|---|
| `lampiao` + inimigo | apaga tudo; a coisa chega, trava na luz do lampião e os outros derrubam. Sem dizer qual, é a armadura vazia |
| `socorro` | grita e corre para trás dos outros; o monstro é um ratinho |

**Coreografias da Olivia.** Servem para dupla e trio:

| Coreografia | O que acontece |
|---|---|
| `berro` | berra no megafone, o som empurra os outros, e no fim todos berram juntos |
| `adesivos` | os adesivos voam da mão dela e ficam colados na testa e no peito de cada um até o fim |

**Coreografias do 1155 do ET.** Servem para dupla e trio:

| Coreografia | O que acontece |
|---|---|
| `sucata` | liga um PC velho: roda, trava, pega fogo e derruba todo mundo |
| `ventoinha` | uma ventoinha de servidor, do tamanho de uma pessoa, sopra os outros para longe |

O PC é `Sucata`, em `Cenas.cs`: 0 desligado, 1 rodando, 2 travado e 3 pegando fogo.

**Coreografias da Ana Jords.** Servem para dupla e trio:

| Coreografia | O que acontece |
|---|---|
| `caverna` | uma caverna desce em cima de todos: só os olhos aparecem, e passam 180 dias |
| `castigo` | os celulares voam para uma caixa com cadeado; os outros não conseguem abrir e acabam lendo |

`Caverna` e `Lista`, em `Cenas.cs`, são os objetos grandes dela. A caverna recebe o x de cada par de olhos.

`show megafone` é o show com o megafone no lugar do microfone. No trio, duas pessoas não podem comandar as mesmas coreografias: se a conferência mostrar `5-5-4-6`, troque uma.

**Quem acompanha.** `Companhia = "Nome"`, na ficha, põe outro personagem nas cenas de um só (`Par` e `CaraPar`, em `Cenas.cs`), e a fala dele começa com o nome e dois-pontos. Se ele já está na tela, essas cenas são puladas.

**Bordões.** São as frases icônicas que viram assunto. Em `= bordão Nome` há duas linhas, cada uma com a frase e o fecho dele, e abaixo de cada linha a reação de todos, inclusive a dele mesmo:

```
= bordão Tony Stark
1b Quem jogou borra de café na pia?! | 1t Isto aqui é oficina ou pensão de motoqueiro?
Thor: t Aquilo era café? Achei que fosse terra boa.
```

Elas entram sozinhas em toda dupla e em todo trio em que ele estiver, além da conta 5-5-5. O `compilar.ps1` acusa quem ficou sem reação.

**Falas soltas.** Cada um diz uma das suas `Falas` a cada um ou dois minutos, andando ou sentado, e também quando é clicado. Nenhuma se repete até passarem todas. No foco, ficam quietos.

**Cenas de um trio só.** Abra um bloco `= A + B + C`, com os nomes na ordem do menu. Cada linha é uma conversa ou uma física, e quem fala é 1, 2 ou 3. Depois da coreografia, `2` ou `3` diz quem comanda. O que faltar para as 15 é completado com as partes de cada um. Coreografias que já existem para um trio só:

| Coreografia | Trio | O que acontece |
|---|---|---|
| `indigno` | Homem de Ferro, Capitão e Thor | o martelo fica no chão e quase sai do lugar |
| `vigia` | Capitão, Leon e Johnny | três durões e uma aranha pequena |
| `ensopado` | Thor, Meliodas e Gojo | a comida do Meliodas passa pelo infinito |
| `aula` | Harry, Gojo e Mahito | o feitiço volta para quem lançou |
| `acustico` | Johnny, Sam e Billie | show baixinho, vaga-lumes e uma rosa |

### Uma pessoa com duas formas

O Tony e o Homem de Ferro são a mesma pessoa e o mesmo item no menu. Para fazer outro assim:

1. Crie as duas fichas em `Fichas.cs`. Na forma que aparece no menu, preencha `Armadura` com o nome da outra.
2. Cada forma tem tudo próprio: cenas, queda, batida, dia, voz e interações. **As físicas precisam ser diferentes**, porque o que cada forma consegue fazer é diferente. De armadura, ele voa e solta raio. Sem ela, é uma pessoa comum com tecnologia.
3. Escreva a troca das duas em `Trocas`, no `Dias.cs`: `Sai` e `Saiu` são de quem vai embora; `Chega` e `Chegou`, de quem aparece.
4. As duas podem se encontrar quando ele aparece repetido, então existe a dupla entre elas, no bloco `= Homem de Ferro + Tony Stark`.

O Tony fica de 18 a 28 minutos, e o Homem de Ferro, de 12 a 20. O tempo está em `Vestir`, no `MeusShimejis.cs`. A troca espera ele estar parado e livre. No menu dá para trocar na hora.

### 8. Conferir

1. `codigo/compilar.ps1` acusa dupla, voz, reação, queda, batida, rolagem, dia, andar, olhar ou arquivo de personalidade que faltar.
2. Monte a ferramenta de fotos e olhe as imagens (abaixo).
3. Compare com os outros lado a lado. Ele precisa parecer da mesma turma.
4. Atualize os documentos e rode `ferramentas/documentos.ps1`: ele acusa nome, conta, item de menu, arquivo, link ou foto da turma que ficou para trás. A lista está em "Documentar sempre", no [PROJETO](PROJETO.md).

## Ferramenta de fotos

Mostra o programa em imagem e testa, **sem abrir nada na tela**: os testes que põem personagem para andar rodam em outra área de trabalho do Windows, que não aparece, em prioridade baixa (`Escondido`, em `Fotos.cs`). Teste novo desse tipo entra na lista `Abrem`: quem usa o computador não pode ser atrapalhado (pedido de 31/12/2026). A exceção é `rolar`, que lê a imagem da tela: ele só abre com a palavra `visivel` no fim, depois de combinar com a pessoa. Monte uma vez a cada mudança:

```powershell
& .\ferramentas\montar.ps1
```

Depois rode `ferramentas\fotos.exe` com um destes:

| Comando | Para que serve |
|---|---|
| `retrato personagens.png` | todos parados, com nome; é a foto do README, e cresce sozinha com personagem novo |
| `retrato-confere personagens.png` | diz quem mudou desde a última foto |
| `animar "Leon+Ashley" 5 pasta 0.8` | uma das 10 cenas da dupla (0 a 9), com as falas: um PNG por quadro, 15 por segundo. O `interacoes.gif` do README junta esta e `"Homem de Ferro+Thor" 5`, a 12,5 quadros por segundo e 640 de largura |
| `matriz saida.png 1 0 4 Parado Correndo Mania Voando Caindo Dormindo Caiu` | poses; escala, quantos pular e quantos mostrar |
| `marcha saida.png Andando 0 4 1` | uma passada completa em 8 fotos; também com `Correndo` |
| `olhar saida.png 0 4 1` | o rosto olhando para os lados, para cima e para baixo, nas caretas e virando |
| `cena Mahito 0 saida.png 6 0.6 1 2 3 4` | uma cena; número dela, colunas, escala e segundos |
| `encontro duelo "Leon+Mahito" saida.png 4 0.6 8` | uma interação |
| `vivo "Thor+Sam+Leon" Pequeno saida.png fumaca` | abre as janelas de verdade e testa uma cena |
| `filme Leon saida.png` | joga, anda, vira e freia |
| `filme Leon saida.png queda` | joga do alto e fotografa a reação inteira |
| `cabelo pasta "Olivia Rodrigo" 1` | 342 fotos seguidas: anda, corre, freia, vira, cai e assenta |
| `pegar` | desenha cada um pendurado pela peça dele, balançando e sacudido |
| `puxar` | pega cada um com o mouse, nos três tamanhos e dos dois lados, e confere se a peça fica embaixo da seta e se as falas vêm na hora |
| `jogar` | simula arremessos de todos e confere se a reação acaba; `jogar 0 4` até `jogar 3 4` dividem em quatro. Este, `trios` e `atualizar` gravam as preferências na pasta do `fotos.exe`: para rodar junto com outro, copie o `fotos.exe` para uma pasta só dele, senão aparece falha falsa |
| `encontro batida "Thor+Leon" saida.png 8 0.5 8` | o segundo caindo em cima do primeiro; `batida:2` troca as falas |
| `bater` | joga cada um em cima de todos, inclusive do igual, 2.784 vezes, e confere o fim; `bater 0 8` até `bater 7 8` fazem um oitavo cada; quatro por vez, leva 2 minutos |
| `cena Thor noite saida.png 2 0.6 2 4.4` | o bocejo; com `festa`, a comemoração; com `rola`, o jeito de se firmar |
| `rolar "Leon" saida.png visivel` | abre uma página de teste no Edge, que rola sozinha, e confere se ele vai junto e cai no limite. Com `fixa`, usa uma caixa que não rola e arrasta a janela; com `fotos`, fotografa. Não mexa no mouse durante o teste (20 segundos) |
| `maos saida.png 0.6 ergue:varinha aponta fala` | todos os personagens em cada gesto, com ou sem objeto, para achar braço torto |
| `trios` | testa os trios guardados, o personagem repetido, a memória das cenas e a batida em cima de janela |
| `cruzar` | dois correm um para o outro 120 vezes: confere que às vezes fazem cena, às vezes só passam, e que ninguém é arrastado |
| `balao saida.png` | mostra o balão de cada um em fundo claro e escuro, e confere se todas as falas cabem nele |
| `dia` | simula um dia de focos, pausas puladas e a virada das 5 da manhã |
| `atualizar` | um GitHub de mentira neste computador: confere que só troca o programa por versão mais nova e inteira, e que não abre de novo no meio do foco |
| `conferir` | confere as falas, se alguém desliza parado numa cena, se os clarões cabem na janela e se o seguidor da rolagem acha quanto a caixa andou |
| `cenas Mahito saida.png 0.6` | todos os passos de todas as cenas dele, mais a noite, a festa e a rolagem, em uma imagem só |
| `cortes 0 4` | o que sai da janela em cada cena, virado para os dois lados; pular e quantos (1 minuto para os 16, em quatro partes). O desenho cabe de -60 a 320 na largura. Raio e fumaça que vêm de cima podem aparecer na lista |
| `baguncar 1 50` | mexe em tudo ao acaso por 50 segundos: pega, sacode, solta, cutuca e clica no menu, com o tempo acelerado. Acusa quem quebra, trava, fica pendurado ou sai da tela. O número é o sorteio: o mesmo número repete quase a mesma bagunça |
| `custo` | quanto custa um quadro de cada um: contas, montagem e pintura |

`ferramentas\medir.ps1` mede o uso do processador e da memória. Referência: 3 personagens no Pequeno gastam uns 9 segundos de processador em 40 segundos e cerca de 95 MB; se os três têm o cabelo em mechas, uns 15 segundos e 105 MB. Com um filme em tela cheia, eles somem e gastam menos de um terço. No Grande, três com mechas gastam uns 15 segundos em 26. Mudou muito? Atualize os requisitos no README.

O que mais pesa é pintar bordas suaves: cada mecha nova custa em todo quadro. Três cuidados mantêm o programa leve:

- Forma, cor e caneta que se repetem são guardadas pela `Tela` (`Ler`, `Cor`, `Tinta`, `Caneta`). Use essas funções, não `Geometry.Parse`. A exceção é a forma que muda em todo quadro.
- Quem não se mexeu nem um quarto de ponto não é pintado de novo (`Igual`, em `Boneco.cs`).
- A placa de vídeo foi testada e gasta mais: 257 MB de memória contra 102, e mais processador.

Em cima de uma caixa de janela, um personagem gasta 21% de um núcleo (contra 18% andando no chão); com a página rolando, uns 30%.

As imagens que você gerar em `ferramentas/` não vão para o GitHub.

## Histórico

Mais novo em cima.

- **31/12/2026: testes escondidos.** Os testes abriam personagens e menus por cima de tudo e atrapalhavam quem usava o computador. Agora o `fotos.exe` roda esses testes em uma área de trabalho invisível, e ficou bem mais rápido. `bater` e `jogar` se dividem em quantas partes quiser.
- **31/12/2026: Ana Jords na lista.** Cinco cenas, rotina, pegada, queda, batida, rolagem, dia, 160 interações, dois bordões e a reação dela às cenas e aos bordões de todos. Coreografias novas: `caverna` e `castigo`; poses novas: `pondera` (parada) e `fone` (pendurada pelo arco do fone); objeto novo: `planner`.
- **31/12/2026: 1155 do ET na lista.** Cinco cenas, rotina, pegada, queda, batida, rolagem, dia, 150 interações, dois bordões e a reação dele às cenas e aos bordões de todos. Coreografias novas: `sucata` e `ventoinha`; poses e gestos novos: `examina` (parado), `aba` (pendurado pelo boné) e `bone` (segura o boné); objetos novos: `placa` e `memoria`. Boné com cabelo em mechas usa `Elmo`. O site não ganha personagem novo: o `documentos.ps1` confere só quem já está lá.
- **31/12/2026: articulações.** Cada braço e cada perna passou a ter duas metades, desenhadas por `Parte`: a de cima, a mão ou o sapato, e a de baixo por cima. Por fora, a dobra faz ponta; por dentro, o contorno de baixo entra no de cima e vira vinco. Acima de 115 graus (`Fechada`), o antebraço passa na frente do braço. O ombro e o quadril que ficam sobre a roupa têm o contorno por baixo do tronco e só uma costura fina por cima (`nasce`). Com as duas mãos na frente, o braço de trás é desenhado primeiro. No gesto "come", os cotovelos apontam para baixo.
- **31/12/2026: Elizabeth.** Três falas soltas e nove conversas do Meliodas citam a Elizabeth; a história dos dois está em `personagens/meliodas.md`.
- **31/12/2026: caneca.** `Caneca` foi redesenhada: o ponto zero é a alça, na mão, e o corpo fica à frente (`CanecaAtras` para o gesto "ergue"). Gesto novo "bebe", em pé, que é a mania do Meliodas e vale na cena do Thor e no `brinde`, que com caneca abre mais espaço.
- **31/12/2026: ícone do cogumelo.** `icone/icone.ico` tem sete tamanhos, de 16 a 256, cada um desenhado do vetor `img/icone.svg` do repositório do site; `icone.png` é o de 256.
- **31/12/2026: todas as falas de gente, e a mão na nuca do Meliodas.** Reescritas à mão as falas que faltavam: as 5 físicas originais das 105 duplas e dos cinco trios, as 50 falas comuns de cada `= voz`, os `= eco` e `= vendo`, as mais duras das cenas comandadas, dos bordões e das perguntas dos trios, e o `Para` das batidas (`Batidas.cs`). No `Boneco.cs`, o canal `Nuca` e o `MaosNaNuca` põem as mãos atrás da cabeça parado, andando, caindo, na rede e na queda: antes a mão sumia no cabelo e parecia que ele não tinha braço. A primeira tentativa, de braço comprido, foi recusada. O README ganhou "Eles conversam assim", e a animação e a foto da turma foram refeitas.
- **31/12/2026: falas de gente.** Reescritas à mão as conversas das 105 duplas e as dos cinco trios exclusivos (`encontros.txt`), os avisos do foco, as reações (`Dias.cs`, `Quedas.cs`, `Batidas.cs`, `Pegadas.cs`, `Rolagem.cs`, `Rotinas.cs`) e parte das falas soltas (`Fichas.cs`), que passaram de 9 para 14 por personagem. Cada ficha ganhou a linha "Gírias e manias".
- **31/12/2026: documentos sempre em dia.** Criado o `ferramentas/documentos.ps1`, que roda também no GitHub e impede publicar com nome, conta, menu, arquivo, link, histórico ou foto da turma desatualizados. O README foi refeito para quem quer instalar: animação, botão de baixar no alto, tabela dos personagens e "É seguro?". A página de download traz o que há de novo, tirado do `CHANGELOG.md`. Comandos novos: `animar` e `retrato-confere`; o `retrato` cresce com personagem novo.
- **31/12/2026: troca de versão sem sumir, de verdade.** Medido na tela, o personagem sumia por 0,3 segundo: a nova só abria depois de a antiga fechar. Agora a antiga fica parada, a nova aparece no mesmo lugar, virada para o mesmo lado e com a companhia onde estava, avisa (`Troca`) e só então a antiga fecha. Se a nova não aparecer em 20 segundos, a antiga continua. A troca espera todos estarem no chão e não repete mais a fala de boas-vindas.
- **31/12/2026: instalação silenciosa.** O `MeusShimejis.exe` baixado se instala sozinho no primeiro clique, sem janela, rodando o `instalar.ps1` escondido (`Instalar.cs`; o `instalar.ps1` ganhou `-Origem`). A troca de versão deixou de piscar: a nova (`--trocar`) espera a atual fechar e assume o lugar. O teste `atualizar` confere quando o exe precisa se instalar.
- **31/12/2026: atualização automática.** O programa instalado busca versão nova no GitHub de hora em hora, confere a soma do arquivo (se falhar, anota em `atualizacao.txt` e tenta em 5 minutos), troca e abre de novo quando está livre (`Atualizacao.cs`; opção **Atualizar sozinho** no menu). O número da versão é a hora em que foi montada (`compilar.ps1`); quem monta a partir do ZIP fica com zero e recebe a publicada em seguida. Cada mudança em `codigo/` ou `icone/` na `main` publica uma versão (`publicar.yml`), depois de montar, testar e abrir o programa. `conferir` e `atualizar` agora avisam o GitHub quando falham.
- **31/12/2026: código aberto.** Licença MIT, `README.md` (era `LEIA-ME.md`) com o passo a passo de instalação, `CONTRIBUTING.md`, `AVISO.md` com os donos dos personagens e conferência automática no GitHub. A camiseta do Johnny trocou o logotipo do jogo por uma estampa nossa (`Estampa`, em `Objetos.cs`), e o programa não usa mais nenhuma imagem de fora.
- **31/12/2026: revisão geral.** Todas as cenas, poses, gestos e coreografias dos 14 fotografados e conferidos. O derretimento do Mahito perdeu a serrilha no cabelo; o carro da Olivia, o armário e o ratinho da Ashley, o Dum-E do Tony, o Hawk do Meliodas e outros objetos não são mais cortados pela borda da janela no tamanho Grande (`Folga`, em `Boneco.cs`); de bruços, a capa do Thor cai sobre as costas. O programa ficou mais leve, e quase para quando há filme em tela cheia. Comandos novos: `cenas`, `cortes`, `baguncar` e `custo`.
- **31/12/2026: menu completo em todos.** Qualquer personagem abre o mesmo menu, montado pelo principal em `MontarMenu(clicado)`. Item novo que muda só um personagem usa `clicado`; o que vale para o programa fica no principal. O teste está em `trios`.
- **31/12/2026: balão de fala discreto.** O balão branco virou uma tarja escura e meio transparente, logo acima da cabeça, com uma linha por vez (`Linhas` e `MostrarFala`, em `MeusShimejis.cs`). A fala é repartida sozinha, com até 28 letras por linha e de preferência na pontuação; quem escreve não precisa quebrar nada. Aviso demorado repete desde a primeira linha. Criado o comando `balao`.
- **31/12/2026: rotina de cada um.** O próximo gesto deixou de ter a mesma chance para todos: cada um tem as suas porcentagens e diz algo do seu jeito quando vai dormir. Criado o `Rotinas.cs`.
- **31/12/2026: pegar com o mouse.** Cada um fica pendurado por uma peça de roupa ou acessório, que vai para baixo da seta, com pose, rosto e falas próprias. Reage à sacudida e à demora, e o cabelo sente a velocidade do mouse. Entrou `codigo/Pegadas.cs`, e a ferramenta de fotos ganhou `pegar` e `puxar`.
- **31/12/2026: cabelo sem cara de peruca e pontas soltas.** O cabelo comprido ficou preso na cabeça até a orelha e cada mecha pega o vento de um jeito; a Sam ganhou cabelo atrás dos dois lados. Leon, Harry, Meliodas, Gojo e Tony ganharam o movimento das pontas, e o cabelo em bloco saiu do programa.
- **31/12/2026: cabelo em mechas para mais seis.** Thor, Johnny, Mahito, Sam, Billie e Ashley. O `Cabelo.cs` ganhou franja na testa, mecha presa com outra, ponta amarrada, mecha de outra cor e elmo por cima do cabelo.
- **31/12/2026: rolagem.** Em cima de uma caixa de janela, ele acompanha a página quando ela rola, em vez de travar e se teletransportar. Cada um perde o equilíbrio e se firma do seu jeito, com 2 falas, e cai quando a caixa sai da área visível. Criados o `Rolagem.cs`, o comando `rolar`, a página `ferramentas/rolagem.html` e cinco gestos. O `compilar.ps1` acusa quem não tiver a sua.
- **30/12/2026: clarão sem recorte.** A luz do estalo, da troca de armadura e das explosões passava da janela e aparecia uma linha reta na lateral. Criado o `Clarao`, em `Personagens.cs`, que para na borda. O `conferir` acusa se voltar.
- **30/12/2026: Olivia Rodrigo na lista.** Cinco cenas, queda, batida, dia, 140 interações, dois bordões e a reação dela às cenas e aos bordões de todos. Coreografias novas: `berro` e `adesivos`; objeto novo: `megafone`. Criados o `Esconde` e o `Encolhe`, para quem está dentro de um carro, e o gesto `dirige`.
- **30/12/2026: cabelo em mechas soltas.** Criado o `Cabelo.cs` e o comando `cabelo`. A Olivia é a primeira: 18 mechas e 34 fios soltos, cada um com seu peso. Os outros ficaram para depois, em `PENDENCIAS.md`.
- **30/12/2026: Billie em português.** Ela voltou a falar português em tudo. A regra vale para qualquer cantor: inglês só no nome da música, do disco e na palavra que marcou uma música. A conferência que acusava português na fala dela saiu.
- **30/12/2026: Ashley na lista.** Quatro cenas, queda, batida, dia, 130 interações, dois bordões e a reação dela às cenas e aos bordões de todos. Coreografias novas: `lampiao` e `socorro`; inimigo novo: `armadura`. O Leon e ela aparecem nas cenas um do outro (`Companhia`).
- **30/12/2026: relações completas.** Faltavam 59 relações entre os personagens antigos em `personagens/`. Foram escritas a partir das conversas que eles já têm, e o `compilar.ps1` passou a acusar a que faltar.
- **30/12/2026: Ashley redesenhada.** Pelo jogo novo: cabelo no queixo, blazer laranja, lenço, saia xadrez verde e o lampião azul. Ganhou o arquivo de personalidade. As interações vêm depois da aprovação do desenho. No modelo de todos, o contorno e a luz não mancham mais o cotovelo bem dobrado (`Parte`, em `Boneco.cs`).
- **30/12/2026: saia sentada e desenho mais suave.** Quem usa saia ou vestido preenche `Saia` (a cor) e `NaSaia` (a estampa): sentada, o pano sai da cintura, cobre as coxas e assenta no chão (`SaiaSentada`, em `Boneco.cs`). Vale para a Ashley e para a Sam. O rosto e a cabeça de todos são pintados com 2,5 pontos por ponto de tela, em vez de 1,6 (`Pontos`, em `Personagens.cs`).
- **30/12/2026: frases icônicas.** Cada um ganhou dois bordões, com a reação de todos os outros, e nove ou mais falas soltas, que agora ele diz sozinho andando pela tela. As frases, com a origem, ficam na personalidade de cada um, e a pesquisa delas virou etapa da `REGRA.md`.
- **30/12/2026: descer da janela.** Quem estava em cima de uma janela pulava e caía de volta nela, e o Interagir agora parecia não fazer nada. Agora vai até o chão. O `cruzar` testa isso.
- **30/12/2026: encontro de verdade.** A cena começa quando eles se cruzam correndo, e nem todo cruzamento vira cena. Dentro das cenas, ninguém mais desliza parado de um lugar para o outro. Criado o comando `cruzar`.
- **30/12/2026: grupo Marvel.** No menu, os Vingadores ficam dentro de Marvel. Em `Grupo`, na ficha, a barra abre um menu dentro do outro: `Marvel/Vingadores`.
- **30/12/2026: multiverso.** O mesmo personagem pode aparecer repetido na tela, na companhia e nos trios guardados. São 130 interações novas: 10 de cada um com ele mesmo e 10 entre o Tony e o Homem de Ferro. Criadas as coreografias `portal` e `sincronia`, as falas `eco` e `vendo` e uma recepção própria para quando ele cai em cima dele mesmo.
- **30/12/2026: Tony e Homem de Ferro viram um só.** Um item no menu e duas formas, que trocam de tempos em tempos com as peças da armadura voando. O Tony ganhou 5 cenas, queda, batida, reações ao dia, o robô Dum-E, 100 interações, as partes dele nos trios e três coreografias novas: `holograma`, `oficina` e `manopla`.
- **30/12/2026: Tony Stark, desenho.** Primeiro personagem pela `REGRA.md`: malha preta com o reator aceso, pose nova `explica`, holograma na mão e chave inglesa para atirar.
- **30/12/2026: regra para personagem novo.** `REGRA.md` fixa o caminho: duas referências, personalidade, desenho com aprovação, o jeito dele, interações 5-5-5 e a lista do que falta para ficar pronto.
- **30/12/2026: Capitão América menos fofo.** Olhar firme, queixo quadrado e ombro largo. Quem usa máscara tem a sobrancelha na cor dela, para não parecer solta.
- **30/12/2026: Thor refeito.** Menos fofo e mais guerreiro, com asas presas no elmo, barba definida e túnica azul. `Olhao` diminui o olho de quem é mais durão.
- **30/12/2026: todos no mesmo padrão de desenho.** Modelo único com a fofura das imagens do Leon: olho grande, rosto redondo, contorno marrom grosso e sombra chapada. Leon, Thor, Meliodas, Sam, Billie e Capitão com cabelo e roupa novos, corpo do Gojo refeito e símbolos de emoção na cabeça.
- **30/12/2026: três visuais do Gojo.** Cabelo refeito por cima de duas imagens de referência, faixa com recorte no nariz, óculos redondos e troca automática entre as versões.
- **30/12/2026: teste na tela, com o mouse.** Quem é jogado em cima de outro agora cai do lado em que não há ninguém. Antes, podia parar em cima do terceiro.
- **30/12/2026: fim das pendências.** Menu Meus trios, cenas exclusivas para cinco trios, perguntas na voz de cada um, memória das cenas, batida em cima de janela e letras da roupa certas para os dois lados. Criado o comando `maos`, e a varinha e a guitarra erguidas deixaram de apontar para o rosto.
- **30/12/2026: reações ao dia.** Bocejo tarde da noite, comemoração a cada três focos e reclamação da pausa pulada, do jeito de cada um. O programa guarda quantos focos foram feitos no dia. Criados o `Dias.cs` e o rosto de bocejo.
- **30/12/2026: um em cima do outro.** Quem está no chão recebe do seu jeito quem é jogado em cima dele, com falas próprias para as duplas que têm história. Criado o `Batidas.cs`.
- **30/12/2026: ao ser jogado.** Cada um reage do seu jeito no ar e no chão, com 3 falas próprias. Criado o `Quedas.cs` e a lanterna do Leon.
- **30/12/2026: criatura do Mahito.** Redesenhada a partir de uma imagem de referência: deitada e comprida, cara de deboche, sorriso de um lado ao outro, juba jogada para trás e corpo liso com duas costuras.
- **30/12/2026: olhar.** Os olhos se mexem dentro do rosto, vão antes da cabeça e seguem quem fala, quem passa, o caminho e o mouse. Cada um olha em volta do seu jeito. O olho do Homem de Ferro ficou só branco.
- **30/12/2026: jeito de andar.** Cada um dos 11 anda do seu jeito, com velocidade própria. Criados este guia e a pasta `ferramentas/`.
- **30/12/2026: asa do Capitão.** O detalhe do capacete parecia a letra F; virou uma asa de três penas.
- **30/12/2026: luz e sombra.** Volume no desenho de todos; metal com reflexo; capa do Thor e criatura do Mahito também.
- **30/12/2026: voz própria.** 44 falas para cada um no lugar das que eram iguais para todos.
- **30/12/2026: movimento realista.** Sombra no chão, arrancada, freada, virada, passo que não desliza, impacto e respiração. Criados o `PROJETO.md` e os arquivos de personalidade.
- **30/12/2026: flutuar.** Quem voa flutua antes de bater no chão quando é jogado.
- **30/12/2026: Billie em inglês.** Ela fala só inglês; a frase dela ao dormir sai com as duas partes invertidas.
- **30/12/2026: tamanhos menores.** Os três tamanhos diminuíram.
- **30/12/2026: interações.** Até 3 na tela; cada dupla e cada trio com 5 conversas, 5 físicas padrão e 5 originais.
- **30/12/2026: instalador e nome.** O programa passou a se chamar Meus Shimejis e aparece no Menu Iniciar.
- **30/12/2026: personagens mais vivos.** Corpo, rosto, pose e movimento próprios.
