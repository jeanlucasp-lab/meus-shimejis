using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Tela = Personagem.Tela;

// O que cada um faz quando é jogado: a pose no ar, a chegada e o que diz depois.
public class Queda
{
    public Passo NoAr;
    public Passo[] Chao = new Passo[0]; // vazio para quem voa: ele paira e fala lá do alto
    public string[] Falas;
    public int Quiques; // quantas vezes quica
    public double Volta = 0.2, Teto = double.PositiveInfinity, Amassa = 1; // força do quique; velocidade máxima da queda; quanto o corpo sente o chão
}

public static partial class Roteiro
{
    public static readonly Dictionary<string, Queda> Quedas = new Dictionary<string, Queda>
    {
        { "Homem de Ferro", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Caindo, Cara = Normal },
            Falas = new[] { "Estabilizadores ligados. Era tudo parte do teste.", "Sexta-feira, anota: fui arremessado. Sem autorização.", "Eu já ia voar mesmo. Você só adiantou a agenda." } } },

        { "Capitão América", new Queda { Quiques = 3, Volta = 0.42,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "escudo", Cara = Bravo, Fundo = NoEscudo },
            Chao = new[] {
                new Passo { Pose = Estado.Mania, Gesto = "escudo", Cara = Feliz, Fundo = NoEscudo, Dura = 0.6 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Dura = 3 } },
            Falas = new[] { "Pouso controlado, soldado. O escudo fez a parte dele.", "Já saltei de avião sem paraquedas. Este foi o fácil.", "Missão cumprida. Da próxima vez, avise a equipe." } } },

        { "Thor", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Feliz },
            Falas = new[] { "HA! Achas que uma queda derruba o deus do trovão?", "Belo arremesso, guerreiro! OUTRA VEZ!", "O Mjolnir sempre vem quando eu chamo!" } } },

        { "Leon", new Queda {
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "enrola", Cara = Bravo },
            Chao = new[] {
                new Passo { Pose = Estado.Mania, Gesto = "enrola", Cara = Fechado, Anda = 210, Rola = s => 360 * Math.Min(1, s / 0.62), Dura = 0.66 },
                new Passo { Pose = Estado.Mania, Gesto = "mira", Cara = Bravo, Objeto = Personagem.Lanterna, Dura = 3 } },
            Falas = new[] { "Limpo.", "Já caí de helicóptero. Isso foi um degrau.", "Da próxima vez, eu uso a escada." } } },

        { "Johnny Silverhand", new Queda {
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "estrela", Cara = Sapeca },
            Chao = new[] { new Passo { Pose = Estado.Mania, Gesto = "toca", Cara = Bravo, Objeto = Personagem.Guitarra, Fundo = Holofotes, Dura = 3.6 } },
            Falas = new[] { "Isso não foi queda. Foi entrada de palco.", "Pulei na plateia. Ninguém segurou. Clássico.", "Mais alto, samurai. O som e o arremesso." } } },

        { "Harry Potter", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Caindo, Cara = Surpreso },
            Falas = new[] { "Ufa! A vassoura chegou a tempo.", "Já caí de mais alto. No quadribol, com chuva.", "Dava para avisar antes, né?" } } },

        { "Meliodas", new Queda { Amassa = 0.3,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "folga", Cara = Normal },
            Chao = new[] { new Passo { Pose = Estado.Parado, Cara = Feliz, Dura = 3 } },
            Falas = new[] { "Opa, cheguei! Hehe.", "Que vista boa lá de cima. Dava para ver a taverna!", "Caí? Nem reparei. Hehe." } } },

        { "Satoru Gojo", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Voando, Cara = Normal },
            Falas = new[] { "O chão tenta, tenta... e nunca me alcança.", "Relaxa~ Entre mim e o chão existe o infinito.", "Só isso? Que arremesso fraquinho." } } },

        { "Mahito", new Queda {
            NoAr = new Passo { Pose = Estado.Caindo, Cara = Encantado },
            Chao = new[] {
                new Passo { Pose = Estado.Mania, Gesto = "gelatina", Cara = Feliz, Dura = 1.4 },
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Dura = 3 } },
            Falas = new[] { "De novo! De novo! Quero virar panqueca outra vez!", "Que forma engraçada. Será que humano também estica?", "Hehehe. O chão tem alma? Acho que ouvi alguma coisa." } } },

        { "Sam", new Queda {
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "senta", Cara = Normal, Fundo = (t, s) => Almofada(t, 0) },
            Chao = new[] { new Passo { Pose = Estado.Mania, Gesto = "senta", Cara = Sapeca, Fundo = (t, s) => Almofada(t, Math.Exp(-s * 5) * Math.Cos(s * 16)), Dura = 3.4 } },
            Falas = new[] { "Eu sabia. Por isso já deixei a almofada aqui.", "De novo... Nesta parte eu sempre caio.", "Hoje eu lembrei de trazer a almofada." } } },

        { "Billie Eilish", new Queda { Teto = 230,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "casaco", Cara = Normal, Fundo = (t, s) => Paraquedas(t, s / 0.3) },
            Chao = new[] {
                new Passo { Pose = Estado.Mania, Gesto = "casaco", Cara = Fechado, Fundo = (t, s) => Paraquedas(t, 1 - s / 0.35), Dura = 0.4 },
                new Passo { Pose = Estado.Parado, Cara = Normal, Dura = 3 } },
            Falas = new[] { "É por isso que eu uso roupa larga. Duh.", "Pouso macio. Nem perdi o sono.", "Tá, foi até tranquilo. Não faz de novo." } } },

        { "Tony Stark", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "calcula", Cara = Fechado, Fundo = Trajeto },
            Chao = new[] {
                new Passo { Pose = Estado.Caiu, Cara = Tonto, Dura = 0.9 },
                new Passo { Pose = Estado.Mania, Gesto = "fala", Cara = Sapeca, Dura = 3.2 } },
            Falas = new[] { "Errei a conta por dois centímetros. O chão é que se mexeu.", "Sem a armadura dói mais. Dado coletado.", "Queda livre, sem orçamento aprovado. Preciso de um café." } } },

        { "Ashley", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "assusta", Cara = Susto },
            Chao = new[] {
                new Passo { Pose = Estado.Caiu, Cara = Tonto, Dura = 0.9 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Surpreso, Objeto = Personagem.Lampiao, Dura = 3.2 } },
            Falas = new[] { "LEOOON! ...Ah. O chão me pegou primeiro.", "O lampião não quebrou! Eu também não!", "Avisa antes de jogar! Eu aviso antes de gritar!" } } },
        { "Olivia Rodrigo", new Queda { Quiques = 1,
            NoAr = new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Susto, Objeto = Personagem.Megafone },
            Chao = new[] {
                new Passo { Pose = Estado.Caiu, Cara = Tonto, Fundo = (t, s) => Buraco(t, s), Dura = 1 },
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Encantado, Objeto = Personagem.Megafone, Palco = Berro, Dura = 3 } },
            Falas = new[] { "Às vezes tem um buraco no palco. Acontece.", "Caí no meio do refrão. E terminei o refrão.", "Este tombo já virou a faixa dois!" } } },
    };

    // O escudo deitado, embaixo dos pés.
    static void NoEscudo(Tela t, double s)
    {
        t.Forma("M80,278 C84,291 166,291 170,278 Z", "#8E1F28", 2);
        t.Em(new Matrix(1.12, 0, 0, 0.2, 125, 278), () => { t.Bola(0, 0, 40, "#C8303B"); t.Bola(0, 0, 31, "#EDEFF3", 1.1); t.Bola(0, 0, 22, "#C8303B", 1.1); t.Bola(0, 0, 14, "#2E62AE", 1.1); });
    }

    // A conta da queda, em luz: a curva, o alvo e o ângulo.
    static void Trajeto(Tela t, double s)
    {
        double q = Math.Min(1, s * 3);
        for (int i = 0; i < 9 * q; i++) { double k = i / 8.0; double x = 6 + k * 40, y = 84 + k * k * 166; t.Oval(x, y, 5.4, 5.4, Tela.Cor("#1B7FB4")); t.Oval(x, y, 3.6, 3.6, Tela.Cor("#B8F4FF")); }
        foreach (double r in new[] { 22.0, 12 }) t.Dc.DrawEllipse(null, Tela.Caneta("#1B7FB4", 3), new Point(50, 268), r, r * 0.4);
        t.Dc.DrawEllipse(null, Tela.Caneta("#1B7FB4", 3), new Point(216, 150), 25, 25);
        Em(t, 216, 150, s * 90, 1.15, () => { t.Linha("M0,0 L0,-19 M0,0 L11,7", "#1B7FB4", 2.2); t.Bola(0, 0, 3, "#8DECFF", 1.2); });
    }

    static void Almofada(Tela t, double amassa)
    {
        t.Em(new Matrix(2.7 + amassa * 0.3, 0, 0, 1.3 - amassa * 0.4, 128, 274 + amassa * 4), () => Coisas["almofada"](t, 0));
    }

    static void Holofotes(Tela t, double s)
    {
        double a = Math.Sin(s * 2.4) * 16, luz = Math.Min(1, s * 4);
        t.Dc.PushOpacity(luz);
        t.Lisa(G("M30,-6 L44,-6 L{0:0.#},289 L{1:0.#},289 Z", 168 + a, 84 + a), "#48FFE27A"); t.Lisa(G("M206,-6 L220,-6 L{0:0.#},289 L{1:0.#},289 Z", 166 - a, 82 - a), "#48FF5C6E");
        t.Dc.Pop();
    }

    // A camiseta enorme abre por cima da cabeça, com as mangas presas nas mãos.
    static void Paraquedas(Tela t, double abre)
    {
        abre = Boneco.Suave(abre);
        if (abre <= 0) return;
        t.Em(new Matrix(0.25 + 0.75 * abre, 0, 0, abre, 125 - 125 * (0.25 + 0.75 * abre), 180 - 180 * abre), () =>
        {
            t.Forma("M36,74 C34,104 52,140 76,180 L88,176 C74,142 62,108 62,76 Z M214,74 C216,104 198,140 174,180 L162,176 C176,142 188,108 188,76 Z", "#1B1A20", 2);
            t.Linha("M70,168 L83,164 M180,168 L167,164", "#7ED63C", 3);
            const string pano = "M28,80 C26,34 70,8 125,8 C180,8 224,34 222,80 C208,68 190,68 176,80 C160,68 140,68 125,78 C110,68 90,68 74,80 C60,68 42,68 28,80 Z";
            t.Lisa(pano, "#1B1A20");
            t.Dentro(pano, d => { d.Lisa("M20,52 C60,34 190,34 230,52 L230,64 C190,46 60,46 20,64 Z", "#7ED63C"); d.Linha("M74,80 C76,50 96,22 125,8 M176,80 C174,50 154,22 125,8 M125,78 L125,8", "#45434E", 1.6); });
            t.Banho(Personagem.Tela.Ler(pano), Personagem.Luz("#1B1A20")); t.Contorno(Personagem.Tela.Ler(pano), 2.4);
        });
    }
}
