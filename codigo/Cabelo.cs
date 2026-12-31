using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

// Uma mecha: por onde passa o meio dela, da raiz à ponta, sempre descendo, e a largura.
public class Mecha
{
    public string Meio; // "x,y x,y ...", nas medidas da cabeça
    public double Largura = 16;
    public bool Atras; // passa por trás do corpo
    public double Peso = 1; // mecha fina é leve: vai mais longe e balança mais rápido
    public double Firme = 1; // cabelo curto ou preso: quanto maior, menos balança
    public bool Testa; // franja: cai por cima do rosto, em vez de escorrer ao lado dele
    public bool Puxa; // é por ela que a pessoa segura, quando pega o personagem com o mouse
    public bool Junto; // presa com a anterior, como num rabo de cavalo: vai para onde ela for
    public string Cor; // quando não é a do cabelo
    public Action<Personagem.Tela> Ponta; // o que fica amarrado no fim dela, desenhado nas medidas da cabeça
}

// O cabelo em mechas soltas. Cada uma é uma corrente presa na cabeça: a raiz vai junto, o meio segue e a ponta chega por último.
public class Cabeleira
{
    const int Juntas = 7;

    class Corrente
    {
        public Mecha Mecha;
        public Point[] Repouso, Alvo, Antes, Agora, Final; // na cabeça, parado; na figura, onde estaria sem balançar; na figura, onde está; na cabeça, onde está
        public Vector[] Veloz = new Vector[Juntas];
        public double Vento; // quanto ela pega de vento: se todas levantassem iguais, o cabelo viraria uma asa
        public double Fase, Lado; // lado do rosto em que ela cai: -1 esquerda, 1 direita
        public Brush Cor, Sombra, Luz, Risco;
        public Corrente Guia; // a mecha com que ela está presa
        public Corrente Par; public bool DoPar; // os dois fios da mesma mecha são pintados juntos
        public List<Personagem.Peca> Ponta;
        public Point[] Meio; public Vector[] Normal; // a curva dela neste quadro, já lisa
    }

    readonly Corrente[] todas;
    readonly List<Personagem.Peca> nuca;
    readonly Brush traco;
    readonly ImageSource topo; // o alto da cabeça não balança e some aos poucos em cima das mechas
    Vector velocidade;
    double relogio;
    int viradoAntes;
    public bool Mexendo { get; private set; }

    public Cabeleira(Personagem p, List<Personagem.Peca> atras, double escala)
    {
        nuca = atras; traco = Tinta(p.Traco);
        topo = p.Pintar(Personagem.AreaCabeca, escala, t => { t.Dc.PushOpacityMask(new LinearGradientBrush(Colors.Black, Colors.Transparent, new Point(0, p.TopoDe), new Point(0, p.TopoAte)) { MappingMode = BrushMappingMode.Absolute }); p.DesenharFranja(t, !p.Elmo); t.Dc.Pop(); if (p.Elmo) p.SobreFranja(t); });
        Corrente guia = null;
        todas = p.Mechas.SelectMany((m, i) => m.Largura < 8 ? new[] { m } : new[] { m, Solto(m, i, -1), Solto(m, i, 1) }).Select((m, i) =>
        {
            Point[] meio = Repartir(Pontos(m.Meio), Juntas);
            // vizinhas balançam quase juntas, como uma onda que atravessa o cabelo
            double claro = m.Largura > 8 ? 1 : 0.9 + i / 3 * 0.618 % 1 * 0.22; // fio solto varia de tom: dá fundo ao cabelo
            string cor = Personagem.Tela.Tom(m.Cor ?? p.Cabelo, (m.Atras ? 0.86 : 1) * claro);
            var c = new Corrente { Mecha = m, Vento = 0.65 + (i * 0.618 + 0.2) % 1 * 0.6, Guia = m.Junto ? guia : null, Ponta = m.Ponta == null ? null : p.Gravar(m.Ponta), Repouso = meio, Final = (Point[])meio.Clone(), Fase = meio[Juntas - 1].X * 0.016 + i * 2.4 % 1 * 0.5, Lado = meio[Juntas - 1].X < 124 ? -1 : 1,
                Cor = Tinta(cor), Sombra = Tinta(Personagem.Tela.Tom(cor, 0.84)), Luz = Tinta(Personagem.Tela.Clarear(cor, 0.16)), Risco = Tinta(Personagem.Tela.Tom(cor, 0.72)) };
            if (!m.Junto && m.Largura >= 8) guia = c;
            return c;
        }).ToArray();
        for (int i = 2; i < todas.Length; i++) if (todas[i].Mecha.Largura < 8 && todas[i - 1].Mecha.Largura < 8 && todas[i - 2].Mecha.Largura >= 8) { todas[i - 1].Par = todas[i]; todas[i].DoPar = true; }
    }

    // Dois fios finos nas beiradas de cada mecha, que se afastam dela na ponta: são eles que dão o ar de cabelo de verdade.
    static Mecha Solto(Mecha m, int i, int lado)
    {
        double acaso = (i * 0.618 + (lado > 0 ? 0.37 : 0)) % 1; Point[] p = Pontos(m.Meio);
        var meio = p.Select((q, k) => { double u = k / (double)(p.Length - 1); return new Point(q.X + lado * (m.Largura * (0.22 + 0.2 * u) + (acaso - 0.4) * 5 * u), q.Y - (k == 0 ? 0 : (0.1 + acaso * 0.9) * 11 * u)); });
        return new Mecha { Meio = string.Join(" ", meio.Select(q => q.ToString(System.Globalization.CultureInfo.InvariantCulture))), Largura = 3 + acaso * 2, Atras = m.Atras, Testa = m.Testa, Junto = m.Junto, Puxa = m.Puxa, Cor = m.Cor, Firme = m.Firme, Peso = m.Peso * (0.62 + acaso * 0.2) };
    }

    static Point[] Pontos(string s) { return PointCollection.Parse(s).ToArray(); }

    // Pontos igualmente espaçados em uma curva que passa por todos os dados.
    public static Point[] Repartir(Point[] p, int quantos)
    {
        var fina = new List<Point>();
        for (int i = 0; i < p.Length - 1; i++) for (int k = 0; k < 12; k++) fina.Add(Curva(p, i, k / 12.0));
        fina.Add(p[p.Length - 1]);
        double total = 0; for (int i = 1; i < fina.Count; i++) total += (fina[i] - fina[i - 1]).Length;
        var r = new Point[quantos]; r[0] = p[0]; double foi = 0; int n = 1;
        for (int i = 1; i < fina.Count && n < quantos; i++)
        {
            double d = (fina[i] - fina[i - 1]).Length;
            while (n < quantos && foi + d >= total * n / (quantos - 1) - 1e-6) { r[n] = fina[i - 1] + (fina[i] - fina[i - 1]) * (d == 0 ? 0 : (total * n / (quantos - 1) - foi) / d); n++; }
            foi += d;
        }
        while (n < quantos) r[n++] = p[p.Length - 1];
        return r;
    }

    // Catmull-Rom entre p[i] e p[i + 1].
    static Point Curva(Point[] p, int i, double f)
    {
        Point a = p[Math.Max(0, i - 1)], b = p[i], c = p[Math.Min(p.Length - 1, i + 1)], d = p[Math.Min(p.Length - 1, i + 2)];
        Func<double, double, double, double, double> um = (q, r, s, t) => 0.5 * (2 * r + (s - q) * f + (2 * q - 5 * r + 4 * s - t) * f * f + (3 * r - q - 3 * s + t) * f * f * f);
        return new Point(um(a.X, b.X, c.X, d.X), um(a.Y, b.Y, c.Y, d.Y));
    }

    static readonly double[] livres = new double[Juntas], cossenos = new double[Juntas], senos = new double[Juntas], molas = new double[Juntas], freios = new double[Juntas];
    static readonly double[,] atrasos = Atrasos();
    static double[,] Atrasos() { var r = new double[6, Juntas]; for (int i = 0; i < Juntas; i++) for (int k = 0; k < 3; k++) { double a = i * (k == 0 ? 0.62 : k == 1 ? 0.5 : 0.6); r[2 * k, i] = Math.Cos(a); r[2 * k + 1, i] = Math.Sin(a); } return r; }

    public Point? Puxada; // onde a seta segura o cabelo

    // cab leva da cabeça para a figura. frente: velocidade do corpo, vista de quem olha para a esquerda. inclina: quanto a cabeça está torta, em graus.
    // chao: abaixo disso o cabelo se espalha em vez de descer.
    public void Passar(Matrix cab, Vector frente, double inclina, double chao, int virado, double passou)
    {
        passou = Math.Min(0.1, passou); relogio += passou;
        Vector tranco = frente - velocidade; velocidade = frente; // o corpo muda de velocidade e o cabelo continua na de antes
        bool virou = virado != viradoAntes; viradoAntes = virado;
        if (virou) tranco = new Vector();
        int vezes = Math.Max(1, (int)Math.Ceiling(passou * 64)); double h = passou / vezes, mexe = 0;
        Matrix volta = cab; volta.Invert();
        var vento = new Vector(-frente.X * 5.6, Math.Max(-1500, Math.Min(600, -frente.Y * 2.4)));
        foreach (Corrente c in todas)
        {
            Point[] alvo = c.Antes ?? new Point[Juntas], antes = c.Alvo ?? alvo; // as duas listas se revezam
            for (int i = 0; i < Juntas; i++) alvo[i] = cab.Transform(c.Repouso[i]);
            double lado = c.Lado, peso = c.Mecha.Peso;
            if (c.Agora == null) c.Agora = (Point[])alvo.Clone();
            if (c.Guia != null)
            {
                for (int i = 0; i < Juntas; i++) { c.Agora[i] = c.Guia.Agora[i] + Girar(alvo[i] - c.Guia.Alvo[i], Torto(c.Guia, i)); c.Final[i] = volta.Transform(c.Agora[i]); }
                c.Antes = c.Alvo; c.Alvo = alvo; continue;
            }
            if (Puxada != null && c.Mecha.Puxa) // esticada da cabeça até a seta
            {
                for (int i = 0; i < Juntas; i++)
                {
                    double u = (double)i / (Juntas - 1); Vector reta = (Puxada.Value - alvo[0]) * u * 1.12 + new Vector(Math.Sin(u * Math.PI) * 7, 0);
                    c.Agora[i] += (alvo[0] + reta - c.Agora[i]) * (i == 0 ? 1 : Math.Min(1, passou * 18)); c.Veloz[i] = new Vector(); c.Final[i] = volta.Transform(c.Agora[i]);
                }
                c.Antes = c.Alvo; c.Alvo = alvo; mexe = 99; continue;
            }
            for (int i = 1; i < Juntas; i++)
            {
                if (virou) { Vector d = c.Agora[i] - antes[i]; c.Agora[i] = alvo[i] + new Vector(-d.X, d.Y); c.Veloz[i].X = -c.Veloz[i].X; } // o desenho espelha, o balanço continua no mesmo lugar
                c.Veloz[i] -= new Vector(tranco.X * 0.38, tranco.Y * 0.2) * ((double)i / (Juntas - 1)) / peso;
            }
            if (virou) antes = alvo;
            for (int i = 1; i < Juntas; i++) // o que não muda dentro deste quadro
            {
                double u = (double)i / (Juntas - 1);
                livres[i] = Math.Max(0.1, Math.Min(1, (c.Repouso[i].Y - 122) / 46)); // preso no couro cabeludo até a orelha; se levantasse desde o alto, pareceria peruca
                double a = -inclina * (0.15 + 0.75 * u) * livres[i] * Math.PI / 180; cossenos[i] = Math.Cos(a); senos[i] = Math.Sin(a);
                molas[i] = (270 - 185 * u) * c.Mecha.Firme / peso; freios[i] = 2 * 0.44 * Math.Sqrt(molas[i]);
            }
            for (int v = 1; v <= vezes; v++)
            {
                double q = (double)v / vezes, hora = relogio - passou * (1 - q);
                double o1 = hora * 5.6 - c.Fase, o2 = hora * 1.1 - c.Fase, o3 = hora * 1.9 - c.Fase * 1.6, s1 = Math.Sin(o1), c1 = Math.Cos(o1), s2 = Math.Sin(o2), c2 = Math.Cos(o2), s3 = Math.Sin(o3), c3 = Math.Cos(o3);
                Point acima = antes[0] + (alvo[0] - antes[0]) * q; c.Agora[0] = acima; double torta = 0;
                Vector leva = (alvo[0] - antes[0]) * (0.82 / vezes); // o passo mexe a cabeça no ritmo em que o cabelo balança; quase todo ele vai junto, senão vira chicote
                for (int i = 1; i < Juntas; i++) c.Agora[i] += leva;
                for (int i = 1; i < Juntas; i++)
                {
                    double u = (double)i / (Juntas - 1), livre = livres[i], mola = molas[i], freio = freios[i];
                    Point aqui = antes[i] + (alvo[i] - antes[i]) * q; Vector osso = aqui - acima; acima = aqui; osso = new Vector(osso.X * cossenos[i] - osso.Y * senos[i], osso.X * senos[i] + osso.Y * cossenos[i]); // a cabeça entorta, o cabelo continua pendurado
                    double onda = 1 + 0.32 * (s1 * atrasos[0, i] - c1 * atrasos[1, i]), brisa = ((s2 * atrasos[2, i] - c2 * atrasos[3, i]) * 34 + (s3 * atrasos[4, i] - c3 * atrasos[5, i]) * 12) * u; // cada junta sente a onda um pouco depois da de cima
                    var forca = new Vector(vento.X * onda + brisa + (vento.Y < -300 ? -lado * vento.Y * 0.55 * onda : 0), vento.Y * onda) * (0.45 + 0.55 * u) * livre * c.Vento / peso;
                    c.Veloz[i] += ((c.Agora[i - 1] + osso - c.Agora[i]) * mola - c.Veloz[i] * freio + forca) * h;
                    Point vaiA = c.Agora[i] + c.Veloz[i] * h, foi = c.Agora[i];
                    Vector daqui = vaiA - c.Agora[i - 1]; // não estica nem faz dobra: cada junta entorta só um pouco mais que a de cima
                    double dobra = (6 + 22 * u) * livre; torta = Math.Max(torta - dobra, Math.Min(torta + dobra, daqui.Length > 0.01 ? Vector.AngleBetween(osso, daqui) : torta));
                    vaiA = c.Agora[i - 1] + Girar(osso, torta);
                    bool encostou = false;
                    if (vaiA.Y > chao) vaiA = new Point(vaiA.X + (vaiA.Y - chao) * lado * 0.25, chao);
                    if (!c.Mecha.Atras && !c.Mecha.Testa) // a mecha da frente encosta no rosto e não passa por cima dele
                    {
                        Point nela = volta.Transform(vaiA); double folga = 4 + Math.Max(0, nela.Y - 196) * 0.55, dentro = (c.Repouso[i].X - nela.X) * lado - folga;
                        if (dentro > 0) // escorre rente a ele, sem fazer barriga
                        {
                            encostou = true; nela.X += dentro * lado; vaiA = cab.Transform(nela);
                            double x = Math.Max(-osso.Length, Math.Min(osso.Length, vaiA.X - c.Agora[i - 1].X)); vaiA = c.Agora[i - 1] + new Vector(x, Math.Sqrt(osso.Length * osso.Length - x * x)); torta = Vector.AngleBetween(osso, vaiA - c.Agora[i - 1]);
                        }
                    }
                    c.Agora[i] = vaiA; c.Veloz[i] = encostou ? new Vector(0, c.Veloz[i].Y * 0.5) : c.Veloz[i] + ((vaiA - foi) / h - c.Veloz[i]) * 0.6;
                    if (c.Veloz[i].Length > 900) c.Veloz[i] *= 900 / c.Veloz[i].Length;
                }
            }
            c.Antes = c.Alvo; c.Alvo = alvo;
            for (int i = 0; i < Juntas; i++) { c.Final[i] = volta.Transform(c.Agora[i]); if (i > 0) mexe = Math.Max(mexe, c.Veloz[i].Length); }
        }
        Mexendo = mexe > 16;
    }

    // Quantos graus a mecha gira, naquela junta, em relação a como ela fica parada.
    static double Torto(Corrente c, int i) { int de = Math.Max(0, i - 1); return Vector.AngleBetween(c.Alvo[de + 1] - c.Alvo[de], c.Agora[de + 1] - c.Agora[de]); }

    public static Vector Girar(Vector v, double graus) { double a = graus * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a); return new Vector(v.X * c - v.Y * s, v.X * s + v.Y * c); }

    static Brush Tinta(string cor) { var b = (Brush)new BrushConverter().ConvertFromString(cor); b.Freeze(); return b; }

    // A mecha nasce fina, engorda e termina em ponta. u vai de 0 na raiz a 1 na ponta.
    static double Grossura(double u) { return u < 0.3 ? Math.Sqrt(1 - Math.Pow(1 - u / 0.3, 2)) : u < 0.5 ? 1 : Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - 0.5) / 0.5, 1.8))); }
    static readonly Dictionary<int, double[]> grossuras = new Dictionary<int, double[]>();
    static double[] Grossuras(int n) { double[] r; if (!grossuras.TryGetValue(n, out r)) grossuras[n] = r = Enumerable.Range(0, n + 1).Select(i => Grossura((double)i / n)).ToArray(); return r; }
    static readonly List<Point> forma = new List<Point>(64);

    // Uma faixa ao longo da mecha, de um lado ao outro do meio (-1 a 1). mais engorda para os lados e na ponta.
    static void Faixa(StreamGeometryContext s, Corrente c, double esquerda, double direita, double mais, int de, int ate)
    {
        int n = c.Meio.Length - 1; forma.Clear(); double meia = c.Mecha.Largura / 2; double[] grossa = Grossuras(n);
        for (int i = de; i <= ate; i++) forma.Add(c.Meio[i] + c.Normal[i] * (meia * grossa[i] * esquerda - mais));
        if (ate == n && mais > 0) { Vector d = c.Meio[n] - c.Meio[n - 1]; if (d.Length > 0) d.Normalize(); forma.Add(c.Meio[n] + d * mais - c.Normal[n] * mais * 0.6); forma.Add(c.Meio[n] + d * mais + c.Normal[n] * mais * 0.6); }
        for (int i = ate; i >= de; i--) forma.Add(c.Meio[i] + c.Normal[i] * (meia * grossa[i] * direita + mais));
        s.BeginFigure(forma[0], true, true); s.PolyLineTo(forma, false, true);
    }

    static void Faixa(DrawingContext dc, Brush tinta, Corrente c, double esquerda, double direita, double mais, int de, int ate)
    {
        var g = new StreamGeometry { FillRule = FillRule.Nonzero }; using (StreamGeometryContext s = g.Open()) { Faixa(s, c, esquerda, direita, mais, de, ate); if (c.Par != null) Faixa(s, c.Par, esquerda, direita, mais, de, ate); } g.Freeze();
        dc.DrawGeometry(tinta, null, g);
    }

    // Tudo é preenchimento, sem contorno nem recorte: com tantas mechas, é isso que mantém o quadro leve.
    void Pintar(DrawingContext dc, Matrix m, bool atras)
    {
        dc.PushTransform(new MatrixTransform(m));
        var borda = new StreamGeometry { FillRule = FillRule.Nonzero }; // a borda de todas vai por baixo, de uma vez: só o contorno do cabelo inteiro fica grosso
        using (StreamGeometryContext s = borda.Open())
            foreach (Corrente c in todas) if (c.Mecha.Atras == atras)
            {
                int cada = c.Mecha.Largura > 8 ? 4 : 2, n = (Juntas - 1) * cada;
                if (c.Meio == null) { c.Meio = new Point[n + 1]; c.Normal = new Vector[n + 1]; }
                for (int i = 0; i <= n; i++) c.Meio[i] = i == n ? c.Final[Juntas - 1] : Curva(c.Final, i / cada, i % cada / (double)cada);
                for (int i = 0; i <= n; i++) { Vector d = c.Meio[Math.Min(n, i + 1)] - c.Meio[Math.Max(0, i - 1)]; if (d.Length > 0) d.Normalize(); c.Normal[i] = new Vector(-d.Y, d.X); }
                Faixa(s, c, -1, 1, 2.8, 0, n);
            }
        borda.Freeze(); dc.DrawGeometry(traco, null, borda);
        foreach (Corrente c in todas) if (c.Mecha.Atras == atras && !c.DoPar)
        {
            int n = c.Meio.Length - 1;
            Faixa(dc, c.Risco, c, -1, 1, 0.7, 0, n);
            Faixa(dc, c.Cor, c, -1, 1, c.Mecha.Largura > 8 ? -0.7 : -0.5, 1, n - 1);
            if (c.Mecha.Largura > 8) { Faixa(dc, c.Sombra, c, -0.88, -0.3, 0, 3, n - 1); Faixa(dc, c.Luz, c, 0.24, 0.48, 0, 6, 15); }
        }
        foreach (Corrente c in todas) if (c.Mecha.Atras == atras && c.Ponta != null)
        {
            Point fim = c.Repouso[Juntas - 1]; double torto = Vector.AngleBetween(fim - c.Repouso[Juntas - 2], c.Final[Juntas - 1] - c.Final[Juntas - 2]);
            Balanco.Pintar(dc, c.Ponta, (p, a, b, d) => c.Final[Juntas - 1] + Girar(p - fim, torto), Matrix.Identity);
        }
        dc.Pop();
    }

    public void DesenharAtras(DrawingContext dc, Matrix m) { Balanco.Pintar(dc, nuca, (p, a, b, d) => p, m); Pintar(dc, m, true); }

    public void DesenharFrente(DrawingContext dc, Matrix m)
    {
        Pintar(dc, m, false);
        dc.PushTransform(new MatrixTransform(m)); dc.DrawImage(topo, Personagem.AreaCabeca); dc.Pop();
    }
}

// O cabelo curto ou espetado. A raiz não sai do lugar: só as pontas tremem, cada uma presa entre os dois vãos ao lado dela.
public class Pontas
{
    class Ponta { public Point Pe; public Vector Eixo; public double Tamanho, Meia, Graus, Veloz, Fase; }

    readonly List<Ponta> todas = new List<Ponta>();
    readonly List<Personagem.Peca> pecas;
    readonly KeyValuePair<Ponta, double>[][][][] puxa; // para cada ponto de cada peça, que pontas o levam e quanto
    Vector velocidade;
    double relogio, inclinaAntes;
    int viradoAntes;
    public bool Mexendo { get; private set; }

    public Pontas(string forma, List<Personagem.Peca> pecas)
    {
        this.pecas = pecas;
        if (forma != null) Achar(forma);
        puxa = pecas.Select(p => p.Pontos == null || p.Duro ? null : p.Pontos.Select(f => f.Select(Quem).ToArray()).ToArray()).ToArray();
    }

    // Onde duas pontas se encostam, manda a que está mais perto: somadas, elas rasgariam o desenho.
    KeyValuePair<Ponta, double>[] Quem(Point q)
    {
        var pesos = todas.Select(t => new KeyValuePair<Ponta, double>(t, Peso(t, q))).Where(k => k.Value > 0.01).ToArray();
        double soma = pesos.Sum(k => k.Value * k.Value), maior = pesos.Length == 0 ? 0 : pesos.Max(k => k.Value);
        return pesos.Select(k => new KeyValuePair<Ponta, double>(k.Key, k.Value * k.Value / soma * maior)).ToArray();
    }

    // Um canto do contorno que aponta para fora é uma ponta; um que aponta para dentro é um vão.
    void Achar(string forma)
    {
        var lugar = new List<Point>(); var reto = new HashSet<Point>(); var vem = new List<Vector>(); var sai = new List<Vector>();
        PathFigure f = PathGeometry.CreateFromGeometry(Geometry.Parse(forma)).Figures[0];
        lugar.Add(f.StartPoint); vem.Add(new Vector());
        foreach (PathSegment s in f.Segments)
        {
            var b = s as BezierSegment; var pb = s as PolyBezierSegment; var r = s as LineSegment; var pr = s as PolyLineSegment; Point antes = lugar[lugar.Count - 1];
            var c = new List<Point>();
            if (b != null) c.AddRange(new[] { b.Point1, b.Point2, b.Point3 });
            if (pb != null) c.AddRange(pb.Points);
            foreach (Point q in r != null ? new[] { r.Point } : pr != null ? pr.Points.ToArray() : new Point[0]) { c.AddRange(new[] { antes + (q - antes) / 3, antes + (q - antes) * 2 / 3, q }); reto.Add(antes); reto.Add(q); antes = q; } // reta só existe onde o cabelo passa por trás da cabeça
            for (int i = 0; i < c.Count; i += 3) { sai.Add(c[i] - lugar[lugar.Count - 1]); lugar.Add(c[i + 2]); vem.Add(c[i + 2] - c[i + 1]); }
        }
        if (lugar[lugar.Count - 1] != lugar[0]) { Vector fecha = lugar[0] - lugar[lugar.Count - 1]; reto.Add(lugar[lugar.Count - 1]); reto.Add(lugar[0]); sai.Add(fecha); lugar.Add(lugar[0]); vem.Add(fecha); }
        int n = lugar.Count - 1; vem[0] = vem[n]; // o último ponto é o primeiro
        double area = 0; for (int i = 0; i < n; i++) area += lugar[i].X * lugar[i + 1].Y - lugar[i + 1].X * lugar[i].Y;
        Func<int, double> canto = i => Vector.AngleBetween(vem[i], sai[i]) * Math.Sign(area);
        for (int i = 0; i < n; i++)
        {
            if (canto(i) < 50 || reto.Contains(lugar[i])) continue;
            Func<int, Point> vao = passo => { int k = i; do { k = (k + passo + n) % n; if (canto(k) >= 50) { k = (k - passo + n) % n; break; } } while (canto(k) > -25 && (lugar[k] - lugar[i]).Length < 34); return lugar[k]; };
            Point a = vao(-1), b = vao(1);
            if (a == lugar[i] || b == lugar[i]) continue; // colada em outra ponta, vai com ela
            Point pe = a + (b - a) / 2; Vector eixo = lugar[i] - pe; double tamanho = eixo.Length;
            if (tamanho < 5) continue;
            todas.Add(new Ponta { Pe = pe, Eixo = eixo / tamanho, Tamanho = tamanho, Meia = Math.Max(5, (b - a).Length / 2), Fase = i * 2.4 });
        }
    }

    // A curva se espalha pela ponta toda. Concentrada no fim, ela dobraria a ponta até virar um risco.
    static double Peso(Ponta t, Point q)
    {
        Vector d = q - t.Pe; double ao = d * t.Eixo / t.Tamanho, lado = Vector.CrossProduct(t.Eixo, d) / (t.Meia * 1.4);
        return ao <= 0 ? 0 : Math.Sqrt(Math.Min(1, ao)) * Math.Exp(-Math.Pow(lado, 6)) * Math.Max(0, Math.Min(1, (1.6 - ao) / 0.4));
    }

    // frente: velocidade do corpo, vista de quem olha para a esquerda. inclina: quanto a cabeça está torta, em graus.
    public void Passar(Vector frente, double inclina, int virado, double passou)
    {
        passou = Math.Min(0.1, passou); relogio += passou;
        Vector tranco = frente - velocidade; velocidade = frente;
        double torceu = inclina - inclinaAntes; inclinaAntes = inclina;
        bool virou = virado != viradoAntes; viradoAntes = virado;
        if (virou) { tranco = new Vector(); torceu = 0; }
        double mexe = 0;
        foreach (Ponta t in todas)
        {
            if (virou) { t.Graus = -t.Graus; t.Veloz = -t.Veloz; }
            double leve = Math.Sqrt(t.Tamanho / 18), forca = Vector.CrossProduct(t.Eixo, -frente) * 0.06 * leve;
            double alvo = 13 * Math.Tanh(forca / 13) + Math.Min(1, frente.Length / 300) * 4 * Math.Sin(relogio * 11 + t.Fase) + Math.Sin(relogio * 1.4 + t.Fase) * 0.9;
            t.Veloz -= Vector.CrossProduct(t.Eixo, tranco) * 0.5 * leve; t.Graus -= torceu * 0.3 * leve;
            double mola = 420 / leve, h = passou / 4;
            for (int v = 0; v < 4; v++) { t.Veloz += ((alvo - t.Graus) * mola - t.Veloz * 0.5 * Math.Sqrt(mola)) * h; t.Graus += t.Veloz * h; }
            if (Math.Abs(t.Graus) > 18) { t.Graus = Math.Sign(t.Graus) * 18; t.Veloz = 0; }
            mexe = Math.Max(mexe, Math.Abs(t.Veloz));
        }
        Mexendo = mexe > 12;
    }

    public void Desenhar(DrawingContext dc, Matrix m)
    {
        Balanco.Pintar(dc, pecas, (p, peca, figura, ponto) =>
        {
            if (puxa[peca] == null) return p;
            var vai = new Vector();
            foreach (var k in puxa[peca][figura][ponto]) { Vector d = p - k.Key.Pe; vai += Cabeleira.Girar(d, k.Key.Graus * k.Value) - d; }
            return p + vai;
        }, m);
    }
}

public partial class Personagem
{
    public double TopoDe = 100, TopoAte = 136; // em que altura o alto do cabelo, que não balança, some em cima das mechas
    public bool Elmo; // o que está por cima do cabelo é duro e não some junto com ele
    public Mecha[] Mechas; // quem tem o cabelo em mechas soltas; sem isso, ele se dobra inteiro
}
