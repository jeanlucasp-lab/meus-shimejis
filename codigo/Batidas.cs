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
            Recebe = new[] { "Peguei. Resgate aéreo: a fatura chega na sexta.", "Calma. A gravidade é minha cliente antiga." },
            Para = { { "Olivia Rodrigo", "Uma estrela caiu. Literalmente. Tudo inteiro?" }, { "Homem de Ferro", "Eu, caindo em mim. Péssimo piloto, ótimo gosto." }, { "Tony Stark", "Cadê a armadura? Eu te fiz uma, gênio." }, { "Capitão América", "Caiu do céu, picolé? Eu seguro." }, { "Thor", "Pesado assim? Foi o banquete ou o martelo?" }, { "Satoru Gojo", "O mais forte, resgatado por mim. Vou emoldurar." }, { "Billie Eilish", "Peguei a estrela do show. O seguro agradece." } },
            Salvo = new[] { "Eu tinha tudo sob controle. Mas valeu.", "Elegante. Nota dez para mim também." }, NoChao = new[] { "Anotado: instalar airbag.", "A lataria aguentou. O orgulho, não." },
            Atos = c => new[] {
                Vem(c, 62, 95, Alto(Fica(Estado.Voando, Normal, 0), 70)),
                c.Com(c.Ato(1.6, null, Alto(Fica(Estado.Voando, Normal, 0), 80), Alto(Fica(Caindo, Surpreso, 62), 92)), 0),
                c.Ato(0.8, null, Fica(Estado.Voando, Normal, -20), Fica(Caindo, Feliz, 110)),
                c.Fala(1, 0, 118) } } },

        { "Capitão América", new Batida { Segura = true, // apara no escudo
            Recebe = new[] { "Eu cubro você, soldado! Escudo no alto!", "Impacto absorvido. Da próxima, avise pelo rádio." },
            Para = { { "Olivia Rodrigo", "Peguei, senhorita. O chão estava ocupado." }, { "Ashley", "Segura, soldada. Já passou." }, { "Capitão América", "Peguei, capitão. Você faria o mesmo." }, { "Homem de Ferro", "Esqueceu que voa, Stark?" }, { "Thor", "Digno do martelo. Da aterrissagem, ainda não." }, { "Leon", "Queda segura, agente. Bom trabalho." }, { "Johnny Silverhand", "Pulou sem plano outra vez, filho?" }, { "Tony Stark", "Sem a armadura, Stark? Então deixa comigo." } },
            Salvo = new[] { "Obrigado. É para isso que serve uma equipe.", "Bela pegada. Voltando à formação." }, NoChao = new[] { "Já levantei de coisa pior. Continuem.", "Estou de pé. Sigam com a missão." },
            Atos = c => { Func<int, double, Papel> escudo = (cara, x) => { var p = Faz("ergue", cara, x, "escudo"); p.Sacou = true; return p; }; return new[] {
                Vem(c, 0, Topo(c.Quem[0]) + 34, escudo(Bravo, 0)),
                c.Ato(0.75, Estouro(0, -225, "TIM!"), escudo(Bravo, 0), Voa(135, 90, 360)),
                c.Com(c.Ato(1.4, null, Fica(Estado.Acenando, Feliz, 0), Fica(Parado, Surpreso)), 0),
                c.Fala(1, 0, 135) }; } } },

        { "Thor", new Batida { Segura = true, // ergue por cima da cabeça, como um troféu
            Recebe = new[] { "HA! Peguei-te! E nem precisei do martelo!", "Chovem guerreiros! Que dia GLORIOSO!" },
            Para = { { "Olivia Rodrigo", "A TROVADORA CHOVEU! Que honra!" }, { "Ashley", "Que GRITO! Digno de uma valquíria!" }, { "Thor", "CHOVE THOR! E que Thor FORMOSO!" }, { "Homem de Ferro", "Homem de lata! És mais leve do que pareces!" }, { "Capitão América", "Capitão! Digno até caindo do céu!" }, { "Meliodas", "Taverneiro! Trouxeste a bebida?" }, { "Billie Eilish", "A barda caiu do céu! Um presente de Asgard!" }, { "Tony Stark", "O homem de lata SEM a lata! Que leveza!" } },
            Salvo = new[] { "Que pegada GLORIOSA! Mereces um banquete!", "Eu DEIXEI que me pegasses, claro!" }, NoChao = new[] { "O CHÃO tremeu mais do que eu!", "Quem pôs este chão aqui?!" },
            Atos = c => { double alto = Topo(c.Quem[0]) + 24; return new[] {
                Vem(c, 0, alto, Faz("levanta", Bravo, 0)),
                c.Com(c.Ato(1.7, null, Faz("levanta", Feliz, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)), 0),
                c.Ato(0.6, null, Faz("joga", Feliz, 0), new Papel { Pose = Caindo, Cara = Surpreso, X = 125, Pulo = 34 }),
                c.Fala(1, 0, 125) }; } } },

        { "Leon", new Batida { // desvia e oferece uma erva
            Recebe = new[] { "Desviei. Reflexo. Toma uma erva.", "Achei que era um zumbi. Força do hábito." },
            Para = { { "Olivia Rodrigo", "Peguei. Sem buraco desta vez." }, { "Ashley", "Ashley! Desculpa. Achei que era um deles." }, { "Leon", "Desviei de mim mesmo. Treinamento bom demais." }, { "Capitão América", "Capitão. Desculpe, foi reflexo. Erva?" }, { "Mahito", "Criatura caindo do teto. Já vi esse filme." }, { "Johnny Silverhand", "Soldado cai em silêncio, Silverhand." }, { "Tony Stark", "Desviei. A lanterna que você fez está inteira." } },
            Salvo = new[] { "Valeu. Fico devendo uma.", "Bom reflexo. Quer emprego?" }, NoChao = new[] { "Já caí em lugar pior. Com cheiro pior.", "Valeu pela ajuda. Que não veio." },
            Atos = c => new[] {
                Vem(c, 25, 0, new Papel { Pose = Correndo, Cara = Bravo, X = -80, Olha = -1, Em = 0.3 }),
                c.Ato(0.9, Juntos(Estouro(25, -150, "PLOFT!"), Po(70)), Faz("mira", Bravo, -80), Tomba(25)),
                c.Com(c.Ato(1.5, Zonzo(c, 1), Faz("brinda", Normal, -70, "erva"), Tomba(25)), 0),
                c.Fala(1, -80, 45) } } },

        { "Johnny Silverhand", new Batida { // os dois vão ao chão e discutem
            Recebe = new[] { "Ei! O mosh é na plateia, não em mim!", "Ótimo. Agora o chão tem dois donos." },
            Para = { { "Olivia Rodrigo", "Agora sim: mosh de respeito." }, { "Ashley", "Filha de presidente caindo do céu. Que dia." }, { "Johnny Silverhand", "Até eu caio em cima de mim. Que dia." }, { "Homem de Ferro", "Uma empresa inteira caiu em cima de mim. De novo." }, { "Billie Eilish", "Se era para um dueto, bastava pedir." }, { "Sam", "Tudo inteiro aí? Relaxa comigo, já caí pior." }, { "Tony Stark", "Tira o olho do meu braço, engenheiro." } },
            Salvo = new[] { "Ninguém me segura, samurai. Só hoje.", "Enfim uma plateia que segura." }, NoChao = new[] { "Chão honesto. Pelo menos ele não mente.", "Melhor show da semana. Doeu tudo." },
            Atos = c => new[] {
                Vem(c, 10, 110, Fica(Parado, Susto, 0)),
                c.Ato(0.5, Juntos(Estouro(10, -190, "CRASH!"), Po(110)), Tomba(-55), Voa(80, 30, 360)),
                c.Ato(1, Zonzo(c, 0, 1), Tomba(-55), Tomba(80)),
                c.Com(c.Ato(1.6, null, Fica(Estado.Sentado, Bravo, -55), Fica(Estado.Sentado, Tonto, 80)), 0),
                c.Com(c.Ato(1.6, null, Fica(Estado.Sentado, Normal, -55), Fica(Estado.Sentado, Bravo, 80)), 1) } } },

        { "Harry Potter", new Batida { Segura = true, // para no ar com um feitiço
            Recebe = new[] { "Wingardium Leviosa! Ufa, funcionou!", "Segurei! Esse feitiço eu treinei muito." },
            Para = { { "Olivia Rodrigo", "Era para você cair no palco, não em mim!" }, { "Harry Potter", "Segurei! Acho que eu me salvei." }, { "Homem de Ferro", "Viu? Sem motor nenhum. É magia, senhor Stark." }, { "Satoru Gojo", "Professor?! O senhor não flutuava sozinho?" }, { "Mahito", "Segurei... e já me arrependi." }, { "Tony Stark", "Segurei! Pode medir à vontade, senhor Stark." } },
            Salvo = new[] { "Obrigado! Achei que ia parar na enfermaria.", "Boa! Você ia bem no gol, no quadribol." }, NoChao = new[] { "Ai. A enfermaria já conhece o meu nome.", "Meus óculos! ...Ah, estão aqui." },
            Atos = c => { Action<Tela, double> magia = Faisca(c); return new[] {
                Vem(c, 105, 120, Faz("aponta", Susto, -10, "varinha")),
                c.Com(c.Ato(1.7, magia, Faz("aponta", Feliz, -10, "varinha"), new Papel { Pose = Caindo, Cara = Surpreso, X = 110, Sobe = 105, Gira = 14 }), 0),
                c.Ato(1, magia, Faz("aponta", Feliz, -10, "varinha"), Fica(Caindo, Feliz, 110)),
                c.Fala(1, -10, 115) }; } } },

        { "Meliodas", new Batida { Segura = true, // cai sentado na cabeça dele, e ele mal percebe
            Recebe = new[] { "Ué, fiquei mais alto? Hehe.", "Chegou visita! Mesa para um?" },
            Para = { { "Olivia Rodrigo", "Opa! O show começou pelo teto hoje?" }, { "Meliodas", "Opa. Fiquei com o dobro da altura, hehe." }, { "Thor", "Thor! A sua mesa é lá no canto, hehe." }, { "Satoru Gojo", "Ô professor, a vista daí é boa? Hehe." }, { "Mahito", "Desce daí, Mahito. Agora." }, { "Billie Eilish", "Oi, Billie! O prato sem carne já está saindo." } },
            Salvo = new[] { "Valeu pela carona! Hehe.", "Que recepção! Rodada por minha conta." }, NoChao = new[] { "Opa. Fiz um buraco? Hehe.", "Nem doeu. O chão é que reclamou." },
            Atos = c => { double alto = Topo(c.Quem[0]); return new[] {
                Vem(c, 0, alto, Fica(Parado, Normal, 0)),
                c.Ato(0.9, null, Fica(Parado, Normal, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)),
                c.Com(c.Ato(1.5, null, Fica(Parado, c.Quem[1].Nome == "Mahito" ? Bravo : Feliz, 0), Alto(Fica(Estado.Sentado, Surpreso, 0), alto)), 0),
                c.Ato(0.6, null, Fica(Parado, Normal, 0), new Papel { Pose = Caindo, Cara = Feliz, X = 120, Pulo = 40 }),
                c.Fala(1, 0, 120) }; } } },

        { "Satoru Gojo", new Batida { // o infinito para a queda; depois ele desliga
            Recebe = new[] { "Viu? Não encosta. Nunca encosta~", "Parou a um dedo de mim. Que fofo." },
            Para = { { "Olivia Rodrigo", "Caiu a minha compositora~" }, { "Satoru Gojo", "Infinito com infinito. Nem eu sei no que dá~" }, { "Homem de Ferro", "Perdeu o voo, lataria? O infinito segura." }, { "Harry Potter", "Aula de hoje, Harry: o infinito." }, { "Meliodas", "Você eu quase deixei encostar, hein." }, { "Mahito", "Nem tenta, Mahito. Fica aí paradinho." }, { "Tony Stark", "Veio medir o infinito, Tony? Aproveita a vista~" } },
            Salvo = new[] { "Eu não precisava, mas foi fofo.", "Me pegou? Fui eu que deixei~" }, NoChao = new[] { "Desliguei o infinito só para ver como era.", "Foi de propósito. Sempre é." },
            Atos = c => { double alto = Topo(c.Quem[0]) + 40; return new[] {
                Vem(c, 40, alto, Fica(Parado, Normal, 0)),
                c.Com(c.Ato(1.9, Infinito, Fica(Parado, Sapeca, 0), new Papel { Pose = Caindo, Cara = Susto, X = 48, Sobe = alto - 8 }), 0),
                c.Ato(0.45, null, Faz("toque", Sapeca, 0), new Papel { Pose = Caindo, Cara = Susto, X = 120, Pulo = 12, Gira = 0 }),
                c.Ato(1, Juntos(Estouro(120, -150, "PLOFT!"), Zonzo(c, 1)), Fica(Parado, Feliz, 0), Tomba(120)),
                c.Fala(1, 0, 125) }; } } },

        { "Mahito", new Batida { Segura = true, // vira cama elástica
            Recebe = new[] { "Eu virei cama elástica! Pula mais!", "Macio, né? É a minha alma." },
            Para = { { "Olivia Rodrigo", "O coração dela não quebrou! Eu ouvi!" }, { "Ashley", "Você gritou antes da careta! Não vale!" }, { "Mahito", "Caí em mim! De verdade, hihi!" }, { "Satoru Gojo", "Ah... é você. Desse pulo eu não gostei." }, { "Leon", "O caçador de monstro caiu no monstro! Hehehe." }, { "Sam", "Você volta sempre... e ainda quica!" }, { "Harry Potter", "A cicatriz quica junto! Faz de novo!" }, { "Billie Eilish", "Você canta sobre medo e cai sem gritar? Uau!" } },
            Salvo = new[] { "Você me pegou! Dá para ouvir a sua alma daqui.", "De novo! Me joga aqui de novo!" }, NoChao = new[] { "Espalhei um pouco. Já me junto.", "O chão é duro. Quero virar chão também." },
            Atos = c => { Papel mola = Faz("gelatina", Feliz, 0); return new[] {
                Vem(c, 0, 62, Faz("gelatina", Encantado, 0)),
                c.Ato(0.8, Estouro(0, -150, "BOING!"), mola, new Papel { Pose = Caindo, Cara = Surpreso, X = 0, Sobe = 62, Pulo = 170 }),
                c.Ato(0.8, Estouro(0, -150, "BOING!"), mola, new Papel { Pose = Caindo, Cara = Feliz, X = 130, Pulo = 150, Gira = 360 }),
                c.Com(c.Ato(1.5, null, Faz("fala", Encantado, 0), Fica(Parado, Surpreso, 130)), 0),
                c.Fala(1, 0, 130) }; } } },

        { "Sam", new Batida { Segura = true, // já sabia: a almofada está no lugar certo
            Recebe = new[] { "Três, dois, um... pronto. Na almofada.", "De novo aqui? Eu guardei o seu lugar." },
            Para = { { "Olivia Rodrigo", "Eu guardei este lugar para você cair." }, { "Ashley", "Pode abrir os olhos. Já passou." }, { "Sam", "Eu sabia que eu ia cair aqui. Almofada pronta." }, { "Thor", "Agora você grita \"HA\". Espera só." }, { "Harry Potter", "Você carrega peso demais. Senta um pouco." }, { "Johnny Silverhand", "O tempo é emprestado. A almofada também." }, { "Billie Eilish", "A sua música sempre toca bem nesta hora." }, { "Mahito", "Pode perguntar, Mahito. Eu já sei qual é." }, { "Tony Stark", "Você não dormiu de novo. Fica um pouco aí." } },
            Salvo = new[] { "Obrigada. Ontem você também me segurou.", "Desta parte do dia eu gosto." }, NoChao = new[] { "Nesta parte sempre dói um pouco.", "Tudo bem. Amanhã eu desvio." },
            Atos = c => { Func<int, Papel> senta = cara => { var p = Faz("senta", cara, 30); p.Fundo = (t, s) => Almofada(t, 0); return p; }; return new[] {
                Vem(c, 30, 0, new Papel { Pose = Parado, Cara = Normal, X = -85, Em = 0.3 }, (t, s) => Em(t, 35, 0, 0, 1, () => { t.Dc.PushTransform(new TranslateTransform(-125, -290)); Almofada(t, 0); t.Dc.Pop(); })),
                c.Ato(0.8, Po(60), Fica(Parado, Sapeca, -85), senta(Surpreso)),
                c.Com(c.Ato(1.6, null, Faz("fala", Feliz, -85), senta(Normal)), 0),
                c.Com(c.Ato(1.6, null, Fica(Parado, Feliz, -85), senta(Feliz)), 1) }; } } },

        { "Billie Eilish", new Batida { // não se mexe e dá nota
            Recebe = new[] { "Nota quatro. Pouso bagunçado.", "Não me mexi. Nem ia. Duh." },
            Para = { { "Olivia Rodrigo", "Você gritou o caminho inteiro. Quatro. Mas afinado." }, { "Billie Eilish", "Ah, sou eu. Quatro do mesmo jeito." }, { "Johnny Silverhand", "Pular do palco é tão século passado. Quatro." }, { "Thor", "Grandão, buraco grande. Quatro também." }, { "Leon", "Caiu que nem em filme de terror. Amei." }, { "Sam", "Oi, Sam. Tudo bem? Quatro, mas um quatro fofo." } },
            Salvo = new[] { "Hum. Boa pegada. Respeito.", "Tá, valeu. Foi até macio." }, NoChao = new[] { "Ai. Que grosseria.", "Eu e o chão somos amigos agora." },
            Atos = c => new[] {
                Vem(c, 128, 0, Fica(Parado, Normal, 0)),
                c.Ato(1, Juntos(Estouro(128, -150, "PLOFT!"), Zonzo(c, 1)), Fica(Parado, Normal, 0), Tomba(128)),
                c.Com(c.Ato(1.7, Nota, Faz("ergue", Normal, 0), Tomba(128)), 0),
                c.Fala(1, 0, 132) } } },

        { "Tony Stark", new Batida { Segura = true, // o Dum-E pega no ar e, depois de tudo resolvido, usa o extintor
            Recebe = new[] { "Dum-E, pega! ...Pela gola. Serve.", "Boa, Dum-E. Agora larga o extintor. LARGA." },
            Para = { { "Olivia Rodrigo", "Eu tampei TODOS os buracos. Você achou o ar." }, { "Ashley", "Aqui é seguro. Só não encosta no Dum-E." }, { "Tony Stark", "Cuidado comigo! Eu sou feito de carne!" }, { "Homem de Ferro", "Cair sem avisar? É a minha cara mesmo." }, { "Capitão América", "Em cima do meu projeto, capitão? De novo?" }, { "Thor", "Cuidado! O martelo fica LONGE da bancada." }, { "Johnny Silverhand", "Já que caiu na oficina, deixa eu ver esse braço?" }, { "Harry Potter", "Garoto, essa vassoura tem freio? Eu ponho um." }, { "Billie Eilish", "Inteira? Ótimo. O som do show está quase pronto." } },
            Salvo = new[] { "Obrigado. Deixa a conta na mesa.", "Boa pegada. Quer um estágio na oficina?" }, NoChao = new[] { "Anotado: acolchoar o planeta.", "Estou bem. O reator também. Obrigado por perguntar." },
            Atos = c => { Func<double, bool, Action<Tela, double>> robo = (alto, espuma) => (t, s) => { DumE(t, 168, 0, -40, -alto, s); if (espuma) Espuma(t, 98, s); }; return new[] {
                Vem(c, 98, 34, Fica(Parado, Surpreso, -60), robo(150, false)),
                c.Com(c.Ato(1.7, robo(150, false), Faz("aponta", Feliz, -60), new Papel { Pose = Caindo, Cara = Surpreso, X = 98, Sobe = 34 }), 0),
                c.Ato(1.1, robo(96, true), Faz("aponta", Bravo, -60), Fica(Parado, Fechado, 98)),
                c.Com(c.Ato(1.6, (t, s) => { DumE(t, 168, 0, -26, -84, s); Espuma(t, 98, s + 1.1); }, Fica(Parado, Sapeca, -60), Fica(Parado, Feliz, 98)), 1) }; } } },

        { "Ashley", new Batida { Segura = true, // corre de braços para cima e segura; os dois acabam sentados no chão
            Recebe = new[] { "Peguei! Eu PEGUEI! Alguém viu isso?", "Avisa antes de cair! Eu ia me esconder!" },
            Para = { { "Olivia Rodrigo", "Eu te segurei! E gritei mais alto que você!" }, { "Ashley", "Duas de mim gritando. Alguém tinha que ouvir!" }, { "Leon", "Desta vez quem te salvou fui EU, Leon!" }, { "Thor", "Você é MUITO mais pesado do que parece!" }, { "Mahito", "Você, não! Vai para lá! ...Machucou?" }, { "Homem de Ferro", "Armadura caindo em mim. Eu tenho trauma disso!" }, { "Satoru Gojo", "Você VOA! Por que caiu logo em mim?" }, { "Billie Eilish", "Caiu em silêncio? Eu gritei por você." } },
            Salvo = new[] { "Obrigada! Eu já ia gritar. Na verdade, gritei.", "Ufa! Nem precisei chamar o Leon." }, NoChao = new[] { "Ai! Cadê o Leon quando eu preciso?", "Tudo bem. Já fugi de uma vila. Isto é só um chão." },
            Atos = c => new[] {
                Vem(c, 14, 70, Faz("levanta", Susto, 0)),
                c.Ato(0.4, Juntos(Estouro(10, -200, "OPA!"), Po(20)), new Papel { Pose = Caindo, Cara = Susto, X = -58, Pulo = 12 }, new Papel { Pose = Caindo, Cara = Surpreso, X = 64, Pulo = 12 }),
                c.Ato(0.8, Zonzo(c, 0), Fica(Estado.Sentado, Tonto), Fica(Estado.Sentado, Surpreso)),
                c.Com(c.Ato(1.7, null, Fica(Estado.Sentado, Feliz), Fica(Estado.Sentado, Normal)), 0),
                c.Fala(1, -62, 66) } } },
        { "Olivia Rodrigo", new Batida { // avisa no megafone, os dois caem e ela cola um adesivo no dodói
            Recebe = new[] { "Calma! Um adesivo e passa.", "Caiu bem na minha rima! Fica, ficou melhor." },
            Para = { { "Olivia Rodrigo", "Déjà vu. Fui eu que caí ou fui eu que caí?" }, { "Billie Eilish", "Você caiu e NÃO gritou? Como?!" }, { "Johnny Silverhand", "Mosh sem avisar? Isso é muito rock." }, { "Thor", "CAIU UM TROVÃO! Com capa e tudo!" }, { "Homem de Ferro", "Amassou. Agora dá para pintar de roxo?" }, { "Tony Stark", "O engenheiro caiu! Quem conserta o consertador?" }, { "Sam", "Você sabia que ia cair aqui, né?" }, { "Ashley", "Belo grito! Entra no próximo disco." } },
            Salvo = new[] { "Me segurou! Palco nenhum fez isso por mim.", "Obrigada! Você acabou de ganhar uma música." }, NoChao = new[] { "Ai. Pelo menos caí no ritmo.", "Tudo bem! Eu já caí com plateia." },
            Atos = c => new[] {
                Vem(c, 12, 90, Faz("canta", Susto, 0, "megafone")),
                c.Ato(0.5, Juntos(Estouro(10, -195, "OPA!"), Po(40)), Tomba(-60), Voa(72, 24, 360)),
                c.Ato(0.9, Zonzo(c, 0, 1), Fica(Estado.Sentado, Tonto, -60), Fica(Estado.Sentado, Tonto, 72)),
                c.Com(c.Ato(1.7, Curativo(c), Fica(Estado.Sentado, Feliz, -60), Fica(Estado.Sentado, Surpreso, 72)), 0),
                c.Com(c.Ato(1.6, Curativo(c, 9), Fica(Estado.Sentado, Encantado, -60), Fica(Estado.Sentado, Normal, 72)), 1) } } },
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
