using System;
using System.Collections.Generic;
using System.Linq;

public enum Gesto { Anda, Corre, Engatinha, Persegue, Mania, Cena, Senta, Le, Deita, Dorme, Voa, Pula, Escala }

// O que cada um prefere fazer sozinho: a porcentagem de cada gesto, somando 100, e o que diz quando vai dormir.
public class Rotina
{
    public int Anda, Corre, Engatinha, Persegue, Mania, Cena, Senta, Le, Deita, Dorme, Voa, Pula, Escala; // Persegue: corre atrás do mouse; Mania: o gesto dele; Pula: para cima de uma janela
    public string[] Sono;

    public int[] Pesos { get { return new[] { Anda, Corre, Engatinha, Persegue, Mania, Cena, Senta, Le, Deita, Dorme, Voa, Pula, Escala }; } } // na ordem de Gesto

    // Em cima de uma janela não há parede nem mouse por perto: esses gestos viram vontade de sair dali, que nunca fica menor que 12, para ninguém morar lá.
    public Gesto Sortear(double r, bool naJanela)
    {
        int[] p = Pesos;
        if (naJanela) { p[(int)Gesto.Pula] = Math.Max(12, Pula + Escala + Persegue); p[(int)Gesto.Escala] = p[(int)Gesto.Persegue] = 0; }
        r *= p.Sum();
        int i = 0;
        while (i < p.Length - 1 && r >= p[i]) r -= p[i++];
        return (Gesto)i;
    }
}

public static partial class Roteiro
{
    public static readonly Dictionary<string, Rotina> Rotinas = new Dictionary<string, Rotina>
    {
        { "Homem de Ferro", new Rotina { Anda = 14, Corre = 3, Persegue = 3, Mania = 12, Cena = 18, Senta = 3, Le = 5, Dorme = 1, Voa = 32, Pula = 4, Escala = 5, // voa sempre que pode
            Sono = new[] { "Vou piscar demorado. Sexta-feira, segura as pontas.", "Se o mundo acabar, me liga. Depois das dez." } } },
        { "Capitão América", new Rotina { Anda = 22, Corre = 20, Engatinha = 2, Persegue = 3, Mania = 13, Cena = 15, Senta = 4, Le = 8, Dorme = 1, Pula = 6, Escala = 6, // corre sem cansar
            Sono = new[] { "Só um cochilo, filho. Prometo não passar de um ano.", "Vou esticar as canelas. Alvorada às cinco, hein!" } } },
        { "Thor", new Rotina { Anda = 18, Corre = 4, Persegue = 4, Mania = 18, Cena = 20, Senta = 4, Le = 1, Deita = 2, Dorme = 3, Voa = 20, Pula = 3, Escala = 3, // barulho e festa; livro, quase nunca
            Sono = new[] { "Comi demais. Vou hibernar que nem URSO!", "Se tremer tudo, é só meu ronco! BOA NOITE!" } } },
        { "Leon", new Rotina { Anda = 30, Corre = 8, Engatinha = 10, Persegue = 3, Mania = 14, Cena = 13, Senta = 4, Le = 4, Dorme = 1, Pula = 6, Escala = 7, // vive em ronda e não relaxa
            Sono = new[] { "Dez minutos. Um olho fechado, outro não.", "Beleza. Ninguém abre porta nenhuma." } } },
        { "Johnny Silverhand", new Rotina { Anda = 18, Corre = 3, Persegue = 2, Mania = 27, Cena = 18, Senta = 12, Le = 2, Deita = 7, Dorme = 4, Pula = 4, Escala = 3, // guitarra na maior parte do tempo
            Sono = new[] { "Intervalo. Quem encostar na guitarra perde o dedo.", "Vou apagar. Não me acorda por besteira, samurai." } } },
        { "Harry Potter", new Rotina { Anda = 12, Corre = 10, Engatinha = 3, Persegue = 12, Mania = 10, Cena = 14, Senta = 4, Le = 6, Deita = 1, Dorme = 2, Voa = 20, Pula = 3, Escala = 3, // vassoura, e o mouse é o pomo
            Sono = new[] { "Só cinco minutinhos. Se for prova, eu não tô.", "Nox. Putz, esqueci o dever. Amanhã." } } },
        { "Meliodas", new Rotina { Anda = 22, Corre = 5, Engatinha = 1, Persegue = 4, Mania = 14, Cena = 18, Senta = 9, Le = 1, Deita = 10, Dorme = 6, Pula = 6, Escala = 4, // tranquilo, sempre com tempo
            Sono = new[] { "Fechei por uma horinha. Hehe. Ou três.", "Hawk, cuida do balcão. E não come o balcão." } } },
        { "Satoru Gojo", new Rotina { Anda = 16, Corre = 1, Persegue = 3, Mania = 11, Cena = 19, Senta = 10, Le = 3, Deita = 9, Dorme = 5, Voa = 19, Pula = 3, Escala = 1, // folgado: não corre nem escala, flutua
            Sono = new[] { "Tô de venda. Vai saber se eu dormi, né?~", "Soninho de beleza. Não que eu precise~" } } },
        { "Mahito", new Rotina { Anda = 12, Corre = 8, Engatinha = 15, Persegue = 10, Mania = 12, Cena = 18, Senta = 2, Le = 8, Deita = 2, Dorme = 1, Pula = 6, Escala = 6, // não para quieto e adora andar que nem bicho
            Sono = new[] { "Vocês fecham o olho e somem?! Quero! Como faz?", "Vou dormir virado do avesso. Hihi. Boa noite!" } } },
        { "Sam", new Rotina { Anda = 26, Corre = 3, Engatinha = 1, Persegue = 3, Mania = 10, Cena = 16, Senta = 14, Le = 14, Deita = 6, Dorme = 3, Pula = 2, Escala = 2, // calma: passeia, senta e lê
            Sono = new[] { "Tá, vou dormir. Tomara que amanhã seja sábado.", "Me acorda se for sexta. Não, pera. Não acorda." } } },
        { "Billie Eilish", new Rotina { Anda = 14, Corre = 1, Engatinha = 1, Persegue = 1, Mania = 14, Cena = 13, Senta = 11, Le = 3, Deita = 16, Dorme = 24, Pula = 1, Escala = 1, // dorme e deita; escalar é a última coisa que faria
            Sono = new[] { "Mó sono.", "Tô com sono. De novo. Sei lá.", "Vou deitar. Que preguiça de ficar em pé.", "Cinco minutos. Ou cinco horas. Tanto faz.", "Acordei. Não gostei. Vou voltar.", "Shh. A aranha dormiu." } } },
        { "Tony Stark", new Rotina { Anda = 28, Corre = 5, Engatinha = 2, Persegue = 3, Mania = 18, Cena = 20, Senta = 5, Le = 12, Dorme = 1, Pula = 3, Escala = 3, // de uma bancada para a outra; quase não dorme
            Sono = new[] { "Não tô dormindo. Tô renderizando.", "Dois minutinhos, Jarvis. Dois. Conta devagar." } } },
        { "Ashley", new Rotina { Anda = 20, Corre = 14, Engatinha = 12, Persegue = 8, Mania = 10, Cena = 17, Senta = 7, Le = 5, Deita = 2, Dorme = 2, Pula = 2, Escala = 1, // corre, se abaixa e procura companhia; altura, não
            Sono = new[] { "Vou dormir. Luz acesa, tá? TÁ? Ninguém apaga!", "Quem fica de vigia? Alguém? ...Gente?" } } },
        { "Olivia Rodrigo", new Rotina { Anda = 20, Corre = 6, Engatinha = 1, Persegue = 3, Mania = 24, Cena = 20, Senta = 9, Le = 8, Deita = 4, Dorme = 2, Pula = 2, Escala = 1, // canta, faz drama e anota no caderno
            Sono = new[] { "Dormir agora? Bad idea, right? ...Tá, boa noite.", "Se eu falar dormindo, anota! Pode ser música!" } } },
        { "1155 do ET", new Rotina { Anda = 18, Corre = 7, Engatinha = 6, Persegue = 4, Mania = 22, Cena = 20, Senta = 9, Le = 3, Deita = 3, Dorme = 2, Pula = 4, Escala = 2, // mostra a placa, testa sucata e procura parafuso de quatro
            Sono = new[] { "Modo de suspensão. Não puxa da tomada, hein?", "Vou hibernar. Deixa a ventoinha ligada, me acalma." } } },
        { "Ana Jords", new Rotina { Anda = 26, Corre = 1, Engatinha = 1, Persegue = 1, Mania = 20, Cena = 20, Senta = 12, Le = 12, Deita = 1, Dorme = 2, Pula = 1, Escala = 3, // anda reto, lê, mostra o planner e risca a lista
            Sono = new[] { "Dormir é o hábito número um, tá? Boa noite.", "Dez e meia. Tá no planner, eu só obedeço." } } },
    };
}
