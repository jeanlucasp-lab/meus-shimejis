using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using Tela = Personagem.Tela;

// O que um personagem faz num pedaço do encontro. X é a distância do meio da roda e Sobe a altura do chão, os dois no fim do pedaço.
public class Papel : Passo
{
    public double X = double.NaN, Sobe, Pulo, Gira, Em; // Pulo: altura do arco no caminho; Gira: graus; Em: segundos para chegar, ou zero para a duração toda
    public int Olha; // -1 esquerda, 1 direita, 0 para quem está falando
    public bool Reto; // sem acelerar nem frear no caminho
    public bool Freia; // vem correndo e para
    public Papel Caminho; // o que faz até chegar em X, quando precisa ir andando
    public Papel Indo(double dx) { var p = (Papel)MemberwiseClone(); p.Pose = Math.Abs(dx) < 60 ? Estado.Andando : Estado.Correndo; p.Gesto = null; p.Pulo = 0; p.Olha = Math.Sign(dx); return p; }
    public bool Rodopia, Sacou; // Sacou: a arma das costas está na mão
}

public class Ato
{
    public double Dura = 1;
    public Papel[] Quem;
    public Action<Tela, double> Palco; // na frente de todos; a origem é o chão, no meio da roda
}

public class Fala { public int Quem, Cara; public char Jeito; public string Texto; }

// Uma interação de dois ou três: quem faz cada papel, o que falam e onde cada um está agora.
public class Cena
{
    public string Nome, Coisa, Marca; // Marca: como ela é lembrada em vistas.txt
    public Personagem[] Quem;
    public Fala[] Falas;
    public Vector[] Onde;
    public double Relogio; // segundos desde o começo
    public bool NoAr, Vira; // começa com um deles caindo em cima do outro; Vira: para que lado
    public double Chega = 0.4, Arco;
    public bool Trio { get { return Quem.Length == 3; } }

    public static double Leitura(string texto) { return Math.Max(1.5, 1 + texto.Length * 0.052); }

    // No trio, quem comanda fica no meio; na dupla, os dois ficam frente a frente.
    public int Sinal(int i) { return Trio ? (i == 0 ? 0 : i == 1 ? 1 : -1) : i == 0 ? 1 : -1; }
    public double Casa(int i) { return Sinal(i) * (Trio ? 132 : 68); }

    public Ato Ato(double dura, Action<Tela, double> palco, Func<int, Papel> cada)
    {
        return new Ato { Dura = dura, Palco = palco, Quem = Enumerable.Range(0, Quem.Length).Select(cada).ToArray() };
    }

    public Ato Ato(double dura, Action<Tela, double> palco, params Papel[] quem) { return new Ato { Dura = dura, Palco = palco, Quem = quem }; }

    // Um pedaço de conversa: quem fala gesticula e chega mais perto; os outros reagem no rosto.
    public Ato Fala(int n, params double[] x)
    {
        Fala f = Falas[n];
        Func<int, double> onde = i => x.Length > i ? x[i] : Casa(i);
        return Ato(Leitura(f.Texto), null, i =>
        {
            if (i != f.Quem) return new Papel { X = onde(i), Cara = Ouvindo(f.Cara), Em = 0.4, Pulo = f.Cara == Personagem.Bravo || f.Cara == Personagem.Susto ? 9 : 0 };
            var p = new Papel { X = onde(i) - Math.Sign(onde(i)) * 9, Cara = f.Cara, Fala = f.Texto, Em = 0.35, Pose = Estado.Mania, Gesto = "fala" };
            switch (f.Jeito)
            {
                case 'Q': p.Pose = Estado.Parado; break;
                case 'A': p.Pose = Estado.Acenando; break;
                case 'P': p.Gesto = "aponta"; break;
                case 'V': p.Pose = Estado.Vergonha; break;
                case 'D': p.Pose = Estado.Deitado; break;
                case 'S': p.Pose = Estado.Sentado; break;
                case 'C': p.Pose = Estado.Caiu; break;
                case 'E': p.Gesto = "ergue"; break;
                case 'G': p.Gesto = "danca"; break;
                case 'M': p.Gesto = "alma"; break;
                case 'J': p.Pulo = 26; break;
            }
            return p;
        });
    }

    static int Ouvindo(int cara)
    {
        switch (cara)
        {
            case Personagem.Feliz: case Personagem.Encantado: return Personagem.Feliz;
            case Personagem.Bravo: case Personagem.Susto: case Personagem.Tonto: return Personagem.Surpreso;
            default: return Personagem.Normal;
        }
    }

    // Põe uma fala no meio da ação.
    public Ato Com(Ato a, int n)
    {
        if (n >= Falas.Length) return a;
        Papel p = a.Quem[Falas[n].Quem];
        p.Fala = Falas[n].Texto; p.Cara = Falas[n].Cara;
        return a;
    }
}

// Conduz a cena: leva cada um de onde estiver até o lugar dele e segue os pedaços até o fim.
public class Encontro
{
    public readonly Cena Cena;
    public readonly bool Espelhado; // a cena é escrita para um lado; se os personagens estão trocados, tudo vira
    public int No; // pedaço atual
    public double Tempo; // segundos dentro dele
    Ato[] atos;
    readonly Vector[] de;
    readonly double[] giro, giroDe;

    public Ato Agora { get { return atos[No]; } }
    public Papel De(int i) { Papel p = Agora.Quem[i]; return p.Caminho != null && Tempo < p.Em ? p.Caminho : p; }
    public Vector Onde(int i) { Vector v = Cena.Onde[i]; return Espelhado ? new Vector(-v.X, v.Y) : v; }
    public double Giro(int i) { return Espelhado ? -giro[i] : giro[i]; }

    // inicio: onde cada um está, contado do meio da roda, na medida do boneco. Negativo em y é acima do chão.
    public Encontro(Cena cena, Vector[] inicio)
    {
        Cena = cena;
        int n = cena.Quem.Length;
        foreach (Fala f in cena.Falas) f.Texto = Roteiro.NaVozDe(cena.Quem[f.Quem], f.Texto); // antes de contar o tempo de leitura
        cena.Onde = new Vector[n]; giro = new double[n]; giroDe = new double[n];
        Ato[] roteiro = Roteiro.Montar(cena);
        double[] alvo = roteiro[0].Quem.Select(p => double.IsNaN(p.X) ? 0 : p.X).ToArray();
        Espelhado = cena.NoAr ? cena.Vira : Enumerable.Range(0, n).Sum(i => Math.Abs(-inicio[i].X - alvo[i])) < Enumerable.Range(0, n).Sum(i => Math.Abs(inicio[i].X - alvo[i]));
        de = inicio.Select(v => new Vector(Espelhado ? -v.X : v.X, v.Y)).ToArray();
        for (int i = 0; i < n; i++) cena.Onde[i] = de[i];
        atos = (cena.NoAr ? roteiro : Chegada(alvo).Concat(roteiro)).ToArray();
        IrAndando();
        DarTempoDeLer();
    }

    // Eles já se encontraram: faltam só os últimos passos, freando.
    IEnumerable<Ato> Chegada(double[] alvo)
    {
        double longe = Enumerable.Range(0, de.Length).Max(i => Math.Abs(de[i].X - alvo[i]));
        if (longe > 4) yield return Cena.Ato(0.15 + longe / 270, null, i => { double dx = alvo[i] - de[i].X; return new Papel { Pose = Math.Abs(dx) < 12 ? Estado.Parado : Estado.Correndo, Cara = Personagem.Feliz, X = alvo[i], Freia = true, Olha = Math.Abs(dx) < 12 ? 0 : Math.Sign(dx) }; });
    }

    // Ninguém desliza parado: quem precisa mudar de lugar vai com as pernas e só depois faz o que a cena pede.
    void IrAndando()
    {
        var lista = new List<Ato>();
        double[] x = de.Select(v => v.X).ToArray(), y = de.Select(v => v.Y).ToArray();
        foreach (Ato a in atos)
        {
            double[] dx = a.Quem.Select((p, i) => double.IsNaN(p.X) ? 0 : p.X - x[i]).ToArray(), leva = dx.Select(d => Math.Abs(d) / (Math.Abs(d) < 60 ? 150 : 330)).ToArray();
            bool[] vai = a.Quem.Select((p, i) => y[i] > -4 && p.Sobe == 0 && Desliza(p, dx[i], a.Dura)).ToArray();
            double maior = Enumerable.Range(0, vai.Length).Max(i => vai[i] ? leva[i] : 0);
            if (maior > a.Dura * 0.7 || maior > 0.25 && a.Palco != null) // não cabe: primeiro chegam, depois a ação começa
            {
                double[] daqui = x.ToArray();
                lista.Add(Cena.Ato(maior, null, i => vai[i] ? new Papel { Pose = Math.Abs(dx[i]) < 60 ? Estado.Andando : Estado.Correndo, Cara = a.Quem[i].Cara, Objeto = a.Quem[i].Objeto, Sacou = a.Quem[i].Sacou, X = a.Quem[i].X, Em = leva[i], Olha = Math.Sign(dx[i]) }
                    : new Papel { Pose = y[i] > -4 ? Estado.Parado : Estado.Caindo, Cara = a.Quem[i].Cara, X = daqui[i], Sobe = -y[i], Objeto = a.Quem[i].Objeto, Sacou = a.Quem[i].Sacou }));
            }
            else for (int i = 0; i < vai.Length; i++) if (vai[i]) { Papel p = a.Quem[i]; p.Em = leva[i]; p.Caminho = p.Indo(dx[i]); }
            lista.Add(a);
            for (int i = 0; i < x.Length; i++) { if (!double.IsNaN(a.Quem[i].X)) x[i] = a.Quem[i].X; y[i] = -a.Quem[i].Sobe; }
        }
        atos = lista.ToArray();
    }

    // Puxar corda, empurrar e dançar em fila já são um jeito de se mover; aí só conta como deslize se for rápido demais.
    static readonly string[] MoveJunto = { "puxa", "empurra", "danca", "soco", "chute" };
    public static bool Desliza(Papel p, double dx, double dura)
    {
        if (Math.Abs(dx) < 22 || p.Pulo > 30 || p.Gira != 0 || p.Pose != Estado.Parado && p.Pose != Estado.Mania && p.Pose != Estado.Acenando && p.Pose != Estado.Vergonha && p.Pose != Estado.Sentado && p.Pose != Estado.Deitado) return false;
        return !MoveJunto.Contains(p.Gesto) || Math.Abs(dx) / (p.Em > 0 ? p.Em : dura) > 230;
    }

    // Uma fala só começa depois de dar tempo de ler a anterior.
    void DarTempoDeLer()
    {
        double falta = 0;
        for (int i = 0; i < atos.Length; i++)
        {
            string[] ditas = atos[i].Quem.Where(p => p.Fala != null).Select(p => p.Fala).ToArray();
            if (ditas.Length > 0) { if (falta > 0) atos[i - 1].Dura += falta; falta = ditas.Max(f => Cena.Leitura(f)); }
            falta -= atos[i].Dura;
        }
        if (falta > 0) atos[atos.Length - 1].Dura += falta;
    }

    // Devolve falso quando a cena acaba.
    public bool Andar(double passou)
    {
        Tempo += passou; Cena.Relogio += passou;
        while (Tempo >= Agora.Dura)
        {
            Tempo -= Agora.Dura;
            for (int i = 0; i < de.Length; i++) { Papel p = De(i); de[i] = new Vector(double.IsNaN(p.X) ? de[i].X : p.X, -p.Sobe); giroDe[i] = p.Gira % 360; }
            if (No + 1 == atos.Length) { Tempo = Agora.Dura; for (int i = 0; i < de.Length; i++) { Cena.Onde[i] = de[i]; giro[i] = 0; } return false; }
            No++;
        }
        for (int i = 0; i < de.Length; i++)
        {
            Papel p = De(i);
            double q = Math.Min(1, Tempo / (p.Em > 0 ? Math.Min(p.Em, Agora.Dura) : Agora.Dura));
            double k = p.Freia ? q * (2 - q) : p.Reto || p.Pulo > 30 || p.Pose == Estado.Correndo || p.Pose == Estado.Andando ? q : Boneco.Suave(q); // correndo ou jogado longe, a velocidade é uma só
            Cena.Onde[i] = new Vector(de[i].X + ((double.IsNaN(p.X) ? de[i].X : p.X) - de[i].X) * k, de[i].Y + (-p.Sobe - de[i].Y) * k - p.Pulo * 4 * q * (1 - q));
            giro[i] = giroDe[i] + (p.Gira - giroDe[i]) * q;
        }
        return true;
    }

    // Todos olham para quem fala; quem fala olha para um e para outro; sem fala, para quem comanda a cena.
    public int Alvo(int i)
    {
        int n = Cena.Quem.Length, fala = Array.FindIndex(Agora.Quem, q => q.Fala != null);
        return fala >= 0 && fala != i ? fala : fala == i && n == 3 ? (i + 1 + (int)(Tempo / 1.3) % 2) % 3 : i == 0 ? 1 : 0;
    }

    public int Lado(int i)
    {
        Papel p = De(i);
        int lado;
        if (p.Rodopia) lado = (int)(Tempo * 9) % 2 == 0 ? 1 : -1;
        else if (p.Olha != 0) lado = p.Olha;
        else if ((p.Pose == Estado.Correndo || p.Pose == Estado.Andando) && Math.Abs(p.X - de[i].X) > 15) lado = Math.Sign(p.X - de[i].X); // corre olhando para a frente
        else
        {
            int fala = Array.FindIndex(Agora.Quem, q => q.Fala != null), alvo = fala >= 0 && fala != i ? fala : i == 0 ? 1 : 0;
            lado = Cena.Onde[alvo].X < Cena.Onde[i].X ? -1 : 1;
        }
        return Espelhado ? -lado : lado;
    }

    public void Pintar(DrawingContext dc)
    {
        if (Agora.Palco == null) return;
        Roteiro.Espelho = Espelhado;
        dc.PushTransform(new ScaleTransform(Espelhado ? -1 : 1, 1));
        Agora.Palco(new Tela(dc, "#17131A"), Tempo);
        dc.Pop();
    }
}

// A camada transparente entre os personagens, onde aparecem a fumaça, os raios e o que é arremessado.
public class Cenario : FrameworkElement
{
    public const double Largura = 800, Altura = 460, Chao = 420;
    public static readonly Rect Janela = new Rect(-Largura / 2, -Chao, Largura, Altura);
    readonly Encontro encontro;
    public Cenario(Encontro e) { encontro = e; Width = Largura; Height = Altura; }
    protected override void OnRender(DrawingContext dc) { dc.PushTransform(new TranslateTransform(Largura / 2, Chao)); encontro.Pintar(dc); dc.Pop(); }
}

public static partial class Roteiro
{
    public static bool Espelho; // quando a cena está virada, as letras são desviradas

    // ---------- o texto das cenas, em encontros.txt ----------

    class Molde { public string Nome, Coisa; public int Comanda; public Fala[] Falas; public Dictionary<string, Fala> Reacoes; }
    static readonly Dictionary<string, List<Molde>> moldes = new Dictionary<string, List<Molde>>(); // "Fulano + Beltrano", "padrão 2", "padrão 3" e "comanda Fulano"
    static readonly List<Molde> assuntos = new List<Molde>(); // cada um tem a sua resposta
    static readonly Dictionary<string, Queue<Cena>> baralhos = new Dictionary<string, Queue<Cena>>();
    static readonly Dictionary<string, string> vozes = new Dictionary<string, string>(); // "nome|fala de todos" e o que ele diz no lugar
    static readonly List<string> erros = new List<string>();

    static Fala LerFala(string texto, int quem = -1)
    {
        Match m = Regex.Match(texto.Trim(), quem < 0 ? @"^([123])([nzfbsprtem])([A-Z]?) (.+)$" : @"^()([nzfbsprtem])([A-Z]?) (.+)$");
        if (!m.Success) { erros.Add("Fala que não entendi: " + texto); return new Fala { Texto = "..." }; }
        return new Fala { Quem = quem < 0 ? m.Groups[1].Value[0] - '1' : quem, Cara = "nzfbsprtem".IndexOf(m.Groups[2].Value), Jeito = m.Groups[3].Value == "" ? ' ' : m.Groups[3].Value[0], Texto = m.Groups[4].Value.Trim() };
    }

    static Roteiro()
    {
        string tudo;
        using (var f = new StreamReader(typeof(Roteiro).Assembly.GetManifestResourceStream("encontros.txt"), Encoding.UTF8)) tudo = f.ReadToEnd();
        List<Molde> grupo = null;
        Molde ultimo = null;
        string voz = "";
        foreach (string crua in tudo.Split('\n'))
        {
            string linha = crua.Trim();
            if (linha == "" || linha[0] == '#') continue;
            if (linha[0] == '=')
            {
                string nome = linha.Substring(1).Trim();
                if (nome.Contains(" + "))
                {
                    string[] dois = nome.Split(new[] { " + " }, StringSplitOptions.None);
                    if (Ordem(dois[0]) < 0 || Enumerable.Range(1, dois.Length - 1).Any(i => Ordem(dois[i - 1]) > Ordem(dois[i]))) erros.Add("Título fora da ordem dos personagens: " + nome);
                    nome = Chave(dois);
                }
                if (nome.StartsWith("voz ")) { voz = nome.Substring(4); if (Ordem(voz) < 0) erros.Add("Voz de quem? " + voz); continue; }
                if (!moldes.TryGetValue(nome, out grupo)) moldes[nome] = grupo = new List<Molde>();
                continue;
            }
            if (linha[0] == '?') { assuntos.Add(ultimo = new Molde { Falas = new[] { LerFala(linha.Substring(1), 0) }, Reacoes = new Dictionary<string, Fala>() }); continue; }
            int seta = linha.IndexOf(" => ");
            if (seta > 0) { vozes[voz + "|" + linha.Substring(0, seta)] = linha.Substring(seta + 4); continue; }
            int pontos = linha.IndexOf(':');
            if (pontos > 0 && ultimo != null && Ordem(linha.Substring(0, pontos)) >= 0) { ultimo.Reacoes[linha.Substring(0, pontos)] = LerFala(linha.Substring(pontos + 1), 0); continue; }
            string[] partes = linha.Split('|');
            if (linha[0] == '@')
            {
                string[] cabeca = partes[0].Substring(1).Trim().Split(' ');
                ultimo = new Molde { Nome = cabeca[0], Comanda = cabeca.Contains("3") ? 2 : cabeca.Contains("2") ? 1 : 0, Coisa = cabeca.Skip(1).FirstOrDefault(q => q != "2" && q != "3"), Reacoes = new Dictionary<string, Fala>() };
                partes = partes.Skip(1).ToArray();
            }
            else ultimo = new Molde { Nome = "conversa", Reacoes = new Dictionary<string, Fala>() };
            ultimo.Falas = partes.Select(p => LerFala(p)).ToArray();
            grupo.Add(ultimo);
        }
    }

    // As falas que servem para todos saem com o jeito de cada um.
    public static string NaVozDe(Personagem p, string texto)
    {
        string dele;
        return vozes.TryGetValue(p.Nome + "|" + texto, out dele) ? dele : texto;
    }

    static int Ordem(string nome) { return Array.FindIndex(Personagem.Todos, p => p.Nome == nome); }
    static string Chave(IEnumerable<string> nomes) { return string.Join(" + ", nomes.OrderBy(q => q, StringComparer.Ordinal)); }

    // ---------- sorteio ----------

    // O que cada grupo já viu fica em vistas.txt, uma linha por cena. "grupo|" sem nada depois quer dizer que recomeçou.
    public static string Memoria; // vazio na montagem e nas fotos: nada é guardado
    static Dictionary<string, HashSet<string>> vistas;

    static HashSet<string> Vistas(string grupo)
    {
        if (vistas == null)
        {
            vistas = new Dictionary<string, HashSet<string>>();
            try
            {
                if (Memoria != null && File.Exists(Memoria))
                {
                    foreach (string linha in File.ReadAllLines(Memoria))
                    {
                        int barra = linha.IndexOf('|');
                        if (barra < 1) continue;
                        if (barra == linha.Length - 1) Vistas(linha.Substring(0, barra)).Clear(); else Vistas(linha.Substring(0, barra)).Add(linha.Substring(barra + 1));
                    }
                    File.WriteAllLines(Memoria, vistas.SelectMany(v => v.Value.Select(q => v.Key + "|" + q)).ToArray());
                }
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { } // sem o arquivo, só não lembra
        }
        HashSet<string> dele;
        if (!vistas.TryGetValue(grupo, out dele)) vistas[grupo] = dele = new HashSet<string>();
        return dele;
    }

    static void Lembrar(string grupo, string marca)
    {
        HashSet<string> dele = Vistas(grupo);
        if (marca == "") dele.Clear(); else dele.Add(marca);
        if (Memoria != null) try { File.AppendAllText(Memoria, grupo + "|" + marca + "\r\n"); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    // As cenas de um personagem só passam em ordem, também de um dia para o outro.
    public static Passo[] Seguinte(Personagem p)
    {
        Passo[][] todas = Cenas[p.Nome];
        int n = Vistas(p.Nome).Count;
        if (n >= todas.Length) { Lembrar(p.Nome, ""); n = 0; }
        Lembrar(p.Nome, n.ToString());
        return todas[n];
    }

    // Cada grupo tem um baralho: 5 conversas, 5 padrão, 5 só dele e os bordões, 2 de cada um que está ali. Nada se repete até ele acabar, nem fechando o programa.
    public static Cena Sortear(Personagem[] quem, Random sorte)
    {
        string chave = Chave(quem.Select(p => p.Nome));
        Queue<Cena> monte;
        if (!baralhos.TryGetValue(chave, out monte) || monte.Count == 0)
        {
            Cena[][] tres = Cenas3(quem, sorte).Select(c => c.OrderBy(q => sorte.Next()).ToArray()).ToArray();
            Cena[] todas = Enumerable.Range(0, tres.Max(c => c.Length)).SelectMany(i => tres.OrderBy(q => sorte.Next()).Where(q => i < q.Length).Select(q => q[i]).ToArray()).ToArray();
            if (monte != null || todas.All(c => Vistas(chave).Contains(c.Marca))) Lembrar(chave, "");
            baralhos[chave] = monte = new Queue<Cena>(todas.Where(c => !Vistas(chave).Contains(c.Marca)));
        }
        Cena vez = monte.Dequeue();
        Lembrar(chave, vez.Marca);
        return vez;
    }

    // Conversas, padrão, originais e bordões do grupo.
    static Cena[][] Cenas3(Personagem[] quem, Random sorte)
    {
        Personagem[] ordem = quem.OrderBy(p => p.Nome, StringComparer.Ordinal).ToArray(), solta = quem.OrderBy(p => sorte.Next()).ToArray();
        Cena[] bordoes = ordem.Distinct().SelectMany(p => { int i = Array.IndexOf(ordem, p); return moldes["bordão " + p.Nome].Select(m => Comandar(m, p, ordem.Where((q, j) => j != i).OrderBy(q => sorte.Next()).ToArray())); }).ToArray();
        var padrao = moldes["padrão " + quem.Length].Select(m => Fazer(m, solta)).ToArray();
        if (quem.Length == 2)
        {
            List<Molde> so = moldes[Chave(quem.Select(p => p.Nome))];
            Personagem[] titulo = quem.OrderBy(p => Array.IndexOf(Personagem.Todos, p)).ToArray(); // no texto, 1 e 2 seguem a ordem da lista de personagens
            return new[] { so.Where(m => m.Nome == "conversa").Select(m => Fazer(m, titulo)).ToArray(), padrao, so.Where(m => m.Nome != "conversa").Select(m => Fazer(m, titulo)).ToArray(), bordoes };
        }
        // Trio: cada um comanda duas cenas suas, e os outros dois reagem do jeito deles a quem comanda.
        var originais = ordem.SelectMany((p, i) => moldes["comanda " + p.Nome].Select(m => Comandar(m, p, ordem.Where((q, j) => j != i).OrderBy(q => sorte.Next()).ToArray())))
            .OrderBy(q => sorte.Next());
        // Alguns trios têm cenas escritas só para eles; elas entram primeiro, e as montadas completam as cinco.
        List<Molde> proprias;
        if (!moldes.TryGetValue(Chave(quem.Select(p => p.Nome)), out proprias)) proprias = new List<Molde>();
        Personagem[] menu = quem.OrderBy(p => Array.IndexOf(Personagem.Todos, p)).ToArray();
        ILookup<bool, Cena> dele = proprias.Select(m => Fazer(m, menu)).ToLookup(c => c.Nome == "conversa");
        int semente = ordem.Sum(p => Array.IndexOf(Personagem.Todos, p) * (Array.IndexOf(ordem, p) * 4 + 1)); // cada trio tem os seus cinco assuntos
        var conversas = Enumerable.Range(0, 5).Select(i => Conversar(assuntos[(semente + i * 4) % assuntos.Count], new[] { ordem[i % 3], ordem[(i + 1) % 3], ordem[(i + 2) % 3] }, i));
        // Com dois iguais, entram também as cenas de um com ele mesmo, e o terceiro comenta o que viu.
        int igual = Enumerable.Range(0, 3).FirstOrDefault(i => ordem[i] == ordem[(i + 1) % 3]);
        Cena[] dobro = ordem.Distinct().Count() == 3 ? new Cena[0] : moldes[Chave(new[] { ordem[igual].Nome, ordem[igual].Nome })].Where(m => ServeParaTrio.Contains(m.Nome)).Select((m, i) => Ver(m, ordem[igual], ordem[(igual + 2) % 3], i)).ToArray();
        return new[] { dele[true].Concat(conversas).Take(5).ToArray(), padrao, dele[false].Concat(dobro.Take(1)).Concat(originais).Concat(dobro.Skip(1)).GroupBy(c => c.Nome).Select(g => g.First()).Take(5).ToArray(), bordoes };
    }

    static Cena Fazer(Molde m, Personagem[] quem)
    {
        int[] papeis = new[] { m.Comanda }.Concat(Enumerable.Range(0, quem.Length).Where(i => i != m.Comanda)).ToArray(); // quem comanda vem primeiro; conta o lugar, porque pode haver dois iguais
        return new Cena { Nome = m.Nome, Coisa = m.Coisa, Marca = m.Falas[0].Texto, Quem = papeis.Select(i => quem[i]).ToArray(), Falas = m.Falas.Select(f => De(f, Array.IndexOf(papeis, f.Quem))).ToArray() };
    }

    static Cena Ver(Molde m, Personagem dois, Personagem outro, int n)
    {
        Cena c = Fazer(m, new[] { dois, dois, outro });
        List<Molde> v = moldes["vendo " + outro.Nome];
        c.Falas = c.Falas.Concat(new[] { De(v[n % v.Count].Falas[0], 2) }).ToArray();
        return c;
    }

    // Dois iguais não repetem a mesma resposta: o segundo concorda do jeito dele.
    static Fala[] SemRepetir(Personagem[] quem, Fala[] falas, int n)
    {
        for (int i = 1; i < falas.Length; i++) if (falas.Take(i).Any(f => f.Texto == falas[i].Texto)) { List<Molde> eco = moldes["eco " + quem[falas[i].Quem].Nome]; falas[i] = De(eco[(n + i * 2) % eco.Count].Falas[0], falas[i].Quem); }
        return falas;
    }

    static Fala De(Fala f, int quem) { return new Fala { Quem = quem, Cara = f.Cara, Jeito = f.Jeito, Texto = f.Texto }; }

    // Quem comanda abre e fecha; no meio, cada um dos outros reage do seu jeito.
    static Cena Comandar(Molde m, Personagem chefe, Personagem[] outros)
    {
        Personagem[] quem = new[] { chefe }.Concat(outros).ToArray();
        return new Cena { Nome = m.Nome, Coisa = m.Coisa, Marca = m.Falas[0].Texto, Quem = quem, Falas = SemRepetir(quem, new[] { De(m.Falas[0], 0) }.Concat(outros.Select((o, i) => De(m.Reacoes[o.Nome], i + 1))).Concat(new[] { De(m.Falas[1], 0) }).ToArray(), m.Falas[0].Texto.Length) };
    }

    static Cena Conversar(Molde m, Personagem[] quem, int n)
    {
        return new Cena { Nome = "conversa", Marca = m.Falas[0].Texto, Quem = quem, Falas = SemRepetir(quem, new[] { De(m.Falas[0], 0), De(m.Reacoes[quem[1].Nome], 1), De(m.Reacoes[quem[2].Nome], 2), De(m.Reacoes[quem[0].Nome], 0) }, n) };
    }

    // Confere o texto todo: cada dupla e cada trio com 5, 5 e 5, e toda cena montando do começo ao fim. Usado na montagem do programa.
    public static string[] Conferir()
    {
        var sorte = new Random(1);
        Personagem[] t = Personagem.Todos;
        foreach (Personagem p in t) if (!Rolagens.ContainsKey(p.Nome) || Rolagens[p.Nome].Falas.Length < 2) throw new Exception(p.Nome + " não sabe o que fazer quando a janela rola: falta em Rolagens");
        var grupos = new List<Personagem[]>();
        for (int a = 0; a < t.Length; a++) for (int b = a; b < t.Length; b++) // cada um também com ele mesmo
        {
            grupos.Add(new[] { t[a], t[b] });
            for (int c = b; c < t.Length; c++) grupos.Add(new[] { t[a], t[b], t[c] });
        }
        var falas = new HashSet<string>();
        foreach (Personagem[] g in grupos)
        {
            string nome = string.Join(" + ", g.Select(p => p.Nome));
            try
            {
                Cena[][] tres = Cenas3(g, sorte);
                if (tres.Take(3).Any(c => c.Length != 5) || tres[3].Length != g.Distinct().Count() * 2) erros.Add(nome + ": " + string.Join("-", tres.Select(c => c.Length)));
                if (tres[2].Select(c => c.Nome).Distinct().Count() != tres[2].Length) erros.Add(nome + ": interação original repetida");
                if (tres[2].Any(c => tres[1].Any(q => q.Nome == c.Nome))) erros.Add(nome + ": interação original igual a uma padrão");
                foreach (Cena c in tres.SelectMany(q => q))
                {
                    if (c.Coisa != null && !Coisas.ContainsKey(c.Coisa) && !Jeitos.Contains(c.Coisa)) erros.Add("Objeto que não existe: " + c.Coisa);
                    var e = new Encontro(c, g.Select((p, i) => new Vector(i * 300, 0)).ToArray());
                    if (c.Trio && c.Falas.GroupBy(f => f.Texto).Any(q => q.Count() > 1)) erros.Add(nome + ": fala repetida na mesma cena: " + c.Nome + ", " + c.Falas[0].Texto);
                    double dura = 0;
                    double[] antes = g.Select((p, i) => e.Onde(i).X).ToArray(); int no = 0;
                    while (e.Andar(0.1))
                    {
                        for (int i = 0; i < antes.Length; i++)
                        {
                            double andou = Math.Abs(e.Onde(i).X - antes[i]); antes[i] = e.Onde(i).X;
                            if (no == e.No && andou > 48 && e.Onde(i).Y == 0 && Encontro.Desliza(e.De(i), andou, 0.1)) erros.Add(nome + ": alguém desliza parado: " + c.Nome + ", " + e.No);
                        }
                        no = e.No;
                        if ((dura += 0.1) > 40) { erros.Add(nome + ": " + c.Nome + " não acaba"); break; }
                    }
                    foreach (Fala f in c.Falas) if (f.Texto.Length > 95) erros.Add("Fala comprida: " + f.Texto);
                    if (g.Length == 2 && c.Nome == "conversa" && !tres[3].Contains(c) && !falas.Add(c.Falas[0].Texto)) erros.Add("Conversa repetida: " + c.Falas[0].Texto);
                }
            }
            catch (KeyNotFoundException) { erros.Add(nome + ": falta texto ou coreografia"); }
        }
        foreach (Personagem p in t) if (!Quedas.ContainsKey(p.Nome)) erros.Add("Falta a reação de " + p.Nome + " ao ser jogado");
        foreach (Personagem p in t) if (p.Falas.Length < 8) erros.Add("Poucas frases soltas de " + p.Nome);
        foreach (string f in t.SelectMany(p => p.Falas)) if (f.Length > 60) erros.Add("Fala comprida: " + f);
        foreach (string f in Quedas.Values.SelectMany(q => q.Falas)) if (f.Length > 95) erros.Add("Fala comprida: " + f);
        foreach (Personagem p in t) if (!Pegadas.ContainsKey(p.Nome)) erros.Add("Falta a reação de " + p.Nome + " ao ser pego com o mouse");
        foreach (string f in Pegadas.Values.SelectMany(q => q.Pegou.Concat(q.Sacudiu).Concat(q.Demorou))) if (f.Length > 60) erros.Add("Fala comprida: " + f);
        foreach (Personagem p in t) if (!Dias.ContainsKey(p.Nome)) erros.Add("Falta a reação ao dia de " + p.Nome);
        foreach (string f in Dias.Values.SelectMany(d => d.Boa.Concat(d.Focos).Concat(d.Pulou))) if (f.Length > 60) erros.Add("Fala comprida: " + f);
        foreach (Personagem p in t) if (!Batidas.ContainsKey(p.Nome)) erros.Add("Falta como " + p.Nome + " recebe quem cai em cima");
        foreach (string n in Batidas.Values.SelectMany(b => b.Para.Keys)) if (Ordem(n) < 0) erros.Add("Batida com quem? " + n);
        foreach (string f in Batidas.Values.SelectMany(b => b.Recebe.Concat(b.Para.Values).Concat(b.Salvo).Concat(b.NoChao))) if (f.Length > 60) erros.Add("Fala comprida: " + f);
        if (erros.Count == 0) foreach (Personagem a in t) foreach (Personagem b in t)
        {
            var e = new Encontro(Bater(a, b, 0.3, 0, false, sorte), new[] { new Vector(), new Vector(60, -400) });
            double dura = 0;
            while (e.Andar(0.1)) if ((dura += 0.1) > 20) { erros.Add("A batida em " + a.Nome + " não acaba"); break; }
        }
        foreach (Personagem p in t) if (p.Outra != null) { if (!Trocas.ContainsKey(p.Nome)) erros.Add("Falta a troca de forma de " + p.Nome); else foreach (string f in Trocas[p.Nome].Saiu.Concat(Trocas[p.Nome].Chegou)) if (f.Length > 60) erros.Add("Fala comprida: " + f); }
        foreach (Personagem p in t)
        {
            Rotina r; if (!Rotinas.TryGetValue(p.Nome, out r)) { erros.Add("Falta a rotina de " + p.Nome); continue; }
            if (r.Pesos.Sum() != 100) erros.Add("A rotina de " + p.Nome + " soma " + r.Pesos.Sum() + ", e não 100");
            if (r.Voa > 0 && p.Voo == null) erros.Add(p.Nome + " não voa, mas a rotina diz que sim");
            foreach (string f in r.Sono) if (f.Length > 60) erros.Add("Fala comprida: " + f);
        }
        foreach (Personagem p in t) if (p.Demora <= 0) erros.Add("Falta o jeito de olhar de " + p.Nome);
        foreach (Personagem p in t) if (p.Andar.Ritmo == 100 && p.Andar.Passo == 17) erros.Add("Falta o jeito de andar de " + p.Nome);
        foreach (Personagem p in t)
            foreach (Fala f in moldes["padrão 2"].Concat(moldes["padrão 3"]).Concat(assuntos).SelectMany(m => m.Falas))
                if (!vozes.ContainsKey(p.Nome + "|" + f.Texto)) erros.Add("Falta a voz de " + p.Nome + ": " + f.Texto);
        foreach (string v in vozes.Values) if (v.Length > 95) erros.Add("Fala comprida: " + v);
        return erros.Distinct().ToArray();
    }

    // ---------- coreografias ----------

    const Estado Parado = Estado.Parado, Correndo = Estado.Correndo, Caindo = Estado.Caindo, Caiu = Estado.Caiu;

    static readonly Dictionary<string, Action<Tela, double>> Coisas = new Dictionary<string, Action<Tela, double>>
    {
        { "escudo", (t, s) => Personagem.Escudo(t, 20) }, { "martelo", (t, s) => Personagem.Martelo(t, 0) }, { "caneca", Personagem.Caneca }, { "guitarra", Personagem.Guitarra }, { "microfone", Personagem.Microfone },
        { "varinha", Personagem.Varinha }, { "hamburguer", Hamburguer }, { "mochi", Mochi }, { "erva", Personagem.Erva },
        { "espada", (t, s) => t.Em(-6, 0, 180, 0.8, () => Personagem.EspadaDragao(t, false)) },
        { "almofada", (t, s) => { t.Forma("M-19,-11 C-12,-14 12,-14 19,-11 C16,-4 16,4 19,11 C12,14 -12,14 -19,11 C-16,4 -16,-4 -19,-11 Z", "#F7D9E3", 2); t.Linha("M-11,-6 C-4,-8 5,-8 11,-6 M-10,6 C-3,7 4,7 9,6", "#D99BB2", 1.5); } },
        { "tigela", (t, s) => { t.Forma("M-17,-3 L17,-3 C16,9 9,13 0,13 C-9,13 -16,9 -17,-3 Z", "#A86F42", 2); t.Forma("M-17,-3 C-10,-9 10,-9 17,-3 C10,1 -10,1 -17,-3 Z", "#8FBF4A", 1.6); } },
        { "bola", (t, s) => { t.Bola(0, 0, 13, "#F2584B", 2); t.Linha("M-12,-3 C-5,2 5,2 12,-3 M0,-13 C4,-5 4,5 0,13", "#FFFFFF", 1.8); } },
        { "pomo", (t, s) => { double a = Math.Sin(s * 40) * 5; t.Forma(G("M6,-2 C14,{0:0.#} 26,{0:0.#} 30,{1:0.#} C22,-2 14,2 6,2 Z M-6,-2 C-14,{0:0.#} -26,{0:0.#} -30,{1:0.#} C-22,-2 -14,2 -6,2 Z", -14 + a, -8 + a), "#F4F1E4", 1.3); t.Brilho(0, 0, 18, "#FFE08A", 0.7); t.Bola(0, 0, 7.5, "#F0C040", 1.7); } },
        { "livro", (t, s) => { t.Forma("M-14,-10 L12,-10 L12,11 L-14,11 Z", "#7A3440", 2); t.Forma("M-10,-7 L14,-7 L14,9 L-10,9 Z", "#FFF6E0", 1.4); t.Forma("M-14,-10 L8,-10 L8,8 L-14,8 Z", "#A6485A", 1.8); t.Linha("M-9,-5 L3,-5 M-9,-1 L0,-1", "#F0C040", 1.5); } },
        { "pizza", (t, s) => { t.Forma("M-16,-10 C-6,-16 6,-16 16,-10 L1,18 Z", "#FFD15C", 2); t.Linha("M-15,-10 C-6,-15 6,-15 15,-10", "#D08A3E", 4); t.Bola(-4, -4, 3, "#D8343F", 1); t.Bola(5, -3, 3, "#D8343F", 1); t.Bola(1, 5, 2.6, "#D8343F", 1); } },
        { "celular", (t, s) => { t.Forma("M-7,-13 L7,-13 L7,13 L-7,13 Z", "#2B2730", 1.8); t.Lisa("M-5,-10 L5,-10 L5,9 L-5,9 Z", "#8FD0FF"); } },
        { "fone", (t, s) => { t.Linha("M-13,4 C-14,-18 14,-18 13,4", "#17131A", 5); t.Linha("M-13,4 C-14,-18 14,-18 13,4", "#7ED63C", 2.4); t.Forma("M-18,0 L-10,0 L-10,13 L-18,13 Z M10,0 L18,0 L18,13 L10,13 Z", "#2B2730", 1.8); } },
        { "maca", (t, s) => { t.Forma("M0,-6 C-8,-13 -16,-4 -11,6 C-8,13 -3,12 0,10 C3,12 8,13 11,6 C16,-4 8,-13 0,-6 Z", "#D8343F", 2); t.Linha("M0,-6 C0,-10 2,-13 4,-14", "#5E3E2A", 2); t.Lisa("M2,-10 C6,-15 12,-13 12,-11 C8,-8 4,-8 2,-10 Z", "#6DBB52"); } },
        { "manopla", (t, s) => { t.Forma("M22,-9 L-2,-8 L-2,8 L22,9 Z", "#C8202B"); t.Forma("M6,-9 L-1,-9 L-1,9 L6,9 Z", "#F0B93A", 1.6); t.Forma("M-2,-8 C-10,-10 -14,-7 -22,-7 C-25,-6 -25,-3 -22,-2.6 C-26,0 -25,3 -22,3 C-23,6 -21,7.6 -18,7 C-12,9 -6,9 -2,8 Z", "#C8202B"); t.Bola(-10, 0, 4, "#E9FDFF", 1.4); } },
        { "lampiao", Personagem.Lampiao }, { "megafone", Personagem.Megafone }, { "placa", Personagem.PlacaDeVideo }, { "memoria", Personagem.Memoria }, { "planner", Personagem.Planner },
        { "lanterna", (t, s) => { t.Lisa("M-16,-7 L-54,-20 L-54,20 L-16,7 Z", "#60FFF0A0"); t.Forma("M-7,-4.5 L14,-4.5 L14,4.5 L-7,4.5 Z", "#4A4F5C", 1.9); t.Forma("M-16,-8 L-7,-5 L-7,5 L-16,8 Z", "#7E8798", 1.9); t.Lisa("M-16,-6 L-14,-5.4 L-14,5.4 L-16,6 Z", "#FFF6C8"); t.Linha("M2,-4.4 L6,-4.4", "#E8506A", 2.4); } },
        { "lata", (t, s) => { t.Forma("M-8,-13 L8,-13 L9,-10 L9,10 L8,13 L-8,13 L-9,10 L-9,-10 Z", "#C8202B", 1.9); t.Lisa("M-9,-3 L9,-7 L9,-1 L-9,3 Z", "#FFFFFF"); t.Linha("M-6,-10.6 L6,-10.6", "#F2A0A6", 1.4); } },
        { "aranha", (t, s) => { t.Linha("M-6,-4 C-14,-12 -18,-6 -19,2 M-7,0 C-14,-4 -17,4 -16,9 M6,-4 C14,-12 18,-6 19,2 M7,0 C14,-4 17,4 16,9", "#2B2028", 2); t.Bola(0, 0, 9, "#4A4452", 2); t.Bola(-3.4, 1, 3, "#FFFFFF", 1); t.Bola(3.4, 1, 3, "#FFFFFF", 1); t.Oval(-3, 1.5, 1.3, 1.6, Tela.Cor("#2B2028")); t.Oval(3, 1.5, 1.3, 1.6, Tela.Cor("#2B2028")); } }
    };

    static readonly string[] ServeParaTrio = { "portal", "sincronia", "holograma", "oficina", "manopla", "explosao", "contra", "infinito", "monstro", "show", "levita", "gelatina", "brinde", "abraco", "espelho", "danca", "selfie", "berro", "adesivos", "sucata", "ventoinha", "caverna", "castigo" };
    static readonly string[] Jeitos = { "forte", "aperta", "calma", "zumbi", "robo", "maldicao", "fantasma", "armadura" }; // no lugar do objeto, o jeito da cena

    static Papel Faz(string gesto, int cara, double x = double.NaN, string coisa = null) { return new Papel { Pose = Estado.Mania, Gesto = gesto, Cara = cara, X = x, Objeto = coisa == null ? null : gesto == "ergue" && (coisa == "varinha" || coisa == "guitarra" || coisa == "caneca") ? (t, s) => t.Em(new Matrix(-1, 0, 0, 1, 0, 0), () => Coisas[coisa](t, s)) : Coisas[coisa] }; } // na mão de trás, o que é comprido aponta para fora, e não para o rosto
    static Papel Fica(Estado pose, int cara, double x = double.NaN) { return new Papel { Pose = pose, Cara = cara, X = x }; }
    static Papel Voa(double x, double alto, double giro) { return new Papel { Pose = Caindo, Cara = Susto, X = x, Pulo = alto, Gira = giro }; }
    static Papel Tomba(double x = double.NaN) { return new Papel { Pose = Caiu, Cara = Tonto, X = x }; }
    static Papel Corre(double x, int cara = Feliz) { return new Papel { Pose = Correndo, Cara = cara, X = x }; }
    static string Poder(Personagem p) { return p.Nome == "Thor" ? "#6FB4FF" : p.Nome == "Homem de Ferro" ? "#7FE3FF" : p.Destaque; } // cor do raio e do brilho
    public static double Topo(Personagem p) { return 93 + 37 * p.Perna + 47 * p.Alto; } // altura para sentar na cabeça dele

    public static Ato[] Montar(Cena c)
    {
        if (c.NoAr) return Batidas[c.Quem[0].Nome].Atos(c);
        var atos = new List<Ato>();
        if (c.Nome == "conversa")
        {
            for (int i = 0; i < c.Falas.Length; i++) atos.Add(c.Fala(i));
            int ultima = c.Falas[c.Falas.Length - 1].Cara;
            bool riso = ultima == Feliz || ultima == Sapeca || ultima == Encantado || ultima == Tonto;
            atos.Add(c.Ato(0.9, null, i => new Papel { X = c.Casa(i), Cara = riso ? Feliz : Surpreso, Pulo = riso ? 16 : 0, Em = 0.4 })); // todos reagem à última
            return atos.ToArray();
        }
        atos.Add(c.Fala(0));
        atos.AddRange(Coreografias[c.Nome](c));
        for (int i = 2; i < c.Falas.Length; i++) atos.Add(c.Fala(i));
        string arma = c.Coisa == "escudo" ? "Capitão América" : c.Coisa == "espada" ? "Meliodas" : null;
        int dono = Array.FindIndex(c.Quem, p => p.Nome == arma);
        if (dono >= 0)
        {
            int de = atos.FindIndex(a => a.Quem[dono].Objeto != null), ate = atos.FindLastIndex(a => a.Quem[dono].Objeto != null);
            for (int i = de; i >= 0 && i <= ate; i++) atos[i].Quem[dono].Sacou = true; // enquanto a arma voa, também não está nas costas
        }
        return atos.ToArray();
    }

    static readonly Dictionary<string, Func<Cena, Ato[]>> Coreografias = new Dictionary<string, Func<Cena, Ato[]>>
    {
        // ---------- padrão, para qualquer grupo ----------

        // Todos somem numa nuvem de poeira, com socos, estrelas e sapatos saindo dela.
        { "fumaca", c => { Action<Tela, double> nuvem = Nuvem(c, false); return new[] {
            c.Ato(0.4, null, i => Corre(c.Sinal(i) * 22, Bravo)),
            c.Com(c.Ato(1.3, Nuvem(c, false, true), i => Mexe(c, i, 24)), 1),
            c.Ato(0.45, nuvem, i => i == 1 ? new Papel { Pose = Caindo, Cara = Susto, X = c.Sinal(1) * 150, Olha = c.Sinal(1), Em = 0.2 } : Mexe(c, i, 20)),
            c.Ato(0.8, nuvem, i => Mexe(c, i, 26)),
            c.Ato(0.45, nuvem, i => i == 0 ? new Papel { Pose = Caindo, Cara = Tonto, X = c.Trio ? -150 : 150, Olha = c.Trio ? -1 : 1, Sobe = 30, Em = 0.2 } : Mexe(c, i, 20)),
            c.Ato(1, nuvem, i => Mexe(c, i, 26)),
            c.Ato(0.65, Nuvem(c, true), i => c.Trio && i == 0 ? Voa(0, 130, 360) : Voa(c.Sinal(i) * 190, 80, c.Sinal(i) * 360)),
            c.Ato(1.3, Zonzo(c, 0, 1, 2), i => Tomba()) }; } },

        { "pegapega", c => new[] {
            c.Com(c.Ato(1.1, null, Corre(-200, Bravo), Corre(-290)), 1),
            c.Ato(0.55, null, Corre(-215, Surpreso), new Papel { Pose = Caindo, Cara = Sapeca, X = -120, Pulo = 120, Olha = 1 }), // pula por cima e volta
            c.Ato(1.2, null, Corre(215, Bravo), Corre(300)),
            c.Ato(0.5, null, new Papel { Pose = Correndo, Cara = Bravo, X = 200, Rodopia = true }, new Papel { Pose = Correndo, Cara = Sapeca, X = 120, Rodopia = true, Pulo = 60 }),
            c.Ato(0.8, null, Corre(-20, Bravo), Corre(-70, Susto)),
            c.Ato(0.55, Estouro(-40, -90, "PEGUEI!"), Voa(-60, 40, -360), Voa(-150, 40, -360)),
            c.Ato(1, Zonzo(c, 0, 1), Tomba(), Tomba()) } },

        { "corrida", c => new[] {
            c.Ato(0.7, Bandeira(), new Papel { Pose = Estado.Heroi, Cara = Bravo, X = 270, Olha = -1 }, new Papel { Pose = Estado.Heroi, Cara = Bravo, X = 180, Olha = -1 }),
            c.Com(c.Ato(1, null, Vai(120, Bravo), Vai(-10, Feliz)), 1),
            c.Ato(0.9, null, Vai(-110, Bravo), Vai(-80, Susto)),
            c.Ato(0.7, Po(-150), Vai(-290, Feliz), Voa(-160, 30, -360)),
            c.Ato(1.1, Zonzo(c, 1), new Papel { Pose = Estado.Acenando, Cara = Encantado, Pulo = 40, Em = 0.5 }, Tomba()) } },

        { "cabo", c => { Action<Tela, double> corda = Corda(c); return new[] {
            c.Ato(0.8, corda, Faz("puxa", Bravo, 95), Faz("puxa", Bravo, -95)),
            c.Com(c.Ato(0.9, corda, Faz("puxa", Sapeca, 135), Faz("puxa", Susto, -55)), 1),
            c.Ato(0.9, corda, Faz("puxa", Susto, 50), Faz("puxa", Sapeca, -140)),
            c.Ato(0.9, corda, Faz("puxa", Bravo, 100), Faz("puxa", Bravo, -90)),
            c.Ato(0.6, Estouro(0, -70, "TREC!"), Voa(210, 60, 360), Voa(-210, 60, -360)),
            c.Ato(1.1, Zonzo(c, 0, 1), Tomba(), Tomba()) }; } },

        { "aperto", c => new[] {
            c.Ato(0.45, Estouro(0, -104, "PLÁ"), Faz("toque", Feliz, 52), Faz("toque", Feliz, -52)),
            c.Ato(0.4, null, Faz("fala", Feliz, 66), Faz("fala", Feliz, -66)),
            c.Com(c.Ato(0.5, Estouro(0, -74, "TOC"), Faz("empurra", Sapeca, 56), Faz("empurra", Sapeca, -56)), 1),
            c.Ato(0.8, null, Gira(Faz("danca", Feliz, 74)), Gira(Faz("danca", Feliz, -74))),
            c.Ato(0.6, null, new Papel { Pose = Caindo, Cara = Encantado, X = -70, Pulo = 95 }, Faz("danca", Feliz, 70)), // trocam de lugar
            c.Ato(0.6, Estouro(0, -110, "PÁ!"), new Papel { Pose = Estado.Mania, Gesto = "toque", Cara = Encantado, X = -54, Pulo = 40 }, new Papel { Pose = Estado.Mania, Gesto = "toque", Cara = Encantado, X = 54, Pulo = 40 }),
            c.Ato(0.9, null, Faz("ergue", Sapeca, -70), Faz("ergue", Sapeca, 70)) } },

        // Um em cima do outro, até cair tudo.
        { "totem", c => { double um = Topo(c.Quem[0]), dois = um + Topo(c.Quem[1]) - 6; Func<int, double, int, Papel> em = (i, x, cara) => i == 0 ? new Papel { Pose = Estado.Andando, Cara = cara, X = x } : new Papel { Pose = Estado.Sentado, Cara = cara, X = x, Sobe = i == 1 ? um : dois }; return new[] {
            c.Ato(0.6, null, i => i == 0 ? Faz("levanta", Feliz, 0) : i == 1 ? new Papel { Pose = Caindo, Cara = Feliz, X = 0, Sobe = um, Pulo = 60 } : Fica(Parado, Surpreso, -140)),
            c.Ato(0.75, null, i => i == 2 ? new Papel { Pose = Caindo, Cara = Feliz, X = 0, Sobe = dois, Pulo = 80 } : em(i, 0, Surpreso)),
            c.Com(c.Ato(1.6, null, i => { var p = em(i, -110, i == 0 ? Bravo : Feliz); p.Olha = -1; return p; }), 1),
            c.Ato(1.8, null, i => { var p = em(i, 60, i == 0 ? Tonto : Susto); p.Olha = 1; p.Gira = i * 7; return p; }),
            c.Ato(0.7, Po(120), i => i == 0 ? Tomba() : Voa(i == 1 ? 190 : -130, 40, i == 1 ? 360 : -360)),
            c.Ato(1.2, Zonzo(c, 0, 1, 2), i => Tomba()) }; } },

        { "trem", c => { Func<double, int, Papel[]> vao = (x, l) => Enumerable.Range(0, 3).Select(i => new Papel { Pose = Estado.Mania, Gesto = i == 0 ? "danca" : "empurra", Cara = i == 0 ? Encantado : Feliz, X = x - l * i * 92, Olha = l }).ToArray(); return new[] {
            c.Ato(0.8, Notas(c), vao(-20, -1)), c.Com(c.Ato(1.7, Notas(c), vao(-250, -1)), 1), c.Ato(0.5, Notas(c), i => Gira(Faz("danca", Feliz))),
            c.Ato(2, Notas(c), vao(180, 1)), c.Ato(0.8, Notas(c), i => new Papel { Pose = Estado.Acenando, Cara = Encantado, Pulo = 40, Em = 0.45 }) }; } },

        // Quem está no meio tenta pegar a bola.
        { "bobinho", c => { string o = c.Coisa ?? "bola"; Func<int, double, Ato> passe = (de, alto) => c.Ato(0.8, Passe(c, de, 3 - de, o, alto), i => i == 0 ? new Papel { Pose = Caindo, Cara = Bravo, X = (de == 1 ? -1 : 1) * 26, Pulo = 70 } : i == de ? Faz("joga", Sapeca) : Faz("abraco", Feliz)); return new[] {
            passe(1, 150), c.Com(passe(2, 170), 1), passe(1, 185),
            c.Ato(0.75, Passe(c, 2, 0, o, 130), i => i == 0 ? new Papel { Pose = Estado.Mania, Gesto = "toque", Cara = Encantado, X = 0, Pulo = 130 } : i == 2 ? Faz("joga", Susto) : Fica(Parado, Surpreso)),
            c.Ato(1.1, null, i => i == 0 ? Faz("ergue", Encantado, 0, o) : Fica(Estado.Vergonha, Surpreso)) }; } },

        { "domino", c => new[] {
            c.Ato(0.6, null, Faz("fala", Sapeca, 150), new Papel { Cara = Normal, X = 20, Olha = -1 }, new Papel { Cara = Normal, X = -100, Olha = -1 }),
            c.Com(c.Ato(0.5, Estouro(70, -80, "OPA"), Faz("empurra", Sapeca, 100), new Papel { Pose = Caindo, Cara = Susto, X = -40, Olha = -1, Gira = -30 }, new Papel { Cara = Normal, X = -100, Olha = -1 }), 1),
            c.Ato(0.55, Estouro(-90, -70, "PAF"), Faz("empurra", Surpreso, 80), new Papel { Pose = Caindo, Cara = Susto, X = -90, Olha = -1, Gira = -80, Sobe = 6 }, Voa(-230, 50, -360)),
            c.Ato(0.7, Zonzo(c, 1, 2), Fica(Estado.Vergonha, Susto), Tomba(-90), Tomba()),
            c.Ato(0.6, null, Fica(Parado, Susto, 90), Corre(20, Bravo), Corre(-60, Bravo)),
            c.Ato(0.6, Estouro(130, -90, "PAF"), Voa(270, 60, 360), Faz("empurra", Bravo, 70), Fica(Parado, Bravo, -60)),
            c.Ato(1, Zonzo(c, 0), Tomba(), Faz("fala", Feliz), Fica(Parado, Feliz)) } },

        // ---------- originais, para dois ou três ----------

        // Um projeto de luz no meio: alguém encosta, desmonta tudo, e quem comanda junta de novo.
        { "holograma", c => { double meio = c.Trio ? 66 : 0; Func<double, double, Action<Tela, double>> luz = (de, ate) => (t, s) => { double q = de + (ate - de) * Boneco.Suave(Math.Min(1, s / 0.5)); t.Brilho(meio, -110, 70, "#8DECFF", 0.35); Em(t, meio - 32, -34, 0, 2, () => Personagem.Projetar(t, c.Relogio, () => Personagem.CapaceteDeLuz(t, q))); };
            double[] casa = { c.Trio ? -30 : 104, c.Trio ? 166 : -104, -146 }; return new[] {
            c.Ato(1.3, luz(0, 0), i => i == 0 ? Faz("aponta", Sapeca, casa[0]) : Fica(Parado, Encantado, casa[i])),
            c.Com(c.Ato(1.3, luz(0, 1), i => i == 0 ? Fica(Parado, Surpreso) : i == 1 ? Faz("toque", Encantado, casa[1] * 0.88) : Fica(Parado, Surpreso)), 1),
            c.Ato(0.9, Juntos(luz(1, 0), Estouro(meio, -205, "PLIM")), i => i == 0 ? Faz("aponta", Fechado) : Fica(Parado, Surpreso, casa[i])),
            c.Ato(0.9, luz(0, 0), i => i == 0 ? Faz("fala", Sapeca) : Fica(Parado, Feliz)) }; } },

        // Conserta a coisa de alguém. Fica ótima, até o Dum-E chegar com o extintor.
        { "oficina", c => { int v = c.Trio ? 1 : -1; Func<double, double, double, Action<Tela, double>> robo = (de, ate, espuma) => (t, s) => t.Em(new Matrix(v, 0, 0, 1, 0, 0), () => { DumE(t, de + (ate - de) * Boneco.Suave(Math.Min(1, s / 0.7)), 0, -40, -96, c.Relogio); if (espuma >= 0) Espuma(t, c.Trio ? 132 : 68, s + espuma); });
            double fica = c.Trio ? 238 : 174; Action<Tela, double> solda = (t, s) => { for (int i = 0; i < 6; i++) { double q = (s * 2.6 + i / 6.0) % 1, a = i * 1.05 + 0.4; Personagem.Estrela(t, c.Onde[0].X + v * 34 + Math.Cos(a) * q * 44, -72 - Math.Sin(a) * q * 44, 8 * (1 - q), "#FFD45E"); } }; return new[] {
            c.Ato(1.5, solda, i => i == 0 ? Faz("come", Fechado, c.Casa(0), c.Coisa) : Fica(Parado, Surpreso, c.Casa(i))),
            c.Com(c.Ato(1.4, robo(fica + 150, fica, -1), i => i == 0 ? Faz("fala", Feliz) : i == 1 ? Faz("aponta", Encantado, double.NaN, c.Coisa) : Fica(Parado, Encantado)), 1),
            c.Ato(1.1, robo(fica, fica, 0), i => i == 0 ? Faz("aponta", Susto) : i == 1 ? Fica(Parado, Fechado) : Fica(Parado, Susto)),
            c.Ato(0.9, robo(fica, fica, 1.1), i => i == 0 ? Fica(Estado.Vergonha, Feliz) : Fica(Parado, i == 1 ? Tonto : Feliz)) }; } },

        // Uma luva da armadura sem o resto: o tiro sai, e quem voa para trás é quem atirou.
        { "manopla", c => { int v = c.Trio ? 1 : -1; Action<Tela, double> carga = (t, s) => t.Brilho(c.Onde[0].X + v * 74, -78, 16 + s * 34, "#6FE4FF"), tiro = (t, s) => { double q = Math.Min(1, s / 0.5), x = c.Casa(0) + v * 74; t.Dc.PushOpacity(1 - q); t.Brilho(x, -78, 60 + q * 190, "#8DECFF"); t.Brilho(x, -78, 40 + q * 60, "#FFFFFF"); t.Dc.Pop(); }; return new[] {
            c.Ato(1.3, carga, i => i == 0 ? Faz("aponta", Sapeca, c.Casa(0), "manopla") : Fica(Parado, Surpreso, c.Casa(i) * 1.2)),
            c.Com(c.Ato(0.8, Juntos(tiro, Estouro(c.Casa(0), -205, "VUUUM!")), i => i == 0 ? Voa(c.Casa(0) - v * 170, 110, -v * 720) : new Papel { Pose = Estado.Mania, Gesto = "defende", Cara = Susto }), 1),
            c.Ato(1.3, Juntos(Zonzo(c, 0), Po(c.Casa(0) - v * 170)), i => i == 0 ? Tomba() : Fica(Parado, Surpreso, c.Casa(i))),
            c.Ato(0.8, null, i => i == 0 ? Corre(c.Casa(0), Tonto) : Fica(Estado.Acenando, Feliz)) }; } },

        { "explosao", c => new[] {
            c.Ato(1.2, Carga(c), i => i == 0 ? Faz("ergue", Bravo, c.Casa(0), c.Coisa) : Fica(Parado, Surpreso, c.Casa(i))),
            c.Com(c.Ato(0.75, Onda(c), i => i == 0 ? Faz("ergue", Susto, c.Casa(0), c.Coisa) : Voa(c.Casa(i) + c.Sinal(i) * 170, 120, c.Sinal(i) * 720)), 1),
            c.Ato(1.3, Zonzo(c, 1, 2), i => i == 0 ? Fica(Estado.Vergonha, Surpreso) : Tomba()),
            c.Ato(0.7, null, i => i == 0 ? Fica(Parado, Sapeca, c.Casa(0)) : Corre(c.Casa(i), Bravo)) } },

        { "contra", c => new[] {
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Sapeca, c.Casa(0)) : Corre(c.Casa(0) + c.Sinal(i) * 105, Bravo)),
            c.Ato(0.8, null, i => i == 0 ? Fica(Parado, Fechado) : Faz("soco", Bravo)),
            c.Com(c.Ato(0.65, Juntos(Risco(c), Estouro(c.Casa(0), -190, "CONTRA!")), i => i == 0 ? Faz("aponta", Bravo, double.NaN, c.Coisa) : Voa(c.Casa(i) + c.Sinal(i) * 170, 110, c.Sinal(i) * 720)), 1),
            c.Ato(1.3, Zonzo(c, 1, 2), i => i == 0 ? Faz("ergue", Feliz, double.NaN, c.Coisa) : Tomba()) } },

        { "infinito", c => new[] {
            c.Com(c.Ato(0.5, null, i => i == 0 ? Fica(Parado, Normal, c.Casa(0)) : Corre(c.Casa(0) + c.Sinal(i) * 128, Bravo)), 1),
            c.Ato(1.7, Aneis(c), i => i == 0 ? Fica(Parado, Normal) : Faz("soco", Bravo, c.Casa(0) + c.Sinal(i) * 118)),
            c.Ato(1, Aneis(c), i => i == 0 ? Fica(Estado.Sentado, Fechado) : Faz("empurra", Bravo)),
            c.Ato(0.7, Estouro(c.Casa(0), -215, "PLIM"), i => i == 0 ? Faz("toque", Sapeca) : Voa(c.Casa(i) + c.Sinal(i) * 150, 70, c.Sinal(i) * 360)),
            c.Ato(1.1, Zonzo(c, 1, 2), i => i == 0 ? Fica(Parado, Feliz) : Tomba()) } },

        { "monstro", c => { Action<Tela, double> vem = (t, s) => Em(t, 0, 0, 0, Math.Min(1, s * 2.4) * 1.5, () => Bicho(t, c.Coisa, s, false)), sofre = (t, s) => { Em(t, Math.Sin(s * 45) * 5, 0, Math.Sin(s * 30) * 7, 1.5, () => Bicho(t, c.Coisa, s, true)); for (int i = 0; i < 3; i++) Personagem.Estrela(t, Math.Sin(s * 20 + i * 2) * 46, -46 + Math.Cos(s * 17 + i * 3) * 34, 11, "#FFD45E"); };
            Func<int, double> x = i => c.Trio ? (i == 0 ? 105 : i == 1 ? 215 : -110) : c.Sinal(i) * 112; string[] golpe = { "soco", "chute", "aponta" }; return new[] {
            c.Com(c.Ato(1.1, vem, i => new Papel { Cara = Susto, X = x(i), Pulo = 24, Em = 0.4, Olha = i == 2 || !c.Trio && i == 1 ? 1 : -1 }), 1),
            c.Ato(1.5, sofre, i => { var p = Faz(golpe[(i + c.Falas[0].Texto.Length) % 3], Bravo, x(i) * (c.Trio && i == 1 ? 1 : 0.8)); p.Olha = i == 2 || !c.Trio && i == 1 ? 1 : -1; return p; }),
            c.Ato(0.8, (t, s) => { Em(t, s * 160, -s * 420, s * 900, 1.5, () => Bicho(t, c.Coisa, s, true)); Estouro(0, -60, "POF!")(t, s); }, i => new Papel { Pose = Estado.Mania, Gesto = "ergue", Cara = Feliz, Pulo = 30, Em = 0.5 }) }; } },

        // Apaga tudo. Quem comanda ergue o lampião, a coisa para na luz e os outros derrubam.
        { "lampiao", c => { string tipo = c.Coisa ?? "armadura"; Func<int, double> x = i => c.Trio ? (i == 0 ? 105 : i == 1 ? 215 : -110) : c.Sinal(i) * 118;
            Func<Papel, int, Papel> vira = (p, i) => { p.Olha = i == 2 || !c.Trio && i == 1 ? 1 : -1; if (double.IsNaN(p.X)) p.X = x(i); return p; };
            Func<double, double, Action<Tela, double>> breu = (de, ate) => (t, s) => Breu(t, c.Onde[0].X + 40, de + (ate - de) * Boneco.Suave(Math.Min(1, s / 0.4)), 1); return new[] {
            c.Ato(1.2, (t, s) => Breu(t, 0, 0, Math.Min(1, s * 5)), i => vira(i == 0 ? Faz("assusta", Susto) : Fica(Parado, Surpreso), i)),
            c.Com(c.Ato(1.5, Juntos((t, s) => Em(t, 0, 0, 0, 1.5 * Math.Min(1, 0.55 + s * 0.4), () => Bicho(t, tipo, Math.Min(s, 1.1), false)), breu(0, 1)), i => vira(i == 0 ? Faz("ergue", Bravo, double.NaN, "lampiao") : Fica(Parado, Susto), i)), 1),
            c.Ato(1.2, Juntos((t, s) => Em(t, Math.Sin(s * 45) * 3, 0, 0, 1.5, () => Bicho(t, tipo, 1.1, true)), breu(1, 1)), i => vira(i == 0 ? Faz("ergue", Sapeca, double.NaN, "lampiao") : Faz("soco", Bravo, x(i) * (i == 1 && c.Trio ? 0.75 : 0.72)), i)),
            c.Ato(0.9, (t, s) => { Em(t, -s * 120, -s * 420, -s * 800, 1.5, () => Bicho(t, tipo, 1.1, true)); Breu(t, c.Onde[0].X + 40, 1, Math.Max(0, 1 - s * 3)); Estouro(0, -70, tipo == "armadura" ? "CLANG!" : "PUF!")(t, s); }, i => vira(i == 0 ? Faz("ergue", Encantado, double.NaN, "lampiao") : new Papel { Pose = Estado.Mania, Gesto = "levanta", Cara = Feliz, Pulo = 30, Em = 0.5 }, i)) }; } },

        // Um grito, uma corrida para trás de alguém, e o monstro é um ratinho.
        { "socorro", c => { double rato = 190, longe = c.Trio ? -200 : -165; Func<int, double> x = i => i == 0 ? 95 : c.Trio ? (i == 1 ? 10 : -95) : -50; Func<double, double, Action<Tela, double>> anda = (de, ate) => (t, s) => { double q = Math.Min(1, s / 0.7); Em(t, de + (ate - de) * q, 0, 0, 1.6, () => { if (ate > de) t.Dc.PushTransform(new ScaleTransform(-1, 1)); Ratinho(t, q < 1 ? s : 0); if (ate > de) t.Dc.Pop(); }); }; Func<Papel, Papel> dir = p => { p.Olha = 1; return p; }; return new[] {
            c.Ato(1, anda(380, rato), i => dir(i == 0 ? Faz("assusta", Susto, x(0)) : Fica(Parado, Surpreso, x(i)))),
            c.Ato(0.85, Juntos(anda(rato, rato), Estouro(rato, -110, "!!!")), i => i == 0 ? Corre(longe, Susto) : dir(Faz("defende", Bravo, x(i)))),
            c.Com(c.Ato(1.3, anda(rato, rato), i => dir(i == 0 ? Fica(Estado.Vergonha, Susto, longe) : Fica(Parado, Surpreso, x(i)))), 1),
            c.Ato(1, Juntos(anda(rato, 120), (t, s) => { double f = Math.Min(1, s); t.Dc.PushOpacity(1 - f * f); Em(t, 130, -62 - f * 40, 0, 1.3, () => Coracao(t, "#FF6F8C")); t.Dc.Pop(); }), i => dir(i == 0 ? Fica(Parado, Surpreso, longe) : Fica(Parado, Feliz, x(i)))),
            c.Ato(0.9, anda(120, 390), i => dir(i == 0 ? Fica(Estado.Acenando, Feliz, longe) : Fica(Estado.Acenando, Feliz, x(i)))) }; } },

        { "show", c => { string o = c.Coisa ?? "microfone"; string g = o == "guitarra" ? "toca" : o == "microfone" || o == "megafone" ? "canta" : "ergue"; Func<bool, Func<int, Papel>> cada = pula => i => i == 0 ? Faz(g, o == "microfone" ? Fechado : Bravo, c.Casa(0), o) : new Papel { Pose = Estado.Mania, Gesto = "danca", Cara = Feliz, X = c.Casa(i) * 1.1, Pulo = pula ? 34 : 0, Em = 0.45 }; return new[] {
            c.Ato(1.4, Luzes(c), cada(false)), c.Com(c.Ato(0.9, Luzes(c), cada(true)), 1), c.Ato(0.9, Luzes(c), cada(true)),
            c.Ato(1, Luzes(c), i => i == 0 ? Faz(g, Encantado, double.NaN, o) : Gira(Faz("danca", Encantado))),
            c.Ato(0.9, Juntos(Luzes(c), Estouro(c.Casa(0), -215, "UAU!")), i => i == 0 ? Faz("ergue", Encantado, double.NaN, g == "toca" ? null : o) : Fica(Estado.Acenando, Encantado)) }; } },

        { "levita", c => { Action<Tela, double> brilho = (t, s) => { for (int i = 1; i < c.Quem.Length; i++) { t.Brilho(c.Onde[i].X, c.Onde[i].Y - 90, 105 + Math.Sin(s * 8) * 8, Poder(c.Quem[0]), 0.5); for (int k = 0; k < 4; k++) Personagem.Estrela(t, c.Onde[i].X + Math.Cos(c.Relogio * 3 + k * 1.6) * 88, c.Onde[i].Y - 90 + Math.Sin(c.Relogio * 3 + k * 1.6) * 64, 7, "#FFFFFF"); } }; Func<double, double, Func<int, Papel>> sobe = (alto, giro) => i => i == 0 ? Faz("aponta", Sapeca, c.Casa(0), c.Coisa) : new Papel { Pose = Caindo, Cara = i == 1 ? Susto : Surpreso, X = c.Casa(i) * 1.15, Sobe = alto + i * 10, Gira = giro * c.Sinal(i) }; return new[] {
            c.Ato(0.9, brilho, sobe(75, 0)), c.Com(c.Ato(1.3, brilho, sobe(105, 180)), 1), c.Ato(1.2, brilho, sobe(70, 360)),
            c.Ato(0.4, null, i => i == 0 ? Faz("fala", Surpreso) : new Papel { Pose = Caindo, Cara = Susto }),
            c.Ato(1.1, Juntos(Zonzo(c, 1, 2), Po(c.Casa(1) * 1.15)), i => i == 0 ? Fica(Estado.Vergonha, Feliz) : Tomba()) }; } },

        { "gelatina", c => { Func<int, Papel> mole = i => new Papel { Cara = Tonto, X = c.Casa(i), Molenga = true }; return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("toque", Sapeca, c.Trio ? 0 : 40) : Fica(Parado, Surpreso, c.Trio ? c.Casa(i) * 0.75 : -62)),
            c.Com(c.Ato(1.9, null, i => i == 0 ? Faz("fala", Encantado, c.Casa(0)) : mole(i)), 1),
            c.Ato(0.9, null, i => i == 0 ? Fica(Estado.Deitado, Feliz) : new Papel { Cara = Susto, Pulo = 60, Em = 0.5 }),
            c.Ato(1, null, i => i == 0 ? Fica(Estado.Deitado, Feliz) : Fica(Parado, Bravo)) }; } },

        { "brinde", c => { string o = c.Coisa ?? "caneca"; bool bebida = o == "caneca"; double longe = !bebida ? 0 : c.Trio ? 40 : 28; return new[] { // a caneca fica na frente da mão e pede mais espaço
            c.Ato(0.7, null, i => Faz("brinda", Feliz, c.Sinal(i) * ((c.Trio ? 125 : 82) + longe), o)),
            c.Com(c.Ato(0.8, Estouro(c.Trio ? -52 - longe / 2 : 0, -104, "TIM TIM"), i => { var p = Faz("brinda", Encantado, c.Sinal(i) * ((c.Trio ? 104 : 52) + longe), o); p.Pulo = 14; p.Em = 0.3; return p; }), 1),
            c.Ato(2.4, null, i => Faz(bebida ? "bebe" : "come", i == 0 && !bebida ? Mastiga : Encantado, c.Casa(i) + c.Sinal(i) * longe, o)),
            c.Ato(0.8, null, i => i == 0 ? Faz("ergue", Encantado, double.NaN, o) : new Papel { Cara = Feliz, Pulo = 24, Em = 0.4 }) }; } },

        { "abraco", c => { bool aperta = c.Coisa == "aperta"; double perto = c.Trio ? 62 : 38; Action<Tela, double> amor = (t, s) => { for (int i = 0; i < 6; i++) { double f = (s * 0.6 + i / 6.0) % 1; t.Dc.PushOpacity(Math.Min(1, 5 * f * (1 - f))); Em(t, (i - 2.5) * 34 + Math.Sin(f * 7 + i) * 9, -165 - f * 80, 0, 1.3, () => Coracao(t, "#FF6F8C")); t.Dc.Pop(); } }; return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("abraco", Encantado, c.Trio ? 0 : 110) : Fica(Parado, Surpreso, c.Casa(i))),
            c.Ato(0.3, null, i => i == 0 ? Corre(c.Trio ? 0 : perto, Encantado) : Corre(c.Sinal(i) * perto, Surpreso)),
            c.Com(c.Ato(1.7, amor, i => i == 0 ? Faz("abraco", Encantado) : aperta ? new Papel { Pose = Caindo, Cara = Susto, Sobe = 20, Em = 0.3 } : Faz("abraco", Feliz)), 1),
            c.Ato(0.9, amor, i => i == 0 ? Faz("abraco", Fechado) : aperta ? new Papel { Pose = Caindo, Cara = Tonto, Sobe = 24 } : Faz("abraco", Fechado)),
            c.Ato(0.4, null, i => Fica(Parado, aperta && i > 0 ? Tonto : Feliz, c.Casa(i))) }; } },

        // O primeiro faz e os outros imitam, sempre um pouco atrasados.
        { "espelho", c => { string[] passos = c.Coisa == "calma" ? new[] { "alma", "levanta", "toque" } : new[] { "danca", "toque", "assusta" }; Func<int, Func<int, Papel>> passo = n => i => { int m = i == 0 ? n : n - 1; return m < 0 ? Fica(Parado, Surpreso, c.Casa(i)) : new Papel { Pose = Estado.Mania, Gesto = passos[m % 3], Cara = i == 0 ? Feliz : i == 1 ? Bravo : Surpreso, X = c.Casa(i), Olha = c.Trio ? -1 : 0 }; }; return new[] {
            c.Ato(0.8, null, passo(0)), c.Ato(0.8, null, passo(1)), c.Com(c.Ato(0.9, null, passo(2)), 1), c.Ato(0.8, null, passo(3)),
            c.Ato(0.65, null, i => i == 0 ? Faz(passos[0], Encantado) : Voa(c.Casa(i) + c.Sinal(i) * 40, 50, c.Sinal(i) * 360)),
            c.Ato(1, Zonzo(c, 1, 2), i => i == 0 ? Fica(Parado, Surpreso) : Tomba()) }; } },

        { "danca", c => new[] {
            c.Ato(1.3, Notas(c), i => Faz("danca", Feliz, c.Casa(i))),
            c.Com(c.Ato(0.6, Notas(c), i => i == 0 ? new Papel { Pose = Caindo, Cara = Encantado, X = -c.Casa(0), Pulo = 110, Gira = -360 } : Faz("danca", Feliz, -c.Casa(i))), 1),
            c.Ato(1, Notas(c), i => Gira(Faz("danca", Encantado))),
            c.Ato(0.7, Notas(c), i => new Papel { Pose = Estado.Mania, Gesto = "danca", Cara = Feliz, X = c.Casa(i), Pulo = 36 }),
            c.Ato(0.9, Estouro(0, -215, "TCHARAM"), i => Faz(i == 0 ? "ergue" : "toque", Encantado)) } },

        { "selfie", c => { Func<int, int, Papel> pose = (i, n) => { var p = i == 0 ? Faz("selfie", new[] { Feliz, Sapeca, Encantado }[n], c.Trio ? -96 : -46, "celular") : n == 0 ? Fica(Parado, Feliz) : n == 1 ? Faz(i == 1 ? "toque" : "ergue", Sapeca) : Faz("assusta", Tonto); if (i > 0) p.X = c.Trio ? (i == 1 ? 4 : 104) : 54; p.Olha = -1; p.Pulo = n == 2 && i > 0 ? 30 : 0; p.Em = 0.4; return p; }; return new[] {
            c.Ato(0.9, null, i => pose(i, 0)), c.Ato(0.7, Flash(), i => pose(i, 0)), c.Com(c.Ato(0.9, Flash(), i => pose(i, 1)), 1), c.Ato(0.9, Flash(), i => pose(i, 2)),
            c.Ato(0.8, null, i => i == 0 ? Faz("selfie", Surpreso, c.Trio ? 0 : 30, "celular") : Fica(Parado, Surpreso, c.Trio ? c.Casa(i) * 0.8 : -40)) }; } },

        // ---------- da Olivia ----------

        // Quem comanda berra no megafone, o som empurra os outros para trás, e aí todo mundo berra junto.
        { "berro", c => { Action<Tela, double> ondas = (t, s) => { for (int i = 1; i < c.Quem.Length; i++) { int l = c.Onde[i].X > c.Onde[0].X ? 1 : -1; for (int k = 0; k < 4; k++) { double q = (s * 1.6 + k / 4.0) % 1, x = c.Onde[0].X + l * (62 + q * 74), r = 12 + q * 34; t.Dc.PushOpacity(1 - q); t.Linha(G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {2:0.#},{4:0.#} {0:0.#},{5:0.#}", x, -98 - r, x + l * r * 0.5, -98 - r * 0.4, -98 + r * 0.4, -98 + r), "#8E63D0", 4); t.Dc.Pop(); } } }; return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("canta", Sapeca, c.Casa(0), "megafone") : Fica(Parado, Normal, c.Casa(i))),
            c.Com(c.Ato(1.2, ondas, i => i == 0 ? Faz("canta", Bravo, double.NaN, "megafone") : new Papel { Pose = Estado.Mania, Gesto = "defende", Cara = Susto, X = c.Casa(i) + c.Sinal(i) * 76, Em = 0.5 }), 1),
            c.Ato(1.3, Juntos(ondas, Estouro(0, -222, "AAAH!")), i => i == 0 ? Faz("canta", Bravo, double.NaN, "megafone") : new Papel { Pose = Estado.Mania, Gesto = "levanta", Cara = Bravo, X = c.Casa(i), Pulo = 26, Em = 0.5 }),
            c.Ato(0.9, Notas(c), i => i == 0 ? Faz("ergue", Encantado, double.NaN, "megafone") : Faz("danca", Encantado)) }; } },

        // Os adesivos voam da mão de quem comanda e ficam colados em cada um até o fim.
        { "adesivos", c => { Func<double, Action<Tela, double>> cola = foi => (t, s) => { for (int i = 1; i < c.Quem.Length; i++) for (int k = 0; k < 2; k++) { double q = Boneco.Suave(Math.Max(0, Math.Min(1, (s + foi - k * 0.3) / 0.6))); if (q > 0) Personagem.Adesivo(t, c.Onde[0].X + (c.Onde[i].X - c.Onde[0].X) * q, c.Onde[0].Y - 100 + (c.Onde[i].Y - Topo(c.Quem[i]) * (k == 0 ? 0.86 : 0.33) - c.Onde[0].Y + 100) * q - Math.Sin(q * Math.PI) * 60, 12, (i + k * 2) % 4); } }; return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("ergue", Sapeca, c.Casa(0)) : Fica(Parado, Normal, c.Casa(i))),
            c.Com(c.Ato(1.3, cola(0), i => i == 0 ? Faz("joga", Encantado) : Fica(Parado, Surpreso)), 1),
            c.Ato(1.2, cola(9), i => i == 0 ? Faz("aponta", Feliz) : Gira(Faz("danca", Feliz))),
            c.Ato(0.9, Juntos(cola(9), Estouro(0, -222, "LINDO!")), i => Fica(Estado.Acenando, Encantado)) }; } },

        // ---------- do 1155 do ET ----------

        // Liga o PC de sucata: roda, trava e pega fogo na cara de todo mundo.
        { "sucata", c => { double meio = c.Trio ? 66 : 0; Func<int, Action<Tela, double>> pc = e => (t, s) => Sucata(t, meio, 0, s, e); double[] casa = { c.Trio ? -40 : 108, c.Trio ? 172 : -108, -150 }; return new[] {
            c.Ato(1.3, pc(0), i => i == 0 ? Faz("toque", Sapeca, casa[0]) : Fica(Parado, Normal, casa[i])),
            c.Com(c.Ato(1.4, pc(1), i => i == 0 ? Faz("levanta", Encantado) : Fica(Parado, Surpreso)), 1),
            c.Ato(1, pc(2), i => i == 0 ? Faz("aponta", Fechado) : Fica(Parado, Normal)),
            c.Ato(0.6, Juntos(pc(3), Estouro(meio, -196, "PUF!")), i => Voa(casa[i] + (casa[i] > meio ? 76 : -76), 64, 0)),
            c.Ato(1.2, Juntos(pc(3), Zonzo(c, 0, 1, 2)), i => Tomba()),
            c.Ato(0.8, (t, s) => { t.Dc.PushOpacity(Math.Max(0, 1 - s / 0.8)); Sucata(t, meio, 0, s, 3); t.Dc.Pop(); }, i => Fica(Parado, i == 0 ? Sapeca : Surpreso)) }; } },

        // Uma ventoinha de servidor, do tamanho de uma pessoa: quem comanda segura o boné, e os outros vão embora no vento.
        { "ventoinha", c => { int v = c.Trio ? 1 : -1; double[] casa = { -v * 128, v * 62, v * 168 }; Func<double, Action<Tela, double>> liga = forca => (t, s) => {
                Em(t, -v * 50, 0, 0, 1, () => Ventoinha(t, c.Relogio * (120 + forca * 420)));
                for (int k = 0; k < 6 && forca > 0; k++) { double q = (s * (1 + forca * 0.6) + k * 0.37) % 1, x = -v * 50 + v * (34 + q * 230), y = -20 - k * 21; t.Dc.PushOpacity((1 - q) * 0.9); t.Linha(G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{1:0.#}", x, y, x + v * 14, y - 7, x + v * 28, y + 7, x + v * 44), "#9FDDF5", 3.4); t.Dc.Pop(); } }; return new[] {
            c.Ato(1.2, liga(0), i => i == 0 ? Faz("toque", Sapeca, casa[0]) : Fica(Parado, Normal, casa[i])),
            c.Com(c.Ato(1.4, liga(1), i => i == 0 ? Faz("bone", Feliz) : new Papel { Pose = Estado.Mania, Gesto = "firma", Cara = Susto, X = casa[i] + v * 22, Em = 1 }), 1),
            c.Ato(0.8, Juntos(liga(2), Estouro(-v * 50, -190, "VRUUUM!")), i => i == 0 ? Faz("bone", Encantado) : Voa(casa[i] + v * 112, 96, v * 540)),
            c.Ato(1.2, Juntos(liga(0), Zonzo(c, 1, 2)), i => i == 0 ? Fica(Estado.Vergonha, Surpreso) : Tomba()),
            c.Ato(0.7, null, i => i == 0 ? Fica(Estado.Acenando, Feliz) : Corre(casa[i], Surpreso)) }; } },

        // ---------- da Ana Jords ----------

        // A caverna desce em cima de todo mundo. Lá dentro, só os olhos e os dias passando; na saída, ela terminou a lista e os outros não aguentam mais.
        { "caverna", c => { Func<double, Action<Tela, double>> pedra = sobe => (t, s) => { double q = Math.Min(1, s / 0.55); Caverna(t, 0, -(sobe < 0 ? Desce(s) : q * q * sobe), c.Trio ? 292 : 206, 262, c.Relogio, c.Onde.Select(o => o.X).ToArray()); }; return new[] {
            c.Ato(0.8, pedra(-1), i => Fica(Parado, i == 0 ? Fechado : Surpreso, c.Casa(i))),
            c.Com(c.Ato(1.5, Juntos(pedra(0), Estouro(0, -262, "BUM!")), i => Fica(Parado, Normal)), 1),
            c.Ato(1.9, Juntos(pedra(0), (t, s) => Letreiro(t, 0, -46, "DIA " + new[] { 1, 30, 90, 180 }[Math.Min(3, (int)(s / 0.45))], 34, "#FFB65C")), i => Fica(Parado, Normal)),
            c.Ato(0.7, pedra(480), i => i == 0 ? Faz("ergue", Feliz, double.NaN, "planner") : Fica(Caiu, Tonto)),
            c.Ato(1.2, Zonzo(c, 1, 2), i => i == 0 ? Faz("ergue", Encantado, double.NaN, "planner") : Fica(Estado.Sentado, Tonto)) }; } },

        // Os celulares voam para a caixa com cadeado. Os outros tentam abrir, caem para trás e acabam lendo.
        { "castigo", c => { double meio = c.Trio ? 84 : 0, ela = meio + 108; double[] casa = { ela, meio - 108, meio - 226 }; Func<Papel, Papel> dir = p => { p.Olha = 1; return p; }; Func<double, double, Action<Tela, double>> caixa = (treme, aberta) => (t, s) => Castigo(t, meio, Math.Sin(s * 40) * treme, aberta); return new[] {
            c.Ato(1.1, caixa(0, 1), i => i == 0 ? Faz("aponta", Normal, casa[0]) : dir(Faz("brinda", Feliz, casa[i], "celular"))),
            c.Com(c.Ato(1.2, (t, s) => { Castigo(t, meio, 0, 1 - Math.Min(1, Math.Max(0, s - 0.8) * 5)); for (int i = 1; i < c.Quem.Length; i++) { double q = Math.Min(1, s / 0.7), x = casa[i] + 40; if (q < 1) Em(t, x + (meio - x) * q, -84 + q * 34 - Math.Sin(q * Math.PI) * 110, q * 720, 1, () => Coisas["celular"](t, s)); } }, i => i == 0 ? Faz("ergue", Feliz) : dir(Faz("assusta", Susto))), 1),
            c.Ato(1.3, caixa(2.4, 0), i => i == 0 ? Fica(Parado, Normal) : dir(Faz("puxa", Bravo, meio - (i == 1 ? 66 : 150)))),
            c.Ato(0.6, Juntos(caixa(0, 0), Estouro(meio, -110, "CLAC!")), i => i == 0 ? Fica(Parado, Sapeca) : dir(Voa(casa[i], 40, 0))),
            c.Ato(0.9, Juntos(caixa(0, 0), Zonzo(c, 1, 2)), i => i == 0 ? Fica(Parado, Feliz) : dir(Tomba())),
            c.Ato(1.7, caixa(0, 0), i => i == 0 ? Fica(Estado.Acenando, Feliz) : dir(Fica(Estado.Lendo, i == 1 ? Normal : Surpreso))) }; } },

        // ---------- de um com ele mesmo ----------

        // Abre uma porta entre os universos. Os dois passam e saem trocados.
        { "portal", c => { double meio = c.Trio ? 66 : 0; Func<double, double, Action<Tela, double>> porta = (de, ate) => (t, s) => { double q = de + (ate - de) * Boneco.Suave(Math.Min(1, s / 0.45)); if (q > 0.02) Em(t, meio, -128, 0, q, () => Portal(t, c.Relogio)); }; return new[] {
            c.Ato(1.2, porta(0, 0.55), i => i == 0 ? Faz("aponta", Sapeca, c.Casa(0) - (c.Trio ? 40 : -50)) : Fica(Parado, Surpreso, c.Trio ? c.Casa(i) * (i == 1 ? 1.4 : 1) : -118)),
            c.Com(c.Ato(0.8, porta(0.55, 1), i => c.Trio && i == 2 ? Fica(Parado, Surpreso) : new Papel { Pose = Caindo, Cara = i == 0 ? Encantado : Surpreso, X = meio, Sobe = 12, Pulo = 40, Em = 0.7 }), 1),
            c.Ato(0.9, porta(1, 1), i => c.Trio && i == 2 ? Fica(Parado, Surpreso) : new Papel { Pose = Caindo, Cara = Tonto, X = meio, Sobe = 12 }),
            c.Ato(0.6, porta(1, 0.4), i => c.Trio && i == 2 ? Fica(Parado, Susto) : Voa(i == 0 ? c.Casa(1) * (c.Trio ? 1.3 : 1.5) : c.Trio ? -30 : 102, 60, i == 0 ? 360 : -360)),
            c.Ato(1, Juntos(porta(0.4, 0), Letra(meio, -225, "?!")), i => c.Trio && i == 2 ? Fica(Parado, Surpreso) : Faz("aponta", Surpreso)),
            c.Ato(0.7, null, i => Corre(c.Casa(i), Surpreso)) }; } },

        // Fazem a mesma coisa na mesma hora, até no passo à frente.
        { "sincronia", c => { Func<Papel, int, Papel> junto = (p, i) => { if (c.Trio && i == 2) return Fica(Parado, Surpreso, -160); p.X = c.Trio ? (i == 0 ? -4 : 136) : c.Casa(i) * 1.25; return p; }; double meio = c.Trio ? 66 : 0; return new[] {
            c.Ato(1, null, i => junto(new Papel { Pose = Estado.Mania, Cara = Sapeca }, i)),
            c.Com(c.Ato(0.8, null, i => junto(Faz("levanta", Feliz), i)), 1),
            c.Ato(0.7, null, i => junto(new Papel { Cara = Encantado, Pulo = 50, Em = 0.6 }, i)),
            c.Ato(0.8, null, i => junto(Faz("danca", Encantado), i)),
            c.Ato(0.35, null, i => c.Trio && i == 2 ? Fica(Parado, Susto) : Corre(meio + (i == 0 != c.Trio ? 46 : -46), Feliz)),
            c.Ato(0.5, Estouro(meio, -185, "TUM!"), i => c.Trio && i == 2 ? Fica(Parado, Susto) : Voa(meio + (i == 0 != c.Trio ? 105 : -105), 36, 0)),
            c.Ato(1.2, Zonzo(c, 0, 1), i => c.Trio && i == 2 ? Fica(Parado, Feliz) : Tomba()) }; } },

        // ---------- originais, só para dois ----------

        { "toque", c => { bool forte = c.Coisa == "forte"; var a = new List<Ato> {
            c.Ato(0.55, null, Faz("toque", Feliz, 100), Faz("toque", Feliz, -100)),
            c.Com(c.Ato(0.35, null, new Papel { Pose = Estado.Mania, Gesto = "toque", Cara = Encantado, X = 53, Pulo = 34 }, new Papel { Pose = Estado.Mania, Gesto = "toque", Cara = Encantado, X = -53, Pulo = 34 }), 1) };
            if (!forte) a.Add(c.Ato(1, Estouro(0, -106, "PLÁ!"), Faz("toque", Encantado), Faz("toque", Encantado)));
            else { a.Add(c.Ato(0.8, Estouro(0, -106, "PLÁÁÁ!"), Faz("toque", Surpreso), Voa(-290, 90, -1080))); a.Add(c.Ato(1.2, Juntos(Zonzo(c, 1), Po(-290)), Fica(Estado.Vergonha, Susto), Tomba())); a.Add(c.Ato(0.7, null, Fica(Parado, Surpreso), Corre(-68, Tonto))); }
            return a.ToArray(); } },

        { "treino", c => new[] {
            c.Ato(1.4, Faiscas(0, -78), Faz("soco", Bravo, 56), Faz("defende", Normal, -56, c.Coisa)),
            c.Com(c.Ato(1.4, Faiscas(0, -78), Faz("defende", Surpreso, 80), Faz("soco", Bravo, -32)), 1),
            c.Ato(0.6, null, new Papel { Pose = Caindo, Cara = Sapeca, X = -110, Pulo = 120, Gira = -360 }, Faz("soco", Surpreso, 0)), // cambalhota por cima
            c.Ato(0.6, Estouro(-40, -85, "POW!"), Faz("chute", Sapeca, -75), Voa(150, 60, 360)),
            c.Ato(1, Zonzo(c, 1), Faz("defende", Feliz), Tomba()),
            c.Ato(0.5, null, Fica(Parado, Feliz, -68), Corre(68, Feliz)) } },

        // Raio contra raio, até explodir no meio.
        { "duelo", c => new[] {
            c.Ato(0.9, (t, s) => { for (int i = 0; i < 2; i++) t.Brilho(c.Onde[i].X - c.Sinal(i) * 58, -78, 14 + s * 34, Poder(c.Quem[i])); }, Faz("aponta", Bravo, 165), Faz("aponta", Bravo, -165)),
            c.Com(c.Ato(2.3, Raio(c), Faz("aponta", Bravo), Faz("aponta", Bravo)), 1),
            c.Ato(0.7, (t, s) => { double f = Math.Min(1, s / 0.6); t.Dc.PushOpacity(1 - f); t.Clarao(0, -80, 90 + f * 240, "#FFFFFF", Cenario.Janela); t.Dc.Pop(); Estouro(0, -90, "BOOM!")(t, s); }, Voa(300, 90, 720), Voa(-300, 90, -720)),
            c.Ato(1.3, Zonzo(c, 0, 1), Tomba(), Tomba()),
            c.Ato(0.7, null, Corre(68), Corre(-68)) } },

        { "arremesso", c => new[] {
            c.Ato(0.35, null, Faz("empurra", Sapeca, 28), Fica(Parado, Surpreso, -40)),
            c.Ato(0.45, null, Faz("levanta", Bravo, 28), new Papel { Pose = Caindo, Cara = Susto, X = 28, Sobe = Topo(c.Quem[0]) }),
            c.Com(c.Ato(0.9, null, Faz("levanta", Sapeca), new Papel { Pose = Caindo, Cara = Susto, Sobe = Topo(c.Quem[0]) + 8 }), 1),
            c.Ato(1, null, Faz("joga", Feliz), Voa(-300, 90, -1080)),
            c.Ato(1.1, Juntos(Po(-300), Zonzo(c, 1)), Faz("ergue", Encantado), Tomba()),
            c.Ato(0.8, null, Fica(Parado, Feliz, 68), Corre(-68, Bravo)) } },

        { "carona", c => { double alto = Topo(c.Quem[0]); Func<double, int, int, Papel> leva = (x, l, cara) => new Papel { Pose = Correndo, Cara = cara, X = x, Olha = l }, vai = (x, l, cara) => new Papel { Pose = Estado.Sentado, Cara = cara, X = x, Olha = l, Sobe = alto }; return new[] {
            c.Ato(0.6, null, Faz("levanta", Feliz, 40), new Papel { Pose = Caindo, Cara = Feliz, X = 40, Sobe = alto, Pulo = 50 }),
            c.Com(c.Ato(1.3, Vento(-1), leva(-250, -1, Feliz), vai(-250, -1, Encantado)), 1),
            c.Ato(2, Vento(1), leva(250, 1, Feliz), vai(250, 1, Encantado)),
            c.Ato(0.9, Vento(-1), leva(60, -1, Tonto), vai(60, -1, Feliz)),
            c.Ato(0.5, null, Fica(Caiu, Tonto, 68), new Papel { Pose = Caindo, Cara = Feliz, X = -68, Pulo = 40 }) }; } },

        { "bola", c => { string o = c.Coisa ?? "bola"; Func<int, double, Ato> passe = (de, alto) => c.Ato(0.78, Passe(c, de, 1 - de, o, alto), i => i == de ? Faz("joga", Feliz) : Faz("abraco", Feliz)); return new[] {
            c.Ato(0.6, null, Faz("ergue", Sapeca, 140, o), Fica(Parado, Surpreso, -140)),
            passe(0, 60), c.Com(passe(1, 90), 1), passe(0, 130), passe(1, 30),
            c.Ato(0.75, Passe(c, 0, 1, o, 20), Faz("joga", Bravo), Fica(Parado, Surpreso)),
            c.Ato(0.6, Estouro(-140, -140, "TUM!"), Fica(Parado, Susto), Voa(-215, 30, -360)),
            c.Ato(1.1, Zonzo(c, 1), Fica(Estado.Vergonha, Surpreso), Tomba()) }; } },

        // Pula-sela.
        { "salto", c => { Func<double, Papel> abaixa = x => new Papel { Pose = Caiu, Cara = Sapeca, X = x }; Func<double, Papel> pula = x => new Papel { Pose = Caindo, Cara = Encantado, X = x, Pulo = 125 }; return new[] {
            c.Ato(0.5, null, Corre(120), abaixa(0)), c.Com(c.Ato(0.6, null, pula(-110), abaixa(0)), 1), c.Ato(0.4, null, abaixa(-110), Corre(20)),
            c.Ato(0.6, null, abaixa(-110), pula(-230)), c.Ato(0.5, null, new Papel { Pose = Correndo, Cara = Feliz, X = -130, Olha = 1 }, new Papel { Pose = Caiu, Cara = Feliz, X = -20, Pulo = 40 }),
            c.Ato(0.65, null, new Papel { Pose = Caindo, Cara = Encantado, X = 110, Pulo = 150, Gira = 360 }, Fica(Caiu, Surpreso, -20)),
            c.Ato(0.8, Estouro(110, -215, "10!"), Faz("ergue", Encantado), Fica(Estado.Acenando, Feliz)) }; } },

        { "braco", c => { Action<Tela, double> barril = (t, s) => { t.Forma("M-25,0 C-32,-16 -32,-36 -25,-52 L25,-52 C32,-36 32,-16 25,0 Z", "#A86F42", 2.2); t.Linha("M-29,-14 L29,-14 M-29,-38 L29,-38", "#5E5A66", 4); t.Linha("M-9,-50 C-12,-30 -12,-20 -9,-2 M9,-50 C12,-30 12,-20 9,-2", "#7A4C2A", 1.6); t.Forma("M-28,-57 L28,-57 L28,-50 L-28,-50 Z", "#C48A56", 2); if (s > 0.2) Faiscas(0, -72)(t, s); }; return new[] {
            c.Ato(0.8, barril, Faz("braco", Bravo, 62), Faz("braco", Bravo, -62)),
            c.Com(c.Ato(1.2, barril, Faz("braco", Bravo, 50), Faz("braco", Susto, -72)), 1),
            c.Ato(1.3, barril, Faz("braco", Susto, 74), Faz("braco", Bravo, -48)),
            c.Ato(0.65, Juntos(barril, Estouro(0, -100, "TUM!")), Faz("braco", Encantado, 52), Voa(-190, 70, -360)),
            c.Ato(1.2, Juntos(barril, Zonzo(c, 1)), Faz("ergue", Encantado, 90), Tomba()) }; } },

        { "susto", c => new[] {
            c.Ato(1.4, null, new Papel { Pose = Estado.Andando, Cara = Sapeca, X = 62 }, new Papel { Pose = Estado.Lendo, Cara = Normal, X = -40, Olha = -1 }), // chega por trás, de fininho
            c.Ato(0.6, null, Faz("assusta", Sapeca, 48), new Papel { Pose = Estado.Lendo, Cara = Normal, Olha = -1 }),
            c.Com(c.Ato(0.55, Estouro(0, -215, "BU!"), Faz("assusta", Encantado), new Papel { Pose = Caindo, Cara = Susto, X = -40, Sobe = 170, Olha = -1, Em = 0.25 }), 1),
            c.Ato(0.45, null, Fica(Parado, Surpreso, 0), new Papel { Pose = Caindo, Cara = Susto, X = 0, Sobe = Topo(c.Quem[0]) }), // cai em cima de quem assustou
            c.Ato(0.6, Po(0), Tomba(0), new Papel { Pose = Estado.Sentado, Cara = Bravo, X = 0, Sobe = 128 }),
            c.Ato(1.1, Zonzo(c, 0), Tomba(), new Papel { Pose = Estado.Sentado, Cara = Sapeca, Sobe = 128 }),
            c.Ato(0.5, null, Fica(Parado, Tonto, 68), new Papel { Pose = Caindo, Cara = Feliz, X = -68, Pulo = 20 }) } },

        { "foguete", c => new[] {
            c.Ato(0.7, Carga(c), Faz("defende", Bravo, 54), Fica(Parado, Surpreso, -40)),
            c.Com(c.Ato(0.8, Estouro(-20, -110, "ZUUUM!"), new Papel { Pose = Estado.Mania, Gesto = "ergue", Cara = Bravo, X = 10, Pulo = 60, Objeto = c.Coisa == null ? null : Coisas[c.Coisa] }, new Papel { Pose = Caindo, Cara = Susto, X = -60, Sobe = 430, Gira = -1080 }), 1),
            c.Ato(1, (t, s) => Personagem.Estrela(t, -60, -400, 6 + 14 * Math.Max(0, Math.Sin(s * 6)), "#FFFFFF"), new Papel { Cara = Surpreso, X = 68 }, new Papel { Pose = Caindo, Cara = Susto, Sobe = 430 }),
            c.Ato(0.5, null, Fica(Parado, Surpreso), new Papel { Pose = Caindo, Cara = Susto, X = -90, Sobe = 0 }),
            c.Ato(1.2, Juntos(Po(-90), Estouro(-90, -70, "CATAPOF"), Zonzo(c, 1)), Fica(Estado.Vergonha, Susto), Tomba()) } },

        { "cocega", c => new[] {
            c.Com(c.Ato(1.4, null, Faz("cocega", Sapeca, 46), Faz("danca", Encantado, -46)), 1),
            c.Ato(1.3, null, Faz("cocega", Encantado, 34), new Papel { Pose = Estado.Vergonha, Cara = Feliz, X = -56 }),
            c.Ato(0.6, null, Fica(Parado, Surpreso, 60), new Papel { Pose = Caindo, Cara = Sapeca, X = -44, Pulo = 40 }), // agora é a vez do outro
            c.Ato(1.4, null, new Papel { Pose = Estado.Vergonha, Cara = Feliz, X = 58 }, Faz("cocega", Sapeca, -30)),
            c.Ato(0.9, null, Fica(Estado.Deitado, Feliz, 68), Fica(Estado.Deitado, Feliz, -68)) } },

        { "cafune", c => { Action<Tela, double> amor = (t, s) => { for (int i = 0; i < 4; i++) { double f = (s * 0.55 + i / 4.0) % 1; t.Dc.PushOpacity(Math.Min(1, 5 * f * (1 - f))); Em(t, -70 + i * 14 + Math.Sin(f * 7 + i) * 8, -185 - f * 60, 0, 1.1, () => Coracao(t, "#FF6F8C")); t.Dc.Pop(); } }; return new[] {
            c.Ato(0.5, null, Faz("fala", Feliz, 52), Fica(Parado, Surpreso, -48)),
            c.Com(c.Ato(1.6, amor, Faz("cafune", Feliz, 46), Fica(Parado, Encantado)), 1),
            c.Ato(1.6, amor, Faz("cafune", Encantado), Fica(Estado.Sentado, Fechado)),
            c.Ato(0.6, null, Faz("fala", Feliz, 68), new Papel { Cara = Feliz, X = -68, Pulo = 22 }) }; } },

        // O primeiro voa e leva o outro pendurado.
        { "voo", c => { Func<double, double, int, Papel> piloto = (x, h, l) => new Papel { Pose = Estado.Voando, Cara = Sapeca, X = x, Sobe = h, Olha = l }, leva = (x, h, l) => new Papel { Pose = Caindo, Cara = Encantado, X = x - l * 34, Sobe = h - 78, Olha = l, Gira = -l * 14 }; return new[] {
            c.Ato(0.6, null, Fica(Parado, Sapeca, 20), Fica(Parado, Surpreso, -30)),
            c.Ato(0.9, Po(0), piloto(-20, 150, -1), leva(-20, 150, -1)),
            c.Com(c.Ato(1.5, Vento(-1), piloto(-260, 210, -1), leva(-260, 210, -1)), 1),
            c.Ato(2.2, Vento(1), piloto(270, 240, 1), leva(270, 240, 1)),
            c.Ato(1.3, Vento(-1), piloto(60, 100, -1), new Papel { Pose = Caindo, Cara = Susto, X = 0, Sobe = 60, Olha = -1, Gira = -360 }),
            c.Ato(0.45, null, Fica(Estado.Heroi, Sapeca, 68), Fica(Caindo, Susto, -68)),
            c.Ato(1.1, Juntos(Po(-68), Zonzo(c, 1)), Fica(Estado.Heroi, Sapeca), Tomba()) }; } },

        { "esconde", c => { Func<double, int, Papel> atras = (x, cara) => new Papel { Pose = Correndo, Cara = cara, X = x, Olha = x > 0 ? -1 : 1 }; return new[] {
            c.Com(c.Ato(0.6, null, new Papel { Cara = Surpreso, X = 0, Olha = -1 }, atras(70, Sapeca)), 1),
            c.Ato(0.8, Letra(0, -225, "?"), new Papel { Cara = Surpreso, Olha = 1 }, atras(-70, Sapeca)),
            c.Ato(0.8, Letra(0, -225, "?!"), new Papel { Cara = Bravo, Olha = -1 }, atras(70, Feliz)),
            c.Ato(0.5, null, new Papel { Cara = Bravo, Rodopia = true }, atras(-70, Feliz)),
            c.Ato(0.5, null, new Papel { Cara = Tonto, Rodopia = true }, atras(70, Encantado)),
            c.Ato(0.9, Estouro(38, -120, "ACHEI"), new Papel { Pose = Caindo, Cara = Susto, X = -30, Pulo = 60, Olha = 1, Em = 0.5 }, Faz("assusta", Encantado, 66)),
            c.Ato(0.5, null, Fica(Parado, Tonto, -68), Fica(Estado.Deitado, Feliz, 68)) }; } },

        // Os dois atiram tudo o que têm, ao mesmo tempo.
        { "guerra", c => { string o = c.Coisa ?? "almofada"; Action<Tela, double> chuva = (t, s) => { for (int i = 0; i < 6; i++) { double f = s * 1.5 - i * 0.24; if (f < 0 || f > 1) continue; int l = i % 2 == 0 ? 1 : -1; Em(t, l * (110 - f * 220), -90 - (50 + i * 16) * 4 * f * (1 - f), l * f * -600, 1, () => Coisas[o](t, s)); } }; return new[] {
            c.Ato(0.5, null, Faz("ergue", Sapeca, 150, o), Faz("ergue", Sapeca, -150, o)),
            c.Com(c.Ato(1.6, chuva, Faz("joga", Bravo), Faz("joga", Bravo)), 1),
            c.Ato(1.5, chuva, new Papel { Pose = Estado.Mania, Gesto = "defende", Cara = Susto, X = 135 }, new Papel { Pose = Estado.Mania, Gesto = "joga", Cara = Encantado, X = -120 }),
            c.Ato(0.6, Juntos(Estouro(135, -120, "PUF"), Estouro(-120, -120, "PUF")), Voa(220, 40, 360), Voa(-220, 40, -360)),
            c.Ato(1.2, Zonzo(c, 0, 1), Tomba(), Tomba()) }; } },

        // ---------- originais, só para três ----------

        // O que foi arremessado bate num, no outro e volta para a mão.
        { "ricochete", c => { string o = c.Coisa ?? "escudo"; return new[] {
            c.Ato(0.6, null, i => i == 0 ? Faz("ergue", Bravo, 0, o) : Fica(Parado, Surpreso, c.Casa(i) * 1.15)),
            c.Ato(0.6, Passe(c, 0, 1, o, 10), i => i == 0 ? Olhando(Faz("joga", Bravo), 1) : Fica(Parado, Surpreso)),
            c.Com(c.Ato(0.8, Juntos(Passe(c, 1, 2, o, 170, 0), Estouro(150, -130, "TÓIM")), i => i == 1 ? Voa(215, 30, 360) : i == 0 ? Olhando(Fica(Parado, Surpreso), -1) : Fica(Parado, Susto)), 1),
            c.Ato(0.6, Juntos(Passe(c, 2, 0, o, 30, 0), Estouro(-150, -130, "TÓIM"), Zonzo(c, 1)), i => i == 2 ? Voa(-215, 30, -360) : i == 1 ? Tomba() : Olhando(Faz("toque", Feliz), -1)),
            c.Ato(1.2, Zonzo(c, 1, 2), i => i == 0 ? Faz("ergue", Sapeca, 0, o) : Tomba()),
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Sapeca, 0) : Corre(c.Casa(i), Bravo)) }; } },

        { "pomo", c => { string o = c.Coisa ?? "pomo"; Action<Tela, double> foge = (t, s) => { double a = c.Relogio * 2.6; Em(t, Math.Sin(a) * 210 + Math.Sin(a * 2.7) * 50, -190 - Math.Sin(a * 1.9) * 60, 0, 1, () => Coisas[o](t, c.Relogio)); }; Func<double, double, double, double, Func<int, Papel>> atras = (x, h0, h1, h2) => i => new Papel { Pose = Caindo, Cara = i == 0 ? Bravo : Encantado, X = x + c.Sinal(i) * 70, Pulo = i == 0 ? h0 : i == 1 ? h1 : h2 }; return new[] {
            c.Ato(0.7, foge, i => new Papel { Cara = Surpreso, Pulo = 20, Em = 0.4 }), c.Com(c.Ato(0.75, foge, atras(160, 110, 40, 70)), 1), c.Ato(0.8, foge, i => Corre(-150 + c.Sinal(i) * 80, Bravo)), c.Ato(0.75, foge, atras(-60, 60, 130, 90)),
            c.Ato(0.8, foge, i => Corre(c.Sinal(i) * 40, Bravo)), c.Ato(0.9, Nuvem(c, false, true), i => Mexe(c, i, 20)),
            c.Ato(0.6, Nuvem(c, true), i => i == 0 ? new Papel { Pose = Caindo, Cara = Encantado, X = 0, Pulo = 60 } : Voa(c.Sinal(i) * 190, 60, c.Sinal(i) * 360)),
            c.Ato(1.2, Zonzo(c, 1, 2), i => i == 0 ? Faz("ergue", Encantado, 0, o) : Tomba()) }; } },

        // Ciranda: cada um corre para o lugar do outro, e quem sobra dá a volta por cima.
        { "roda", c => { double[] lugar = { 0, 132, -132 }; Func<int, Func<int, Papel>> gira = n => i => { double de = lugar[(i + n) % 3], ate = lugar[(i + n + 1) % 3]; bool salta = Math.Abs(ate - de) > 200; return new Papel { Pose = salta ? Caindo : Correndo, Cara = n > 5 ? Tonto : Feliz, X = ate, Pulo = salta ? 125 : 0, Gira = salta ? Math.Sign(ate - de) * 360 : 0, Olha = Math.Sign(ate - de) }; }; var a = Enumerable.Range(0, 9).Select(n => c.Ato(Math.Max(0.3, 0.6 - n * 0.045), Notas(c), gira(n))).ToList(); c.Com(a[2], 1);
            a.Add(c.Ato(1.2, Zonzo(c, 0, 1, 2), i => Tomba())); return a.ToArray(); } },

        { "malabares", c => { double alto = Topo(c.Quem[0]) - 40; Func<int, Func<int, Papel>> troca = n => i => i == 0 ? Faz("levanta", n > 2 ? Tonto : Feliz, 0) : new Papel { Pose = Caindo, Cara = n % 2 == 0 ? Susto : Encantado, X = c.Sinal(i) * (n % 2 == 0 ? -78 : 78), Sobe = alto, Pulo = i == 1 ? 110 : 45, Gira = c.Sinal(i) * (n % 2 == 0 ? -360 : 360) }; return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("levanta", Sapeca, 0) : new Papel { Pose = Caindo, Cara = Susto, X = c.Sinal(i) * 78, Sobe = alto, Pulo = 40 }),
            c.Ato(0.65, null, troca(0)), c.Com(c.Ato(0.65, null, troca(1)), 1), c.Ato(0.6, null, troca(2)), c.Ato(0.6, null, troca(3)), c.Ato(0.55, null, troca(4)),
            c.Ato(0.5, Po(0), i => i == 0 ? Fica(Parado, Susto) : Voa(c.Sinal(i) * -160, 20, c.Sinal(i) * -360)),
            c.Ato(1.2, Zonzo(c, 1, 2), i => i == 0 ? Faz("ergue", Encantado) : Tomba()),
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Feliz, 0) : new Papel { Pose = Correndo, Cara = Bravo, X = c.Casa(i) }) }; } },

        // Os dois atacam pelos lados, ele pula na hora e eles batem de cara.
        { "esquiva", c => new[] {
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Normal, 0) : new Papel { Pose = Correndo, Cara = Bravo, X = c.Sinal(i) * 250, Olha = c.Sinal(i) }),
            c.Com(c.Ato(0.75, null, i => i == 0 ? Fica(Parado, Sapeca) : Corre(c.Sinal(i) * 70, Bravo)), 1),
            c.Ato(0.4, null, i => i == 0 ? new Papel { Pose = Caindo, Cara = Sapeca, X = 0, Sobe = 215, Em = 0.3 } : Corre(c.Sinal(i) * 28, Susto)),
            c.Ato(0.7, Estouro(0, -110, "PLAFT!"), i => i == 0 ? new Papel { Pose = Caindo, Cara = Feliz, Sobe = 225, Gira = 360 } : new Papel { Pose = Caindo, Cara = Tonto, X = c.Sinal(i) * 40 }),
            c.Ato(0.5, null, i => i == 0 ? Fica(Caindo, Feliz) : new Papel { Pose = Caindo, Cara = Tonto, X = c.Sinal(i) * 150, Pulo = 20 }),
            c.Ato(1.3, Zonzo(c, 1, 2), i => i == 0 ? Fica(Estado.Heroi, Sapeca) : Tomba()) } },

        // Mergulho na plateia: os dois carregam quem pulou.
        { "mosh", c => { double alto = Math.Max(Topo(c.Quem[1]), Topo(c.Quem[2])) + 34; Func<double, int, int, Func<int, Papel>> leva = (x, l, cara) => i => i == 0 ? new Papel { Pose = Caindo, Cara = Encantado, X = x, Sobe = alto, Gira = -85, Olha = -1 } : Olhando(Faz("levanta", cara, x + c.Sinal(i) * 66), l); return new[] {
            c.Ato(0.5, null, i => i == 0 ? Faz("ergue", Encantado, 0) : Faz("levanta", Surpreso, c.Sinal(i) * 100)),
            c.Ato(0.6, null, i => { var p = leva(0, -1, Susto)(i); if (i == 0) p.Pulo = 110; return p; }),
            c.Com(c.Ato(1.5, Notas(c), leva(-200, -1, Feliz)), 1), c.Ato(2, Notas(c), leva(200, 1, Bravo)), c.Ato(1, Notas(c), leva(70, -1, Tonto)),
            c.Ato(0.45, null, i => i == 0 ? new Papel { Pose = Caindo, Cara = Susto, X = 20, Gira = -85, Olha = -1 } : Fica(Parado, Susto, c.Casa(i))),
            c.Ato(1.1, Juntos(Po(20), Estouro(20, -190, "TUM!"), Zonzo(c, 0)), i => i == 0 ? Tomba() : Fica(Estado.Vergonha, Surpreso)) }; } },

        // ---------- originais de um trio só ----------

        // O martelo fica no chão: um puxa com tudo e nada, o outro quase consegue. Papéis: Thor, Homem de Ferro e Capitão.
        { "indigno", c => { Func<double, double, Action<Tela, double>> chao = (sobe, treme) => (t, s) => Em(t, 0, -52 - sobe + Math.Sin(s * 34) * treme * 0.4, 180 + Math.Sin(s * 26) * treme, 1.15, () => Personagem.Martelo(t, 0)); return new[] {
            c.Ato(0.6, Juntos(chao(0, 0), Estouro(0, -60, "TUM!")), i => i == 0 ? new Papel { Pose = Caindo, Cara = Sapeca, X = 250, Pulo = 60 } : Fica(Parado, Surpreso, i == 1 ? 78 : -120)),
            c.Com(c.Ato(1.7, Juntos(chao(0, 0), Faiscas(96, -24)), i => i == 0 ? Olhando(Fica(Parado, Feliz), -1) : i == 1 ? Olhando(Faz("puxa", Bravo, 56), -1) : Fica(Parado, Surpreso)), 1),
            c.Ato(0.7, Juntos(chao(0, 0), Estouro(60, -110, "FSSS")), i => i == 0 ? Faz("ergue", Encantado) : i == 1 ? Voa(150, 50, 360) : Fica(Parado, Normal, -56)),
            c.Ato(0.9, Juntos(chao(0, 2), Zonzo(c, 1)), i => i == 0 ? Fica(Parado, Sapeca) : i == 1 ? Tomba() : Olhando(Faz("puxa", Normal, -56), 1)),
            c.Ato(1.2, chao(9, 7), i => i == 0 ? Olhando(Faz("assusta", Susto), -1) : i == 1 ? Olhando(Fica(Parado, Surpreso), -1) : Olhando(Faz("puxa", Bravo), 1)),
            c.Ato(0.5, Juntos(chao(0, 0), Estouro(0, -60, "TUM!")), i => i == 0 ? Corre(62, Susto) : Fica(Parado, Surpreso, c.Casa(i))),
            c.Ato(0.8, null, i => i == 0 ? Faz("ergue", Bravo, 0, "martelo") : Fica(Parado, i == 1 ? Bravo : Feliz)) }; } },

        // Três durões, de costas um para o outro, e uma aranha desce. Papéis: Leon, Capitão e Johnny.
        { "vigia", c => { double alto = Topo(c.Quem[0]); Func<double, double, Action<Tela, double>> aranha = (de, ate) => (t, s) => { double y = de + (ate - de) * Boneco.Suave(Math.Min(1, s / 0.9)), x = 84 + Math.Sin(c.Relogio * 3) * 4; t.Linha(G("M84,-400 L{0:0.#},{1:0.#}", x, y - 5), "#E8ECF4", 1.6); Em(t, x, y, Math.Sin(c.Relogio * 6) * 12, 0.8, () => Coisas["aranha"](t, s)); };
            Papel luz = Olhando(Faz("mira", Normal, 0), 1); luz.Objeto = Personagem.Lanterna; Papel ve = Olhando(Faz("mira", Surpreso), 1); ve.Objeto = Personagem.Lanterna; return new[] {
            c.Ato(1.3, null, i => i == 0 ? luz : i == 1 ? Olhando(Faz("defende", Bravo, 150, "escudo"), 1) : Olhando(Faz("defende", Bravo, -92), -1)),
            c.Ato(1.2, Juntos(aranha(-400, -150), Letra(0, -235, "?")), i => i == 0 ? ve : i == 1 ? Olhando(Faz("defende", Surpreso, double.NaN, "escudo"), -1) : Olhando(Fica(Parado, Surpreso), 1)),
            c.Com(c.Ato(0.6, Juntos(aranha(-150, -150), Estouro(-130, -260, "AAAH!")), i => i == 0 ? Olhando(Faz("levanta", Susto), 1) : i == 1 ? new Papel { Pose = Estado.Sentado, Cara = Susto, X = 0, Sobe = alto, Pulo = 60, Olha = 1 } : new Papel { Pose = Estado.Mania, Gesto = "abraco", Cara = Susto, X = -52, Pulo = 40, Olha = 1 }), 1),
            c.Ato(1.4, aranha(-150, -128), i => i == 0 ? Olhando(Faz("levanta", Tonto), 1) : i == 1 ? new Papel { Pose = Estado.Sentado, Cara = Susto, Sobe = alto, Olha = 1 } : Olhando(Faz("abraco", Fechado), 1)),
            c.Ato(0.9, aranha(-128, -430), i => i == 0 ? Olhando(Faz("levanta", Surpreso), 1) : i == 1 ? new Papel { Pose = Estado.Sentado, Cara = Surpreso, Sobe = alto, Olha = 1 } : Olhando(Faz("abraco", Surpreso), 1)),
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Normal) : i == 1 ? new Papel { Pose = Caindo, Cara = Surpreso, X = 132, Pulo = 30 } : Fica(Parado, Normal, -132)) }; } },

        // O ensopado do Meliodas derruba até o infinito. Papéis: Meliodas, Thor e Gojo.
        { "ensopado", c => { Action<Tela, double> panela = (t, s) => { t.Forma("M-38,-44 C-46,-20 -36,0 -20,0 L20,0 C36,0 46,-20 38,-44 Z", "#4A4652", 2.4); t.Forma("M-43,-51 L43,-51 L43,-43 L-43,-43 Z", "#6A6474", 2); t.Linha("M-24,-34 C-26,-20 -22,-10 -14,-6", "#8E889C", 2.6); for (int i = 0; i < 3; i++) { double f = (c.Relogio * 0.6 + i / 3.0) % 1; t.Bola(-22 + i * 22, -54 - f * 10, 5 * (1 - f) + 1.5, "#8FBF4A", 1.2); } }; return new[] {
            c.Ato(1, panela, i => i == 0 ? Faz("levanta", Feliz, 0) : Fica(Parado, Surpreso, c.Casa(i))),
            c.Ato(1.6, panela, i => i == 0 ? Faz("fala", Feliz) : Faz("come", Mastiga, double.NaN, "tigela")),
            c.Com(c.Ato(0.9, Juntos(panela, Estouro(c.Casa(2), -225, "BLÉ!")), i => i == 0 ? Fica(Parado, Surpreso) : i == 1 ? Faz("come", Encantado, double.NaN, "tigela") : new Papel { Pose = Estado.Mania, Gesto = "assusta", Cara = Susto, Pulo = 40, Em = 0.4 }), 1),
            c.Ato(0.7, panela, i => i == 0 ? Fica(Parado, Susto) : i == 1 ? Faz("come", Mastiga, double.NaN, "tigela") : Voa(-225, 40, -360)),
            c.Ato(1.3, Juntos(panela, Zonzo(c, 2), Estouro(c.Casa(1), -235, "BURP!")), i => i == 0 ? Faz("come", Mastiga, double.NaN, "tigela") : i == 1 ? Faz("ergue", Encantado, double.NaN, "tigela") : Tomba()),
            c.Ato(0.8, panela, i => i == 0 ? Fica(Estado.Vergonha, Tonto) : i == 1 ? Faz("ergue", Encantado, double.NaN, "tigela") : Tomba()) }; } },

        // O feitiço faz cócega na maldição e volta para quem lançou; o professor assiste do alto. Papéis: Gojo, Harry e Mahito.
        { "aula", c => { Func<double, double, double, string, Action<Tela, double>> bola = (de, ate, r, cor) => (t, s) => { double q = Math.Min(1, s / 0.6); if (q >= 1) return; for (int k = 3; k >= 0; k--) t.Brilho(de + (ate - de) * Math.Max(0, q - k * 0.06), -86, r * (1 - k * 0.18), cor, 1 - k * 0.22); t.Bola(de + (ate - de) * q, -86, r * 0.32, "#FFFFFF", 0); }; Func<int, Papel> alto = cara => new Papel { Pose = Estado.Mania, Gesto = "folga", Cara = cara, X = 0, Sobe = 190 }; return new[] {
            c.Ato(0.9, null, i => i == 0 ? alto(Feliz) : i == 1 ? Olhando(Faz("ergue", Bravo, 190, "varinha"), -1) : Olhando(Fica(Estado.Acenando, Feliz, -180), 1)),
            c.Ato(0.7, bola(135, -150, 30, "#FF6A5C"), i => i == 0 ? alto(Normal) : i == 1 ? Olhando(Faz("aponta", Bravo, double.NaN, "varinha"), -1) : Olhando(Fica(Parado, Encantado), 1)),
            c.Com(c.Ato(1.6, (t, s) => t.Brilho(c.Onde[2].X, -86, 70 + Math.Sin(s * 14) * 12, "#FF6A5C", 0.5), i => i == 0 ? alto(Sapeca) : i == 1 ? Olhando(Fica(Parado, Surpreso), -1) : new Papel { Cara = Encantado, Molenga = true, Olha = 1 }), 1),
            c.Ato(0.7, bola(-130, 160, 46, "#B07BFF"), i => i == 0 ? alto(Surpreso) : i == 1 ? Olhando(Faz("defende", Susto), -1) : Olhando(Faz("empurra", Sapeca), 1)),
            c.Ato(0.7, Estouro(185, -120, "ZAP!"), i => i == 0 ? alto(Feliz) : i == 1 ? Voa(300, 80, 720) : Olhando(Faz("ergue", Encantado), 1)),
            c.Ato(1.2, Zonzo(c, 1), i => i == 0 ? alto(Sapeca) : i == 1 ? Tomba() : Olhando(Faz("danca", Encantado), 1)),
            c.Ato(0.6, null, i => i == 0 ? Fica(Parado, Sapeca, 0) : i == 1 ? Corre(132, Tonto) : Fica(Parado, Feliz, -132)) }; } },

        // Show pequeno, com vaga-lumes, e uma rosa no fim. Papéis: Billie, Johnny e Sam.
        { "acustico", c => { Action<Tela, double> luzes = (t, s) => { for (int i = 0; i < 9; i++) { double a = c.Relogio * 0.7 + i * 2.3; t.Brilho(Math.Sin(a) * 40 + (i - 4) * 66, -70 - i * 53 % 190 + Math.Cos(a * 1.4) * 14, 9 + Math.Sin(c.Relogio * 3 + i * 1.7) * 4, "#FFE58A", 0.9); } }; Papel dar = Faz("brinda", Feliz, -98), ganhou = Faz("brinda", Feliz); dar.Objeto = ganhou.Objeto = Personagem.Rosa; return new[] {
            c.Ato(1.6, luzes, i => i == 0 ? Faz("canta", Fechado, 0, "microfone") : i == 1 ? Faz("toca", Fechado, 140, "guitarra") : Fica(Estado.Sentado, Feliz, -140)),
            c.Com(c.Ato(1.8, Juntos(luzes, Notas(c)), i => i == 0 ? Faz("canta", Fechado, double.NaN, "microfone") : i == 1 ? Faz("toca", Fechado, double.NaN, "guitarra") : Fica(Estado.Sentado, Fechado)), 1),
            c.Ato(1.7, Juntos(luzes, Notas(c)), i => i == 0 ? Faz("canta", Encantado, double.NaN, "microfone") : i == 1 ? Faz("toca", Feliz, double.NaN, "guitarra") : Faz("danca", Fechado)),
            c.Ato(1.2, luzes, i => i == 0 ? Olhando(Fica(Parado, Surpreso), -1) : i == 1 ? Faz("toca", Feliz, double.NaN, "guitarra") : dar),
            c.Ato(1, luzes, i => i == 0 ? ganhou : i == 1 ? Fica(Estado.Acenando, Feliz) : Fica(Parado, Encantado, -132)) }; } },

        { "ima", c => { Action<Tela, double> puxa = (t, s) => { t.Brilho(0, -90, 70 + Math.Sin(s * 10) * 14, Poder(c.Quem[0]), 0.8); for (int i = 0; i < 4; i++) { double f = 1 - (s * 0.9 + i / 4.0) % 1; t.Dc.DrawEllipse(null, new Pen(Tela.Tinta(Color.FromArgb((byte)(210 * (1 - f)), 255, 255, 255)), 3), new Point(0, -90), f * 230, f * 120); } }; return new[] {
            c.Ato(0.8, puxa, i => i == 0 ? Faz("sela", Bravo, 0) : Olhando(Fica(Correndo, Susto, c.Casa(i) * 1.5), c.Sinal(i))), // corre para fugir
            c.Com(c.Ato(1.3, puxa, i => i == 0 ? Faz("sela", Sapeca) : new Papel { Pose = Correndo, Cara = Susto, X = c.Sinal(i) * 110, Olha = c.Sinal(i) }), 1),
            c.Ato(0.4, puxa, i => i == 0 ? Faz("abraco", Encantado) : new Papel { Pose = Caindo, Cara = Susto, X = c.Sinal(i) * 34, Sobe = 14 }),
            c.Ato(0.9, Estouro(0, -215, "GRUDOU"), i => i == 0 ? Faz("ergue", Encantado) : new Papel { Pose = Caindo, Cara = Tonto, Sobe = 14 }),
            c.Ato(0.7, Onda(c), i => i == 0 ? Faz("levanta", Feliz) : Voa(c.Sinal(i) * 290, 100, c.Sinal(i) * 720)),
            c.Ato(1.1, Zonzo(c, 1, 2), i => i == 0 ? Fica(Parado, Sapeca) : Tomba()),
            c.Ato(0.8, null, i => i == 0 ? Fica(Parado, Feliz) : Corre(c.Casa(i), Bravo)) }; } }
    };

    // ---------- movimentos de apoio ----------

    static Papel Vai(double x, int cara) { return new Papel { Pose = Correndo, Cara = cara, X = x, Olha = -1 }; }
    static Papel Gira(Papel p) { p.Rodopia = true; return p; }
    static Papel Olhando(Papel p, int lado) { p.Olha = lado; return p; }
    static Papel Mexe(Cena c, int i, double x) { return new Papel { Pose = Estado.Mania, Gesto = "soco", Cara = Bravo, X = (i == 0 ? 1 : c.Sinal(i)) * x, Rodopia = i == 0 }; }

    // ---------- o que aparece entre eles ----------

    static Action<Tela, double> Juntos(params Action<Tela, double>[] todos) { return (t, s) => { foreach (var p in todos) p(t, s); }; }

    static void Letreiro(Tela t, double x, double y, string texto, double corpo, string cor)
    {
        var f = new FormattedText(texto, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Italic, FontWeights.Black, FontStretches.Normal), corpo, Brushes.Black, 1);
        Geometry letras = f.BuildGeometry(new Point(-f.Width / 2, -f.Height / 2));
        t.Dc.PushTransform(new MatrixTransform(new Matrix(Espelho ? -1 : 1, 0, 0, 1, x, y)));
        t.Dc.DrawGeometry(null, Tela.Caneta("#FFFFFF", 5), letras); t.Forma(letras, cor, 1.4);
        t.Dc.Pop();
    }

    static Action<Tela, double> Letra(double x, double y, string texto) { return (t, s) => Letreiro(t, x, y - Math.Abs(Math.Sin(s * 7)) * 8, texto, 40, "#F2584B"); }

    // Ventoinha de gabinete em pé no chão, vista de lado. gira: graus.
    static void Ventoinha(Tela t, double gira)
    {
        t.Em(new Matrix(0.46, 0, 0, 1, 0, -56), () =>
        {
            t.Forma("M-54,-46 C-54,-52 -52,-54 -46,-54 L46,-54 C52,-54 54,-52 54,-46 L54,46 C54,52 52,54 46,54 L-46,54 C-52,54 -54,52 -54,46 Z", "#3A3D49", 2.8); t.Bola(0, 0, 47, "#1F2129", 2);
            for (int i = 0; i < 7; i++) t.Em(0, 0, gira + i * 360 / 7.0, 1, () => t.Lisa("M-3,-9 C10,-16 20,-32 14,-43 C2,-46 -10,-34 -9,-10 Z", "#8E96A8"));
            t.Bola(0, 0, 12, "#C3CAD6", 1.8);
            foreach (int x in new[] { -46, 46 }) foreach (int y in new[] { -46, 46 }) t.Bola(x, y, 3.4, "#C3CAD6", 1);
        });
    }

    // Estouro de gibi, com a palavra dentro.
    static Action<Tela, double> Estouro(double x, double y, string texto)
    {
        return (t, s) =>
        {
            if (s > 0.75) return;
            double f = Math.Min(1, s * 9), larga = 34 + texto.Length * 7.5;
            string g = "";
            for (int i = 0; i < 24; i++) { double a = i * Math.PI / 12 + 0.1, r = i % 2 == 0 ? 1 : 0.7; g += G("{0}{1:0.#},{2:0.#} ", i == 0 ? "M" : "L", Math.Cos(a) * r * larga, Math.Sin(a) * r * 38); }
            t.Dc.PushOpacity(Math.Min(1, (0.75 - s) * 5));
            Em(t, x, y, -5, f * (1 + 0.06 * Math.Sin(s * 40)), () => { t.Forma(g + "Z", "#FFE45C", 2.6); Letreiro(t, 0, 0, texto, 25, "#E8343F"); });
            t.Dc.Pop();
        };
    }

    static Action<Tela, double> Zonzo(Cena c, params int[] quem)
    {
        return (t, s) => { foreach (int i in quem) if (i < c.Onde.Length) for (int k = 0; k < 4; k++) { double a = c.Relogio * 5 + k * Math.PI / 2; Personagem.Estrela(t, c.Onde[i].X + Math.Cos(a) * 52, c.Onde[i].Y - 178 + Math.Sin(a) * 11, 8, "#FFD45E"); } };
    }

    static Action<Tela, double> Po(double x) { return (t, s) => { t.Dc.PushTransform(new TranslateTransform(x - 130, -290)); Poeira(t, s); t.Dc.Pop(); }; }

    static Action<Tela, double> Faiscas(double x, double y)
    {
        return (t, s) => { double f = s * 5.4 % 1; for (int i = 0; i < 5; i++) { double a = i * 1.26 + Math.Floor(s * 5.4); Personagem.Estrela(t, x + Math.Cos(a) * (8 + f * 30), y + Math.Sin(a) * (8 + f * 30), 11 * (1 - f), i % 2 == 0 ? "#FFD45E" : "#FFFFFF"); } };
    }

    static Action<Tela, double> Notas(Cena c)
    {
        return (t, s) => { for (int i = 0; i < 6; i++) { double f = (c.Relogio * 0.5 + i / 6.0) % 1; t.Dc.PushOpacity(Math.Min(1, 5 * f * (1 - f))); Personagem.Nota(t, (i - 2.5) * 62 + Math.Sin(f * 7 + i) * 12, -175 - f * 85, c.Quem[i % c.Quem.Length].Destaque); t.Dc.Pop(); } };
    }

    // Dois holofotes que varrem o palco e um brilho no artista.
    static Action<Tela, double> Luzes(Cena c)
    {
        Action<Tela, double> notas = Notas(c);
        return (t, s) =>
        {
            for (int l = -1; l <= 1; l += 2)
            {
                double alvo = c.Onde[0].X + Math.Sin(c.Relogio * 2.4 + l) * 70;
                t.Dc.PushOpacity(0.26); t.Lisa(G("M{0},-395 L{1:0.#},0 L{2:0.#},0 Z", l * 230, alvo - 62, alvo + 62), l < 0 ? Poder(c.Quem[0]) : "#FFF3B8"); t.Dc.Pop();
            }
            notas(t, s);
        };
    }

    static Action<Tela, double> Flash() { return (t, s) => { if (s < 0.35) { t.Dc.PushOpacity(1 - s / 0.35); t.Clarao(-110, -120, 60 + s * 700, "#FFFFFF", Cenario.Janela); t.Dc.Pop(); } }; }

    static Action<Tela, double> Bandeira() { return (t, s) => { t.Cordao("M310,0 L310,-120", "#8A6A50", 4); for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) t.Forma(G("M{0},{1} L{2},{1} L{2},{3} L{0},{3} Z", 311 + i * 13, -120 + k * 13, 324 + i * 13, -107 + k * 13), (i + k) % 2 == 0 ? "#FFFFFF" : "#2B2730", 0.8); Letreiro(t, 225, -225, s < 0.4 ? "JÁ..." : "JÁ!", 34, "#F2584B"); }; }

    static Action<Tela, double> Vento(int lado) { return (t, s) => { for (int i = 0; i < 6; i++) { double x = (lado * (i * 137 - s * 520) % 760 + 1140) % 760 - 380; t.Linha(G("M{0:0.#},{1} L{2:0.#},{1}", x, -40 - i * 47, x + 52), "#B0FFFFFF", 3.2); } }; }

    static Action<Tela, double> Corda(Cena c)
    {
        return (t, s) => { double a = c.Onde[0].X - 32, b = c.Onde[1].X + 32, meio = (a + b) / 2; string g = G("M{0:0.#},-62 L{1:0.#},-62", a + 46, b - 46); t.Linha(g, "#17131A", 7); t.Linha(g, "#D9B27A", 4); t.Forma(G("M{0:0.#},-62 L{1:0.#},-62 L{1:0.#},-44 L{2:0.#},-51 L{0:0.#},-44 Z", meio - 7, meio + 7, meio), "#E8343F", 1.6); };
    }

    static Action<Tela, double> Passe(Cena c, int de, int ate, string coisa, double alto, double espera = 0.25)
    {
        return (t, s) =>
        {
            double q = Math.Max(0, Math.Min(1, (s - espera) / 0.5)), a = c.Onde[de].X, b = c.Onde[ate].X;
            if (q >= 1) return;
            a += Math.Sign(b - a) * 45; b -= Math.Sign(b - a) * 40;
            Em(t, a + (b - a) * q, -88 - alto * 4 * q * (1 - q), Math.Sign(b - a) * q * 540, 1, () => Coisas[coisa](t, s));
        };
    }

    static Action<Tela, double> Raio(Cena c)
    {
        return (t, s) =>
        {
            double meio = Math.Sin(s * 3.4) * 34, forca = Math.Min(1, s * 4);
            for (int i = 0; i < 2; i++)
            {
                double mao = c.Onde[i].X - c.Sinal(i) * 56;
                string g = G("M{0:0.#},-78 L{1:0.#},{2:0.#}", mao, mao + (meio - mao) * forca, -80 + Math.Sin(s * 30 + i) * 2);
                t.Linha(g, Poder(c.Quem[i]), 24 + Math.Sin(s * 40) * 3); t.Linha(g, "#FFFFFF", 9);
            }
            if (forca < 1) return;
            t.Brilho(meio, -80, 60 + s * 26 + Math.Sin(s * 34) * 8, "#FFFFFF"); Em(t, meio, -80, s * 200, 1 + s * 0.35, () => Personagem.Estrela(t, 0, 0, 40, "#FFF3B8"));
        };
    }

    static Action<Tela, double> Carga(Cena c)
    {
        return (t, s) => { double x = c.Onde[0].X; t.Brilho(x, -100, 60 + s * 50, Poder(c.Quem[0]), 0.8); for (int i = 0; i < 7; i++) { double f = 1 - (s * 1.4 + i / 7.0) % 1, a = i * 0.9; Personagem.Estrela(t, x + Math.Cos(a) * f * 130, -95 + Math.Sin(a) * f * 105, 9, "#FFFFFF"); } };
    }

    static Action<Tela, double> Onda(Cena c)
    {
        Action<Tela, double> bum = Estouro(c.Casa(0), -200, "BUUUM!");
        return (t, s) => { double f = Math.Min(1, s / 0.6), x = c.Onde[0].X; t.Dc.PushOpacity(1 - f); t.Clarao(x, -90, 90 + f * 260, Poder(c.Quem[0]), Cenario.Janela); t.Dc.DrawEllipse(null, new Pen(Brushes.White, 10 * (1 - f) + 2), new Point(x, -90), 40 + f * 300, 30 + f * 150); t.Dc.Pop(); bum(t, s); };
    }

    // O Infinito: o soco nunca chega.
    static Action<Tela, double> Aneis(Cena c)
    {
        return (t, s) => { for (int l = -1; l <= (c.Trio ? 1 : -1); l += 2) for (int i = 0; i < 3; i++) { double f = (s * 1.3 + i / 3.0) % 1; t.Dc.DrawEllipse(null, new Pen(Tela.Tinta(Color.FromArgb((byte)(230 * (1 - f)), 120, 190, 255)), 3), new Point(c.Onde[0].X + l * 62, -80), 5 + f * 13, 10 + f * 46); } };
    }

    static Action<Tela, double> Risco(Cena c)
    {
        return (t, s) => { double f = Math.Min(1, s * 5); if (s > 0.6) return; t.Dc.PushOpacity(Math.Min(1, (0.6 - s) * 4)); for (int l = -1; l <= (c.Trio ? 1 : -1); l += 2) Em(t, c.Onde[0].X + l * (50 + s * 120), -90, l > 0 ? 180 : 0, 0.8 + f * 0.7, () => { t.Brilho(-6, 0, 58, Poder(c.Quem[0]), 0.8); t.Forma("M10,-54 C-34,-36 -34,36 10,54 C-14,30 -14,-30 10,-54 Z", "#2B2442", 2); t.Linha("M2,-44 C-26,-26 -26,26 2,44", "#FFFFFF", 2.6); }); t.Dc.Pop(); };
    }

    // A nuvem da briga: bolotas de poeira que giram, e a cada instante sai alguma coisa dela.
    static Action<Tela, double> Nuvem(Cena c, bool some, bool nasce = false)
    {
        string[] gritos = { "POW", "#@!", "AI!", "SOC", "TUM", "$%&", "EI!" };
        return (t, s) =>
        {
            double r = c.Relogio, sobra = some ? Math.Max(0, 1 - s / 0.6) : nasce ? Math.Min(1, 0.4 + s * 5) : 1, espalha = some ? 1 + s * 1.1 : 1;
            t.Dc.PushOpacity(some ? sobra : 1);
            t.Dc.PushTransform(new ScaleTransform(1.28, 1.28));
            int vez = (int)(r * 5);
            if (!some) for (int i = 0; i < 4; i++) // o que escapa da nuvem fica atrás dela
            {
                double a = (vez * 2.4 + i * 1.7) % 6.28, sai = Math.Sin(Math.PI * (r * 5 % 1)), x = Math.Cos(a) * (128 + sai * 34), y = -98 - Math.Abs(Math.Sin(a)) * (84 + sai * 36);
                Personagem q = c.Quem[(vez + i) % c.Quem.Length];
                if (i == 0) Em(t, x, y, a * 57 + 90, 1.25, () => { t.Cordao("M0,30 L0,4", q.Manga ?? q.Pele, 11); t.Bola(0, 0, 10, q.Mao ?? q.Pele, 2); t.Linha("M-5,-3 L-5,3 M0,-4 L0,3 M5,-3 L5,3", q.Traco, 1.4); });
                else if (i == 1) Em(t, x, y, a * 57 + 90, 1.25, () => { t.Cordao("M0,30 L0,2", q.Calca ?? q.Pele, 11); t.Forma("M-7,-8 C-7,-16 14,-14 15,-5 L15,1 L-7,1 Z", q.Sapato, 2); });
                else if (i == 2) Personagem.Estrela(t, x * 1.08, y, 20, "#FFD45E");
            }
            for (int i = 0; i < 11; i++)
            {
                double a = i * Math.PI * 2 / 11 + r * 1.5, x = Math.Cos(a) * 98 * espalha, y = -92 + Math.Sin(a) * 62 * espalha;
                t.Bola(x, Math.Min(-26, y), (44 + Math.Sin(r * 13 + i * 2) * 8) * sobra, i % 3 == 0 ? "#E6DCCB" : "#F6F0E4", 2.6);
            }
            if (sobra > 0.7) { t.Lisa("M-104,-92 C-104,-150 104,-150 104,-92 C104,-34 -104,-34 -104,-92 Z", "#F6F0E4"); Em(t, 0, -92, r * 190, 1, () => t.Linha("M-52,0 C-52,-46 40,-46 40,0 C40,30 -24,30 -24,0 C-24,-16 14,-16 14,0", "#C9BBA2", 5)); }
            if (!some) { double a = vez * 1.9; Letreiro(t, Math.Cos(a) * 76, -100 + Math.Sin(a) * 48, gritos[vez % gritos.Length], 30, vez % 2 == 0 ? "#E8343F" : "#2E62AE"); }
            t.Dc.Pop(); t.Dc.Pop();
        };
    }

    // A porta entre os universos, com a origem no meio dela. Fica na frente de quem está passando.
    static void Portal(Tela t, double s)
    {
        t.Brilho(0, 0, 190, "#B58CFF", 0.7);
        t.Oval(0, 0, 112, 142, Tela.Cor("#FFB347")); t.Oval(0, 0, 104, 134, Tela.Cor("#FFE9B0")); t.Oval(0, 0, 98, 128, Tela.Cor("#3A2A78"));
        string[] cor = { "#5A44B8", "#7E68E0", "#A894F6", "#E4DBFF" };
        for (int k = 0; k < 4; k++) { double r = 1 - k * 0.23; int n = k; Em(t, Math.Sin(s * 3 + k) * 5, Math.Cos(s * 3 + k) * 6, 0, r * 0.86, () => t.Oval(0, 0, 98, 128, Tela.Cor(cor[n]))); }
        for (int i = 0; i < 12; i++) { double a = i * 0.524 + s * 2.4, f = 0.35 + (i * 0.37 + s * 0.5) % 0.6; Personagem.Estrela(t, Math.Cos(a) * 98 * f, Math.Sin(a) * 128 * f, 7 + i % 3 * 2, "#FFFFFF"); }
    }

    // A sala às escuras: luz vai de 0 a 1, em volta de quem segura o lampião.
    static void Breu(Tela t, double x, double luz, double forca)
    {
        Func<double, Color> cor = a => Color.FromArgb((byte)(205 * a), 14, 17, 36);
        var b = new RadialGradientBrush { MappingMode = BrushMappingMode.Absolute, Center = new Point(0, -102), GradientOrigin = new Point(x * 0.8, -104), RadiusX = 385, RadiusY = 146 };
        b.GradientStops.Add(new GradientStop(cor(1 - luz), 0)); b.GradientStops.Add(new GradientStop(cor(1 - luz * 0.85), 0.4)); b.GradientStops.Add(new GradientStop(cor(1), 0.72)); b.GradientStops.Add(new GradientStop(cor(0), 1));
        t.Dc.PushOpacity(forca);
        t.Dc.DrawEllipse(b, null, new Point(0, -102), 385, 146);
        if (luz > 0) t.Brilho(x, -120, 150 * luz, "#7FC4FF", 0.45);
        t.Dc.Pop();
    }

    // Os inimigos das lutas em grupo. A origem é o chão, no meio dele.
    static void Bicho(Tela t, string tipo, double s, bool dor)
    {
        if (tipo == "zumbi") { t.Dc.PushTransform(new TranslateTransform(-24, -292)); Zumbi(t, 1, dor ? 0.3 : 0); t.Dc.Pop(); return; }
        double bate = Math.Sin(s * 9) * 3;
        if (tipo == "armadura") // vazia por dentro; na luz, trava
        {
            string aco = dor ? "#BFD6EA" : "#8E97A8", fundo = dor ? "#7F9AB4" : "#646C7D";
            t.Cordao(G("M-20,-50 L-36,{0:0.#} M20,-50 L36,{1:0.#}", -34 + bate, -40 - bate), fundo, 9); t.Forma(G("M34,{0:0.#} L39,{0:0.#} L41,-96 L37,-104 L33,-96 Z", -36 - bate), "#DCE4EE", 1.6); t.Linha(G("M28,{0:0.#} L46,{0:0.#}", -38 - bate), "#8A6A3A", 4);
            t.Forma("M-17,-24 L-3,-24 L-4,0 L-20,0 Z M3,-24 L17,-24 L20,0 L4,0 Z", fundo, 1.9); t.Linha("M-18,-12 L-4,-12 M4,-12 L18,-12", "#2B2F3A", 1.4);
            t.Forma("M-24,-58 C-12,-64 12,-64 24,-58 L20,-22 C8,-16 -8,-16 -20,-22 Z", aco, 2.2); t.Linha("M0,-60 L0,-19 M-20,-34 C-8,-29 8,-29 20,-34", fundo, 2);
            t.Forma("M-17,-60 C-20,-88 -10,-96 0,-96 C10,-96 20,-88 17,-60 C8,-55 -8,-55 -17,-60 Z", aco, 2.2); t.Lisa("M-14,-81 L14,-81 L13,-74 L-13,-74 Z", "#14161F"); t.Linha("M0,-95 L0,-82 M-7,-68 L-7,-62 M0,-68 L0,-61 M7,-68 L7,-62", "#2B2F3A", 1.8);
            t.Forma("M0,-95 C4,-108 18,-108 24,-98 C16,-100 8,-98 4,-93 Z", "#A8323C", 1.6);
            if (!dor) foreach (int l in new[] { -1, 1 }) { t.Brilho(l * 6, -77.5, 7, "#FF5A4A"); t.Oval(l * 6, -77.5, 2, 2, Tela.Cor("#FFD0C0")); }
            return;
        }
        if (tipo == "robo")
        {
            t.Cordao("M0,-62 L0,-76", "#5F6776", 3); t.Bola(0, -79, 5, "#FF4D4D", 1.6); t.Cordao(G("M-28,-34 L-46,{0:0.#} M28,-34 L46,{1:0.#}", -24 + bate, -24 - bate), "#7F8899", 7);
            t.Forma("M-20,-8 L-8,-8 L-8,0 L-22,0 Z M8,-8 L20,-8 L22,0 L8,0 Z", "#5F6776", 1.8); t.Forma("M-28,-62 L28,-62 L30,-8 L-30,-8 Z", "#A9B3C4", 2.4); t.Forma("M-21,-55 L21,-55 L21,-35 L-21,-35 Z", "#23262F", 1.8); t.Linha("M-16,-20 L16,-20 M-16,-14 L16,-14", "#6F7786", 2.4);
        }
        else if (tipo == "fantasma") t.Forma(G("M-28,-4 C-34,-84 34,-84 28,-4 L18,{0:0.#} L9,-3 L0,{1:0.#} L-9,-3 L-18,{0:0.#} Z", -15 + bate, -15 - bate), "#EEF1FA", 2.4);
        else { t.Forma("M-24,-54 L-34,-82 L-10,-62 Z M24,-54 L34,-82 L10,-62 Z", "#D9C8F0", 2); t.Forma(G("M-36,0 C-50,-30 -34,{0:0.#} 0,-70 C34,{0:0.#} 50,-30 36,0 Z", -72 + bate), "#7B5FA8", 2.4); t.Forma("M-22,-22 L22,-22 C18,-4 -18,-4 -22,-22 Z", "#2B1C3E", 2); t.Lisa("M-18,-22 L-13,-14 L-8,-22 Z M-4,-22 L1,-13 L6,-22 Z M10,-22 L14,-15 L18,-22 Z", "#FFFFFF"); }
        if (dor) { t.Linha("M-16,-50 L-7,-41 M-7,-50 L-16,-41 M7,-50 L16,-41 M16,-50 L7,-41", tipo == "robo" ? "#FF4D4D" : "#2B2028", 2.8); return; }
        if (tipo == "robo") { t.Oval(-9, -45, 5, 5, Tela.Cor("#FF4D4D")); t.Oval(9, -45, 5, 5, Tela.Cor("#FF4D4D")); return; }
        foreach (int l in new[] { -1, 1 }) { t.Bola(l * 11, -44, 8, "#FFFFFF", 1.8); t.Oval(l * 11, -43 + bate / 3, 3, 4, Tela.Cor("#2B2028")); }
        if (tipo == "fantasma") t.Oval(0, -27, 5, 7, Tela.Cor("#2B2028"));
    }
}
