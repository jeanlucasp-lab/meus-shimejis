using System;
using System.Collections.Generic;
using System.Windows.Media;
using Tela = Personagem.Tela;

// Como cada um reage ao dia de quem estuda: o sono de noite, a comemoração de vários focos e a pausa pulada.
public class Dia
{
    public Passo[] Noite, Festa; // a fala sai no último passo
    public string[] Boa, Focos, Pulou; // Focos: {0} é quantos já foram hoje; Pulou: a primeira do dia e as seguintes
    public int CaraPulou = Personagem.Bravo;
}

// A armadura do Tony: a cena de quem sai e a de quem chega no lugar.
public class Troca
{
    public Passo Sai, Chega;
    public string[] Saiu, Chegou;
}

public static partial class Roteiro
{
    public static readonly Dictionary<string, Troca> Trocas = new Dictionary<string, Troca>
    {
        { "Tony Stark", new Troca {
            Sai = new Passo { Pose = Estado.Mania, Gesto = "levanta", Cara = Personagem.Sapeca, Palco = (t, s) => { Pecas(t, s, true); Lampejo(t, 1 - Math.Max(0, s - 2.6) / 0.4); }, Dura = 3 },
            Chega = new Passo { Pose = Estado.Acenando, Cara = Personagem.Feliz, Palco = (t, s) => { Pecas(t, s, false); Lampejo(t, s / 0.6); }, Dura = 3.2 },
            Saiu = new[] { "Jarvis, a armadura. Com freio, desta vez.", "Acabou o café. Hora de trabalhar de uniforme.", "Já volto. Aliás, já vou voando." },
            Chegou = new[] { "Ufa. Agora dá para tomar um café.", "De volta à oficina. Alguém viu a minha caneca?", "Sem o capacete eu penso melhor. E respiro também." } } },
        { "Homem de Ferro", new Troca {
            Sai = new Passo { Pose = Estado.Mania, Gesto = "levanta", Cara = Personagem.Normal, Palco = (t, s) => Lampejo(t, 1 - Math.Max(0, s - 2.4) / 0.4), Dura = 2.8 },
            Chega = new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Personagem.Sapeca, Palco = (t, s) => Lampejo(t, s / 0.6), Dura = 3 },
            Saiu = new[] { "Bateria em três por cento. Vou descer para a oficina.", "Chega de lata por hoje. Está quente aqui dentro.", "Pausa técnica. Até herói precisa coçar o nariz." },
            Chegou = new[] { "Vestido em três segundos. Recorde meu, claro.", "Agora, sim: gênio à prova de bala.", "Sentiram falta do brilho? Eu senti." } } }
    };

    // As peças da armadura: chegam uma por uma e encaixam, ou se soltam e vão embora.
    static void Pecas(Tela t, double s, bool chega)
    {
        double[][] onde = { new[] { 112.0, 282, -150, 60 }, new[] { 142.0, 282, 170, 70 }, new[] { 125.0, 226, -190, -40 }, new[] { 82.0, 180, -170, -110 }, new[] { 170.0, 180, 180, -90 }, new[] { 126.0, 128, 20, -230 } };
        for (int i = 0; i < onde.Length; i++)
        {
            double q = Math.Max(0, Math.Min(1, (s - i * 0.34) / 0.7)); if (!chega) q = 1 - Math.Max(0, Math.Min(1, (s - i * 0.08) / 0.9));
            if (q <= 0) continue;
            double longe = (1 - q) * (1 - q); int n = i;
            t.Dc.PushOpacity(Math.Min(1, q * 3));
            Em(t, onde[i][0] + onde[i][2] * longe, onde[i][1] + onde[i][3] * longe, (i % 2 * 2 - 1) * 200 * longe, 1, () =>
            {
                if (q < 1) t.Brilho(0, 0, 26, "#6FE4FF", 0.8);
                if (n < 2) { t.Forma("M-11,-16 L9,-16 L10,8 L-15,8 C-16,2 -12,-2 -11,-16 Z", "#C8202B"); t.Forma("M-11,-9 L9,-9 L9,-4 L-11,-4 Z", "#F0B93A", 1.4); }
                else if (n == 2) { t.Forma("M-21,-24 C-10,-30 10,-30 21,-24 L22,8 C10,26 -10,26 -22,8 Z", "#C8202B"); t.Forma("M-10,8 L10,8 L8,20 L-8,20 Z", "#F0B93A", 1.4); t.Bola(1, -5, 7, "#CFF6FF", 1.8); }
                else if (n < 5) { t.Forma("M-9,-12 C-9,-18 9,-18 9,-12 L8,14 L-8,14 Z", "#C8202B"); t.Forma("M-8,6 L8,6 L8,14 L-8,14 Z", "#F0B93A", 1.4); t.Bola(0, -5, 4, "#E9FDFF", 1.4); }
                else
                {
                    t.Forma("M-66,2 C-68,-46 -40,-78 2,-78 C44,-78 68,-46 66,2 C66,20 60,38 50,50 L26,69 L-26,69 L-50,50 C-60,38 -66,20 -66,2 Z", "#C8202B"); t.Lisa("M-46,-34 C-38,-56 -22,-66 -4,-69 C-20,-58 -30,-46 -34,-32 Z", "#E8636B");
                    t.Forma("M-50,-4 L-34,-34 L-16,-40 L-9,-22 L9,-22 L16,-40 L34,-34 L50,-4 L44,34 L22,57 L-22,57 L-44,34 Z", "#F0B93A"); t.Forma("M-43,2 L-11,10 L-14,21 L-38,17 Z M43,2 L11,10 L14,21 L38,17 Z", "#FFFFFF", 1.8); t.Linha("M-14,43 L14,43 M-33,30 L-24,50 M33,30 L24,50", "#8A5A1C", 2);
                }
            });
            t.Dc.Pop();
        }
    }

    // O clarão que esconde a troca: 0 é todo branco; 1, nada.
    static void Lampejo(Tela t, double q) { if (q < 1) { t.Dc.PushOpacity(1 - Math.Max(0, q)); foreach (double r in new[] { 175.0, 130, 100 }) t.Clarao(125, 180, r, "#FFFFFF", Boneco.Janela); t.Dc.Pop(); } }

    static Passo P(Estado pose, int cara, double dura, string gesto = null, Action<Tela, double> objeto = null, Action<Tela, double> palco = null, Action<Tela, double> fundo = null)
    {
        return new Passo { Pose = pose, Cara = cara, Dura = dura, Gesto = gesto, Objeto = objeto, Palco = palco, Fundo = fundo };
    }

    static readonly int Boceja = Personagem.Boceja;

    public static readonly Dictionary<string, Dia> Dias = new Dictionary<string, Dia>
    {
        { "Homem de Ferro", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "levanta"), P(Estado.Mania, Sapeca, 4, "brinda", Cafe) },
            Boa = new[] { "Virar a noite é hobby de gênio. Você, vai dormir.", "Sexta-feira, apaga a luz de quem ainda está estudando." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", null, Fogos) },
            Focos = new[] { "{0} focos hoje. Quase no meu ritmo. Quase.", "{0} focos! Os fogos são por minha conta." },
            Pulou = new[] { "Pular a pausa? Isso é defeito meu. Não copia.", "Outra vez? Até o reator precisa esfriar." } } },

        { "Capitão América", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Acenando, Normal, 4) },
            Boa = new[] { "Toque de recolher, soldado. Descansar também é dever.", "Eu dormi setenta anos. Você precisa só de oito horas." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", (t, s) => Personagem.Escudo(t, 20), Estrelinhas) },
            Focos = new[] { "{0} missões cumpridas hoje. Orgulho da equipe.", "{0} focos, sem desistir. É assim que se faz." },
            Pulou = new[] { "Soldado que não descansa não dura. Pense nisso.", "De novo sem pausa? Vou ter que fazer um relatório." } } },

        { "Thor", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 2.2, "levanta", null, Trovao), P(Estado.Acenando, Feliz, 4) },
            Boa = new[] { "Perdão pelo trovão. Eu BOCEJEI. Vai dormir, guerreiro!", "Até o trovão dorme! AMANHÃ tem mais batalha!" },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.Caneca, Confete) },
            Focos = new[] { "{0} batalhas vencidas HOJE! Tragam o banquete!", "{0} focos! És digno, guerreiro! DIGNO!" },
            Pulou = new[] { "Guerreiro também SENTA, sabias?", "DE NOVO?! Nem em Asgard se luta sem lanche!" } } },

        { "Leon", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.2, "boceja"), P(Estado.Mania, Normal, 4, "brinda", Cafe) },
            Boa = new[] { "Turno da noite é comigo. Você, vai dormir.", "Nada de bom acontece a esta hora. Confia." },
            Festa = new[] { P(Estado.Parado, Fechado, 0.9), P(Estado.Acenando, Sapeca, 4) },
            Focos = new[] { "{0} áreas limpas hoje. Bom trabalho.", "{0} focos. Sem nenhum arranhão. Nada mau." },
            Pulou = new[] { "Sem pausa? Já vi isso acabar mal.", "De novo. Depois não reclama da mira." } } },

        { "Johnny Silverhand", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.6), P(Estado.Sentado, Sapeca, 4) },
            Boa = new[] { "A noite é minha, samurai. A sua é na cama.", "Cidade acordada, você caindo de sono. Desliga isso." },
            Festa = new[] { P(Estado.Mania, Bravo, 4.6, "toca", Personagem.Guitarra, null, Holofotes) },
            Focos = new[] { "{0} focos. Esse bis você mereceu, samurai.", "{0} hoje? Isso sim é fazer barulho." },
            Pulou = new[] { "Trabalhar na pausa? Algum patrão agradece.", "De novo? Você virou propaganda de empresa." } } },

        { "Harry Potter", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Mania, Surpreso, 4, "aponta", Personagem.Varinha, Lumos) },
            Boa = new[] { "Lumos. Já passou do toque de recolher.", "Se o zelador pega a gente acordado, já era." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "aponta", Personagem.Varinha, Fogos) },
            Focos = new[] { "{0} focos! Cinquenta pontos para a sua casa!", "{0} hoje? Nem a Hermione no fim do ano!" },
            Pulou = new[] { "Até a Hermione faz pausa. Às vezes.", "De novo? Isso devia dar detenção." }, CaraPulou = Surpreso } },

        { "Meliodas", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "levanta"), P(Estado.Deitado, Feliz, 4) },
            Boa = new[] { "A taverna já fechou. Boa noite! Hehe.", "O Hawk já está roncando. Só falta você." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.Caneca, Confete) },
            Focos = new[] { "{0} focos! Rodada por conta da casa!", "{0} hoje? Que apetite! Hehe." },
            Pulou = new[] { "Ué, nem um golinho de água? Hehe.", "De novo? O Hawk está comendo o seu lanche, hein." }, CaraPulou = Surpreso } },

        { "Satoru Gojo", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Acenando, Sapeca, 4) },
            Boa = new[] { "Até o mais forte dorme. Quer dizer... às vezes~", "Aula encerrada. Dever de casa: dormir." },
            Festa = new[] { P(Estado.Mania, Feliz, 2, "danca", null, Confete), P(Estado.Mania, Mastiga, 4, "come", Mochi, Confete) },
            Focos = new[] { "{0} focos? Tá, isso foi forte. Eu mereço um doce.", "{0} hoje! Eu que ensinei. De nada~" },
            Pulou = new[] { "Sem recreio? Relaxa, eu sou o professor e deixo~", "De novo? Quem não cansa aqui sou eu, hein." }, CaraPulou = Sapeca } },

        { "Mahito", new Dia {
            Noite = new[] { new Passo { Pose = Estado.Parado, Cara = Boceja, Molenga = true, Dura = 2 }, P(Estado.Acenando, Encantado, 4) },
            Boa = new[] { "Dorme logo! Quero ver a sua alma sonhando.", "Abri tanto a boca que quase virei do avesso. Hehehe." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "danca", null, Confete) },
            Focos = new[] { "{0} focos! A sua alma está até brilhando!", "{0}?! Gente é um bicho muito esquisito. Adorei!" },
            Pulou = new[] { "Você não descansa? Será que a alma gasta?", "De novo! Quero ver até onde você estica." }, CaraPulou = Encantado } },

        { "Sam", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Sentado, Normal, 4) },
            Boa = new[] { "Já é tarde. Deixa um pouco para amanhã.", "Eu já vi esta noite. Ela acaba melhor se você dormir." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "brinda", Personagem.Rosa, Coracoes) },
            Focos = new[] { "{0} focos. Este é um dia que vale lembrar.", "{0} hoje... Toma, esta rosa é sua." },
            Pulou = new[] { "Essa pausa não volta. Disso eu entendo.", "De novo? Guarda um tempinho para você." }, CaraPulou = Surpreso } },

        { "Billie Eilish", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "boceja"), P(Estado.Deitado, Fechado, 4) },
            Boa = new[] { "Está muito tarde. Cama. Agora. Duh.", "Até a aranha já dormiu. Vai para a cama." },
            Festa = new[] { P(Estado.Mania, Normal, 4.6, "ergue", null, NotaDez) },
            Focos = new[] { "{0} hoje. Nota dez. É sério.", "{0}? Tá, fiquei impressionada de verdade." },
            Pulou = new[] { "Pulou a pausa? Que jeito estranho de se exibir.", "De novo? Tá. Pelo menos bebe água." }, CaraPulou = Fechado } },

        { "Tony Stark", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "boceja"), P(Estado.Parado, Sapeca, 4, null, null, Reator, Abajur) },
            Boa = new[] { "Não bocejei. Foi o reator. Dorme você, por mim.", "Um de nós dois precisa dormir. Eu voto em você." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.TrofeuDeLuz, Estrelinhas) },
            Focos = new[] { "{0} focos. Fiz um troféu de luz. Não junta pó.", "{0} hoje? Ficou bom. Amanhã a gente faz a versão dois." },
            Pulou = new[] { "Pulou a pausa? Conheço esse defeito. É de fábrica.", "De novo? Vou mandar o Dum-E te buscar." }, CaraPulou = Surpreso } },

        { "Ashley", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Mania, Normal, 4, "ergue", Personagem.Lampiao) },
            Boa = new[] { "A luz eu deixo acesa. Você, vai dormir.", "Eu vigio um pouco. Com medo, mas vigio. Dorme." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.Lampiao, Confete) },
            Focos = new[] { "{0} focos! E nem precisou gritar por ajuda!", "{0} hoje? Você é mais forte do que parece!" },
            Pulou = new[] { "Sem pausa? Até eu paro para respirar. E gritar.", "De novo?! Vou ter que chamar o Leon." }, CaraPulou = Surpreso } },
        { "Olivia Rodrigo", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Lendo, Normal, 4.4) },
            Boa = new[] { "Compor às duas da manhã? Bad idea, right? Dorme.", "Eu fico só até o fim da estrofe. Você, cama." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "canta", Personagem.Megafone, Confete) },
            Focos = new[] { "{0} focos! Good 4 u! E desta vez é sério!", "{0} hoje?! Isso merece um disco inteiro!" },
            Pulou = new[] { "Sem pausa? Bad idea, right? RIGHT?!", "Vai ter música brava sobre essa pausa." }, CaraPulou = Bravo } },
    };

    static void Cafe(Tela t, double s)
    {
        t.Forma("M-9,-12 L9,-12 L7,9 L-7,9 Z", "#F4F1EA", 1.9); t.Lisa("M-8.4,-5 L8.4,-5 L7.6,3 L-7.6,3 Z", "#8A5A3A"); t.Forma("M-10.5,-15 L10.5,-15 L10.5,-11 L-10.5,-11 Z", "#3B2A22", 1.6);
        for (int i = 0; i < 2; i++) { double q = (s * 0.6 + i * 0.5) % 1; t.Dc.PushOpacity(0.7 * (1 - q)); t.Em(-3 + i * 6, -18 - q * 16, 0, 1, () => t.Linha("M0,0 C-3,-3 3,-6 0,-9", "#FFFFFF", 2.2)); t.Dc.Pop(); }
    }

    static readonly string[] CoresDaFesta = { "#FFD23F", "#FF6F8C", "#6FE4FF", "#7ED63C", "#B48CFF" };

    static void Fogos(Tela t, double s)
    {
        for (int i = 0; i < 3; i++)
        {
            double q = (s - i * 0.45) % 1.5 / 1.1, x = i == 0 ? 34 : i == 1 ? 214 : 60, y = i == 0 ? 66 : i == 1 ? 44 : 130;
            if (q < 0 || q > 1) continue;
            string cor = CoresDaFesta[(i + (int)(s / 1.5)) % 5];
            t.Dc.PushOpacity(1 - q * q);
            t.Brilho(x, y, 20 + q * 30, cor, 0.5);
            for (int k = 0; k < 10; k++) { double a = k * Math.PI / 5, r = 40 * Boneco.Suave(q); Personagem.Estrela(t, x + Math.Cos(a) * r, y + Math.Sin(a) * r + q * q * 14, 5.4 - q * 2, k % 2 == 0 ? cor : "#FFFFFF"); }
            t.Dc.Pop();
        }
    }

    static void Confete(Tela t, double s)
    {
        for (int i = 0; i < 22; i++)
        {
            double q = (s * 0.42 + i * 0.618) % 1; int n = i;
            if (s * 0.42 < q) continue; // no começo, só caem os que já saíram do alto
            Em(t, 14 + i * 37 % 224 + Math.Sin(s * 3 + i) * 8, 20 + q * 268, s * 200 + i * 40, 1, () => t.Forma("M-4,-2.4 L4,-2.4 L4,2.4 L-4,2.4 Z", CoresDaFesta[n % 5], 1));
        }
    }

    static void Lumos(Tela t, double s)
    {
        double q = Boneco.Suave(Math.Min(1, s / 0.4));
        t.Brilho(48, 200, (64 + Math.Sin(s * 5) * 4) * q, "#FFF6C8", 0.75); t.Brilho(48, 200, 16 * q, "#FFFFFF");
    }

    static void NotaDez(Tela t, double s) { Placa(t, 181, 143, s, "M-13,-10 L-7,-15 L-7,15 M7,-15 C15,-15 15,15 7,15 C-1,15 -1,-15 7,-15 Z"); }
}
