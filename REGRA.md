# Regra: como criar um personagem novo

Vale sempre que for pedido um personagem novo. Siga as etapas na ordem e não pule nenhuma. Esta regra diz **o que fazer**; os campos, as medidas e os exemplos estão no [GUIA-DE-PERSONAGENS](GUIA-DE-PERSONAGENS.md).

## 1. Duas referências

1. **Uma imagem boa do personagem,** de corpo inteiro, com a roupa mais icônica. Tem que dar para ver cabelo, rosto, cores, acessórios e o objeto dele. Se o corpo inteiro não aparecer, junte uma do rosto e uma da roupa.
2. **Shimejis ou chibis que já existem dele.** Pesquise e compare com os nossos: servem se tiverem mais ou menos a mesma proporção e o mesmo tipo de traço.

- Se foram enviadas imagens, elas vêm primeiro. A pesquisa só completa.
- Se o personagem tem várias roupas ou fases e nenhuma é claramente a mais icônica, pergunte qual antes de desenhar.
- Não achou shimeji pronto, ou o que achou é fraco? Use a imagem para a roupa e um personagem nosso parecido como segunda referência. Avise.
- Baixe só imagem, nunca programa ou pacote de shimeji. Guarde em `Downloads\shimeji ref\Nome`, fora do projeto.
- A referência é para estudar. O desenho final é nosso, no nosso padrão, nunca uma cópia.

## 2. Personalidade

Antes de desenhar, pesquise a história de origem e escreva `personagens/nome.md`, com as mesmas seções dos outros. É ela que decide a pose, o rosto, o andar e as falas.

- Diga como ele fala, o que sabe fazer, o que **nunca** faz e se voa na história.
- Escreva a relação dele com **cada** personagem que já existe e acrescente a volta no arquivo do outro, na seção **Com os outros** (`- **Nome:** ...`). O `compilar.ps1` não monta o programa enquanto faltar alguma.
- Defina o tom do rosto: **fofo**, como o Leon, ou **durão**, como o Thor e o Capitão. Soldado, guerreiro e líder não ficam com olhão de bebê.
- Todos falam português. Cantor usa inglês só ao falar do próprio trabalho: nome de música, de disco ou a palavra que marcou uma música.

### Frases icônicas

Pesquise as frases que todo fã repete e escreva em `personagens/nome.md`, na seção **Frases icônicas**, com a origem e onde cada uma entra no programa.

- Procure as famosas e, principalmente, as engraçadas: a que virou meme, a bronca boba, a resposta atravessada. Exemplo: o Tony querendo saber quem jogou borra de café na pia.
- Pesquise em português e no idioma original, e anote de qual filme, jogo, episódio ou entrevista ela é. Se não achar a origem, avise.
- Cantor: use frase de entrevista, nome de música ou de disco e piada dos fãs. **Nunca trecho de letra.** Ele fala português; só o nome da música, do disco e a palavra que marcou uma música ficam em inglês. Os outros personagens comentam sobre ele nas reações.
- Escolha de 5 a 8. As **duas que mais rendem conversa** viram os bordões dele; o resto vai para as falas soltas e as cenas.
- Use curta ou adaptada, sem palavrão, como ele diria hoje.

## 3. Desenho

- Use o modelo comum. Olho, contorno, sombra, mãos e sapatos são os mesmos de todos.
- Trace por cima da referência na medida da cabeça do jogo, em vez de desenhar de olho.
- A silhueta e as cores precisam dizer quem é, mesmo no tamanho Pequeno.
- Confira de perto, nas oito poses, nas expressões, virado para os dois lados e ao lado da turma toda.

**Pare aqui e mostre a imagem:** o personagem sozinho e junto com os outros. Só siga depois da aprovação. Corrigir o desenho agora é rápido; depois das falas e cenas, não.

## 4. O jeito dele

Tudo isto é próprio de cada um, sem copiar o de outro:

- [ ] jeito de andar e de olhar
- [ ] rotina: a porcentagem de cada gesto, somando 100, e duas falas de sono (`Rotinas.cs`). O que ele faria o dia todo fica alto; o que não combina fica em 0 ou 1.
- [ ] objeto, mania e o que atira no site bloqueado
- [ ] voo, só se ele voa na história
- [ ] 3 a 5 cenas sozinho
- [ ] pelo menos 8 falas soltas, com as frases icônicas entre elas, e a bronca. Ele diz essas falas sozinho, andando pela tela
- [ ] reação ao ser pego com o mouse: por qual peça de roupa ou acessório, a pose, 3 falas, 2 da sacudida e 2 da demora
- [ ] reação ao ser jogado
- [ ] como recebe quem cai em cima dele, e o que diz quando é ele que cai
- [ ] como perde o equilíbrio e se firma quando a página rola embaixo dele, com 2 falas
- [ ] bocejo da noite, comemoração dos três focos e pausa pulada

## 5. Interações: a conta é 5-5-5

Com **cada** personagem que já existe:

| Quantas | Tipo | O que é |
|---|---|---|
| 5 | conversas | mostram a relação dos dois |
| 5 | físicas padrão | as mesmas de todos, mas com as falas na voz dele |
| 5 | físicas próprias | só daquela dupla, com o que os dois sabem fazer |

As conversas e as físicas próprias são escritas de novo para cada dupla. As padrão já existem: falta só a voz dele.

Ele também ganha a dupla **com ele mesmo**, de outro universo, com 5 conversas e 5 físicas próprias. E as falas `eco` (5) e `vendo` (3), para os trios com dois iguais. O guia explica em "Multiverso".

**Bordões.** Valem para dupla e trio, além da conta 5-5-5:

- [ ] 2 frases icônicas dele, com a reação de cada um dos outros e a dele mesmo, de outro universo
- [ ] a reação dele aos 2 bordões de cada um dos outros

Nos **trios**, os grupos com ele se formam sozinhos, desde que existam:

- [ ] 2 cenas que ele comanda, com a reação de cada um dos outros
- [ ] a reação dele às 2 cenas que cada um dos outros comanda
- [ ] a resposta dele às 15 perguntas
- [ ] a voz dele em todas as falas comuns, inclusive os avisos do foco

Se ele combina muito com dois personagens, vale uma cena exclusiva desse trio.

**Tamanho do trabalho.** Sendo N os personagens que já existem: 10 × N interações escritas, mais 10 com ele mesmo, 4 × N reações em trio e 4 × N reações aos bordões. O Tony conta como dois, por causa das duas formas. Com 16, são 170 interações e 128 reações.

## 6. Limites

- Teste de toda fala: se servir igual para outro personagem, reescreva.
- **Fala é falada, não escrita.** Leia em voz alta. Use "tá", "tô", "pra", gíria, interrupção, teimosia e frase pela metade. Nem toda conversa é pergunta, resposta e piada: alguém insiste, desconversa, erra ou fica sem resposta. A linha "Gírias e manias", na ficha, diz como cada um fala. Quem fala diferente por personalidade continua assim: o Capitão fala certinho e com gíria de avô, o Thor usa "tu".
- Nada de letra de música, romance, conteúdo sexual ou frase longa copiada da obra.
- Pessoa real: só tom amigável e sem inventar fatos.
- Desenho de fã: não vender. Acrescente o personagem e o dono da obra no [AVISO](AVISO.md).
- O repositório é público: a imagem de referência, o logotipo oficial e qualquer arquivo de fora ficam no seu computador. Estampa e símbolo são desenhados por nós.

## 7. Só está pronto quando

- [ ] `codigo/compilar.ps1` não acusa nada faltando
- [ ] os testes da ferramenta de fotos passam: `conferir`, `puxar`, `jogar`, `bater`, `trios`, `dia` e `vivo`. O `rolar` aparece na tela: só se a rolagem mudou, e combinando antes
- [ ] ele aparece no menu e em Meus trios, e o menu continua cabendo na tela
- [ ] `ferramentas/documentos.ps1` não acusa nada: PROJETO, README, AVISO, REGRA, `personagens.png` e as tabelas, as contas e o histórico do guia estão atualizados
- [ ] o CHANGELOG anuncia o personagem, e o README diz o jeito dele em uma linha
- [ ] o programa foi instalado, sem abrir se a ordem for manter fechado
- [ ] a imagem final foi mostrada, com o que ficou sem conferir

O envio para o GitHub é sempre a última coisa. Com os testes certos, instale e mescle direto, sem pedir um "pode enviar".
