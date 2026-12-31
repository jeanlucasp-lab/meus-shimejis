# Pendências do Meus Shimejis

O que falta, na ordem sugerida. Quando um item ficar pronto, passe para "Já feito" e renumere.

## O que falta

1. **Redesenhar todos os personagens a partir de referências.** Um de cada vez, na ordem em que as imagens chegarem.

   Como fazer:
   1. A pessoa dona do projeto manda uma imagem em alta qualidade do personagem.
   2. Desenhar o personagem inteiro por cima dela: cabelo, rosto, corpo, roupa e objetos. O guia explica como traçar.
   3. Mostrar o desenho parado e esperar a aprovação.
   4. Só então adaptar os movimentos ao desenho novo: andar, voar, sentar, deitar, cenas, quedas e interações.
   5. Conferir em imagem todas as poses, para os dois lados, e rodar os testes.

   Referências em `Downloads/shimeji ref`. O padrão de desenho foi aprovado em 30/12/2026; falta só o que está sem marca.

   Situação de cada um:
   - [x] Homem de Ferro: no modelo novo; a roupa já era como a da referência
   - [x] Capitão América: desenhado pela referência
   - [x] Thor: desenhado pela referência
   - [x] Leon: desenhado pela referência
   - [ ] Johnny Silverhand: no modelo novo, sem imagem de referência
   - [ ] Harry Potter: no modelo novo, sem imagem de referência
   - [x] Meliodas: desenhado pela referência
   - [x] Satoru Gojo: desenhado pela referência
   - [x] Mahito: no modelo novo; a roupa já era como a da referência
   - [x] Sam: desenhado pela referência
   - [x] Billie Eilish: desenhado pela referência
   - [x] Olivia Rodrigo: desenhado pela referência

2. **Arrumar as articulações de todos os personagens.** É o maior problema do desenho hoje, segundo a pessoa dona do projeto (31/12/2026). Ombro, cotovelo, punho, quadril, joelho e tornozelo precisam parecer dobras de um corpo, e não tubos emendados.

   Como fazer:
   1. Fotografar cada personagem em todas as poses e marcar onde a dobra fica ruim. Começar pelas que mais dobram: sentado, na beirada, escalando, na mesinha e pendurado.
   2. Corrigir na base, que é uma só para todos: `Junta`, `Parte`, `Braco` e `NoOsso`, em `Boneco.cs`. Só depois ajustar o que for de um personagem.
   3. Mostrar um personagem pronto, antes e depois, e esperar a aprovação antes de passar para os outros.

   Cuidado já combinado: braço chibi é curto. Nada de braço comprido, tipo polvo; na dobra, basta aparecer um pouco do cotovelo.

3. **Dar mais conteúdo a cada personagem: o mundo dele.** Pedido de 31/12/2026: eles ainda estão superficiais. Cada um deve falar da própria vida e das pessoas da história dele, e ter **muito mais falas** do que as 14 soltas de hoje.

   Como fazer, um personagem por vez:
   1. Pesquisar a obra e listar quem faz parte da vida dele: amigos, rivais, família, amor, lugares, acontecimentos e memes.
   2. Escrever na ficha dele, em `personagens/`, uma parte "O mundo dele": quem é cada pessoa e **como ele fala dela**. O Tony não fala do Thor como fala do Capitão.
   3. Criar as falas a partir dessa lista: soltas, nas conversas e nas reações. Quem é citado e também mora na tela ganha resposta.
   4. Conferir cada fato e frase na fonte, montar, testar e atualizar o site.

   Por onde começar:
   - **Meliodas:** os Sete Pecados Capitais (Diane, King, Ban, Gowther, Merlin e Escanor), os Dez Mandamentos, o Hawk e a Elizabeth. O que já foi escrito sobre a Elizabeth veio de memória: conferir.
   - **Tony Stark e Homem de Ferro:** cada um dos Vingadores, de um jeito diferente.
   - **Os outros:** analisar um por um e ver quem faz parte do mundo de quem. Os que são da mesma obra (Tony, Capitão e Thor; Leon e Ashley; Gojo e Mahito) falam das mesmas pessoas, cada um do seu lado.
   - **Billie Eilish e Olivia Rodrigo** são pessoas reais: só música, discos, shows e o que elas já disseram em público. Nada de vida amorosa, família ou fato inventado.

4. **Atualizar o passo a passo de personagem novo, a [REGRA](REGRA.md).** Todo personagem deve nascer com esse conteúdo, sem precisar voltar depois.

   O que acrescentar:
   1. **Descobrir primeiro o que ele é:** de série, filme, anime, jogo ou livro, ou uma pessoa real, como um cantor. A resposta decide o que pesquisar.
   2. **Pesquisar a obra inteira, não só ele:** história, outros personagens, relações, lugares, frases e memes. Se for cantor: músicas, discos, shows e entrevistas.
   3. **Escrever a parte "O mundo dele"** na ficha, antes de qualquer fala.
   4. **Definir uma quantidade mínima de falas,** bem maior que a de hoje, com uma parte só sobre as outras pessoas da história e outra sobre a vida dele.
   5. Ligar com quem já mora na tela e é da mesma obra.

5. **Redesenhar o Hawk, o porco do Meliodas.** Ele está muito pequeno e com cara estranha. Antes de desenhar, procurar imagens dele no anime para usar de referência; nenhuma entra no repositório. Aumentar o tamanho ao lado do Meliodas e mostrar o desenho antes de instalar. O desenho fica em `Hawk`, chamado nas cenas do Meliodas (`Cenas.cs`).

## Para depois: interação com você

Só ideias. A única pronta é a reação ao ser pego com o mouse; fora ela, as interações são só entre os personagens: **não comece nenhuma destas sem um pedido.** Nenhuma pode usar internet, ler o texto das janelas, guardar o que é digitado ou mexer no mouse de verdade.

**Com o mouse**
- Gojo: com o Infinito ligado, ele escapa da seta por um triz, toda vez.
- Mahito: tenta pegar a seta e fica curioso porque ela não tem alma.
- Thor: manda a seta provar que é digna.
- Leon: aponta a lanterna para a seta quando ela fica parada tempo demais.
- Ashley: chega perto da seta quando está sozinha, para ter companhia.
- Harry: corre atrás da seta como se fosse o pomo.

**Com o computador**
- Homem de Ferro: comenta bateria fraca, muitas janelas abertas e hora avançada.
- Tony: oferece uma "melhoria" quando o computador está lento.
- Leon e Ashley: desconfiam de uma janela que abre sozinha. Ele confere, ela se esconde.
- Thor: fala com o computador como se fosse uma criatura.

**Com o seu dia**
- Todos: chamam você pelo nome, se você quiser escrever um no menu.
- Todos: cada um cumprimenta do seu jeito quando você volta depois de um tempo longe.
- Capitão América: dá bom-dia para quem liga o computador cedo.
- Sam: avisa segundos antes de o foco acabar e tem fala especial na sexta-feira.
- Meliodas: lembra você de beber água, servindo um copo.
- Billie: fica quieta com você quando a tarde está puxada.

**Conversa e brincadeira**
- Um personagem faz uma pergunta e você responde em um de dois botões. A reação muda com a resposta.
- Johnny: chama para pedra, papel e tesoura e não aceita perder.
- Gojo: dá uma "aula" com uma pergunta fácil e nota dez para si mesmo.
- Sam: deixa uma flor na tela, e ela some quando você clica.
- Billie: a aranha dela passeia pela tela até você achar.

## Já feito

- Site para baixar o programa: [meus-shimejis.github.io](https://meus-shimejis.github.io), com os personagens para pegar e soltar, as conversas, o foco e as dúvidas. O código dele fica em [meus-shimejis/meus-shimejis.github.io](https://github.com/meus-shimejis/meus-shimejis.github.io).
- Instalação silenciosa: o exe baixado se instala sozinho no primeiro clique, sem janela.
- Atualização automática de quem já instalou.
- Repositório pronto para código aberto: licença, aviso sobre os personagens, instalação, como contribuir e conferência automática.
- Revisão geral: objetos cortados na borda, cabelo serrilhado do Mahito derretendo, capa do Thor de bruços, programa mais leve e um teste que mexe em tudo ao acaso.
- Balão de fala discreto: escuro, meio transparente e com uma linha por vez.
- Pegar com o mouse: cada um fica pendurado por uma peça de roupa ou acessório, com pose e falas próprias, e o cabelo balança.
- Cabelo sem cara de peruca na queda, e movimento das pontas no cabelo curto (Leon, Harry, Meliodas, Gojo e Tony).
- Cabelo em mechas soltas: Thor, Johnny, Mahito, Sam, Billie e Ashley, além da Olivia.
- Rolagem: em cima de uma caixa de janela, ele vai junto com a página, se equilibra do seu jeito e cai quando a caixa some.
- Clarão sem recorte reto: no estalo do Homem de Ferro, na troca de armadura e nas explosões das interações.
- Olivia Rodrigo, com cabelo em 18 mechas e fios soltos, 140 interações e duas coreografias só dela.
- Tony Stark e Homem de Ferro em um personagem só, com duas formas, 100 interações novas e a cena da armadura.
- Gojo com três visuais: com faixa, sem faixa e de óculos.
- Teste na tela, com o mouse de verdade: arremesso, flutuar, paraquedas da Billie, quiques do Capitão, batida no chão e em cima de janela, menu Meus trios e a aula do Gojo.
- Multiverso: o mesmo personagem repetido na tela, com 10 interações de cada um com ele mesmo e 10 entre o Tony e o Homem de Ferro.
- Trios: menu para montar e guardar até cinco, e cenas exclusivas para cinco trios.
- Perguntas dos trios na voz de cada um.
- As cenas já vistas são lembradas depois de fechar o programa.
- Batida em cima de janela.
- Nome certo na blusa da Billie e na camiseta do Johnny, para os dois lados.
- Varredura em imagem de 28 gestos e dos objetos mais usados com os 11 personagens. A varinha e a guitarra erguidas estavam viradas para o rosto.
- Reações ao dia: bocejo tarde da noite, comemoração a cada três focos e reclamação da pausa pulada.
- Reação de cada um ao ser jogado.
- Jogar um em cima do outro: cada um recebe do seu jeito, e quem caiu responde.
- Realismo: sombra, peso, passo, impacto, ritmo próprio, olhar, jeito de andar, luz e sombra.
- Falas de cada um revisadas com o arquivo dele em `personagens/`, com voz própria nas que eram iguais para todos.
