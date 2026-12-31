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
            Saiu = new[] { "Jarvis, me veste. Com carinho, da outra vez beliscou.", "Acabou o café. Vou de lata mesmo.", "Já volto. Não mexe em nada. Em NADA." },
            Chegou = new[] { "Ufa. Pescoço, que saudade de você.", "Voltei. Cadê minha caneca? Quem lavou minha caneca?!", "Ar fresco! ...Pera, esse cheiro sou eu?" } } },
        { "Homem de Ferro", new Troca {
            Sai = new Passo { Pose = Estado.Mania, Gesto = "levanta", Cara = Personagem.Normal, Palco = (t, s) => Lampejo(t, 1 - Math.Max(0, s - 2.4) / 0.4), Dura = 2.8 },
            Chega = new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Personagem.Sapeca, Palco = (t, s) => Lampejo(t, s / 0.6), Dura = 3 },
            Saiu = new[] { "Três por cento de bateria. É, eu também tô assim.", "Chega de lata. Tá um forno aqui dentro, sério.", "Pausa. Tem uma coceira no nariz há duas horas." },
            Chegou = new[] { "Três segundos cravados. Pode cronometrar, eu espero.", "Pronto. Agora sim eu tô apresentável.", "Sentiram minha falta? Nem responde, eu sei." } } }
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
            Boa = new[] { "Virar a noite é coisa minha, campeão. Cama. Anda.", "Sexta-feira, apaga a luz na cara dele. Com jeitinho." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", null, Fogos) },
            Focos = new[] { "{0} focos? Tá, admito: tô levemente impressionado.", "{0}! Solta os fogos! Eu pago. Eu sempre pago." },
            Pulou = new[] { "Pulou a pausa? Ei, esse defeito é meu. Devolve.", "De novo? Campeão, até o reator pede arrego." } } },

        { "Capitão América", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Acenando, Normal, 4) },
            Boa = new[] { "Luz apagada, soldado! No quartel já era silêncio.", "Dormi setenta anos e ainda acho pouco. Já pra cama, filho." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", (t, s) => Personagem.Escudo(t, 20), Estrelinhas) },
            Focos = new[] { "{0} missões! Que coisa mais batuta, filho.", "{0} focos! Se eu tivesse uma medalha aqui, era sua." },
            Pulou = new[] { "Filho, até tanque para pra abastecer. Senta aí.", "De novo sem pausa? Ora, essa mocidade..." } } },

        { "Thor", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 2.2, "levanta", null, Trovao), P(Estado.Acenando, Feliz, 4) },
            Boa = new[] { "UAAAH! Perdão. Foi um bocejo. Derrubei alguma coisa?", "DORME, criatura! Até o trovão põe pijama!" },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.CanecaAtras, Confete) },
            Focos = new[] { "{0} BATALHAS! Matem um boi! ...Tá, peçam uma pizza!", "{0} FOCOS! Vou contar isso pro meu pai! Ele vai CHORAR!" },
            Pulou = new[] { "SENTA, cabeça de bigorna! O corpo não é de ferro!", "DE NOVO?! E o LANCHE?! Quem vive sem LANCHE?!" } } },

        { "Leon", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.2, "boceja"), P(Estado.Mania, Normal, 4, "brinda", Cafe) },
            Boa = new[] { "Vai dormir, cara. Essa hora só tem coisa ruim acordada.", "Ouviu esse barulho? Não? Ótimo. Cama." },
            Festa = new[] { P(Estado.Parado, Fechado, 0.9), P(Estado.Acenando, Sapeca, 4) },
            Focos = new[] { "{0} hoje. Nada mau, novato.", "{0} e nenhum arranhão. Me ensina?" },
            Pulou = new[] { "Sem pausa. Beleza. Eu também achava que aguentava.", "De novo? Tá. Mas eu não carrego você no colo." } } },

        { "Johnny Silverhand", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.6), P(Estado.Sentado, Sapeca, 4) },
            Boa = new[] { "A noite é minha, samurai. Vai babar no travesseiro.", "Olha essa cara. Zumbi de escritório. Desliga essa joça." },
            Festa = new[] { P(Estado.Mania, Bravo, 4.6, "toca", Personagem.Guitarra, null, Holofotes) },
            Focos = new[] { "{0}?! Caramba. Tá, essa rodada eu pago. Mentira.", "{0} hoje. Mandou bem. Não me faz repetir." },
            Pulou = new[] { "Trampando na pausa? Teu chefe agradece, otário.", "De novo? Que saco. Vira logo o crachá da firma." } } },

        { "Harry Potter", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Mania, Surpreso, 4, "aponta", Personagem.Varinha, Lumos) },
            Boa = new[] { "Lumos. Caramba, já é essa hora?! Corre pra cama!", "Shhh! Se o zelador pega a gente, tô ferrado. DE NOVO." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "aponta", Personagem.Varinha, Fogos) },
            Focos = new[] { "{0}?! Caramba! Cinquenta pontos! Cem! Sei lá, todos!", "{0} hoje? A Hermione ia te pedir o caderno emprestado." },
            Pulou = new[] { "Putz, pulou a pausa? Quem faz isso é a Hermione.", "De novo? Vou contar pra Hermione. Não, pera, ela ia gostar." }, CaraPulou = Surpreso } },

        { "Meliodas", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "levanta"), P(Estado.Deitado, Feliz, 4) },
            Boa = new[] { "Fechou, freguês! Vai dormir que eu viro as cadeiras. Hehe.", "Ouviu o ronco? É o Hawk. Falta o seu. Hehe." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.CanecaAtras, Confete) },
            Focos = new[] { "{0}! Opa, desce uma rodada! De suco. Hehe.", "{0} hoje? Que fome, hein, freguês! Hehe." },
            Pulou = new[] { "Opa, e a aguinha? Nem um golinho? Hehe.", "De novo? O Hawk já tá de olho no teu lanche, hein." }, CaraPulou = Surpreso } },

        { "Satoru Gojo", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.6, "boceja"), P(Estado.Acenando, Sapeca, 4) },
            Boa = new[] { "Vai naná, vai. Seu professor cuida do universo~", "Ai, ai... olheira não combina com aluno meu. Cama!" },
            Festa = new[] { P(Estado.Mania, Feliz, 2, "danca", null, Confete), P(Estado.Mania, Mastiga, 4, "come", Mochi, Confete) },
            Focos = new[] { "{0}? Olha só, puxou o professor. Me dá um doce?", "{0} hoje! Que orgulho... de mim. Ensino bem demais~" },
            Pulou = new[] { "Sem recreio? Que horror. Eu só dou aula pelo recreio.", "De novo? Ai, tadinho. Alguém dá um mochi pra ele." }, CaraPulou = Sapeca } },

        { "Mahito", new Dia {
            Noite = new[] { new Passo { Pose = Estado.Parado, Cara = Boceja, Molenga = true, Dura = 2 }, P(Estado.Acenando, Encantado, 4) },
            Boa = new[] { "Dorme, vai! Quero ver a careta que você faz. Hihi.", "Uaaah... ué, minha boca não fecha. Ah! Fechou." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "danca", null, Confete) },
            Focos = new[] { "{0}! Aaah, você ficou todo brilhoso! Que fofo!", "{0}?! Vocês fazem isso por GOSTO? Que bicho esquisito!" },
            Pulou = new[] { "Hmmm? Não vai parar? Vai rasgar, hein. Eu olho!", "De novo! Estica mais! Quero ver onde isso arrebenta!" }, CaraPulou = Encantado } },

        { "Sam", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Sentado, Normal, 4) },
            Boa = new[] { "Ai, para, já tá tarde. Amanhã tem mais. Espero.", "Tá, spoiler: você dorme agora e acorda melhor." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "brinda", Personagem.Rosa, Coracoes) },
            Focos = new[] { "{0} focos! Tá, esse dia eu repetiria.", "{0} hoje? Para! Toma, essa rosa é sua." },
            Pulou = new[] { "Ei. Essa pausa não volta, tá? Vai por mim.", "De novo? Tipo... e você? Quem cuida de você?" }, CaraPulou = Surpreso } },

        { "Billie Eilish", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "boceja"), P(Estado.Deitado, Fechado, 4) },
            Boa = new[] { "Tá tarde. Cama. Nem discute.", "Até a aranha já dormiu. E ela é da noite." },
            Festa = new[] { P(Estado.Mania, Normal, 4.6, "ergue", null, NotaDez) },
            Focos = new[] { "{0}. Tá. Isso foi muito legal. Não vou repetir.", "{0}? Que bizarro. Parabéns, eu acho." },
            Pulou = new[] { "Pulou a pausa? Que preguiça de você.", "De novo. Tá. Bebe uma água, pelo menos." }, CaraPulou = Fechado } },

        { "Tony Stark", new Dia {
            Noite = new[] { P(Estado.Mania, Boceja, 1.8, "boceja"), P(Estado.Parado, Sapeca, 4, null, null, Reator, Abajur) },
            Boa = new[] { "Não bocejei. Isso foi... ventilação. Vai dormir.", "Um de nós precisa dormir. Votei em você. Ganhei." },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.TrofeuDeLuz, Estrelinhas) },
            Focos = new[] { "{0} focos. Fiz um troféu. É de luz. Não encosta. Encostou.", "{0} hoje? Ficou bom. Odeio admitir. Não anota isso." },
            Pulou = new[] { "Pulou a pausa. Tá, olha pra mim. Quer acabar ASSIM?", "De novo? Dum-E, busca. Com jeito. Dum-E, COM JEITO!" }, CaraPulou = Surpreso } },

        { "Ashley", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Mania, Normal, 4, "ergue", Personagem.Lampiao) },
            Boa = new[] { "Dorme, vai. A luz fica acesa. É por você! ...É por mim.", "Eu vigio! Tá, vigio de olho fechado. Mas vigio!" },
            Festa = new[] { P(Estado.Mania, Feliz, 4.6, "ergue", Personagem.Lampiao, Confete) },
            Focos = new[] { "{0}! Gente! {0}! E ninguém precisou ser resgatado!", "{0} hoje?! Ai, meu Deus, eu tô gritando de orgulho!" },
            Pulou = new[] { "Sem pausa? Pera, pera, respira! Eu respiro com você!", "DE NOVO?! Chega. Vou chamar o Leon. LEEEON!" }, CaraPulou = Surpreso } },
        { "Olivia Rodrigo", new Dia {
            Noite = new[] { P(Estado.Sentado, Boceja, 1.8), P(Estado.Lendo, Normal, 4.4) },
            Boa = new[] { "Duas da manhã, a gente sensível... Bad idea, right? CAMA!", "Gente do céu, olha a hora. Dorme que eu sofro por dois." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "canta", Personagem.Megafone, Confete) },
            Focos = new[] { "{0}! Good 4 u! Não, juro, sem ironia dessa vez!", "{0} hoje?! Eu tô PASSADA! Vou fazer um cartaz!" },
            Pulou = new[] { "Sem pausa? Bad idea, right? ...RIGHT?! Me responde!", "De novo? Tô ótima. Não tô brava. TÔ ÓTIMA." }, CaraPulou = Bravo } },
        { "1155 do ET", new Dia {
            Noite = new[] { P(Estado.Parado, Boceja, 1.8), P(Estado.Mania, Normal, 4.4, "toque", null, (t, s) => Sucata(t, 12, 289, s, s < 2.2 ? 1 : 0)) },
            Boa = new[] { "Duas da manhã. Desliga direito, não puxa da tomada!", "Vai dormir. Até servidor reinicia de vez em quando." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "ergue", Personagem.PlacaDeVideo, Confete) },
            Focos = new[] { "{0} focos sem travar! Liso, liso, liso!", "{0} hoje! Isso é overclock de gente!" },
            Pulou = new[] { "Sem pausa o chip derrete. O chip é você.", "De novo sem resfriar? Tô sentindo cheiro de queimado." }, CaraPulou = Surpreso } },
        { "Ana Jords", new Dia {
            Noite = new[] { P(Estado.Parado, Boceja, 1.8), P(Estado.Mania, Normal, 1.3, "joga", null, Foge), P(Estado.Acenando, Fechado, 3.2) },
            Boa = new[] { "Sono é o hábito número um, tá? Vai pra cama.", "Bom, o dia acabou. O que sobrou vai pra lista de amanhã." },
            Festa = new[] { P(Estado.Mania, Encantado, 4.6, "levanta", null, Juntos(NaLista(3), Confete)) },
            Focos = new[] { "{0} focos! Você passou 99% das pessoas, tá?", "{0} riscados da lista. Isso é constância, né?" },
            Pulou = new[] { "A pausa também é item da lista, tá?", "Pular a pausa é força bruta. Não é sobre isso." }, CaraPulou = Fechado } },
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
