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
            Pegou = new[] { "Ei, o capacete não é alça!", "Sexta-feira, tem uma mão gigante na minha cabeça.", "Solta. Levei três versões para acertar esse capacete." },
            Sacudiu = new[] { "Turbulência! E olha que eu voo para viver!", "Isso anula a garantia. Fui eu que escrevi a garantia." },
            Demorou = new[] { "Eu tenho jatos, sabia? Só estou sendo educado.", "Vou mandar a conta do estacionamento." } } },

        { "Capitão América", new Pegada { Jeito = "firme", Onde = new Point(200, 178), Torto = -20, Leva = new Vector(9, -13), Cara = Bravo, CaraSacode = Fechado, CaraDemora = Normal,
            Pegou = new[] { "Soldado, o escudo não é maçaneta.", "Me ponha no chão. É uma ordem.", "Com licença? No meu tempo, a gente avisava." },
            Sacudiu = new[] { "Já passei por turbulência pior. Sem cinto.", "Eu... já entendi... o recado, soldado!" },
            Demorou = new[] { "Eu posso fazer isso o dia todo.", "Fiquei setenta anos no gelo. Eu espero." } } },

        { "Thor", new Pegada { Jeito = "festa", Onde = new Point(210, 152), Torto = -18, Pano = "#C8303B", De = new Point(-6, -46), Ate = new Point(19, -8), Sobra = 74, Objeto = (t, s) => Personagem.Martelo(t, -14), Cara = Bravo, CaraSacode = Feliz, CaraDemora = Sapeca,
            Pegou = new[] { "A CAPA, NÃO! Ela é de Asgard!", "HA! Ergueste o deus do trovão! Serás digno?", "Quem ousa me pendurar como um casaco?" },
            Sacudiu = new[] { "ISSO! MAIS FORTE! Parece uma tempestade!", "Cuidado! Eu acabei de sair de um banquete!" },
            Demorou = new[] { "Teu braço cansa antes do meu orgulho, guerreiro!", "Daqui enxergo Asgard! ...Não. É a barra de tarefas." } } },

        { "Leon", new Pegada { Jeito = "agente", Onde = new Point(194, 176), Torto = -22, Pano = "#25262D", De = new Point(6, -46), Ate = new Point(17, -34), Alca = true, Objeto = Personagem.Lanterna, Cara = Bravo, CaraSacode = Fechado, CaraDemora = Normal,
            Pegou = new[] { "Essa alça é para resgate. Eu estou bem.", "Não, valeu, parceiro.", "Uma mão nas minhas costas. Péssimo começo." },
            Sacudiu = new[] { "Gosta de montanha-russa? Eu não.", "Para. O cabelo, não." },
            Demorou = new[] { "Perímetro visto de cima. Limpo.", "Já fiquei pendurado em helicóptero. Tinha café." } } },

        { "Johnny Silverhand", new Pegada { Jeito = "palco", Onde = new Point(168, 183), Torto = -20, Cara = Bravo, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Cuidado com o braço, samurai. É edição única.", "Tira a mão da prata.", "Quer um autógrafo ou quer o braço?" },
            Sacudiu = new[] { "Assim você arranha o disco!", "Já bati cabeça em show pior que este!" },
            Demorou = new[] { "Vai ficar segurando ou vai pôr um som?", "Pendurado pelo sistema. Isso dava uma música." } } },

        { "Harry Potter", new Pegada { Jeito = "corda", Onde = new Point(50, 160), Torto = 18, Pano = "#A3263A", Listra = "#E3AE3C", De = new Point(-7, -46), Ate = new Point(3, -38), Fita = true, PorCima = true, Sobra = 26, Cara = Surpreso, CaraSacode = Susto, CaraDemora = Normal,
            Pegou = new[] { "Ei! O cachecol é da Grifinória!", "Isso foi um Levi-Ô-sa? Nem vi a varinha!", "Eu não fiz nada! Desta vez é verdade!" },
            Sacudiu = new[] { "É pior que pegar carona em dragão!", "Meus óculos! Cadê os meus óculos?" },
            Demorou = new[] { "Daqui de cima dava para ver o pomo.", "Já dormi em armário. Aqui até que é espaçoso." } } },

        { "Meliodas", new Pegada { Jeito = "rede", Onde = new Point(204, 184), Torto = -16, Leva = new Vector(4, -8), Cara = Feliz, CaraSacode = Surpreso, CaraDemora = Fechado,
            Pegou = new[] { "Opa! Essa alça aí é um dragão, viu? Hehe.", "Vai me levar para a taverna? Hehe.", "Puxou a espada e o capitão veio junto!" },
            Sacudiu = new[] { "Hehe! Assim eu saio batido, com gelo!", "Mais uma volta! Por conta da casa!" },
            Demorou = new[] { "Rede boa, essa. Vou tirar um cochilo.", "Se for demorar, peço uma rodada. Hehe." } } },

        { "Satoru Gojo", new Pegada { Jeito = "lotus", Onde = new Point(224, 168), Torto = -10, Solta = 0.4, Pano = "#232A4C", De = new Point(7, -46), Ate = new Point(19, -22), Cara = Sapeca, CaraSacode = Feliz, CaraDemora = Normal,
            Pegou = new[] { "Olha direito. Você não está encostando em mim~", "Pela gola? Eu merecia um trono, no mínimo.", "Entre o seu mouse e eu, existe um infinito." },
            Sacudiu = new[] { "Sacode mais~ O cabelo já era assim.", "Relaxa. Quem vai enjoar é você." },
            Demorou = new[] { "Que transporte bom. Me leva na loja de doce?", "Ainda segurando? Eu nem comecei a pesar~" } } },

        { "Mahito", new Pegada { Jeito = "boneco", Onde = new Point(212, 62), Torto = -10, Solta = 0.45, Cara = Encantado, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Ai! Hehe. Puxa mais! Quero ver se estica!", "Cabelo também é alma, sabia? Puxa de novo!", "A sua mão tem alma. Faz cócega~" },
            Sacudiu = new[] { "Hehehe! Mistura tudo! Onde foi parar o braço?", "Mais rápido! Quero virar vitamina!" },
            Demorou = new[] { "Já cansou? Eu ainda nem mudei de forma.", "Que tédio... Vamos trocar? Eu seguro você~" } } },

        { "Sam", new Pegada { Jeito = "calma", Onde = new Point(220, 192), Torto = -24, Pano = "#2E2A35", De = new Point(9, -44), Ate = new Point(19, -12), Cara = Normal, CaraSacode = Surpreso, CaraDemora = Feliz,
            Pegou = new[] { "Eu sabia que você vinha. É sempre nesta hora.", "Cuidado com o casaco. A rosa está presa nele.", "De novo pela gola? Ontem foi igual." },
            Sacudiu = new[] { "Isto é novo! Nas outras sextas você não sacudia!", "Desta parte eu não lembrava!" },
            Demorou = new[] { "Fica mais um pouco. Este momento é bom.", "Daqui de cima, o dia parece outro." } } },

        { "Billie Eilish", new Pegada { Jeito = "gato", Onde = new Point(206, 156), Torto = -24, Pano = "#29262F", De = new Point(-4, -47), Ate = new Point(25, 2), Cara = Normal, CaraSacode = Tonto, CaraDemora = Fechado,
            Pegou = new[] { "Tá. Virei gato.", "Puxa à vontade. A camiseta é enorme. Duh.", "Eu estava bem ali, quieta." },
            Sacudiu = new[] { "Ei. Devagar. Eu acabei de acordar.", "Tá, agora eu estou tonta. Parabéns." },
            Demorou = new[] { "Boa noite.", "Dá para dormir aqui. Não me solta." } } },

        { "Tony Stark", new Pegada { Jeito = "bancada", Onde = new Point(200, 178), Torto = -18, Pano = "#26262E", De = new Point(5, -46), Ate = new Point(20, -16), Objeto = Personagem.Chave, Cara = Surpreso, CaraSacode = Tonto, CaraDemora = Sapeca,
            Pegou = new[] { "Ei, a malha! Deixa o gênio na mesa, por favor.", "Não gosto que me entreguem coisas. Nem que me levem.", "Interessante. Que motor tem essa mão?" },
            Sacudiu = new[] { "Eu já tenho café demais me sacudindo por dentro!", "Anotado: instalar cinto de segurança em mim!" },
            Demorou = new[] { "Já calculei três jeitos de descer. Dois doem.", "Enquanto isso, projeto um guindaste melhor." } } },

        { "Ashley", new Pegada { Jeito = "debate", Onde = new Point(220, 204), Torto = -30, Pano = "#D26C2A", De = new Point(11, -42), Ate = new Point(18, -6), Objeto = Personagem.Lampiao, Cara = Susto, CaraSacode = Susto, CaraDemora = Surpreso,
            Pegou = new[] { "LEOOON! Tem uma mão me levando!", "Eu sei andar sozinha! ...Não solta, não solta!", "O blazer, não! Socorro!" },
            Sacudiu = new[] { "PARA, PARA, PARA! O lampião vai apagar!", "Cuidado! Eu vou gritar! JÁ ESTOU GRITANDO!" },
            Demorou = new[] { "Tá... a vista é bonita. Mas não me deixa aqui!", "Leon? Pode demorar. Acho que me acostumei." } } },

        { "Olivia Rodrigo", new Pegada { Jeito = "drama", Onde = new Point(206, 146), Torto = -20, Pano = "#CDB2EE", NaMao = true, PorCima = true, Objeto = Personagem.Megafone, Cara = Susto, CaraSacode = Tonto, CaraDemora = Encantado,
            Pegou = new[] { "A minha manga! É felpuda, ela estica!", "Ser levada pela manga? Bad idea, right?", "Que vergonha! Me pega pelo lado bom, pelo menos!" },
            Sacudiu = new[] { "Isto não estava na coreografia!", "Fiquei tonta por sua causa! Good 4 u!" },
            Demorou = new[] { "Já escrevi duas estrofes aqui em cima.", "Se for demorar, alguém traz o meu diário?" } } },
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
