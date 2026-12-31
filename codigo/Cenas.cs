using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Tela = Personagem.Tela;

// Um pedaço de cena: a pose, a cara, a fala e o que aparece em volta. Na cena todos olham para a esquerda.
public class Passo
{
    public double Dura = 2.5, Anda; // segundos; velocidade para a frente
    public Estado Pose = Estado.Parado;
    public string Gesto, Fala; // o gesto vale quando a pose é Mania
    public int Cara;
    public Action<Tela, double> Objeto, Palco, Fundo; // na mão, na frente e atrás; recebem os segundos desde o começo do passo
    public Estado? Par; // o que a companhia faz; vazio quando ela não está
    public int CaraPar;
    public bool Falha, Molenga, Sozinho; // Molenga: o corpo incha, entorta e afunda; Sozinho: o Fundo desenha o corpo inteiro
    public double Esconde; // abaixo desta altura o corpo não aparece: está atrás de alguma coisa do Palco
    public double Encolhe = 1; // com Esconde: o tamanho do corpo dentro dela
    public Func<double, double> Rola; // graus, rolando para a frente
    public Func<double, double> Carne; // quanto do corpo já virou carne, de 0 a 1
}

// As piadas mais conhecidas de cada personagem.
public static partial class Roteiro
{
    const int Normal = Personagem.Normal, Fechado = Personagem.Fechado, Feliz = Personagem.Feliz, Bravo = Personagem.Bravo, Susto = Personagem.Susto, Sapeca = Personagem.Sapeca, Surpreso = Personagem.Surpreso, Tonto = Personagem.Tonto, Encantado = Personagem.Encantado, Mastiga = Personagem.Mastiga;

    public static readonly Dictionary<string, Passo[][]> Cenas = new Dictionary<string, Passo[][]>
    {
        { "Homem de Ferro", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Bravo, Fala = "E eu... sou... o Homem de Ferro.", Objeto = Joias, Dura = 3 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Fechado, Fala = "*ESTALO*", Objeto = Joias, Palco = Clarao, Dura = 1.2 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Pronto. De nada, universo." } },
            new[] {
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Fala = "Te amo mil milhões.", Palco = Coracoes, Dura = 4 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Bravo, Fala = "Preciso de uma coisa. Agora." },
                new Passo { Pose = Estado.Mania, Gesto = "come", Cara = Mastiga, Fala = "Um cheeseburger.", Objeto = Hamburguer, Dura = 5 } },
            new[] {
                new Passo { Pose = Estado.Heroi, Cara = Sapeca, Fala = "Pouso de herói. Acaba com o joelho.", Palco = Poeira, Dura = 3 } } } },

        { "Capitão América", new[] {
            new[] {
                new Passo { Pose = Estado.Correndo, Cara = Feliz, Fala = "À sua esquerda!", Anda = 270, Dura = 1.6 },
                new Passo { Pose = Estado.Correndo, Cara = Sapeca, Fala = "À sua esquerda!!", Anda = 270, Dura = 1.6 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Cansou? Eu aqueci." } },
            new[] {
                new Passo { Pose = Estado.Caiu, Cara = Tonto, Fala = "Ai...", Palco = Estrelinhas, Dura = 1.6 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Bravo, Fala = "Posso fazer isso o dia todo." , Objeto = (t, s) => { t.Dc.PushTransform(new TranslateTransform(0, -20)); Personagem.Escudo(t, 22); t.Dc.Pop(); }, Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Bravo, Fala = "Ei! Olha a linguagem!" },
                new Passo { Pose = Estado.Vergonha, Cara = Feliz, Fala = "Eles não vão esquecer isso nunca..." , Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Espera..." , Dura = 1.4 },
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Fala = "Eu entendi a referência!", Dura = 3 } } } },

        { "Thor", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "bebe", Cara = Encantado, Fala = "Essa bebida é boa!", Objeto = Personagem.Caneca, Dura = 3 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "MAIS UMA!", Palco = Cacos, Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Bravo, Fala = "Tragam o Thanos!", Objeto = (t, s) => { Personagem.Raios(t, 0, -40, s); Personagem.Martelo(t, 0); }, Palco = Trovao, Dura = 3.5 } },
            new[] {
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Fala = "Eu conheço ele! É um amigo do trabalho!", Dura = 3.5 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Ele é o mais forte, dizem.", Dura = 2.2 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Será que é mesmo?" } } } },

        { "Leon", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Ashley: LEOOON! SOCORRO!", Par = Estado.Correndo, CaraPar = Susto, Dura = 1.5 },
                new Passo { Pose = Estado.Mania, Gesto = "mira", Cara = Bravo, Fala = "Atrás de mim, Ashley!", Objeto = Personagem.Pistola, Palco = (t, s) => Zumbi(t, Math.Min(1, s * 0.8), 0), Par = Estado.Vergonha, CaraPar = Susto, Dura = 2.2 },
                new Passo { Pose = Estado.Mania, Gesto = "mira", Cara = Bravo, Fala = "*POF*", Objeto = Personagem.PistolaAtirando, Palco = (t, s) => Zumbi(t, 1, s), Par = Estado.Vergonha, CaraPar = Susto, Dura = 1.8 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Ashley: Obrigada, Leon!", Par = Estado.Acenando, CaraPar = Encantado, Dura = 2.6 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "Só faço meu trabalho.", Par = Estado.Parado, CaraPar = Feliz } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Ashley, espera aqui.", Par = Estado.Parado, CaraPar = Normal },
                new Passo { Pose = Estado.Mania, Gesto = "mira", Cara = Bravo, Fala = "Ashley: Tá bom!", Objeto = Personagem.Pistola, Par = Estado.Sentado, CaraPar = Feliz, Dura = 5 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Limpo. Vem comigo.", Par = Estado.Acenando, CaraPar = Feliz },
                new Passo { Pose = Estado.Andando, Cara = Normal, Par = Estado.Andando, CaraPar = Feliz, Anda = 100, Dura = 2.5 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Ué, cadê todo mundo?", Dura = 2.2 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "Foram pro bingo?", Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "come", Cara = Mastiga, Fala = "Erva verde. Cura tudo.", Objeto = Personagem.Erva, Palco = Personagem.Subindo(4, 150, 190, 70, (t, x, y) => Cruz(t, x, y)), Dura = 5 } } } },

        { "Johnny Silverhand", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Falha = true, Dura = 1.2 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "Acorda, samurai.", Dura = 2.6 },
                new Passo { Pose = Estado.Mania, Gesto = "toca", Cara = Bravo, Fala = "Temos uma cidade pra queimar.", Objeto = Personagem.Guitarra, Palco = Fogueira, Dura = 4.5 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Sapeca, Fala = "Você é de tirar o fôlego!", Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Sentado, Cara = Normal, Fala = "...", Dura = 3 },
                new Passo { Pose = Estado.Sentado, Cara = Normal, Falha = true, Fala = "Tô na sua cabeça, lembra?", Dura = 3 } } } },

        { "Harry Potter", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Encantado, Fala = "Wingardium Levi-Ô-sa!", Objeto = Personagem.Varinha, Palco = Pena, Dura = 4 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "É levi-Ô-sa, não levio-SÁ." } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Bravo, Fala = "EXPECTO PATRONUM!", Objeto = Personagem.Varinha, Palco = Patrono, Dura = 4 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "HARRY, você pôs seu nome no Cálice de Fogo?", Dura = 2.8 },
                new Passo { Pose = Estado.Caindo, Cara = Susto, Fala = "NÃO FUI EU!", Dura = 2 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Eu sou... o quê?", Dura = 2 },
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Fala = "Um BRUXO?!", Palco = Estrelinhas } } } },

        { "Meliodas", new[] {
            new[] {
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Fiz o almoço! Quem quer?", Dura = 2.4 },
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Hawk: RESTOS?! É comigo!", Palco = (t, s) => Hawk(t, Math.Min(1, s * 0.7), s, false), Dura = 2.4 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Hawk: QUE GOSTO HORRÍVEL!", Palco = (t, s) => Hawk(t, 1, s, true), Dura = 2.6 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Hehe. Eu sabia~", Palco = (t, s) => Hawk(t, 1, s, true) } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Pode atacar.", Dura = 1.8 },
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Bravo, Fala = "FULL COUNTER!", Objeto = (t, s) => t.Em(-6, 0, 180, 0.8, () => Personagem.EspadaDragao(t, false)), Palco = Corte, Dura = 2.2 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "bebe", Cara = Encantado, Fala = "Primeira rodada é por conta da casa!", Objeto = Personagem.Caneca, Dura = 4 } } } },

        { "Satoru Gojo", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "\"Você perderia?\"", Dura = 2.2 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Nah. Eu venceria.", Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Bravo, Fala = "Expansão de Domínio...", Dura = 1.8 },
                new Passo { Pose = Estado.Mania, Gesto = "sela", Cara = Encantado, Fala = "VAZIO INFINITO.", Fundo = Vazio, Dura = 4.5 } },
            new[] {
                new Passo { Pose = Estado.Voando, Cara = Encantado, Fala = "Entre o céu e a terra, só eu sou o honrado.", Fundo = Aureola, Dura = 4.5 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "come", Cara = Mastiga, Fala = "Kikufuku! Vale a viagem.", Objeto = Mochi, Dura = 5 } } } },

        { "Mahito", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Quer ver uma coisa?", Dura = 1.8 },
                new Passo { Pose = Estado.Mania, Gesto = "alma", Cara = Encantado, Fala = "Transfiguração~", Molenga = true, Carne = s => (s - 0.7) / 1.4, Dura = 2.3 },
                new Passo { Cara = Sapeca, Sozinho = true, Fundo = (t, s) => Nascer(t, s / 1.3, s), Dura = 1.3 },
                new Passo { Cara = Sapeca, Fala = "Hehehehe.", Sozinho = true, Fundo = (t, s) => Criatura(t, s, 1, 1, 1), Anda = 45, Dura = Math.PI * 8 / Rasteja },
                new Passo { Cara = Sapeca, Sozinho = true, Fundo = (t, s) => Nascer(t, 1 - s / 0.7, s), Dura = 0.7 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Voltei!", Carne = s => 1 - s / 0.5, Dura = 2.6 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Sapeca, Fala = "Posso ser o que eu quiser.", Objeto = Personagem.Lamina, Palco = Fumaca, Dura = 3 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Encantado, Fala = "Qualquer coisa!", Objeto = Personagem.MaoGrande, Palco = Fumaca, Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Sapeca, Fala = "Toca aqui!", Objeto = Personagem.MaoGrande, Dura = 3 },
                new Passo { Pose = Estado.Parado, Cara = Encantado, Fala = "Transfiguração~", Molenga = true, Dura = 3 },
                new Passo { Pose = Estado.Deitado, Cara = Feliz, Fala = "HAHAHA!", Dura = 2.6 } },
            new[] {
                new Passo { Pose = Estado.Engatinhando, Cara = Sapeca, Fala = "Eu tô vendo a sua alma...", Anda = 55, Dura = 4 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Bu!", Dura = 2 } },
            new[] {
                new Passo { Pose = Estado.Lendo, Cara = Normal, Fala = "Humanos escrevem cada coisa...", Dura = 5 } } } },

        { "Sam", new[] {
            new[] {
                new Passo { Pose = Estado.Dormindo, Cara = Fechado, Fala = "TRIIIM!", Palco = Despertador, Dura = 1.8 },
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Sexta-feira... de novo?", Dura = 2.2 },
                new Passo { Pose = Estado.Dormindo, Cara = Fechado, Fala = "TRIIIM!", Palco = Despertador, Dura = 1.8 },
                new Passo { Pose = Estado.Parado, Cara = Tonto, Fala = "DE NOVO?!", Dura = 2 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Então hoje eu faço diferente.", Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Encantado, Fala = "Rosas do Dia do Cupido!", Objeto = Personagem.Rosa, Palco = Coracoes, Dura = 4 } } } },

        { "Billie Eilish", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Palco = Aranha, Dura = 2.4 },
                new Passo { Pose = Estado.Parado, Cara = Encantado, Fala = "Oi, amiguinha.", Palco = (t, s) => Aranha(t, s + 2.4), Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Fechado, Fala = "I'm the bad guy...", Objeto = Personagem.Microfone, Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Duh.", Dura = 2.4 } },
            new[] {
                new Passo { Pose = Estado.Dormindo, Cara = Fechado, Fala = "When we fall asleep, where do we go?", Dura = 5 } } } },

        { "Tony Stark", new[] {
            new[] {
                new Passo { Pose = Estado.Acenando, Cara = Normal, Fala = "Dum-E, a chave dez. Só a chave dez.", Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Dum-E: Bip bip!", Palco = (t, s) => DumE(t, 226 + 60 * (1 - Math.Min(1, s)), 291, -34, -92, s, () => Donut(t, 0)), Dura = 2.4 },
                new Passo { Pose = Estado.Mania, Gesto = "come", Cara = Mastiga, Fala = "Eu pedi a CHAVE. Isso é um donut. ...Tá, eu perdoo.", Objeto = Donut, Palco = (t, s) => DumE(t, 226, 291, -16, -78 + Math.Sin(s * 9) * 5, s), Dura = 4.5 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Normal, Fala = "Jarvis, abre o projeto.", Objeto = Personagem.Holograma, Dura = 2.4 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Fechado, Fala = "Tira. Tira. Horrível, tira. Opa, isso é lindo, fica.", Objeto = (t, s) => Personagem.Projetar(t, s, () => Personagem.CapaceteDeLuz(t, Boneco.Suave(Math.Min(1, s)))), Dura = 3.6 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "Pronto! Versão noventa e dois. Agora vai. Eu acho.", Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "brinda", Cara = Normal, Fala = "É o primeiro café do dia. Do dia de ontem.", Objeto = Cafe, Dura = 3.2 },
                new Passo { Pose = Estado.Sentado, Cara = Fechado, Fala = "Não tô dormindo. Tô... calculando. Zzz.", Dura = 3.4 },
                new Passo { Pose = Estado.Mania, Gesto = "assusta", Cara = Susto, Fala = "QUEM ABAIXOU A MÚSICA?!", Dura = 2.4 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Acabou a luz?", Fundo = Escuro, Dura = 2 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Calma, gente. Eu já venho com abajur.", Fundo = Abajur, Palco = Reator, Dura = 3.8 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Sapeca, Fala = "Manopla, vem cá.", Dura = 1.8 },
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Surpreso, Fala = "Devagar. DEVAGAR!", Palco = Manopla, Dura = 1.3 },
                new Passo { Pose = Estado.Caiu, Cara = Tonto, Fala = "Tá. Freio. Por que ninguém me falou do freio?", Palco = Estrelinhas, Dura = 3 } } } },

        { "Ashley", new[] {
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Quem apagou a luz?", Fundo = Escuro, Dura = 2.2 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Susto, Fala = "Tá tudo bem, tá tudo bem! Eu tenho o lampião!", Objeto = Personagem.Lampiao, Fundo = NoLampiao, Dura = 3 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Feliz, Fala = "Viu? Nem foi tão ruim. ...O que foi isso?!", Objeto = Personagem.Lampiao, Fundo = (t, s) => NoLampiao(t, s + 3), Dura = 3.4 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "assusta", Cara = Susto, Fala = "LEOOON! SOCORRO!", Palco = (t, s) => Em(t, -40 + 66 * Math.Min(1, s), 289, 0, 1.3, () => Ratinho(t, s)), Dura = 2 },
                new Passo { Pose = Estado.Vergonha, Cara = Susto, Fala = "Leon: Cheguei! Onde ele está?", Palco = (t, s) => Em(t, 26, 289, 0, 1.3, () => Ratinho(t, s)), Par = Estado.Correndo, CaraPar = Bravo, Dura = 1.8 },
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Leon: Ashley. É um rato.", Palco = (t, s) => Em(t, 26, 289, 0, 1.3, () => Ratinho(t, s)), Par = Estado.Parado, CaraPar = Fechado, Dura = 2.6 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Obrigada, Leon! Tchau, ratinho!", Palco = (t, s) => { t.Dc.PushOpacity(Math.Max(0, 1 - s / 0.9)); Em(t, 26 - 86 * Math.Min(1, s), 289, 0, 1.3, () => Ratinho(t, s)); t.Dc.Pop(); }, Par = Estado.Parado, CaraPar = Sapeca, Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Ouviu isso?! Armário! TODO MUNDO NO ARMÁRIO!", Dura = 2.4 },
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Ninguém me vê. Ninguém me vê.", Palco = Armario, Dura = 3.4 },
                new Passo { Pose = Estado.Parado, Cara = Feliz, Fala = "Ah. Era a pizza. A gente fugiu da PIZZA.", Fundo = ArmarioAberto, Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Bravo, Fala = "Me desenharam de ratinha. De RATINHA!", Dura = 2.8 },
                new Passo { Pose = Estado.Parado, Cara = Feliz, Fala = "...Tá. Ficou fofo.", Fundo = Orelhas, Palco = (t, s) => Em(t, 22, 289, 0, 1.3, () => Ratinho(t, s)), Dura = 3.4 } } } },

        { "Olivia Rodrigo", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Feliz, Fala = "Olha! Olha! Drivers License!", Objeto = Carteira, Dura = 2.6 },
                new Passo { Pose = Estado.Mania, Gesto = "dirige", Cara = Normal, Fala = "Espelho. Seta. Sem drama.", Esconde = 238, Encolhe = 0.84, Fundo = Banco, Palco = (t, s) => Carro(t, s * 5), Anda = 62, Dura = 2.6 },
                new Passo { Pose = Estado.Mania, Gesto = "dirige", Cara = Surpreso, Fala = "Agora de ré. Devagarinho...", Esconde = 238, Encolhe = 0.84, Fundo = Banco, Palco = (t, s) => Carro(t, -s * 2.6), Anda = -30, Dura = 2.6 },
                new Passo { Pose = Estado.Mania, Gesto = "dirige", Cara = Encantado, Fala = "DE PRIMEIRA! Alguém filmou?!", Esconde = 238, Encolhe = 0.84, Fundo = Banco, Palco = (t, s) => { Carro(t, 0); Personagem.Subindo(5, 30, 110, 190, (q, x, y) => Personagem.Adesivo(q, x, y, 8, (int)(x + 900) / 7 % 4))(t, s); }, Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Com licença. Pode aumentar o som?", Dura = 2.4 },
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Bravo, Fala = "GET HIM BACK! AGORA TODO MUNDO!", Objeto = Personagem.Megafone, Palco = Berro, Dura = 3 },
                new Passo { Pose = Estado.Parado, Cara = Feliz, Fala = "Obrigada, vizinhança! Desculpa, vizinhança!", Dura = 2.6 } },
            new[] {
                new Passo { Pose = Estado.Lendo, Cara = Normal, Fala = "Querido diário: acenei para um manequim.", Dura = 3 },
                new Passo { Pose = Estado.Vergonha, Cara = Susto, Fala = "Ele tinha uma cara tão legal!", Dura = 2.4 },
                new Passo { Pose = Estado.Lendo, Cara = Encantado, Fala = "Love Is Embarrassing. Já tem até título.", Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Fechado, Fala = "E agora, a parte mais bonita...", Objeto = Personagem.Microfone, Dura = 2.2 },
                new Passo { Cara = Susto, Sozinho = true, Fundo = (t, s) => { Buraco(t, s); Poeira(t, s); }, Dura = 1.4 },
                new Passo { Pose = Estado.Deitado, Cara = Tonto, Fala = "Tô ótima! Era só um buraco. No palco. Tô ÓTIMA!", Fundo = (t, s) => Buraco(t, 1), Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Encantado, Fala = "Onde eu parei? Ah. Na parte bonita.", Objeto = Personagem.Microfone, Palco = Estrelinhas, Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Gente do céu, que tela sem graça.", Dura = 2.2 },
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Encantado, Fala = "Adesivo aqui. E aqui. E mais um.", Fundo = Colados, Dura = 3.2 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Agora sim. Tem personalidade.", Fundo = (t, s) => Colados(t, s + 3.2), Dura = 3 } } } },

        { "1155 do ET", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "toque", Cara = Normal, Fala = "Achei na rua. Vamos ver se liga.", Palco = NaBancada(0), Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "levanta", Cara = Encantado, Fala = "LIGOU! E RODOU GAMES!", Palco = NaBancada(1), Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Sapeca, Fala = "Liso, liso, liso... pera.", Palco = NaBancada(2), Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "assusta", Cara = Susto, Fala = "É normal sair FOGO?!", Palco = NaBancada(3), Dura = 2.4 },
                new Passo { Pose = Estado.Acenando, Cara = Feliz, Fala = "Se explodiu, rendeu vídeo.", Palco = NaBancada(3), Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Normal, Fala = "Montado! Sobrou um parafuso.", Objeto = Parafuso, Palco = NaBancada(1), Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Sapeca, Fala = "Se sobrou, não precisava.", Objeto = Parafuso, Palco = NaBancada(1), Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Susto, Fala = "*CLANC*", Palco = (t, s) => { Sucata(t, 12, 289, s, 0, Math.Min(1, s * 4)); Em(t, -44, 145, 0, 0.5, () => Poeira(t, s)); }, Dura = 1.6 },
                new Passo { Pose = Estado.Vergonha, Cara = Tonto, Fala = "...Precisava.", Palco = (t, s) => Sucata(t, 12, 289, s, 0, 1), Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Noventa graus! E acabou a pasta térmica!", Palco = NaBancada(3), Dura = 3 },
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Sapeca, Fala = "Vai pasta de dente. Confia.", Objeto = PastaDeDente, Palco = NaBancada(3), Dura = 2.8 },
                new Passo { Pose = Estado.Acenando, Cara = Encantado, Fala = "Quarenta graus! E hálito fresco!", Palco = NaBancada(1), Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Tela preta. Calma. Ninguém respira.", Palco = NaBancada(0), Dura = 2.6 },
                new Passo { Pose = Estado.Mania, Gesto = "come", Cara = Fechado, Fala = "Assopra o pente de memória. Fuuu.", Objeto = Personagem.Memoria, Palco = NaBancada(0), Dura = 3 },
                new Passo { Pose = Estado.Mania, Gesto = "levanta", Cara = Encantado, Fala = "VOLTOU! Eu nunca duvidei!", Palco = NaBancada(1), Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Feliz, Fala = "Esse é o meu servidor caseiro.", Palco = NaBancada(1), Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Normal, Fala = "Servidor, me vê um café.", Palco = NaBancada(1), Dura = 2.6 },
                new Passo { Pose = Estado.Parado, Cara = Fechado, Fala = "...", Palco = NaBancada(2), Dura = 1.8 },
                new Passo { Pose = Estado.Vergonha, Cara = Sapeca, Fala = "Faz de tudo. Menos servir.", Palco = NaBancada(2), Dura = 3.2 } } } },

        { "Ana Jords", new[] {
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "fala", Cara = Normal, Fala = "Então. Vou entrar no modo caverna.", Dura = 2.8 },
                new Passo { Pose = Estado.Parado, Cara = Fechado, Palco = NaCaverna(true), Dura = 1.6 },
                new Passo { Pose = Estado.Parado, Cara = Fechado, Fala = "Seis meses. Sem distração nenhuma.", Palco = NaCaverna(false), Dura = 3 },
                new Passo { Pose = Estado.Parado, Cara = Fechado, Fala = "...Esqueci de carregar o fone.", Palco = NaCaverna(false), Dura = 3 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "brinda", Cara = Normal, Fala = "Celular no outro cômodo. Simples, tá?", Objeto = Personagem.CelularLonge, Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "joga", Cara = Feliz, Palco = Foge, Dura = 1.3 },
                new Passo { Pose = Estado.Parado, Cara = Surpreso, Fala = "Bom... qual cômodo?", Dura = 2.4 },
                new Passo { Pose = Estado.Engatinhando, Cara = Surpreso, Fala = "Alguém me liga? Tá no silencioso.", Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "ergue", Cara = Feliz, Fala = "Esse é o meu segundo cérebro.", Objeto = Personagem.Planner, Dura = 2.8 },
                new Passo { Pose = Estado.Lendo, Cara = Normal, Fala = "Ele lembra de tudo por mim.", Dura = 2.6 },
                new Passo { Pose = Estado.Vergonha, Cara = Surpreso, Fala = "O primeiro só precisa lembrar de abrir.", Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Mania, Gesto = "aponta", Cara = Normal, Fala = "Três itens no dia. Só três, tá?", Palco = NaLista(0), Dura = 2.8 },
                new Passo { Pose = Estado.Mania, Gesto = "toque", Cara = Feliz, Fala = "Acordar. Feito.", Palco = NaLista(1), Dura = 2.2 },
                new Passo { Pose = Estado.Mania, Gesto = "toque", Cara = Feliz, Fala = "Escrever a lista. Feito.", Palco = NaLista(2), Dura = 2.4 },
                new Passo { Pose = Estado.Acenando, Cara = Sapeca, Fala = "Dois terços do dia, e nem tomei café.", Palco = NaLista(2), Dura = 3.2 } },
            new[] {
                new Passo { Pose = Estado.Sentado, Cara = Fechado, Fala = "Uma hora em silêncio. Valendo.", Dura = 3 },
                new Passo { Pose = Estado.Sentado, Cara = Fechado, Fala = "...", Dura = 2 },
                new Passo { Pose = Estado.Sentado, Cara = Sapeca, Fala = "Já foi uma hora, né?", Dura = 2.2 },
                new Passo { Pose = Estado.Vergonha, Cara = Surpreso, Fala = "Doze segundos. Anotado. Amanhã, treze.", Dura = 3.4 } } } },
    };

    // ---------- coisas de cena ----------

    static Action<Tela, double> NaCaverna(bool chega) { return (t, s) => Caverna(t, 122, 289 - (chega ? Desce(s) : 0), 112, 246, s, 116); }
    static void PlannerNoPeito(Tela t, double s) { t.Em(6, 32, -16, 0.92, () => Personagem.Planner(t, s)); } // embaixo do queixo, para não tapar o rosto
    static Action<Tela, double> NaLista(int feitos) { return (t, s) => Lista(t, 6, 289, s, feitos); }
    static double Desce(double s) { double q = Math.Min(1, Math.Max(0, s - 0.35) / 0.4); return 460 * (1 - q * q); } // quanto falta para a pedra chegar ao chão
    static void Foge(Tela t, double s) { double q = Math.Max(0, s - 0.25) / 0.6; if (s > 0.25 && q < 1) Em(t, 74 - q * 150, 208 - Math.Sin(q * Math.PI * 0.8) * 110, -q * 700, 1, () => Personagem.CelularLonge(t, s)); }

    // A caverna da Ana Jords, com o meio da entrada em x e o chão em y. Lá dentro só aparecem os olhos, um par em cada x de olhos.
    static void Caverna(Tela t, double x, double y, double meia, double alto, double s, params double[] olhos)
    {
        Func<string, double[], string> forma = (molde, n) => G(molde, n.Select((v, i) => (object)(i % 2 == 0 ? x + v * meia : y - v * alto)).ToArray());
        string pedra = forma("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#} C{8:0.#},{9:0.#} {10:0.#},{11:0.#} {12:0.#},{13:0.#} C{14:0.#},{15:0.#} {16:0.#},{17:0.#} {18:0.#},{19:0.#} C{20:0.#},{21:0.#} {22:0.#},{23:0.#} {24:0.#},{25:0.#} Z",
            new[] { -1, 0, -1.04, 0.36, -0.98, 0.6, -0.8, 0.72, -0.7, 0.96, -0.3, 1.02, -0.06, 0.95, 0.3, 1.06, 0.68, 0.94, 0.78, 0.72, 0.98, 0.62, 1.04, 0.3, 1, 0 });
        string boca = forma("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#} C{8:0.#},{9:0.#} {10:0.#},{11:0.#} {12:0.#},{13:0.#} Z", new[] { -0.82, 0, -0.86, 0.5, -0.5, 0.83, 0, 0.83, 0.5, 0.83, 0.86, 0.5, 0.82, 0 });
        t.Forma(pedra, "#77707E", 3);
        t.Dentro(pedra, d => { d.Pincel(forma("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#}", new[] { -0.86, 0.7, -0.66, 0.92, -0.3, 0.97, -0.06, 0.91 }), "#A19AA8", 7); d.Pincel(forma("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#}", new[] { 0.7, 0.88, 0.86, 0.64, 0.98, 0.4, 0.98, 0 }), "#57515E", 9); });
        t.Linha(forma("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#} L{4:0.#},{5:0.#} M{6:0.#},{7:0.#} L{8:0.#},{9:0.#}", new[] { -0.6, 0.86, -0.52, 0.8, -0.56, 0.75, 0.46, 0.93, 0.52, 0.86 }), "#4A4550", 2.4);
        t.Forma(boca, "#15141D", 2.6);
        t.Dentro(boca, d => { foreach (double k in new[] { -0.4, -0.16, 0.12, 0.38 }) d.Lisa(G("M{0:0.#},{2:0.#} L{1:0.#},{3:0.#} L{4:0.#},{2:0.#} Z", x + (k - 0.07) * meia, x + k * meia, y - alto * 0.86, y - alto * (Math.Abs(k) > 0.3 ? 0.62 : 0.72), x + (k + 0.07) * meia), "#57515E"); });
        for (int i = 0; i < olhos.Length; i++)
        {
            double pisca = (s + i * 0.7) % 2.1 < 0.14 ? 0.12 : 1;
            foreach (int l in new[] { -1, 1 }) { t.Oval(olhos[i] + l * 15, y - 132, 10, 12 * pisca, Tela.Cor("#FFFFFF")); if (pisca == 1) t.Oval(olhos[i] + l * 15 + Math.Sin(s * 2 + i) * 3, y - 131, 4.6, 6, Tela.Cor("#15141D")); }
        }
    }

    // A lista de três itens, em pé no chão. feitos: quantos já têm o visto; o último é riscado na hora.
    static void Lista(Tela t, double x, double y, double s, int feitos)
    {
        t.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#} M{4:0.#},{1:0.#} L{5:0.#},{3:0.#}", x - 18, y - 30, x - 28, y, x + 18, x + 28), "#8A5A3A", 5);
        t.Forma(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#} L{2:0.#},{3:0.#} L{0:0.#},{3:0.#} Z", x - 42, y - 128, x + 42, y - 22), "#30313A", 2.6); t.Lisa(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#} L{2:0.#},{3:0.#} L{0:0.#},{3:0.#} Z", x - 36, y - 120, x + 36, y - 28), "#FBF6EA");
        for (int i = 0; i < 3; i++)
        {
            double linha = y - 104 + i * 30, q = i < feitos - 1 ? 1 : i == feitos - 1 ? Math.Min(1, Math.Max(0, s - 0.4) * 5) : 0;
            t.Bola(x - 22, linha, 8.4, q > 0 ? "#F0913F" : "#FFFFFF", 1.8); t.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#}", x - 6, linha, x + (i == 1 ? 28 : 20)), q > 0 ? "#C9C0AE" : "#6B6470", 4);
            if (q > 0) Em(t, x - 22, linha, 0, q * (1 + 0.5 * (1 - q)), () => t.Linha("M-4.4,0.2 L-1.2,3.8 L5,-4", "#FFFFFF", 2.8));
        }
    }

    // A caixa em que os celulares ficam de castigo. aberta: de 0 a 1.
    static void Castigo(Tela t, double x, double treme, double aberta)
    {
        Em(t, x + treme, 0, treme, 1, () =>
        {
            t.Forma("M-40,-50 L40,-50 L38,0 L-38,0 Z", "#D98A45", 2.6); t.Lisa("M-38.6,-12 L38.6,-12 L37,-1.4 L-37,-1.4 Z", "#B56C30"); t.Linha("M-24,-49 L-23,-2 M24,-49 L23,-2", "#8A4E22", 3);
            Em(t, 42, -50, aberta * 105, 1, () => { t.Forma("M-85,-13 L1,-13 L1,1 L-85,1 Z", "#F0A860", 2.6); });
            if (aberta < 0.1) { t.Linha("M-7,-42 C-7,-54 7,-54 7,-42", "#5E6678", 4); t.Forma("M-12,-43 L12,-43 L12,-24 L-12,-24 Z", "#F2C53D", 2); t.Bola(0, -35, 2.8, "#4A3A20", 0.5); }
        });
    }

    static Action<Tela, double> NaBancada(int estado) { return (t, s) => Sucata(t, 12, 289, s, estado); }

    // O PC de sucata do 1155 do ET, com o meio dos pés em x, y. estado: 0 desligado, 1 rodando, 2 travado, 3 pegando fogo; caiu: quanto o monitor afundou no gabinete.
    static void Sucata(Tela t, double x, double y, double s, int estado, double caiu = 0)
    {
        double treme = estado == 1 || estado == 3 ? Math.Sin(s * 46) * 0.8 : 0;
        Em(t, x + treme, y, 0, 1, () =>
        {
            Em(t, 0, 16 * caiu, 11 * caiu, 1, () =>
            {
                const string vidro = "M-29,-87 C-10,-89 10,-89 29,-87 L29,-45 C10,-43 -10,-43 -29,-45 Z";
                t.Forma("M-15,-24 L-19,-34 L19,-34 L15,-24 Z", "#B9AD90", 2);
                t.Forma("M-37,-94 C-20,-97 20,-97 37,-94 L39,-36 C20,-33 -20,-33 -39,-36 Z", "#E2D8BD", 2.4); t.Lisa("M-37,-42 L37,-42 L37.6,-37 C20,-34.4 -20,-34.4 -37.6,-37 Z", "#C4B898");
                t.Lisa(vidro, estado == 0 || estado == 3 ? "#2B3038" : "#8FD0FF");
                if (estado == 1 || estado == 2) t.Dentro(vidro, d =>
                {
                    double q = estado == 1 ? s : 0.42; // travado: o jogo para no meio do pulo
                    d.Lisa("M-32,-56 L32,-56 L32,-40 L-32,-40 Z", "#6DBB52"); d.Linha("M-32,-56 L32,-56", "#3F8A3A", 2);
                    for (int i = 0; i < 2; i++) { double c = 34 - (q * 42 + i * 38) % 76; d.Lisa(G("M{0:0.#},-56 L{0:0.#},-66 L{1:0.#},-66 L{1:0.#},-56 Z", c, c + 7), "#C8653A"); }
                    double h = Math.Abs(Math.Sin(q * 4)) * 17; d.Lisa(G("M-16,{0:0.#} L-8,{0:0.#} L-8,{1:0.#} L-16,{1:0.#} Z", -56 - h, -65 - h), "#E8506A");
                    if (estado == 2) for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4 + Math.Floor(s * 8) * Math.PI / 4; d.Dc.PushOpacity(0.2 + i * 0.1); d.Oval(12 + Math.Cos(a) * 9, -72 + Math.Sin(a) * 9, 2.2, 2.2, Tela.Cor("#FFFFFF")); d.Dc.Pop(); }
                });
                t.Linha(vidro, "#6B6048", 2); t.Linha("M-23,-81 L-23,-68", "#80FFFFFF", 2.4);
            });
            t.Forma("M-45,-25 L45,-25 L45,-1 L-45,-1 Z", "#DACFB2", 2.4); t.Lisa("M-43.6,-7 L43.6,-7 L43.6,-2.4 L-43.6,-2.4 Z", "#BFB393");
            t.Linha("M8,-19 L38,-19 M8,-13 L38,-13", "#857A5E", 2.4); t.Forma("M-30,-26 L-17,-26 L-21,0 L-34,0 Z", "#9AA0AC", 1.5); // a fita que segura tudo
            t.Bola(-7, -13, 3, estado == 0 ? "#7A6F58" : estado == 3 ? "#F0434C" : "#5FD08A", 1.2);
            if (estado == 3) foreach (double f in new[] { -20.0, 3, 24 }) Em(t, f, -90, 0, 0.75 + 0.22 * Math.Sin(s * 12 + f), () => { t.Forma("M-11,0 C-18,-16 -6,-22 -8,-38 C2,-32 3,-24 5,-20 C8,-24 8,-28 7,-31 C16,-20 16,-8 10,0 Z", "#F0434C", 2); t.Lisa("M-6,-1 C-9,-10 -2,-13 -2,-22 C5,-15 8,-8 5,-1 Z", "#FFC23D"); });
            if (estado == 1 || estado == 3) for (int i = 0; i < 3; i++) { double q = (s * 0.55 + i / 3.0) % 1; t.Dc.PushOpacity(0.75 * (1 - q)); t.Oval(26 + Math.Sin(q * 6 + i) * 6, -98 - q * 46 - (estado == 3 ? 24 : 0), 6 + q * 9, 5 + q * 8, Tela.Cor("#C6CAD3")); t.Dc.Pop(); }
        });
    }

    static void Parafuso(Tela t, double s)
    {
        t.Em(0, -20, 12, 1, () => { t.Forma("M-4,-4 L4,-4 L3.4,12 L0,17 L-3.4,12 Z", "#AEB6C4", 1.7); t.Linha("M-3.6,1 L3.6,-1 M-3.4,6 L3.4,4 M-3,11 L3,9", "#5E6678", 1.4); t.Forma("M-9,-5 C-8,-12 8,-12 9,-5 Z", "#D5DBE4", 1.8); });
        Personagem.Estrela(t, 11, -33, 5 + Math.Sin(s * 6) * 2, "#FFFFFF");
    }

    static void PastaDeDente(Tela t, double s)
    {
        t.Forma("M15,-9 L-13,-6 L-13,6 L15,9 Z", "#FFFFFF", 2); t.Lisa("M14,-3 L-12,-1.6 L-12,3 L14,5 Z", "#4FB6D8"); t.Forma("M-13,-4.4 L-20,-3.6 L-20,3.6 L-13,4.4 Z", "#E8506A", 1.6);
        double q = Math.Min(1, s * 1.4); t.Bola(-22 - q * 4, 0, 2 + q * 3, "#BFF3E6", 1.3);
    }

    // A carteira de motorista, na mão.
    static void Carteira(Tela t, double s)
    {
        t.Forma("M-21,-34 L21,-34 L21,-6 L-21,-6 Z", "#D9C8F5", 2); t.Lisa("M-20,-33 L20,-33 L20,-28 L-20,-28 Z", "#8E63D0");
        t.Forma("M-17,-25 L-5,-25 L-5,-10 L-17,-10 Z", "#FFFFFF", 1.2); t.Oval(-11, -18.6, 3.4, 3.6, Tela.Cor("#F6D3B6")); t.Linha("M-14.6,-12 C-15.6,-24 -6.4,-24 -7.4,-12", "#523830", 2.4);
        t.Linha("M0,-22 L16,-22 M0,-17 L12,-17", "#6B5A8C", 1.8); Personagem.Adesivo(t, 13, -11, 4, 0);
    }

    // O conversível roxo dela, na frente do corpo. volta gira as rodas.
    static void Carro(Tela t, double volta)
    {
        double treme = volta == 0 ? 0 : Math.Sin(volta * 9) * 0.7; // o motor
        t.Dc.PushTransform(new TranslateTransform(0, treme));
        t.Linha("M66,232 L78,212", "#3A3142", 4.4); t.Em(80, 210, -24, 1, () => t.Linha("M0,-16 C6,-16 8,-7 8,0 C8,7 6,16 0,16 C-6,16 -8,7 -8,0 C-8,-7 -6,-16 0,-16 Z", "#3A3142", 3.6)); // volante
        t.Dc.PushOpacity(0.85); t.Forma("M56,232 L27,183 L36,180 L72,232 Z", "#D9F0FA", 2.6); t.Dc.Pop();
        t.Forma("M-34,268 C-38,250 -26,241 -6,238 C16,234 36,231 56,229 L196,227 C226,226 262,230 277,242 C287,250 289,264 285,280 L255,280 C253,250 197,250 195,280 L61,280 C59,250 3,250 1,280 L-30,280 C-34,277 -35,272 -34,268 Z", "#8E63D0", 2.8);
        t.Lisa("M-27,250 C-10,242 20,238 58,233 L196,231 C226,230 258,234 272,243 C230,237 70,240 -27,250 Z", "#B998EA");
        t.Lisa("M61.6,270 L194.4,270 L193.6,278.6 L62.4,278.6 Z M-32,270 L2.4,270 L0,278.6 L-29,278.6 Z M253.6,270 L285.4,270 L283.6,278.6 L256,278.6 Z", "#6E49AE");
        t.Linha("M86,229 C81,243 81,257 85,269 M168,228 C173,243 173,257 169,269 M146,243 L159,243", "#5A3A93", 2.2);
        t.Forma("M-40,266 L-22,266 L-22,274 L-38,274 Z M272,266 L290,266 L288,274 L272,274 Z", "#D7DEE6", 1.8); t.Bola(-22, 254, 8, "#FFF0AE", 2); t.Forma("M276,247 L284,251 L286,261 L278,260 Z", "#E8505E", 1.8);
        t.Dc.Pop();
        foreach (double x in new[] { 31.0, 225 }) { t.Bola(x, 272, 19, "#2E2834", 2.6); t.Em(x, 272, volta * 45, 1, () => { t.Bola(0, 0, 9.6, "#D7DEE6", 1.8); t.Linha("M-7,0 L7,0 M0,-7 L0,7", "#7D8794", 2); }); }
        Personagem.Adesivo(t, 113, 251, 12, 1); Personagem.Adesivo(t, 139, 258, 8, 2); Personagem.Adesivo(t, 184, 243, 7, 0); Personagem.Adesivo(t, 68, 246, 7, 3);
    }

    // O que fica atrás dela no carro: a sombra no chão, o banco e a outra porta.
    static void Banco(Tela t, double s)
    {
        t.Oval(125, 290, 160, 7, Tela.Cor("#46141428"));
        t.Forma("M52,240 L58,222 L214,220 L222,240 Z", "#5A3A93", 2.4);
        t.Forma("M170,244 C166,222 172,196 190,193 C210,192 216,214 214,244 Z", "#F1E8D8", 2.6); t.Linha("M184,204 C182,216 182,228 183,238 M198,203 C200,216 200,228 200,238", "#CDBFA6", 2);
    }

    // As ondas que saem do megafone.
    static void Berro(Tela t, double s)
    {
        for (int i = 0; i < 3; i++) { double q = (s * 1.3 + i / 3.0) % 1, r = 10 + q * 26; t.Dc.PushOpacity(1 - q); t.Linha(G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {2:0.#},{4:0.#} {0:0.#},{5:0.#}", 48 - q * 34, 194 - r, 40 - q * 46, 194 - r * 0.4, 194 + r * 0.4, 194 + r), "#8E63D0", 3.4); t.Dc.Pop(); }
    }

    // O buraco no palco, visto de cima, com a tábua quebrada em volta.
    static void Buraco(Tela t, double s)
    {
        double q = Boneco.Suave(Math.Min(1, s * 6));
        t.Em(126, 288, 0, q, () =>
        {
            t.Dc.PushTransform(new ScaleTransform(1.5, 1.25));
            t.Forma("M-70,1 L-60,-7 L-46,-5 L-34,-11 L-12,-8 L6,-12 L24,-8 L44,-10 L56,-4 L70,0 L58,7 L38,6 L22,11 L-4,8 L-26,11 L-44,6 L-58,8 Z", "#B98552", 2.2);
            t.Lisa("M-58,1 C-44,-7 40,-8 58,0 C44,8 -42,8 -58,1 Z", "#2A1C1C");
            t.Dc.Pop();
        });
    }

    // Os adesivos que ela vai colando na tela.
    static void Colados(Tela t, double s)
    {
        double[] onde = { 36, 120, 214, 104, 30, 206, 222, 186, 58, 78, 196, 262, 172, 62 };
        for (int i = 0; i < onde.Length / 2; i++) { double q = Math.Min(1, (s - i * 0.4) * 6); if (q > 0) Personagem.Adesivo(t, onde[i * 2], onde[i * 2 + 1], 13 * (q < 1 ? q * 1.2 : 1), i % 4); }
    }

    // No escuro, a luz do lampião que ela segura.
    static void NoLampiao(Tela t, double s) { Escuro(t, 1); double q = Boneco.Suave(Math.Min(1, s / 0.5)); t.Brilho(176, 212, (78 + Math.Sin(s * 4) * 3) * q, "#5FB4FF", 0.85); }

    // O ratinho, olhando para a esquerda. A origem é o chão, no meio dele.
    static void Ratinho(Tela t, double s)
    {
        double p = Math.Abs(Math.Sin(s * 9)) * 1.6;
        t.Linha(G("M14,-6 C26,-3 28,{0:0.#} 38,{1:0.#}", -16 + p * 2, -12 - p * 2), "#E6A3A8", 3);
        t.Forma("M-6,-2 L0,-2 L0,1 L-8,1 Z M8,-2 L14,-2 L14,1 L6,1 Z", "#E6A3A8", 1.4);
        t.Bola(9, -26 - p, 7.5, "#B7B0BC", 2); t.Oval(9, -25.6 - p, 4, 4.4, Tela.Cor("#F2B8C0"));
        t.Forma("M-24,-7 C-20,-18 -10,-26 2,-25 C15,-24 21,-12 17,-1 C6,1 -10,1 -18,-2 C-22,-3 -25,-5 -24,-7 Z", "#B7B0BC", 2);
        t.Lisa("M-14,-3 C-6,-8 8,-8 15,-1.6 C6,0 -8,0 -14,-3 Z", "#D9D3DC");
        t.Bola(-4, -25 - p, 8, "#B7B0BC", 2); t.Oval(-4, -24.6 - p, 4.4, 4.8, Tela.Cor("#F2B8C0"));
        t.Oval(-12, -12.6, 2.6, 3.2, Tela.Cor("#2B2028")); t.Oval(-12.8, -13.8, 1, 1.1, Colors.White); t.Oval(-24, -7.4, 2.4, 2, Tela.Cor("#E8707E"));
        t.Linha("M-19,-6 L-28,-2 M-19,-7 L-29,-10", "#6E6674", 1);
    }

    // De porta fechada, só os olhos aparecem pela fresta.
    static void Armario(Tela t, double s)
    {
        t.Dc.PushTransform(new TranslateTransform(s < 0.4 ? Math.Sin(s * 60) * 3 : 0, 0)); // a porta bate
        t.Forma("F0 M22,66 L228,66 L228,291 L22,291 Z M62,150 L190,150 L190,204 L62,204 Z", "#6F8596", 2.8);
        t.Lisa("M212,68 L227,68 L227,290 L212,290 Z", "#566A79");
        t.Linha("M70,88 L184,88 M70,100 L184,100 M70,112 L184,112 M38,80 L38,278", "#4A5C6A", 3); t.Forma("M194,220 L204,220 L204,250 L194,250 Z", "#D7DEE6", 1.8);
        t.Dc.Pop();
    }

    static void ArmarioAberto(Tela t, double s)
    {
        t.Forma("M22,66 L228,66 L228,291 L22,291 Z", "#6F8596", 2.8); t.Forma("M36,80 L214,80 L214,284 L36,284 Z", "#26303A", 2); t.Linha("M36,96 L214,96", "#4A5C6A", 4);
        t.Forma("M22,66 L-22,54 L-22,302 L22,291 Z", "#8297A7", 2.6); t.Linha("M-14,82 L14,88 M-14,94 L14,100 M-14,106 L14,112", "#4A5C6A", 3);
    }

    static void Orelhas(Tela t, double s)
    {
        double q = Boneco.Suave(Math.Min(1, s / 0.35));
        foreach (double x in new[] { 84.0, 170 }) Em(t, x, 108, 0, q, () => { t.Bola(0, 0, 27, "#B7B0BC", 2.6); t.Oval(0, 2, 17, 18, Tela.Cor("#F2B8C0")); });
    }

    static string G(string molde, params object[] n) { return string.Format(CultureInfo.InvariantCulture, molde, n); }

    static void Em(Tela t, double x, double y, double giro, double tamanho, Action pinta)
    {
        t.Dc.PushTransform(new MatrixTransform(new Matrix(tamanho, 0, 0, tamanho, 0, 0) * Boneco.Encaixe(x, y, giro)));
        pinta();
        t.Dc.Pop();
    }

    static void Coracao(Tela t, string cor) { t.Forma("M0,8 C-12,1 -10,-9 -4,-9 C-1,-9 0,-6 0,-5 C0,-6 1,-9 4,-9 C10,-9 12,1 0,8 Z", cor, 1.8); }
    static void Cruz(Tela t, double x, double y) { t.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#} M{3:0.#},{4:0.#} L{3:0.#},{5:0.#}", x - 4, y, x + 4, x, y - 4, y + 4), "#5FCF63", 3.4); }

    static void Coracoes(Tela t, double s) { Personagem.Subindo(5, 90, 130, 90, (p, x, y) => Em(p, x * 3 - 200, y, 0, 1.2, () => Coracao(p, "#FF6F8C")))(t, s); }

    static void Joias(Tela t, double s)
    {
        string[] cores = { "#9B4DFF", "#3B7BFF", "#E8343F", "#FF9A2E", "#3BC46B", "#FFD23F" };
        t.Brilho(0, -4, 26 + Math.Sin(s * 9) * 4, "#FFE08A");
        for (int i = 0; i < 6; i++) { double a = s * 2.5 + i * Math.PI / 3; t.Bola(Math.Cos(a) * 13, -5 + Math.Sin(a) * 11, 3.4, cores[i], 1.2); }
    }

    static void Clarao(Tela t, double s)
    {
        t.Dc.PushOpacity(Math.Max(0, 1 - s));
        t.Clarao(193, 186, 40 + s * 240, "#FFFFFF", Boneco.Janela); t.Clarao(193, 186, 30 + s * 120, "#FFE08A", Boneco.Janela);
        t.Dc.Pop();
    }

    static void Hamburguer(Tela t, double s)
    {
        t.Forma("M-16,4 L14,4 C15,10 11,12 7,12 L-9,12 C-14,12 -17,10 -16,4 Z", "#E0A052", 1.8); t.Forma("M-18,0 L16,0 L16,5 L-18,5 Z", "#7A4630", 1.5);
        t.Lisa("M-18,0 L16,0 L10,6 L4,0 Z", "#FFC93D"); t.Linha("M-18,-1 C-14,-4 -11,2 -7,-1 C-3,-4 0,2 4,-1 C8,-4 11,2 16,-1", "#6DBB52", 3);
        t.Forma("M-17,-3 C-18,-16 15,-16 16,-3 Z", "#F0B264", 1.8); t.Linha("M-9,-9 L-7,-10 M-2,-11 L0,-11 M5,-9 L7,-8", "#FFF3D6", 1.7);
    }

    static void Mochi(Tela t, double s) { t.Bola(0, 0, 11, "#F2FBE4", 2); t.Lisa("M-9,-4 C-5,-10 4,-10 9,-4 C5,0 -4,0 -9,-4 Z", "#A9D98A"); t.Oval(-3, -5, 1.6, 1, Colors.White); }

    static void Poeira(Tela t, double s)
    {
        if (s > 0.8) return;
        t.Dc.PushOpacity(1 - s / 0.8);
        foreach (int l in new[] { -1, 1 }) for (int i = 0; i < 3; i++) t.Bola(130 + l * (30 + s * 90 + i * 14), 284 - i * 5 - s * 14, 8 - i * 1.6, "#F3EDE2", 1.4);
        t.Dc.Pop();
        if (s < 0.5) t.Linha("M84,292 L68,296 M96,294 L88,300 M108,293 L112,300", "#5A5264", 1.8);
    }

    static void Estrelinhas(Tela t, double s) { for (int i = 0; i < 4; i++) { double a = s * 4 + i * Math.PI / 2; Personagem.Estrela(t, 125 + Math.Cos(a) * 62, 96 + Math.Sin(a) * 14, 8, "#FFD45E"); } }

    static void Cacos(Tela t, double s)
    {
        for (int i = 0; i < 7; i++)
        {
            double y = Math.Min(290, 262 - 60 * s + 260 * s * s), x = 96 + (i - 3) * 13 * Math.Min(1, s * 1.7);
            int n = i;
            Em(t, x, y, y < 290 ? s * 400 + n * 50 : n * 50, 1, () => t.Forma("M-5,3 L0,-6 L5,2 Z", n % 2 == 0 ? "#FFC04A" : "#FFFFFF", 1.4));
        }
    }

    static void Trovao(Tela t, double s)
    {
        if (s % 1.1 > 0.28) return;
        const string raio = "M196,-30 L178,30 L200,38 L182,88 L204,94 L192,146";
        t.Linha(raio, "#706FB4FF", 16); t.Linha(raio, "#9FD0FF", 8); t.Linha(raio, "#FFFFFF", 3.6);
    }

    // Um zumbizinho sai do chão; com o tiro, fica tonto e volta.
    static void Zumbi(Tela t, double subiu, double tiro)
    {
        double y = 292 + (1 - subiu) * 60 + Math.Max(0, tiro - 0.7) * 90;
        t.Dc.PushClip(new RectangleGeometry(new Rect(-80, 150, 140, 142)));
        Em(t, 24 - Math.Min(tiro * 26, 8), y, Math.Sin(tiro * 9) * 7 - Math.Min(tiro * 40, 16), 1, () =>
        {
            t.Forma("M-13,0 L-11,-20 L11,-20 L13,0 Z", "#7A6A86"); t.Cordao("M9,-15 L22,-24", "#A9C487", 5); t.Cordao("M-7,-14 L8,-19", "#A9C487", 5);
            t.Forma("M-18,-34 C-20,-54 18,-56 19,-35 C19,-22 10,-17 0,-17 C-10,-17 -17,-22 -18,-34 Z", "#B4CF92");
            t.Linha("M-10,-50 L-12,-57 M-3,-52 L-3,-59 M5,-51 L8,-58", "#4B4450", 2.4); t.Linha("M9,-47 L15,-43 M11,-49 L10,-43", "#7C9660", 1.5);
            if (tiro > 0) { t.Linha("M-10,-39 L-4,-33 M-4,-39 L-10,-33 M5,-39 L11,-33 M11,-39 L5,-33", "#2B2028", 2); t.Linha("M-5,-25 C-2,-28 0,-22 3,-25 C5,-27 7,-24 8,-25", "#2B2028", 1.8); }
            else { t.Bola(-7, -36, 4.6, "#FFFFFF", 1.5); t.Bola(8, -36, 3.6, "#FFFFFF", 1.5); t.Oval(-6, -36, 1.4, 1.4, Tela.Cor("#2B2028")); t.Oval(8, -35, 1.4, 1.4, Tela.Cor("#2B2028")); t.Forma("M-5,-28 C-1,-29 5,-29 8,-27 C7,-22 -3,-21 -5,-28 Z", "#7A3440", 1.4); }
        });
        t.Dc.Pop();
        if (tiro > 0 && tiro < 0.9) for (int i = 0; i < 3; i++) { double a = tiro * 7 + i * 2.1; Personagem.Estrela(t, 20 + Math.Cos(a) * 22, y - 56 + Math.Sin(a) * 6, 7, "#FFD45E"); }
    }

    static void Fogueira(Tela t, double s)
    {
        double[] x = { 28, 52, 196, 220, 244 };
        for (int i = 0; i < x.Length; i++)
        {
            double f = (0.8 + 0.25 * Math.Sin(s * 11 + i * 2)) * Math.Min(1, s * 1.5);
            Em(t, x[i], 292, 0, f, () => { t.Forma("M-11,0 C-18,-16 -6,-22 -8,-38 C2,-32 3,-24 5,-20 C8,-24 8,-28 7,-31 C16,-20 16,-8 10,0 Z", "#F0434C", 2); t.Lisa("M-6,-1 C-9,-10 -2,-13 -2,-22 C5,-15 8,-8 5,-1 Z", "#FFC23D"); });
        }
    }

    static void Pena(Tela t, double s)
    {
        double y = 246 - Math.Min(s * 34, 100) + Math.Sin(s * 4) * 5;
        Em(t, 34, y, -30 + Math.Sin(s * 3) * 14, 1, () => { t.Brilho(0, 0, 26, "#FFE9A8", 0.7); t.Forma("M-22,10 C-22,-6 -4,-16 20,-14 C18,2 2,12 -14,9 Z", "#FFFFFF", 2); t.Linha("M-27,14 C-14,4 0,-4 14,-10 M-8,5 L-12,-2 M0,0 L-3,-8 M7,-3 L5,-11", "#A9B3C9", 1.5); });
    }

    static void Patrono(Tela t, double s)
    {
        double f = Math.Min(1, s * 1.2);
        t.Dc.PushOpacity(f * (s > 3.3 ? Math.Max(0, 4 - s) / 0.7 : 1));
        t.Dc.PushTransform(new MatrixTransform(new Matrix(-1.05 * f, 0, 0, 1.05 * f, 34 - s * 3, 176 + Math.Sin(s * 5) * 5)));
        t.Brilho(0, -12, 62, "#8FD0FF", 0.9);
        const string cervo = "M-26,-8 C-20,-16 -4,-16 8,-14 L16,-28 C15,-34 19,-38 24,-37 L33,-31 C33,-27 29,-26 26,-26 L20,-6 C18,0 13,2 11,4 L20,18 L16,20 L5,5 L-13,4 L-24,18 L-28,16 L-20,2 C-26,0 -28,-4 -26,-8 Z", chifre = "M22,-37 L16,-53 M19,-45 L26,-53 M18,-48 L9,-54 M25,-37 L31,-51 M28,-44 L37,-50";
        t.Linha(chifre, "#8FD0FF", 5); t.Lisa(cervo, "#F2FAFF"); t.Linha(cervo, "#8FD0FF", 1.6); t.Linha(chifre, "#FFFFFF", 2.4); t.Oval(25, -32, 1.4, 1.4, Tela.Cor("#5FA8E0"));
        t.Dc.Pop(); t.Dc.Pop();
    }

    static void Hawk(Tela t, double chegou, double s, bool ruim)
    {
        double anda = chegou < 1 ? Math.Sin(s * 22) * 3 : 0;
        Em(t, 222 + (1 - chegou) * 46, 291, 0, 0.95, () =>
        {
            t.Linha("M22,-22 C30,-26 30,-14 25,-17 C22,-20 30,-24 32,-19", "#2B2028", 2.2);
            foreach (double x in new[] { -13.0, 11 }) t.Forma(G("M{0},-9 L{1},-9 L{2},0 L{3},0 Z", x - 4, x + 4, x + 3 + anda, x - 4 + anda), "#F2A6B0", 1.8);
            t.Forma("M-24,-20 C-26,-40 22,-42 25,-20 C26,-5 -22,-3 -24,-20 Z", "#FFC2CB"); t.Forma("M6,-32 C14,-34 20,-28 19,-20 C12,-16 4,-20 6,-32 Z", "#8FC46B", 1.5);
            t.Forma("M-10,-40 C-10,-50 2,-52 6,-46 C6,-40 0,-36 -5,-36 Z", "#F2A6B0", 2); t.Forma("M-28,-38 C-32,-47 -24,-51 -18,-46 L-17,-39 Z", "#F2A6B0", 2); t.Bola(5, -40, 2.6, "#FFD45E", 1.2);
            t.Forma("M-34,-26 C-35,-42 -2,-44 -1,-27 C-2,-13 -33,-12 -34,-26 Z", "#FFC2CB"); t.Forma("M-29,-23 C-29,-30 -14,-30 -14,-23 C-14,-17 -29,-17 -29,-23 Z", "#F2909E", 1.8); t.Linha("M-24.5,-24.5 L-24.5,-21.5 M-18.5,-24.5 L-18.5,-21.5", "#8F3E50", 2);
            if (ruim) { t.Linha("M-30,-35 L-25,-31 M-25,-35 L-30,-31 M-13,-35 L-8,-31 M-8,-35 L-13,-31", "#2B2028", 1.9); t.Forma("M-24,-16 C-22,-9 -17,-9 -17,-16 Z", "#8FC46B", 1.4); }
            else { t.Oval(-26.5, -33, 1.9, 2.6, Tela.Cor("#2B2028")); t.Oval(-10, -33, 1.9, 2.6, Tela.Cor("#2B2028")); t.Linha("M-25,-15.6 C-22,-13.6 -19,-13.6 -16,-15.6", "#8F3E50", 1.6); }
        });
        if (ruim) Em(t, 182, 291, 0, 1, () => { t.Forma("M-15,-6 L15,-6 L10,0 L-10,0 Z", "#FFFFFF", 1.8); t.Forma("M-10,-6 C-10,-15 9,-16 10,-6 Z", "#9A7BB0", 1.6); t.Linha("M-4,-18 C-7,-22 -1,-25 -4,-30 M4,-18 C1,-22 7,-25 4,-30", "#8FC46B", 1.8); });
    }

    // O robô ajudante do Tony, virado para a esquerda. x e y são as rodas; gx e gy, a garra a partir delas.
    static void DumE(Tela t, double x, double y, double gx, double gy, double s, Action naGarra = null)
    {
        Em(t, x, y, 0, 1, () =>
        {
            double cx = gx * 0.4 + 20, cy = gy - 12;
            t.Forma("M-20,-6 L-16,-20 L16,-20 L20,-6 Z", "#6C7586"); t.Bola(-13, -5, 5.4, "#2A2E38", 1.8); t.Bola(13, -5, 5.4, "#2A2E38", 1.8); t.Oval(-13, -5, 1.8, 1.8, Tela.Cor("#C9D2E0")); t.Oval(13, -5, 1.8, 1.8, Tela.Cor("#C9D2E0"));
            t.Linha("M-14,-12 L14,-12", "#F2B233", 2.4);
            t.Cordao(G("M0,-22 L{0:0.#},{1:0.#}", cx, cy), "#AEB8C8", 9); t.Cordao(G("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#}", cx, cy, gx + 8, gy), "#AEB8C8", 8);
            t.Bola(0, -22, 6.4, "#F2B233", 1.8); t.Bola(cx, cy, 6.4, "#F2B233", 1.8);
            if (naGarra != null) Em(t, gx - 17, gy + 5, 0, 1, naGarra);
            t.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#} L{4:0.#},{5:0.#} M{0:0.#},{6:0.#} L{2:0.#},{7:0.#} L{4:0.#},{8:0.#}", gx + 2, gy - 4, gx - 8, gy - 12, gx - 16, gy - 7, gy + 4, gy + 12, gy + 9), "#2A2E38", 4);
            t.Forma(G("M{0:0.#},{1:0.#} L{2:0.#},{1:0.#} L{2:0.#},{3:0.#} L{0:0.#},{3:0.#} Z", gx - 3, gy - 9, gx + 14, gy + 9), "#D5DCE8", 2);
            t.Bola(gx + 5, gy, 5, "#2A2E38", 1.4); t.Oval(gx + 4 + Math.Sin(s * 5), gy - 1, 2, 2, Tela.Cor("#8FE0FF"));
        });
    }

    static void Donut(Tela t, double s)
    {
        t.Bola(0, 0, 12, "#E3AE6B", 2); t.Lisa("M-10.6,-1 C-10,-14 10,-14 10.6,-1 C8,3 6,-1 3,2 C0,5 -3,0 -6,3 C-8,4 -10,2 -10.6,-1 Z", "#F48FB1"); t.Bola(0, -0.6, 3.6, "#FFFFFF", 1.6);
        t.Linha("M-7,-5 L-5,-7 M-1,-9 L1.6,-8 M5,-6 L7,-4 M-7.6,0 L-6,0", "#FFF3B8", 1.7);
    }

    static void Escuro(Tela t, double s)
    {
        t.Dc.PushOpacity(Math.Min(1, s * 6));
        t.Dc.DrawEllipse(new RadialGradientBrush(new GradientStopCollection { new GradientStop(Tela.Cor("#F0121422"), 0), new GradientStop(Tela.Cor("#F0121422"), 0.8), new GradientStop(Tela.Cor("#00121422"), 1) }), null, new Point(125, 182), 134, 134);
        t.Dc.Pop();
    }

    // No escuro, a luz do reator: a grande por trás dele, para não lavar o rosto, e a pequena no peito.
    static void Abajur(Tela t, double s) { Escuro(t, 1); t.Brilho(126, 205, (118 + Math.Sin(s * 4) * 4) * Boneco.Suave(Math.Min(1, s / 0.5)), "#5FB4FF", 0.85); }
    static void Reator(Tela t, double s) { double q = Boneco.Suave(Math.Min(1, s / 0.5)); t.Brilho(126, 221, 30 * q, "#8FD4FF", 0.8); t.Brilho(126, 221, 11 * q, "#FFFFFF"); }

    // Vem voando da esquerda e acerta a testa.
    static void Manopla(Tela t, double s)
    {
        double q = Math.Min(1, s / 1.1);
        Em(t, -40 + q * 104, 190 - q * 46, -14, 1.15, () =>
        {
            t.Brilho(-24, 0, 20 + Math.Sin(s * 40) * 4, "#6FE4FF"); t.Forma("M-20,-9 L2,-8 L2,8 L-20,9 Z", "#C8202B"); t.Forma("M-4,-9 L2,-9 L2,9 L-4,9 Z", "#F0B93A", 1.6);
            t.Forma("M2,-8 C10,-10 14,-7 22,-7 C25,-6 25,-3 22,-2.6 L24,-1.6 C26,0 25,3 22,3 C23,6 21,7.6 18,7 C12,9 6,9 2,8 Z", "#C8202B"); t.Bola(9, 0, 3.6, "#E9FDFF", 1.4);
        });
    }

    static void Corte(Tela t, double s)
    {
        double f = Math.Min(1, s * 4);
        if (s > 1.4) return;
        t.Dc.PushOpacity(Math.Min(1, (1.4 - s) * 2));
        Em(t, 66 - s * 9, 206, 0, 0.6 + f * 0.7, () => { t.Brilho(-6, 0, 58, "#9B4DFF", 0.8); t.Forma("M10,-54 C-34,-36 -34,36 10,54 C-14,30 -14,-30 10,-54 Z", "#3A2458", 2); t.Linha("M2,-44 C-26,-26 -26,26 2,44", "#D9B8FF", 2.6); });
        t.Dc.Pop();
    }

    static void Vazio(Tela t, double s)
    {
        double r = Math.Min(1, s * 1.6) * 122;
        var bola = new EllipseGeometry(new Point(125, 184), r, r);
        t.Dc.DrawGeometry(new RadialGradientBrush(Tela.Cor("#4B2F8F"), Tela.Cor("#0B0A1C")), new Pen(Tela.Tinta(Tela.Cor("#C9B8FF")), 3), bola);
        t.Dc.PushClip(bola);
        for (int i = 0; i < 26; i++) { double a = i * 2.4 + s * 0.25, d = 20 + i * 53 % 104; Personagem.Estrela(t, 125 + Math.Cos(a) * d, 184 + Math.Sin(a) * d, 2.5 + i % 4 + Math.Sin(s * 5 + i), i % 3 == 0 ? "#8FE0FF" : "#FFFFFF"); }
        for (int i = 0; i < 3; i++) { double f = (s * 0.5 + i / 3.0) % 1; t.Dc.DrawEllipse(null, new Pen(Tela.Tinta(Color.FromArgb((byte)(200 * (1 - f)), 190, 225, 255)), 2), new Point(125, 184), f * 122, f * 122); }
        t.Dc.Pop();
    }

    static void Aureola(Tela t, double s)
    {
        t.Brilho(125, 170, 128, "#BFE6FF", 0.8);
        for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6 + s * 0.3; t.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#}", 125 + Math.Cos(a) * 96, 170 + Math.Sin(a) * 96, 125 + Math.Cos(a) * 116, 170 + Math.Sin(a) * 116), "#FFFFFF", 3); }
    }

    static void Despertador(Tela t, double s)
    {
        Em(t, 28 + Math.Sin(s * 60) * 2, 270, Math.Sin(s * 50) * 7, 1, () =>
        {
            t.Linha("M-10,14 L-14,20 M10,14 L14,20", "#2B2028", 4); t.Bola(-11, -17, 6.5, "#FFD45E", 2); t.Bola(11, -17, 6.5, "#FFD45E", 2); t.Linha("M0,-17 L0,-23", "#2B2028", 3);
            t.Bola(0, 0, 18, "#F2607C"); t.Bola(0, 0, 13, "#FFFFFF", 1.6); t.Linha("M0,0 L0,9 M0,0 L-6,5", "#2B2028", 2.2);
        });
        t.Linha("M-2,240 L-8,234 M56,240 L62,234 M28,232 L28,224", "#F2607C", 2.6);
    }

    static void Fumaca(Tela t, double s)
    {
        if (s > 0.6) return;
        double f = s / 0.6;
        t.Dc.PushOpacity(1 - f);
        for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4 + 0.3; t.Bola(125 + Math.Cos(a) * (24 + f * 60), 232 + Math.Sin(a) * (18 + f * 44), 25 - f * 11, "#FFFFFF", 1.6); }
        t.Dc.Pop();
    }

    // ---------- transfiguração do Mahito ----------

    // Corpo, bola de carne e criatura são o mesmo contorno, medido em raios a partir do meio: por isso um vira o outro sem troca de desenho.
    const int Raios = 96;
    static readonly Point MeioDaCarne = new Point(125, 226);
    static double[] silhueta;

    static double Bola(int i) // redonda em cima e assentada no chão
    {
        double a = i * Math.PI * 2 / Raios, n = Math.Sin(a) < 0 ? 2.1 : 3.4;
        return Math.Pow(Math.Pow(Math.Abs(Math.Cos(a)) / 90, n) + Math.Pow(Math.Abs(Math.Sin(a)) / (n < 3 ? 78 : 63.5), n), -1 / n);
    }

    // Vai de 0 a 1, passa um pouco e assenta.
    static double Salta(double x) { return x <= 0 ? 0 : 1 - Math.Exp(-6.5 * x) * Math.Cos(9 * x); }

    static Point NaCarne(double[] r, int i, double quanto, double chao = 289)
    {
        double a = i * Math.PI * 2 / Raios;
        return new Point(MeioDaCarne.X + Math.Cos(a) * r[i] * quanto, Math.Min(chao, MeioDaCarne.Y + Math.Sin(a) * r[i] * quanto));
    }

    // Os raios da criatura parada, com a juba ainda baixa.
    static double[] Silhueta()
    {
        if (silhueta != null) return silhueta;
        var r = new double[Raios];
        foreach (string g in new[] { CorpoCriatura(0), CaraCriatura, JubaCriatura(0, 0.12) })
        {
            PathGeometry p = Personagem.Tela.Ler(g).GetFlattenedPathGeometry();
            for (int i = 0; i < 3000; i++)
            {
                Point q, d;
                p.GetPointAtFractionLength(i / 3000.0, out q, out d);
                Vector v = q + new Vector(-8, 0) - MeioDaCarne;
                int k = ((int)Math.Round(Math.Atan2(v.Y, v.X) / (Math.PI * 2) * Raios) + Raios) % Raios;
                r[k] = Math.Max(r[k], v.Length);
            }
        }
        for (int i = 0; i < Raios; i++) if (r[i] == 0) r[i] = r[(i + Raios - 1) % Raios];
        return silhueta = r;
    }

    static string Contorno(double[] r, double chao = 289)
    {
        Func<int, Point> p = i => NaCarne(r, (i + Raios) % Raios, 1, chao);
        Func<int, Point> entre = i => p(i) + (p(i + 1) - p(i)) / 2;
        var g = new System.Text.StringBuilder(G("M{0:0.#},{1:0.#} ", entre(-1).X, entre(-1).Y));
        for (int i = 0; i < Raios; i++) g.Append(G("Q{0:0.#},{1:0.#} {2:0.#},{3:0.#} ", p(i).X, p(i).Y, entre(i).X, entre(i).Y));
        return g.Append("Z").ToString();
    }

    // Pele com sombra embaixo, brilho em cima e costuras que esticam junto. Devolve o contorno.
    static string Pele(Tela t, double[] r, double costura)
    {
        string forma = Contorno(r);
        t.Contorno(Personagem.Tela.Ler(forma), 4.4);
        t.Lisa(forma, "#FBE3C8");
        t.Dentro(forma, d =>
        {
            Point de = NaCarne(r, 2, 1), baixo = NaCarne(r, 24, 0.62), ate = NaCarne(r, 46, 1);
            d.Lisa(G("M{0:0.#},{1:0.#} Q{2:0.#},{3:0.#} {4:0.#},{5:0.#} L-20,300 L300,300 Z", de.X + 6, de.Y, baixo.X + 14, baixo.Y + 10, ate.X - 6, ate.Y + 34), "#E3BE9A");
            Point b1 = NaCarne(r, 58, 0.84), b2 = NaCarne(r, 66, 0.94), b3 = NaCarne(r, 76, 0.86);
            d.Pincel(G("M{0:0.#},{1:0.#} Q{2:0.#},{3:0.#} {4:0.#},{5:0.#}", b1.X, b1.Y, b2.X, b2.Y, b3.X, b3.Y), "#FFF6E6", 6);
            if (costura > 0.05) foreach (int i in new[] { 6, 30, 44, 60, 80 })
            {
                Point c = NaCarne(r, i, 0.58);
                Em(d, c.X, c.Y, i * 47, costura * (0.8 + i % 4 * 0.14), () => d.Linha("M-15,2 C-6,-3 6,-3 15,2 M-9,-5 L-8,4 M-1,-6 L-0.6,3 M7,-5.4 L7.6,3.6", "#A98566", 1.7));
            }
        });
        t.Banho(Personagem.Tela.Ler(forma), Personagem.Luz(Personagem.SombraDaPele, 0.5));
        return forma;
    }

    // Até onde a carne já tomou o corpo, a partir do peito.
    public static Geometry Mancha(double q, double s)
    {
        var r = new double[Raios];
        for (int i = 0; i < Raios; i++) r[i] = Math.Max(1, 230 * q * (1 + 0.2 * Calombos(i * Math.PI * 2 / Raios, s * 0.5)));
        return Geometry.Parse(Contorno(r, 400)); // muda em todo quadro: não adianta guardar
    }

    // A carne estufa por trás do corpo, em calombos, até engolir tudo. q vai de 0 a 1.
    public static void Massa(Tela t, double q, double s)
    {
        if (q <= 0) return;
        q = Math.Min(1, q);
        var r = new double[Raios];
        for (int i = 0; i < Raios; i++)
        {
            double a = i * Math.PI * 2 / Raios, atraso = 0.5 + 0.5 * Math.Sin(3 * a + 0.7);
            r[i] = Bola(i) * (0.2 + 0.8 * Boneco.Suave(q * 1.35 - 0.35 * atraso) + Calombos(a, s) * (0.05 + 0.5 * q * (1 - q)));
        }
        Pele(t, r, q);
    }

    static double Calombos(double a, double s) { return 0.55 * Math.Sin(5 * a + s * 8) + 0.45 * Math.Sin(8 * a - s * 11 + 1); }

    // A bola de carne vira a criatura: estica até a forma dela, a juba espeta, os olhos abrem e o sorriso rasga. De trás para a frente, desfaz.
    static void Nascer(Tela t, double q, double s)
    {
        double f = Salta(q / 0.5 - 0.1), aparece = Boneco.Suave((q - 0.22) / 0.14);
        double[] fim = Silhueta(), r = new double[Raios];
        for (int i = 0; i < Raios; i++) r[i] = (Bola(i) + (fim[i] - Bola(i)) * f) * (1 + Calombos(i * Math.PI * 2 / Raios, s) * 0.05 * Math.Max(0, 1 - f));
        if (aparece < 1)
        {
            string forma = Pele(t, r, 1 - aparece);
            if (aparece <= 0) return;
            t.Dc.PushClip(Personagem.Tela.Ler(forma)); t.Dc.PushOpacity(aparece);
        }
        Criatura(t, 0, 0.12 + 0.88 * Salta((q - 0.38) / 0.45), Boneco.Suave((q - 0.52) / 0.1), Salta((q - 0.64) / 0.36));
        if (aparece < 1) { t.Dc.Pop(); t.Dc.Pop(); }
    }

    const double Rasteja = 4.4; // velocidade da criatura; de 2π em 2π ela volta ao mesmo lugar

    // Comprido e liso, afinando até a cauda. k de 0, esticado, a 1, encolhido em arco.
    static Point[] CostasCriatura(double k)
    {
        double xt = 262 - 30 * k, yh = 215 - 6 * k, longo = xt - 34 - 142;
        return new[] { new Point(142, yh), new Point(142 + longo * 0.36, yh + 9 - 14 * k), new Point(142 + longo * 0.72, 236 - 20 * k), new Point(xt - 34, 245 - 2 * k) };
    }

    static string CorpoCriatura(double k)
    {
        Point[] c = CostasCriatura(k); double xt = 262 - 30 * k;
        return G("M90,289 L90,{0:0.#} C108,{1:0.#} 128,{1:0.#} {2:0.#},{3:0.#} C{4:0.#},{5:0.#} {6:0.#},{7:0.#} {8:0.#},{9:0.#} C{10:0.#},{11:0.#} {12:0.#},264 {12:0.#},{13:0.#} C{12:0.#},288 {14:0.#},289 {15:0.#},289 L{16:0.#},289 C{17:0.#},{18:0.#} 160,{18:0.#} 134,289 Z",
            c[0].Y + 6, c[0].Y - 4, c[0].X, c[0].Y, c[1].X, c[1].Y, c[2].X, c[2].Y, c[3].X, c[3].Y, c[3].X + (c[3].X - c[2].X) * 0.6, c[3].Y + (c[3].Y - c[2].Y) * 0.6, xt, 279, xt - 2, xt - 7, xt - 24, xt - 50, 289 - 22 * k);
    }

    // Testa caída para trás, nariz e queixo para a frente.
    const string CaraCriatura = "M106.9,289.0 L18.9,289.0 C9.0,289.0 4.6,282.3 8.3,274.9 C7.7,272.0 9.0,269.8 11.4,268.3 C2.8,266.1 -0.3,255.0 7.1,246.1 C9.6,239.4 12.1,232.8 15.8,226.8 C20.7,218.0 26.3,212.0 33.1,207.6 C59.8,193.5 103.2,205.4 113.1,233.5 L115.6,289.0 Z";

    static readonly double[] JubaFora = { 31.3, 213.5, 46.2, 197.2, 43.1, 202.4, 64.8, 186.9, 60.4, 192.8, 88.3, 180.2, 80.9, 188.4, 115.6, 175.8, 106.9, 185.4, 133.0, 186.9, 125.5, 192.8, 152.8, 196.5, 141.0, 203.9, 165.2, 218.7, 150.3, 221.7, 172.6, 239.4, 154.7, 240.2, 167.7, 260.1, 152.8, 259.4, 165.2, 281.6, 146.6, 277.2 }, JubaDentro = { 98.2, 289.0, 92.0, 282.3, 104.4, 276.4, 95.8, 269.0, 107.5, 261.6, 97.0, 254.2, 108.8, 246.8, 95.8, 240.9, 105.7, 232.0, 90.8, 229.8, 98.2, 220.2, 82.1, 221.7, 85.8, 212.0, 68.5, 216.5, 71.0, 206.9, 53.6, 214.3, 54.8, 206.1, 41.2, 215.7, 37.5, 209.8 };

    // Pares de raiz e ponta: as pontas crescem com espeta e balançam.
    static void Tufos(System.Text.StringBuilder g, double[] p, double s, double espeta)
    {
        Func<int, Point> em = i => new Point(p[i * 2], p[i * 2 + 1]);
        for (int i = 1; i + 1 < p.Length / 2; i += 2)
        {
            Point a = em(i - 1), b = em(i + 1), meio = a + (b - a) / 2, ponta = meio + (em(i) - meio) * espeta + new Vector(Math.Sin(s * 5 + i * 0.7) * 1.3, Math.Cos(s * 5 + i * 0.7)) * espeta;
            Vector sobe = ponta - a, desce = b - ponta;
            Point q1 = a + sobe * 0.5 + new Vector(sobe.Y, -sobe.X) * 0.16, q2 = ponta + desce * 0.5 - new Vector(desce.Y, -desce.X) * 0.1;
            g.Append(G("Q{0:0.#},{1:0.#} {2:0.#},{3:0.#} Q{4:0.#},{5:0.#} {6:0.#},{7:0.#} ", q1.X, q1.Y, ponta.X, Math.Min(288, ponta.Y), q2.X, q2.Y, b.X, b.Y));
        }
    }

    // Por fora a juba vai jogada para trás; por dentro, em bicos, faz a moldura do rosto.
    static string JubaCriatura(double s, double espeta)
    {
        var g = new System.Text.StringBuilder(G("M{0:0.#},{1:0.#} ", JubaFora[0], JubaFora[1]));
        Tufos(g, JubaFora, s, espeta);
        g.Append(G("L147.8,289.0 L{0:0.#},{1:0.#} ", JubaDentro[0], JubaDentro[1]));
        Tufos(g, JubaDentro, s + 1, espeta);
        return g.Append("Z").ToString();
    }

    // A forma do Mahito: deitado, com cara de deboche, juba e um corpo costurado que encolhe, sobe em arco e se estica para andar.
    static void Criatura(Tela t, double s, double espeta, double abre, double sorri)
    {
        double k = 0.5 - 0.5 * Math.Cos(s * Rasteja);
        const string pele = "#FBE3C8", dobra = "#E8C6A3", linha = "#A98566", pelo = "#93AAB3", tinta = "#0F0E13";
        t.Dc.PushTransform(new TranslateTransform(-8 * Math.Cos(s * Rasteja), 0));
        // corpo
        string corpo = CorpoCriatura(k);
        t.Lisa(corpo, pele);
        t.Dentro(corpo, d =>
        {
            d.Lisa(G("M84,292 L84,278 C130,{0:0.#} 180,{0:0.#} 266,272 L266,292 Z", 283 - 18 * k), dobra);
            Point[] c = CostasCriatura(k);
            foreach (double u in new[] { 0.52, 0.99 })
            {
                double v = 1 - u, x = v * v * v * c[0].X + 3 * v * v * u * c[1].X + 3 * v * u * u * c[2].X + u * u * u * c[3].X, y = v * v * v * c[0].Y + 3 * v * v * u * c[1].Y + 3 * v * u * u * c[2].Y + u * u * u * c[3].Y, h = 290 - y;
                d.Linha(G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {2:0.#},{4:0.#} {5:0.#},292", x, y - 3, x + 7, y + h * 0.3, y + h * 0.7, x + 1), linha, 2);
                foreach (double f in new[] { 0.38, 0.56 }) d.Linha(G("M{0:0.#},{1:0.#} L{2:0.#},{3:0.#}", x - 2, y + h * f - 1, x + 12, y + h * f + 1), linha, 1.8);
            }
        });
        t.Banho(Personagem.Tela.Ler(corpo), Personagem.Luz(Personagem.SombraDaPele, 0.4)); t.Contorno(Personagem.Tela.Ler(corpo), 2.6);
        // cara
        t.Lisa(CaraCriatura, pele);
        t.Dentro(CaraCriatura, d => d.Lisa("M12.7,289.0 C41.2,291.2 72.2,288.3 89.6,269.0 C97.0,254.2 99.5,232.0 90.8,214.3 L118.7,209.8 L118.7,292.7 L12.7,292.7 Z", dobra));
        t.Banho(Personagem.Tela.Ler(CaraCriatura), Personagem.Luz(Personagem.SombraDaPele, 0.4)); t.Contorno(Personagem.Tela.Ler(CaraCriatura), 2.6);
        // juba
        string juba = JubaCriatura(s, espeta);
        t.Lisa(juba, pelo);
        t.Dentro(juba, d =>
        {
            d.Lisa("M106.9,292.7 C125.5,276.4 129.2,246.8 118.1,218.7 C136.7,223.1 147.8,239.4 150.3,261.6 L147.8,292.7 Z", "#7C939D");
            d.Pincel("M59.8,202.4 C67.2,196.5 74.7,195.0 82.1,196.5 M78.4,206.9 C89.6,199.5 100.7,198.0 111.9,202.4 M99.5,215.7 C109.4,209.8 123.0,209.8 133.0,215.7 M113.1,230.5 C123.0,227.6 134.2,230.5 142.9,237.9 M115.6,246.8 C126.8,245.3 136.7,249.8 144.1,258.7 M113.1,263.1 C123.0,263.1 133.0,267.5 140.4,274.9", "#54707C", 2);
            d.Pincel("M49.9,203.9 C56.1,196.5 62.3,195.0 68.5,196.5 M92.0,199.5 C103.2,192.1 113.1,193.5 123.0,199.5", "#C3D3D9", 2.4);
        });
        t.Banho(Personagem.Tela.Ler(juba), Personagem.Luz(pelo)); t.Contorno(Personagem.Tela.Ler(juba), 2.6);
        // testa franzida, olheiras e narinas
        t.Linha("M33.1,218.7 C35.0,220.9 36.2,223.1 36.9,226.8 M43.1,217.2 C41.2,220.2 40.6,223.1 41.2,226.8 M47.4,226.1 C53.6,222.4 61.0,223.9 66.6,229.8 M16.4,224.6 C20.1,220.9 24.5,221.7 28.8,226.1 M48.6,246.8 C53.6,249.8 59.8,249.8 64.1,246.8 M18.3,243.1 C21.4,246.1 25.1,246.1 28.2,243.9", linha, 1.5);
        t.Linha("M26.3,253.5 L28.2,256.4 M36.2,256.4 L38.7,254.2", tinta, 2.4);
        // olhos meio fechados, um de cada cor
        bool pisca = s % 2.6 > 2.46 || abre < 0.25;
        foreach (bool longe in new[] { true, false })
        {
            string cima = longe ? "M15.8,234.2 C19.5,229.1 26.3,229.8 31.9,237.9" : "M45.5,237.9 C51.1,230.5 62.3,231.3 71.0,241.6";
            if (pisca) { t.Pincel(longe ? "M15.8,235.0 C20.1,240.2 26.3,240.9 31.3,237.2" : "M45.5,237.2 C52.4,243.1 62.3,244.6 70.3,240.2", tinta, 3); continue; }
            string olho = cima + (longe ? " C26.3,243.1 18.9,241.6 15.8,234.2 Z" : " C62.3,247.6 49.9,246.1 45.5,237.9 Z");
            t.Dc.PushTransform(new ScaleTransform(1, abre, 60, 237));
            t.Lisa(olho, "#FFFFFF");
            Point o = longe ? new Point(23.2, 235.0) : new Point(56.7,237.2);
            t.Dentro(olho, d => { d.Oval(o.X, o.Y, longe ? 4.2 : 5.6, 6.4, Tela.Cor("#16233E")); d.Oval(o.X, o.Y + 0.6, longe ? 3.2 : 4.5, 5.2, Tela.Cor(longe ? "#6F8F9C" : "#2F5AA6")); d.Oval(o.X, o.Y, 1.7, 2.3, Tela.Cor(tinta)); d.Oval(o.X - 1.7, o.Y - 1.2, 1.3, 1.3, Colors.White); });
            t.Contorno(Personagem.Tela.Ler(olho), 1.3); t.Pincel(cima, tinta, 3.4);
            t.Dc.Pop();
        }
        // o sorriso vai de um lado ao outro do rosto e treme quando ele ri
        double ri = Math.Sin(s * 8) * 1.3;
        t.Dc.PushTransform(new ScaleTransform(0.35 + 0.65 * sorri, Math.Max(0.06, sorri), 44, 276));
        string boca = G("M12.1,269.0 C33.8,280.9 64.8,279.4 82.1,260.9 C78.4,{0:0.#} 47.4,{1:0.#} 21.4,{2:0.#} C15.2,{3:0.#} 11.4,274.9 12.1,269.0 Z", 281 + ri, 287 + ri, 283 + ri, 281 + ri);
        t.Lisa(boca, "#FFFFFF");
        t.Dentro(boca, d => { d.Lisa("M10.2,280.9 C35.0,289.7 66.0,285.3 83.4,263.1 L84.6,295.7 L10.2,295.7 Z", "#DDE1E8"); d.Linha("M12.7,274.9 C35.0,285.3 63.5,283.1 80.9,263.8", "#7C8593", 1.2); d.Linha("M20.1,272.0 L19.5,285.3 M28.8,274.9 L28.2,288.3 M38.7,276.4 L38.7,289.7 M48.6,276.4 L49.3,289.0 M58.6,274.2 L60.4,286.8 M67.9,270.5 L71.0,282.3", "#A9B0BC", 1); });
        t.Contorno(Personagem.Tela.Ler(boca), 2);
        t.Linha("M78.4,258.7 C81.5,257.9 85.2,260.9 85.2,265.3", tinta, 2.2);
        t.Dc.Pop();
        t.Dc.Pop();
    }

    static void Aranha(Tela t, double s)
    {
        double y = Math.Min(188, 40 + s * 75) + Math.Sin(s * 3) * 3;
        t.Linha(G("M40,20 L40,{0:0.#}", y - 8), "#D8D4E0", 1.3);
        Em(t, 40, y, Math.Sin(s * 2.2) * 8, 1, () =>
        {
            t.Linha("M-6,-4 C-14,-12 -18,-6 -19,2 M-7,0 C-14,-4 -17,4 -16,9 M-6,3 C-11,4 -12,10 -10,14 M6,-4 C14,-12 18,-6 19,2 M7,0 C14,-4 17,4 16,9 M6,3 C11,4 12,10 10,14", "#2B2028", 2);
            t.Bola(0, 0, 9, "#4A4452", 2); t.Bola(-3.4, 1, 3.2, "#FFFFFF", 1); t.Bola(3.4, 1, 3.2, "#FFFFFF", 1); t.Oval(-2.8, 1.6, 1.4, 1.7, Tela.Cor("#2B2028")); t.Oval(2.8, 1.6, 1.4, 1.7, Tela.Cor("#2B2028")); t.Linha("M-2,5.6 C-1,6.8 1,6.8 2,5.6", "#96EE4C", 1.3);
        });
    }
}
