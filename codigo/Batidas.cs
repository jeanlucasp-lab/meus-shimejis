using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Tela = Personagem.Tela;

// Jogado em cima de outro: como cada um recebe quem cai e o que diz quem caiu.
public class Batida
{
    public string[] Recebe; // o que diz ao receber qualquer um
    public Dictionary<string, string> Para = new Dictionary<string, string>(); // e a quem tem história com ele
    public string[] Salvo, NoChao; // o que ele diz quando é ele que cai: se alguém o segurou e se não
    public bool Segura; // segura quem cai, ou deixa ir ao chão
    public Func<Cena, Ato[]> Atos; // ele é o 0 e fica no meio; quem cai é o 1 e termina à direita
}

public static partial class Roteiro
{
    public static readonly Dictionary<string, Batida> Batidas = new Dictionary<string, Batida>
    {
        { "Homem de Ferro", new Batida { Segura = true, // sobe e pega no ar
            Recebe = new[] { "Te peguei. De nada, aliás. A conta vai por e-mail.", "Calma, campeão. Eu caio todo dia. É hobby." },
            Para = { { "Ana Jords", "Peguei. Na minha caverna tinha teto, sabia?" }, { "1155 do ET", "Peguei o da sucata. Veio com parafuso solto." }, { "Olivia Rodrigo", "Uma estrela caiu. Literalmente. Tá inteira?" }, { "Homem de Ferro", "Eu, caindo em mim. Piloto ruim, gosto ótimo." }, { "Tony Stark", "Cadê a armadura? Eu te fiz TRINTA, gênio." }, { "Capitão América", "Caiu do céu, picolé? Tô segurando." }, { "Thor", "Que peso! Foi o banquete ou o martelo?" }, { "Satoru Gojo", "Eu salvei o mais forte. Vou emoldurar isso." }, { "Billie Eilish", "Peguei a estrela do show! O seguro agradece." } },
            Salvo = new[] { "Tava tudo calculado. Tá, não tava. Valeu.", "Boa pegada, chefia. Quer um emprego?" }, NoChao = new[] { "Anotado: airbag. Muito airbag.", "A lata aguentou. Meu orgulho pediu demissão." },
            Atos = c => new[] {
                Vem(c, 62, 95, Alto(Fica(Estado.Voando, Normal, 0), 70)),
                c.Com(c.Ato(1.6, null, Alto(Fica(Estado.Voando, Normal, 0), 80), Alto(Fica(Caindo, Surpreso, 62), 92)), 0),
                c.Ato(0.8, null, Fica(Estado.Voando, Normal, -20), Fica(Caindo, Feliz, 110)),
                c.Fala(1, 0, 118) } } },

        { "Capitão América", new Batida { Segura = true, // apara no escudo
            Recebe = new[] { "Te peguei, filho! Respira. Isso. Batuta!", "Opa! Calma lá, soldado. Tá inteiro?" },
            Para = { { "Ana Jords", "Peguei! E caiu no horário. Gostei de ver." }, { "1155 do ET", "Peguei, filho! E a sua pecinha também!" }, { "Olivia Rodrigo", "Peguei, moça! O chão estava ocupado." }, { "Ashley", "Segura firme, filha. Já passou." }, { "Capitão América", "Peguei, capitão. O senhor faria o mesmo." }, { "Homem de Ferro", "Ora, Stark, esqueceu que voa?" }, { "Thor", "Digno do martelo. Do pouso, ainda não." }, { "Leon", "Caiu direitinho, filho!" }, { "Johnny Silverhand", "Pulou sem plano outra vez, rapaz?" }, { "Tony Stark", "Sem a armadura, Stark? Deixa comigo." } },
            Salvo = new[] { "Agradecido, filho. Bela pegada, essa.", "Supimpa! Na próxima eu te seguro." }, NoChao = new[] { "Ora bolas. Já levantei de tombo pior.", "Tô de pé. Ninguém viu, certo?" },
            Atos = c => { Func<int, double, Papel> escudo = (cara, x) => { var p = Faz("ergue", cara, x, "escudo"); p.Sacou = true; return p; }; return new[] {
                Vem(c, 0, Topo(c.Quem[0]) + 34, escudo(Bravo, 0)),
                c.Ato(0.75, Estouro(0, -225, "TIM!"), escudo(Bravo, 0), Voa(135, 90, 360)),
                c.Com(c.Ato(1.4, null, Fica(Estado.Acenando, Feliz, 0), Fica(Parado, Surpreso)), 0),
                c.Fala(1, 0, 135) }; } } },

        { "Thor", new Batida { Segura = true, // ergue por cima da cabeça, como um troféu
            Recebe = new[] { "HA! TE PEGUEI! És leve como um frango!", "TÁ CHOVENDO GENTE! Que dia LINDO!" },
            Para = { { "Ana Jords", "A SENHORA DA CAVERNA CAIU DO TETO!" }, { "1155 do ET", "CHOVEU O FERREIRO DAS CAIXAS!" }, { "Olivia Rodrigo", "A TROVADORA CHOVEU! QUE HONRA!" }, { "Ashley", "QUE GRITO! Até o meu pai ouviu!" }, { "Thor", "CHOVE THOR! E QUE THOR BONITO!" }, { "Homem de Ferro", "Homem de lata! Tu és levinho!" }, { "Capitão América", "CAPITÃO! Digno até caindo!" }, { "Meliodas", "Taverneiro! Trouxeste a bebida?!" }, { "Billie Eilish", "A BARDA CAIU DO CÉU! Um presente!" }, { "Tony Stark", "O homem de lata SEM A LATA! Que leveza!" } },
            Salvo = new[] { "QUE PEGADA! Vem cá, me dá um abraço! VEM!", "Eu DEIXEI, tá? Que fique CLARO!" }, NoChao = new[] { "Coitado do chão! ALGUÉM ACODE O CHÃO!", "QUEM pôs esse chão aqui?! QUEM?!" },
            Atos = c => { double alto = Topo(c.Quem[0]) + 24; return new[] {
                Vem(c, 0, alto, Faz("levanta", Bravo, 0)),
                c.Com(c.Ato(1.7, null, Faz("levanta", Feliz, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)), 0),
                c.Ato(0.6, null, Faz("joga", Feliz, 0), new Papel { Pose = Caindo, Cara = Surpreso, X = 125, Pulo = 34 }),
                c.Fala(1, 0, 125) }; } } },

        { "Leon", new Batida { // desvia e oferece uma erva
            Recebe = new[] { "Opa. Desviei. Foi mal, cara. Reflexo.", "Quase atirei. Não cai assim em cima de mim." },
            Para = { { "Ana Jords", "Peguei. Isso tava no planner?" }, { "1155 do ET", "Peguei. A placa também. Respira." }, { "Olivia Rodrigo", "Peguei. Dessa vez sem buraco." }, { "Ashley", "Ashley! Foi mal. Achei que era um deles." }, { "Leon", "Desviei de mim mesmo. Treinei demais." }, { "Capitão América", "Capitão. Foi mal, reflexo. Quer erva?" }, { "Mahito", "Beleza. Criatura caindo do teto. Já vi." }, { "Johnny Silverhand", "Cai mais baixo, cara. Tem coisa ouvindo." }, { "Tony Stark", "Desviei. A sua lanterna tá inteira." } },
            Salvo = new[] { "Valeu. Te devo um café.", "Belo reflexo. Não conta pra ninguém." }, NoChao = new[] { "Maravilha. Chão gelado. Bem o que faltava.", "Não, tranquilo. Podem ficar só olhando." },
            Atos = c => new[] {
                Vem(c, 25, 0, new Papel { Pose = Correndo, Cara = Bravo, X = -80, Olha = -1, Em = 0.3 }),
                c.Ato(0.9, Juntos(Estouro(25, -150, "PLOFT!"), Po(70)), Faz("mira", Bravo, -80), Tomba(25)),
                c.Com(c.Ato(1.5, Zonzo(c, 1), Faz("brinda", Normal, -70, "erva"), Tomba(25)), 0),
                c.Fala(1, -80, 45) } } },

        { "Johnny Silverhand", new Batida { // os dois vão ao chão e discutem
            Recebe = new[] { "Ei, mané! Pula na plateia, não em mim!", "Que saco. Agora eu virei colchão?" },
            Para = { { "Ana Jords", "Caiu da rotina, foi? Bem-vinda ao chão." }, { "1155 do ET", "Caiu com peça e tudo, moleque? Respeito." }, { "Olivia Rodrigo", "Aí sim! Isso é que é mosh!" }, { "Ashley", "Filha de presidente caindo do céu. Que dia." }, { "Johnny Silverhand", "Até EU caio em cima de mim. Que saco." }, { "Homem de Ferro", "Uma empresa INTEIRA caiu em mim. De novo." }, { "Billie Eilish", "Se queria dueto, era só pedir, pô." }, { "Sam", "Tá inteira? Relaxa, já caí pior." }, { "Tony Stark", "Tira o olho do meu braço, engenheiro." } },
            Salvo = new[] { "Me segurou. Tá. Não vamos falar disso.", "Olha só. Um que segura. Tá aprendendo." }, NoChao = new[] { "Que saco. Nem o chão me respeita.", "Doeu tudo. Melhor noite do mês." },
            Atos = c => new[] {
                Vem(c, 10, 110, Fica(Parado, Susto, 0)),
                c.Ato(0.5, Juntos(Estouro(10, -190, "CRASH!"), Po(110)), Tomba(-55), Voa(80, 30, 360)),
                c.Ato(1, Zonzo(c, 0, 1), Tomba(-55), Tomba(80)),
                c.Com(c.Ato(1.6, null, Fica(Estado.Sentado, Bravo, -55), Fica(Estado.Sentado, Tonto, 80)), 0),
                c.Com(c.Ato(1.6, null, Fica(Estado.Sentado, Normal, -55), Fica(Estado.Sentado, Bravo, 80)), 1) } } },

        { "Harry Potter", new Batida { Segura = true, // para no ar com um feitiço
            Recebe = new[] { "Wingardium Leviosa! Caramba, funcionou! FUNCIONOU!", "Te segurei! Nem acredito! Alguém viu?!" },
            Para = { { "Ana Jords", "Eu ia fazer o plano de estudo hoje! Juro!" }, { "1155 do ET", "Caramba! Choveu computador!" }, { "Olivia Rodrigo", "Era pra cair no PALCO, não em mim!" }, { "Harry Potter", "Segurei! Caramba, eu me salvei!" }, { "Homem de Ferro", "Viu? Sem motor! É magia, senhor Stark!" }, { "Satoru Gojo", "Professor?! O senhor não flutuava?!" }, { "Mahito", "Segurei... putz, me arrependi." }, { "Tony Stark", "Segurei! Pode medir, senhor Stark!" } },
            Salvo = new[] { "Valeu! Putz, achei que ia pra enfermaria de novo.", "Caramba, que reflexo! Você joga quadribol?" }, NoChao = new[] { "Ai. Tá, a culpa foi minha. Acho.", "Meus óculos! Pisei? Não pisa! ...Pisei." },
            Atos = c => { Action<Tela, double> magia = Faisca(c); return new[] {
                Vem(c, 105, 120, Faz("aponta", Susto, -10, "varinha")),
                c.Com(c.Ato(1.7, magia, Faz("aponta", Feliz, -10, "varinha"), new Papel { Pose = Caindo, Cara = Surpreso, X = 110, Sobe = 105, Gira = 14 }), 0),
                c.Ato(1, magia, Faz("aponta", Feliz, -10, "varinha"), Fica(Caindo, Feliz, 110)),
                c.Fala(1, -10, 115) }; } } },

        { "Meliodas", new Batida { Segura = true, // cai sentado na cabeça dele, e ele mal percebe
            Recebe = new[] { "Opa! Ganhei um chapéu? Hehe.", "Chegou freguês pelo telhado! Mesa pra um?" },
            Para = { { "Ana Jords", "Opa! Caiu com caderno e tudo! Anotou a queda?" }, { "1155 do ET", "Opa! Caiu parafuso no ensopado! Melhorou!" }, { "Olivia Rodrigo", "Opa! Hoje o show começou pelo teto?" }, { "Meliodas", "Opa! Fiquei com o dobro do tamanho, hehe." }, { "Thor", "Thor! A sua mesa é a do canto, hehe!" }, { "Satoru Gojo", "Ô, professor! A vista daí é boa?" }, { "Mahito", "Desce daí, Mahito. Agora." }, { "Billie Eilish", "Oi, Billie! Seu prato sem carne já vem!" } },
            Salvo = new[] { "Opa, valeu! A próxima é por conta da casa!", "Que braço, hein! Quer lavar uns pratos? Hehe." }, NoChao = new[] { "Hehe. Será que o chão tá bem?", "Caí em cima do lanche do Hawk. Foge." },
            Atos = c => { double alto = Topo(c.Quem[0]); return new[] {
                Vem(c, 0, alto, Fica(Parado, Normal, 0)),
                c.Ato(0.9, null, Fica(Parado, Normal, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)),
                c.Com(c.Ato(1.5, null, Fica(Parado, c.Quem[1].Nome == "Mahito" ? Bravo : Feliz, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)), 0),
                c.Ato(0.6, null, Fica(Parado, Normal, 0), new Papel { Pose = Caindo, Cara = Feliz, X = 120, Pulo = 40 }),
                c.Fala(1, 0, 120) }; } } },

        { "Satoru Gojo", new Batida { // o infinito para a queda; depois ele desliga
            Recebe = new[] { "Ops. Parou no ar, né? Eu sei. Lindo~", "Um dedinho. Faltou um dedinho. Tadinho~" },
            Para = { { "Ana Jords", "Peguei~ Na frente de 99%, atrás de mim." }, { "1155 do ET", "Olha, caiu o menino da ventoinha~" }, { "Olivia Rodrigo", "Ai, caiu a minha compositora~" }, { "Satoru Gojo", "Infinito com Infinito. Nem eu sei no que dá~" }, { "Homem de Ferro", "Perdeu o voo, latinha? Relaxa, segurei." }, { "Harry Potter", "Aula de hoje, Harry: não cair~" }, { "Meliodas", "Você eu quase deixei encostar, hein." }, { "Mahito", "Nem tenta, Mahito. Paradinho aí." }, { "Tony Stark", "Veio medir o Infinito, Tony? Aproveita~" } },
            Salvo = new[] { "Me segurou no colo? Ai, que cavalheiro~", "Eu deixei, tá? Mas continua, tá gostoso." }, NoChao = new[] { "Desliguei o infinito um segundo. UM segundo!", "Foi de propósito. Fica bonito em câmera lenta." },
            Atos = c => { double alto = Topo(c.Quem[0]) + 40; return new[] {
                Vem(c, 40, alto, Fica(Parado, Normal, 0)),
                c.Com(c.Ato(1.9, Infinito, Fica(Parado, Sapeca, 0), new Papel { Pose = Caindo, Cara = Susto, X = 48, Sobe = alto - 8 }), 0),
                c.Ato(0.45, null, Faz("toque", Sapeca, 0), new Papel { Pose = Caindo, Cara = Susto, X = 120, Pulo = 12, Gira = 0 }),
                c.Ato(1, Juntos(Estouro(120, -150, "PLOFT!"), Zonzo(c, 1)), Fica(Parado, Feliz, 0), Tomba(120)),
                c.Fala(1, 0, 125) }; } } },

        { "Mahito", new Batida { Segura = true, // vira cama elástica
            Recebe = new[] { "Boing! Hihi, faz de novo! Eu viro mais mole!", "Ué, macio, né? Tirei os ossos hoje cedo." },
            Para = { { "Ana Jords", "Caíram dois cérebros! Qual deles eu abro?" }, { "1155 do ET", "Ele caiu e não largou a pecinha! Por quê?" }, { "Olivia Rodrigo", "O coração dela não quebrou! Eu ouvi!" }, { "Ashley", "Você gritou ANTES da careta! Não vale!" }, { "Mahito", "Caí em mim! De verdade! Hihi!" }, { "Satoru Gojo", "Ah. É você. Desse pulo eu não gostei." }, { "Leon", "O caçador de monstro caiu no monstro! Hihi!" }, { "Sam", "Você volta sempre... e QUICA!" }, { "Harry Potter", "A cicatriz quica junto! De novo!" }, { "Billie Eilish", "Você caiu sem gritar?! Ué! UÉ!" } },
            Salvo = new[] { "Aaah, que colo quentinho! Posso morar aqui?", "De novo! Vai! Mais alto! Vai, vai, vai!" }, NoChao = new[] { "Ploft! Pera, cadê meu braço? Ah, tá ali.", "Hmmm, o chão é geladinho. Lambi. Não gostei." },
            Atos = c => { Papel mola = Faz("gelatina", Feliz, 0); return new[] {
                Vem(c, 0, 62, Faz("gelatina", Encantado, 0)),
                c.Ato(0.8, Estouro(0, -150, "BOING!"), mola, new Papel { Pose = Caindo, Cara = Surpreso, X = 0, Sobe = 62, Pulo = 170 }),
                c.Ato(0.8, Estouro(0, -150, "BOING!"), mola, new Papel { Pose = Caindo, Cara = Feliz, X = 130, Pulo = 150, Gira = 360 }),
                c.Com(c.Ato(1.5, null, Faz("fala", Encantado, 0), Fica(Parado, Surpreso, 130)), 0),
                c.Fala(1, 0, 130) }; } } },

        { "Sam", new Batida { Segura = true, // já sabia: a almofada está no lugar certo
            Recebe = new[] { "Três, dois, um... Oi. Almofada. De nada.", "Ai, eu sabia! Toda vez nessa hora!" },
            Para = { { "Ana Jords", "Nas outras vezes você também caía anotando." }, { "1155 do ET", "Segura a placa. Eu já vi ela quebrar aqui." }, { "Olivia Rodrigo", "Eu guardei esse lugar pra você cair. Sério." }, { "Ashley", "Pode abrir o olho. Já passou." }, { "Sam", "Eu sabia que ia cair aqui. Trouxe almofada." }, { "Thor", "Agora você grita \"HA\". Pera só." }, { "Harry Potter", "Você carrega tanta coisa... senta um pouco." }, { "Johnny Silverhand", "Cuidado, tá? Usa a almofada. É emprestada." }, { "Billie Eilish", "Ai, a sua música sempre toca nessa hora." }, { "Mahito", "Pode perguntar, Mahito. Eu já sei." }, { "Tony Stark", "Você não dormiu, né? Fica aí um pouquinho." } },
            Salvo = new[] { "Ai, valeu. Você é tipo... muito legal, sabia?", "Tá, essa parte é nova. Gostei dela." }, NoChao = new[] { "Ai. Tá. Amanhã eu venho por outro lado.", "Toda sexta. TODA sexta esse mesmo tombo." },
            Atos = c => { Func<int, Papel> senta = cara => { var p = Faz("senta", cara, 30); p.Fundo = (t, s) => Almofada(t, 0); return p; }; return new[] {
                Vem(c, 30, 0, new Papel { Pose = Parado, Cara = Normal, X = -85, Em = 0.3 }, (t, s) => Em(t, 35, 0, 0, 1, () => { t.Dc.PushTransform(new TranslateTransform(-125, -290)); Almofada(t, 0); t.Dc.Pop(); })),
                c.Ato(0.8, Po(60), Fica(Parado, Sapeca, -85), senta(Surpreso)),
                c.Com(c.Ato(1.6, null, Faz("fala", Feliz, -85), senta(Normal)), 0),
                c.Com(c.Ato(1.6, null, Fica(Parado, Feliz, -85), senta(Feliz)), 1) }; } } },

        { "Billie Eilish", new Batida { // não se mexe e dá nota
            Recebe = new[] { "Quatro. Por educação.", "Eu vi. Não ia me mexer. Que preguiça." },
            Para = { { "Ana Jords", "Ela caiu reta. Até caindo é organizada." }, { "1155 do ET", "Caiu. E a ventoinha ainda faz barulho." }, { "Olivia Rodrigo", "Gritou o caminho todo. Quatro. Mas afinado." }, { "Billie Eilish", "Ah. Sou eu. Quatro do mesmo jeito." }, { "Johnny Silverhand", "Pular do palco. Que antigo. Quatro." }, { "Thor", "Grandão, buraco grande. Quatro." }, { "Leon", "Caiu que nem filme de terror. Amei." }, { "Sam", "Oi, Sam. Tudo bem? Quatro, mas fofo." } },
            Salvo = new[] { "Tá. Isso foi legal. Valeu.", "Hmm. Quentinho. Não solta ainda." }, NoChao = new[] { "Ai. Tá. Vou ficar aqui, então.", "Que bizarro. O chão é confortável." },
            Atos = c => new[] {
                Vem(c, 128, 0, Fica(Parado, Normal, 0)),
                c.Ato(1, Juntos(Estouro(128, -150, "PLOFT!"), Zonzo(c, 1)), Fica(Parado, Normal, 0), Tomba(128)),
                c.Com(c.Ato(1.7, Nota, Faz("ergue", Normal, 0), Tomba(128)), 0),
                c.Fala(1, 0, 132) } } },

        { "Tony Stark", new Batida { Segura = true, // o Dum-E pega no ar e, depois de tudo resolvido, usa o extintor
            Recebe = new[] { "Dum-E, pega! Pega! ...Pela gola. Tá, serve.", "Boa, garoto! Não. Não. Larga o extintor. LARGA." },
            Para = { { "Ana Jords", "Peguei. Três noites sem dormir, viu? Anota isso." }, { "1155 do ET", "Cuidado com a placa! E com você. Nessa ordem." }, { "Olivia Rodrigo", "Eu tampei TODOS os buracos. Você achou o AR." }, { "Ashley", "Aqui é seguro. Só não encosta no Dum-E." }, { "Tony Stark", "Pera, cuidado comigo! Eu sou de CARNE!" }, { "Homem de Ferro", "Cair sem avisar? É, é a minha cara." }, { "Capitão América", "Em cima do meu projeto, vovô? DE NOVO?" }, { "Thor", "Olha o martelo! LONGE da bancada!" }, { "Johnny Silverhand", "Já que caiu aqui... deixa eu ver o braço?" }, { "Harry Potter", "Garoto, isso tem freio? Eu ponho. Dois minutos." }, { "Billie Eilish", "Tá inteira? Ótimo. O seu som tá quase pronto." } },
            Salvo = new[] { "Valeu. Não espalha. Tenho uma reputação.", "Boa mão. Tá livre terça? Preciso de estagiário." }, NoChao = new[] { "Ai. Quem projetou esse chão? Zero ergonomia.", "Tô bem. Tô bem. Não tô bem. Café." },
            Atos = c => { Func<double, bool, Action<Tela, double>> robo = (alto, espuma) => (t, s) => { DumE(t, 168, 0, -40, -alto, s); if (espuma) Espuma(t, 98, s); }; return new[] {
                Vem(c, 98, 34, Fica(Parado, Surpreso, -60), robo(150, false)),
                c.Com(c.Ato(1.7, robo(150, false), Faz("aponta", Feliz, -60), new Papel { Pose = Caindo, Cara = Surpreso, X = 98, Sobe = 34 }), 0),
                c.Ato(1.1, robo(96, true), Faz("aponta", Bravo, -60), Fica(Parado, Fechado, 98)),
                c.Com(c.Ato(1.6, (t, s) => { DumE(t, 168, 0, -26, -84, s); Espuma(t, 98, s + 1.1); }, Fica(Parado, Sapeca, -60), Fica(Parado, Feliz, 98)), 1) }; } } },

        { "Ashley", new Batida { Segura = true, // corre de braços para cima e segura; os dois acabam sentados no chão
            Recebe = new[] { "PEGUEI! Gente! EU PEGUEI! Alguém filmou?!", "Ai, meu Deus, tá vivo?! Fala comigo! FALA!" },
            Para = { { "Ana Jords", "Te segurei! Tem BICHO naquela caverna! Eu falei!" }, { "1155 do ET", "Te segurei! Isso aí tá soltando FUMAÇA?!" }, { "Olivia Rodrigo", "Te segurei! E gritei mais alto que VOCÊ!" }, { "Ashley", "Duas de mim gritando! Alguém TEM que ouvir!" }, { "Leon", "Dessa vez EU te salvei, Leon! EU!" }, { "Thor", "Gente, como você é PESADO!" }, { "Mahito", "Você, NÃO! Sai! ...Pera, machucou?" }, { "Homem de Ferro", "Armadura caindo em mim! Eu tenho TRAUMA!" }, { "Satoru Gojo", "Você VOA! Por que caiu em MIM?!" }, { "Billie Eilish", "Caiu quietinha? Eu gritei por você!" } },
            Salvo = new[] { "Ai, obrigada! Eu já tava no meio do grito!", "Ufa! Tá, pode soltar. Não! Pera! Agora pode." }, NoChao = new[] { "Ai! Leon! Ah, esquece. Eu levanto. Eu consigo!", "Tá tudo bem, tá tudo bem. Só quebrou meu orgulho." },
            Atos = c => new[] {
                Vem(c, 14, 70, Faz("levanta", Susto, 0)),
                c.Ato(0.4, Juntos(Estouro(10, -200, "OPA!"), Po(20)), new Papel { Pose = Caindo, Cara = Susto, X = -58, Pulo = 12 }, new Papel { Pose = Caindo, Cara = Surpreso, X = 64, Pulo = 12 }),
                c.Ato(0.8, Zonzo(c, 0), Fica(Estado.Sentado, Tonto), Fica(Estado.Sentado, Surpreso)),
                c.Com(c.Ato(1.7, null, Fica(Estado.Sentado, Feliz), Fica(Estado.Sentado, Normal)), 0),
                c.Fala(1, -62, 66) } } },
        { "Olivia Rodrigo", new Batida { // avisa no megafone, os dois caem e ela cola um adesivo no dodói
            Recebe = new[] { "Gente do céu! Fica quieto, tenho adesivo!", "Caiu bem em cima do meu caderno! ...Rimou." },
            Para = { { "Ana Jords", "Gente! Caiu um planner com uma moça junto!" }, { "1155 do ET", "Que barulho LINDO! Cai de novo? Tô gravando!" }, { "Olivia Rodrigo", "Déjà vu. Fui eu que caí ou fui eu que caí?" }, { "Billie Eilish", "Você caiu e NÃO GRITOU?! Como?!" }, { "Johnny Silverhand", "Mosh sem avisar?! Que ROCK!" }, { "Thor", "CAIU UM TROVÃO! COM CAPA!" }, { "Homem de Ferro", "Amassou! Agora dá pra pintar de roxo?" }, { "Tony Stark", "O engenheiro caiu! Quem conserta ELE?!" }, { "Sam", "Você sabia que ia cair aqui, né?" }, { "Ashley", "Que GRITO! Tá no próximo disco!" } },
            Salvo = new[] { "Você me SEGUROU?! Eu vou chorar. Pera. Chorei.", "Obrigada! Já tem música sua. É rápida e brava." }, NoChao = new[] { "Ai. Doeu. Mas doeu bonito, sabe?", "Tô ótima! Quem caiu? Ninguém caiu!" },
            Atos = c => new[] {
                Vem(c, 12, 90, Faz("canta", Susto, 0, "megafone")),
                c.Ato(0.5, Juntos(Estouro(10, -195, "OPA!"), Po(40)), Tomba(-60), Voa(72, 24, 360)),
                c.Ato(0.9, Zonzo(c, 0, 1), Fica(Estado.Sentado, Tonto, -60), Fica(Estado.Sentado, Tonto, 72)),
                c.Com(c.Ato(1.7, Curativo(c), Fica(Estado.Sentado, Feliz, -60), Fica(Estado.Sentado, Surpreso, 72)), 0),
                c.Com(c.Ato(1.6, Curativo(c, 9), Fica(Estado.Sentado, Encantado, -60), Fica(Estado.Sentado, Normal, 72)), 1) } } },

        { "1155 do ET", new Batida { // estava no meio do teste, e o PC paga a conta
            Recebe = new[] { "Bem na hora do teste! Caiu trinta FPS!", "Ih, deu gap. Um gap com braço e perna." },
            Para = { { "Ana Jords", "Caiu o segundo cérebro! Tinha backup? TINHA?!" }, { "1155 do ET", "O PC reserva caiu em cima do principal!" }, { "Homem de Ferro", "Quanto metal! Dá pra aproveitar tudo!" }, { "Tony Stark", "Choveu engenheiro! Serve! Segura aqui!" }, { "Thor", "Pico de energia! PICO DE ENERGIA!" }, { "Satoru Gojo", "O cooler infinito despencou. Faltou parafuso." }, { "Billie Eilish", "Caiu sem barulho nenhum. Que gabinete é esse?!" }, { "Ashley", "O alarme caiu! E continua apitando!" } },
            Salvo = new[] { "Valeu! Sem arranhão. A placa. Eu nem conferi.", "Amortecimento liso, liso, liso. Nota dez." }, NoChao = new[] { "Ai. Acho que soltou a minha placa-mãe.", "Reiniciando... pronto. Só perdi a dignidade." },
            Atos = c => { Func<int, Action<Tela, double>> pc = e => (t, s) => Sucata(t, -96, 0, s, e); Func<string, int, Papel> nele = (g, cara) => { Papel p = Faz(g, cara, 0); p.Olha = -1; return p; }; return new[] {
                Vem(c, 14, 92, nele("toque", Sapeca), (t, s) => Em(t, -96, 0, 0, Math.Min(1, s * 6), () => Sucata(t, 0, 0, s, 1))),
                c.Ato(0.5, Juntos(pc(2), Estouro(10, -195, "GAP!"), Po(40)), Tomba(0), Voa(104, 26, 360)),
                c.Ato(0.9, Juntos(pc(2), Zonzo(c, 0, 1)), Tomba(0), Fica(Estado.Sentado, Tonto, 104)),
                c.Com(c.Ato(1.8, pc(3), nele("aponta", Susto), Fica(Estado.Sentado, Surpreso, 104)), 0),
                c.Com(c.Ato(1.6, (t, s) => { t.Dc.PushOpacity(Math.Max(0, 1 - s / 0.6)); Sucata(t, -96, 0, s, 3); t.Dc.Pop(); }, Fica(Parado, Feliz, 0), Fica(Estado.Sentado, Normal, 104)), 1) }; } } },

        { "Ana Jords", new Batida { // está no modo caverna, e quem cai bate na pedra
            Recebe = new[] { "Quem bateu? Eu tô no modo caverna, tá?", "Bom. A caverna aguentou. Você não, né?" },
            Para = { { "Ana Jords", "Duas na mesma caverna? Acabou o silêncio, né?" }, { "Homem de Ferro", "Logo você, bater numa caverna? Entra, a casa é sua." }, { "Thor", "Não tem monstro aqui, tá? Pode guardar o martelo." }, { "Johnny Silverhand", "Contra a rotina e contra a pedra. A pedra ganhou." }, { "Harry Potter", "Deixou o pouso pra última hora de novo, né?" }, { "Satoru Gojo", "Na frente de 99,9%. E embaixo de uma pedra." }, { "Mahito", "Não. O segundo cérebro não tá aqui. Nem o primeiro." }, { "Billie Eilish", "Caiu de sono? Então tá aprovado." }, { "Ashley", "Não é bicho, sou eu! Respira. Três vezes, tá?" } },
            Salvo = new[] { "Obrigada, tá? Reflexo assim só com constância.", "Bom. Me segurou de primeira. Anotei: confiável." }, NoChao = new[] { "Enfim. Isso não tava nos três passos.", "Ai. Pelo menos o celular ficou longe, né?" },
            Atos = c => { Func<double, Action<Tela, double>> pedra = sobe => (t, s) => { double q = Math.Min(1, s / 0.5); Caverna(t, 0, -q * q * sobe, 104, 226, c.Relogio, -6); }; return new[] {
                Vem(c, 6, 212, Fica(Parado, Fechado, 0), pedra(0)),
                c.Ato(0.6, Juntos(pedra(0), Estouro(10, -238, "TOC!")), Fica(Parado, Fechado, 0), Voa(142, 30, 360)),
                c.Ato(1, Juntos(pedra(0), Zonzo(c, 1)), Fica(Parado, Fechado, 0), Tomba(142)),
                c.Com(c.Ato(1.8, pedra(480), Fica(Estado.Acenando, Normal, 0), Fica(Estado.Sentado, Tonto, 142)), 0),
                c.Com(c.Ato(1.6, null, Faz("ergue", Feliz, 0, "planner"), Fica(Estado.Sentado, Normal, 142)), 1) }; } } },
    };

    // Monta a batida de um no outro. chega: segundos até encostar; arco: quanto a queda faz curva nesse tempo; vira: quem cai termina à esquerda.
    public static Cena Bater(Personagem quem, Personagem cai, double chega, double arco, bool vira, Random sorte)
    {
        Batida b = Batidas[quem.Nome], dele = Batidas[cai.Nome];
        string[] fim = b.Segura ? dele.Salvo : dele.NoChao;
        string ola = b.Para.ContainsKey(cai.Nome) && sorte.Next(2) == 0 ? b.Para[cai.Nome] : b.Recebe[sorte.Next(b.Recebe.Length)];
        int cara = quem.Nome == "Billie Eilish" ? Normal : quem.Nome == "Johnny Silverhand" ? Bravo : quem.Nome == "Leon" ? Normal : quem.Nome == "Satoru Gojo" ? Sapeca : ola.EndsWith("Agora.") ? Bravo : Feliz;
        return new Cena { Nome = "batida", NoAr = true, Vira = vira, Chega = chega, Arco = arco, Quem = new[] { quem, cai },
            Falas = new[] { new Fala { Quem = 0, Cara = cara, Jeito = ' ', Texto = ola }, new Fala { Quem = 1, Cara = cai.Nome == "Billie Eilish" ? Normal : b.Segura ? Feliz : Bravo, Jeito = 'Q', Texto = fim[sorte.Next(fim.Length)] } } };
    }

    // Um adesivo voa dela até a testa de quem caiu.
    static Action<Tela, double> Curativo(Cena c, double foi = 0)
    {
        return (t, s) => { double q = Boneco.Suave(Math.Min(1, (s + foi) / 0.6)); Vector de = c.Onde[0], para = c.Onde[1]; Personagem.Adesivo(t, de.X + 30 + (para.X - de.X - 30) * q, de.Y - 60 + (para.Y - 136 - de.Y + 60) * q - Math.Sin(q * Math.PI) * 50, 11, 1); };
    }

    // O fim da queda: quem foi jogado mantém a pose dele no ar até encostar.
    static Ato Vem(Cena c, double x, double sobe, Papel quem, Action<Tela, double> palco = null)
    {
        Passo ar = Quedas[c.Quem[1].Nome].NoAr;
        return c.Ato(c.Chega, palco, quem, new Papel { Pose = ar.Pose, Gesto = ar.Gesto, Cara = ar.Cara, Fundo = ar.Fundo, X = x, Sobe = sobe, Pulo = c.Arco, Reto = true });
    }

    static Papel Alto(Papel p, double sobe) { p.Sobe = sobe; return p; }

    // Sai do extintor e se junta nos pés.
    static void Espuma(Tela t, double x, double s)
    {
        for (int i = 0; i < 12; i++) { double q = Math.Min(1, Math.Max(0, s * 2.2 - i * 0.12)); if (q > 0) t.Bola(x + 26 - q * (26 + (i * 23 % 76) - 38), -92 + q * (86 - i % 3 * 6), 5 + q * (6 + i % 3 * 2), "#FFFFFF", 1.6); }
    }

    static Action<Tela, double> Faisca(Cena c)
    {
        return (t, s) =>
        {
            double x = c.Onde[1].X, y = c.Onde[1].Y - 95;
            t.Brilho(x, y, 100 + Math.Sin(s * 8) * 6, "#FFE9A8", 0.5);
            for (int k = 0; k < 5; k++) Personagem.Estrela(t, x + Math.Cos(c.Relogio * 3 + k * 1.26) * 84, y + Math.Sin(c.Relogio * 3 + k * 1.26) * 70, 7, "#FFFFFF");
        };
    }

    static void Infinito(Tela t, double s)
    {
        for (int i = 0; i < 3; i++) { double q = (s * 0.8 + i / 3.0) % 1; t.Dc.PushOpacity(1 - q); foreach (string cor in new[] { "#5B3FD6", "#E9E2FF" }) t.Dc.DrawEllipse(null, Tela.Caneta(cor, cor == "#5B3FD6" ? 7 : 3), new Point(24, -205), 30 + q * 90, 8 + q * 20); t.Dc.Pop(); }
    }

    // A plaquinha com a nota; o número não vira quando a cena vira.
    static void Nota(Tela t, double s)
    {
        Placa(t, -53, -147, s, "M6,15 L6,-16 L-12,6 L13,6");
    }

    static void Placa(Tela t, double x, double y, double s, string numero)
    {
        double q = Boneco.Suave(Math.Min(1, s / 0.25));
        Em(t, x, y, 0, q, () =>
        {
            t.Linha("M0,22 L-3,62", "#8A6A50", 5);
            t.Forma("M-24,-26 L24,-26 L24,24 L-24,24 Z", "#FFFFFF", 2.4);
            t.Dc.PushTransform(new ScaleTransform(Espelho ? -1 : 1, 1));
            t.Linha(numero, "#17131A", 5);
            t.Dc.Pop();
        });
    }
}
