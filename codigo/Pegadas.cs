using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Tela = Personagem.Tela;

// O que cada um faz quando você o pega com o mouse: por qual peça ele fica preso, a pose e o que diz.
public class Pegada
{
    public string Jeito; // o que braços e pernas fazem, em Boneco.Pendurar
    public Point Onde; // onde a seta segura, com ele olhando para a esquerda e sem girar
    public double Torto, Solta = 0.7; // graus em que fica quando parado; quanto balança
    public string Pano, Listra; // cor da peça esticada até a seta; vazio quando nada estica
    public Point De = new Point(4, -47), Ate = new Point(19, -22); // de que parte do tronco ela sai
    public double Sobra; // quanto pano cai do outro lado da seta
    public bool NaMao, Fita, Alca, PorCima; // sai da mão, e não do tronco; tira de largura igual; alça; passa na frente do rosto
    public Vector Leva; // quanto o que está nas costas sobe com o puxão
    public Action<Tela, double> Objeto;
    public int Cara, CaraSacode, CaraDemora;
    public string[] Pegou, Sacudiu, Demorou;
}

public static partial class Roteiro
{
    public static readonly Dictionary<string, Pegada> Pegadas = new Dictionary<string, Pegada>
    {
        { "Homem de Ferro", new Pegada { Jeito = "capacete", Onde = new Point(125, 99), Cara = Bravo, CaraSacode = Tonto, CaraDemora = Normal,
            Pegou = new[] { "Ei, ei, ei! Capacete não é alça, campeão!", "Sexta-feira, tem um dedo gigante em mim. Processa.", "Tá, escuta: lavou essa mão? Isso aqui é polido!" },
            Sacudiu = new[] { "Turbulência! Tô... tô... tô no controle!", "Perdeu a garantia! Eu que escrevi a garantia!" },
            Demorou = new[] { "Eu tenho jato, sabia? Tô aqui por educação.", "Tá cobrando estacionamento? Porque eu tô." } } },

        { "Capitão América", new Pegada { Jeito = "firme", Onde = new Point(200, 178), Torto = -20, Leva = new Vector(9, -13), Cara = Bravo, CaraSacode = Fechado, CaraDemora = Normal,
            Pegou = new[] { "Ora bolas! O escudo não é maçaneta, filho!", "Me põe no chão, soldado. Com jeito. Por favor.", "Epa! No meu tempo se dizia \"com licença\"!" },
            Sacudiu = new[] { "Isso... é... pior... que... bonde... velho!", "Já... entendi... filho! Já... entendi!" },
            Demorou = new[] { "Sem pressa. Já esperei setenta anos.", "Bela vista. Dá pra ver uma livraria daqui?" } } },

        { "Thor", new Pegada { Jeito = "festa", Onde = new Point(210, 152), Torto = -18, Pano = "#C8303B", De = new Point(-6, -46), Ate = new Point(19, -8), Sobra = 74, Objeto = (t, s) => Personagem.Martelo(t, -14), Cara = Bravo, CaraSacode = Feliz, CaraDemora = Sapeca,
            Pegou = new[] { "A CAPA NÃO! Foi minha MÃE que passou!", "ME ERGUESTE?! Come bem, tu, hein?!", "SOLTA! Eu sou um deus, não um CASACO!" },
            Sacudiu = new[] { "ISSO! MAIS! Parece cavalo bravo!", "PARA! O javali do almoço tá VOLTANDO!" },
            Demorou = new[] { "Teu braço já tá tremendo! O meu orgulho, NÃO!", "Daqui vejo ASGARD! ...Não. É a lixeira." } } },

        { "Leon", new Pegada { Jeito = "agente", Onde = new Point(194, 176), Torto = -22, Pano = "#25262D", De = new Point(6, -46), Ate = new Point(17, -34), Alca = true, Objeto = Personagem.Lanterna, Cara = Bravo, CaraSacode = Fechado, CaraDemora = Normal,
            Pegou = new[] { "Opa. Essa alça é pra resgate. Tô bem.", "Beleza. Virei bolsa.", "Mão nas minhas costas. Quase te dei um chute." },
            Sacudiu = new[] { "Cara. Cara. O cabelo. Para.", "Maravilha. Vou vomitar a erva." },
            Demorou = new[] { "Tudo limpo daqui de cima. Pode descer, tá?", "Tranquilo. Já fiquei pendurado em coisa pior." } } },

        { "Johnny Silverhand", new Pegada { Jeito = "palco", Onde = new Point(168, 183), Torto = -20, Cara = Bravo, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Ô, mané! Esse braço não sai. Quer dizer, sai. LARGA.", "Tira a pata da prata, samurai.", "Qual é? Quer autógrafo? Pede que nem gente." },
            Sacudiu = new[] { "Tá batendo o ritmo errado, ô!", "Continua! Já fiz turnê em van pior!" },
            Demorou = new[] { "Vai ficar me segurando, é? Põe um som, pelo menos.", "Pendurado que nem casaco de executivo. Que fase." } } },

        { "Harry Potter", new Pegada { Jeito = "corda", Onde = new Point(50, 160), Torto = 18, Pano = "#A3263A", Listra = "#E3AE3C", De = new Point(-7, -46), Ate = new Point(3, -38), Fita = true, PorCima = true, Sobra = 26, Cara = Surpreso, CaraSacode = Susto, CaraDemora = Normal,
            Pegou = new[] { "Ei! Tá me enforcando! O cachecol! O CACHECOL!", "Isso foi feitiço? Cadê a varinha? CADÊ?", "Não fui eu! Seja lá o que for! Juro!" },
            Sacudiu = new[] { "Caramba, isso é pior que o Nôitibus!", "Meus óculos! Putz! Meus óculos!" },
            Demorou = new[] { "Tá, daqui dá pra ver tudo. Menos o chão. Socorro.", "Já dormi em armário. Aqui tem mais espaço, até." } } },

        { "Meliodas", new Pegada { Jeito = "rede", Onde = new Point(204, 184), Torto = -16, Leva = new Vector(4, -8), Cara = Feliz, CaraSacode = Surpreso, CaraDemora = Fechado,
            Pegou = new[] { "Opa! Puxou a espada, veio o dono junto! Hehe.", "Chega mais! Vai me levar pra casa? Hehe.", "Cuidado, freguês, isso aí morde. Hehe." },
            Sacudiu = new[] { "Hehehe! Vou sair daqui com espuma!", "Mais uma! Eu pago! Ah não, a casa é minha!" },
            Demorou = new[] { "Que rede boa. Me acorda no jantar. Hehe.", "Tá com fome? Eu cozinho! ...Por que soltou?" } } },

        { "Satoru Gojo", new Pegada { Jeito = "lotus", Onde = new Point(224, 168), Torto = -10, Solta = 0.4, Pano = "#232A4C", De = new Point(7, -46), Ate = new Point(19, -22), Cara = Sapeca, CaraSacode = Feliz, CaraDemora = Normal,
            Pegou = new[] { "Hmm? Você acha que tá encostando em mim? Fofo~", "Pela gola? Ai, ai. Nem um tapete vermelho?", "Olha de pertinho. Mais. Viu? Nem encostou~" },
            Sacudiu = new[] { "Sacode, vai. O cabelo já acorda assim~", "Relaxaaa. Quem vai enjoar é você." },
            Demorou = new[] { "Já que tá me levando: loja de doce, à direita.", "Cansou? Ai, tadinho. E olha que eu tô leve hoje." } } },

        { "Mahito", new Pegada { Jeito = "boneco", Onde = new Point(212, 62), Torto = -10, Solta = 0.45, Cara = Encantado, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Aaah! Hihi! Puxa mais! Vai até a porta?", "Ué, quer pra você? Eu faço crescer outro!", "Que mão quentinha! Me empresta um dedo?" },
            Sacudiu = new[] { "Hehehe! Tô misturando tudo! Cadê meu nariz?", "MAIS! MAIS! Quero virar vitamina!" },
            Demorou = new[] { "Já cansou? Aaah. Eu nem comecei a derreter.", "Troca! Agora eu seguro você! Vai! Deixa!" } } },

        { "Sam", new Pegada { Jeito = "calma", Onde = new Point(220, 192), Torto = -24, Pano = "#2E2A35", De = new Point(9, -44), Ate = new Point(19, -12), Cara = Normal, CaraSacode = Surpreso, CaraDemora = Feliz,
            Pegou = new[] { "Oi. Eu sabia. É sempre nessa hora.", "Ai, cuidado com a rosa! Ela já sofreu muito hoje.", "Tá, pela gola. Igualzinho a ontem. Que é hoje." },
            Sacudiu = new[] { "Pera, isso é novo! Você nunca sacudiu!", "Ai, para! Tipo, para MESMO!" },
            Demorou = new[] { "Fica mais um pouquinho? Sei lá. Tá gostoso.", "Nossa. Daqui de cima até a sexta fica bonita." } } },

        { "Billie Eilish", new Pegada { Jeito = "gato", Onde = new Point(206, 156), Torto = -24, Pano = "#29262F", De = new Point(-4, -47), Ate = new Point(25, 2), Cara = Normal, CaraSacode = Tonto, CaraDemora = Fechado,
            Pegou = new[] { "Tá. Agora eu sou um gato.", "Puxa. Tem camiseta sobrando.", "Eu tava tão quieta ali. Poxa." },
            Sacudiu = new[] { "Devagar. Eu acordei agora. Tipo, faz três horas.", "Tá, fiquei tonta. Que bizarro." },
            Demorou = new[] { "Tá bom aqui. Boa noite.", "Hmm. Não solta. Sério. Tá perfeito." } } },

        { "Tony Stark", new Pegada { Jeito = "bancada", Onde = new Point(200, 178), Torto = -18, Pano = "#26262E", De = new Point(5, -46), Ate = new Point(20, -16), Objeto = Personagem.Chave, Cara = Surpreso, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Ei, a malha! Tá, deixa o gênio na mesa. Devagar.", "Não gosto que me entreguem coisas. Eu SOU a coisa?", "Pera. Que motor é esse na sua mão? Deixa eu ver." },
            Sacudiu = new[] { "Já tomei seis cafés! Eu já vim sacudido!", "Tá! Tá! Cinto de segurança! Anotado! PARA!" },
            Demorou = new[] { "Tem três jeitos de descer. Dois doem. O outro também.", "Isso. Fica aí. Tive uma ideia. Não mexe a mão." } } },

        { "Ashley", new Pegada { Jeito = "debate", Onde = new Point(220, 204), Torto = -30, Pano = "#D26C2A", De = new Point(11, -42), Ate = new Point(18, -6), Objeto = Personagem.Lampiao, Cara = Susto, CaraSacode = Susto, CaraDemora = Surpreso,
            Pegou = new[] { "LEEEON! Tem uma MÃO! Tem uma mão me LEVANDO!", "Me solta! ...Não solta! NÃO SOLTA!", "O blazer não! Gente! Isso é novo! Socorro!" },
            Sacudiu = new[] { "PARA! PARA! Vou gritar! JÁ TÔ GRITANDO!", "O lampião! A luz! Ai, meu Deus, a LUZ!" },
            Demorou = new[] { "Tá... a vista é bonita. Mas não me esquece aqui!", "Leon? Sem pressa, tá? Acho que tô gostando." } } },

        { "Olivia Rodrigo", new Pegada { Jeito = "drama", Onde = new Point(206, 146), Torto = -20, Pano = "#CDB2EE", NaMao = true, PorCima = true, Objeto = Personagem.Megafone, Cara = Susto, CaraSacode = Tonto, CaraDemora = Encantado,
            Pegou = new[] { "A minha manga! Ela é FELPUDA! Tenha respeito!", "Ser carregada pela manga? Bad idea, right?", "Gente do céu, que mico. Pega meu lado bom, pelo menos!" },
            Sacudiu = new[] { "Isso não tava no ensaio! NÃO TAVA NO ENSAIO!", "Fiquei tonta por sua causa! Good 4 u!" },
            Demorou = new[] { "Tô aqui pendurada. Tipo assim, que metáfora.", "Alguém me joga o caderno? Tá vindo uma ideia!" } } },

        { "1155 do ET", new Pegada { Jeito = "aba", Onde = new Point(44, 125), Torto = 22, Objeto = Personagem.PlacaDeVideo, Cara = Susto, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "A aba não! Segura no gabinete! No GABINETE!", "Calma, calma! A placa! Cuidado com a PLACA!", "Me pegou pelo boné. Isso é insalubre, cara." },
            Sacudiu = new[] { "Para! Vai soltar a memória! A MINHA!", "Assim desencaixa tudo! Já caiu um parafuso!" },
            Demorou = new[] { "Tá testando o quê? A costura do boné?", "Pendurado liso, liso, liso. Zero gap. Quase." } } },

        { "Ana Jords", new Pegada { Jeito = "fone", Onde = new Point(118, 60), Torto = 6, PorCima = true, Objeto = PlannerNoPeito, Cara = Surpreso, CaraSacode = Tonto, CaraDemora = Fechado,
            Pegou = new[] { "O fone não, tá? Ele é a porta da minha caverna.", "Bom. Isso não tava no planner. Deixa eu anotar.", "Então você largou a sua tarefa pra me pegar, né?" },
            Sacudiu = new[] { "Isso é dopamina barata! A SUA!", "Para! Você tá embaralhando os meus dois cérebros!" },
            Demorou = new[] { "Vinte segundos. Constância você tem. Falta a meta, né?", "Enfim. Aqui em cima ninguém me chama. Gostei." } } },
    };

    // A peça esticada, do corpo até a seta.
    public static void Puxar(Tela t, Pegada p, Matrix tron, Point mao, double s)
    {
        if (p.Pano == null) return;
        bool infinito = p.Jeito == "lotus";
        Point g = p.Onde, a = p.NaMao ? mao + new Vector(-9, -4) : tron.Transform(p.De), b = p.NaMao ? mao + new Vector(4, 9) : tron.Transform(p.Ate), meio = a + (b - a) / 2;
        Vector eixo = g - meio; eixo.Normalize(); var lado = new Vector(-eixo.Y, eixo.X); if ((b - a) * lado < 0) lado = -lado;
        if (infinito) { g -= eixo * 19; for (int i = 0; i < 3; i++) { double q = (s * 0.8 + i / 3.0) % 1; t.Dc.PushOpacity(1 - q); foreach (string cor in new[] { "#5B3FD6", "#E9E2FF" }) t.Dc.DrawEllipse(null, Tela.Caneta(cor, cor == "#5B3FD6" ? 4 : 1.8), p.Onde, 5 + q * 17, 5 + q * 17); t.Dc.Pop(); } }
        string escuro = Tela.Tom(p.Pano, 0.72), fio = Tela.Risco(p.Pano);
        if (p.Alca) { t.Cordao(G("M{0:0.#},{1:0.#} Q{2:0.#},{3:0.#} {4:0.#},{5:0.#}", a.X, a.Y, a.X + 34, a.Y - 26, g.X, g.Y) + G(" Q{0:0.#},{1:0.#} {2:0.#},{3:0.#}", b.X + 30, b.Y - 10, b.X, b.Y), p.Pano, 6); return; }
        Func<Point, double, double, string> em = (q, x, y) => { Point r = q + lado * x + eixo * y; return G("{0:0.#},{1:0.#}", r.X, r.Y); };
        if (p.Fita)
        {
            double longe = (g - meio).Length, balanca = Math.Sin(s * 5) * 3;
            string tira = "M" + em(meio, -6, 0) + " L" + em(g, -5, 2) + " L" + em(g, 5, 2) + " L" + em(meio, 6, 0) + " Z", cai = G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#} L{3:0.#},{4:0.#} L{5:0.#},{4:0.#} Z", g.X - 6, g.Y - 1, g.X + 5, g.X + 4 + balanca, g.Y + p.Sobra, g.X - 8 + balanca);
            t.Lisa(cai, p.Pano); t.Dentro(cai, d => d.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#}", g.X - 12, g.Y + 13, g.X + 12), p.Listra, 5)); t.Contorno(Personagem.Tela.Ler(cai), 2);
            for (int i = 0; i < 4; i++) t.Linha(G("M{0:0.#},{1:0.#} L{0:0.#},{2:0.#}", g.X - 6.5 + i * 3.2 + balanca, g.Y + p.Sobra, g.Y + p.Sobra + 5), p.Listra, 1.8);
            t.Lisa(tira, p.Pano);
            t.Dentro(tira, d => { for (double k = 10; k < longe; k += 15) d.Linha("M" + em(meio, -9, k) + " L" + em(meio, 9, k), p.Listra, 5); d.Lisa("M" + em(meio, 2.6, 0) + " L" + em(g, 2.4, 2) + " L" + em(g, 9, 2) + " L" + em(meio, 9, 0) + " Z", "#30000014"); });
            t.Contorno(Personagem.Tela.Ler(tira), 2);
            return;
        }
        if (p.Sobra > 0) // a capa cai em dobra do outro lado da seta
        {
            double v = Math.Sin(s * 4) * 4;
            string dobra = G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#} ", g.X - 3, g.Y - 2, g.X + 14, g.Y + 18, g.X + 17 + v, g.Y + 48, g.X + 13 + v, g.Y + p.Sobra) + G("C{0:0.#},{1:0.#} {2:0.#},{3:0.#} {4:0.#},{5:0.#} L{6:0.#},{7:0.#} Z", g.X - 6 + v, g.Y + p.Sobra + 9, b.X + 16, b.Y + 22, b.X - 2, b.Y + 12, b.X - 6, b.Y - 20);
            t.Lisa(dobra, escuro); t.Dentro(dobra, d => d.Linha(G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#} ", g.X, g.Y, g.X + 4, g.Y + 26, g.X + 2 + v, g.Y + 50, g.X - 2 + v, g.Y + p.Sobra + 8), fio, 1.8)); t.Contorno(Personagem.Tela.Ler(dobra), 2.4);
        }
        // Entre o corpo e a seta o pano afina em curva; as dobras saem todas do ponto em que ele é puxado.
        double larga = (b - a).Length / 2, vai = (g - meio).Length;
        string pano = "M" + em(meio, -larga, -6) + " C" + em(meio, -larga * 0.72, vai * 0.3) + " " + em(meio, -5, vai * 0.66) + " " + em(g, -3.4, 0) + " L" + em(g, -5.5, 6) + " L" + em(g, 0, 4) + " L" + em(g, 5.5, 6) + " L" + em(g, 3.4, 0) + " C" + em(meio, 5, vai * 0.66) + " " + em(meio, larga * 0.72, vai * 0.3) + " " + em(meio, larga, -6) + " Z";
        t.Lisa(pano, p.Pano);
        t.Dentro(pano, d =>
        {
            d.Lisa("M" + em(meio, larga * 0.25, -8) + " C" + em(meio, larga * 0.3, vai * 0.3) + " " + em(meio, 1.5, vai * 0.66) + " " + em(g, 0.6, 2) + " L" + em(g, 20, 2) + " L" + em(meio, larga + 20, -8) + " Z", escuro);
            foreach (double k in new[] { -0.5, 0.05, 0.55 }) d.Linha("M" + em(meio, larga * k, vai * 0.1) + " Q" + em(meio, larga * k * 0.4, vai * 0.55) + " " + em(g, k * 2, -3), fio, 1.6);
        });
        t.Contorno(Personagem.Tela.Ler(pano), 2.4);
    }
}
