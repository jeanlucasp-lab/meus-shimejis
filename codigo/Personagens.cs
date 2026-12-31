using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// O jeito de andar. O tronco positivo joga o peito para trás; a cabeça positiva ergue o queixo.
public class Andar
{
    public double Ritmo = 100, Passo = 17, Levanta = 9; // velocidade, abertura da passada e altura do pé
    public double Tronco = -4, Cabeca, Baixo, Sobe = 2.5, Aceno = 1.8; // inclinação, joelhos dobrados, quique do corpo e balanço do queixo a cada passo
    public double Ginga, Mole; // balanço de um lado para o outro e atraso da cabeça e dos braços
    public double Bracos = 17, MaoAlta, Vigia, Pisa; // balanço e altura das mãos, olhar de ronda e força da pisada
}

// Desenho no estilo shimeji: cabeça grande meio de lado, corpo pequeno, cor chapada com uma sombra e contorno fino.
// Todos olham para a esquerda; para a direita, o Boneco espelha o desenho.
// O rosto é pintado uma vez e vira imagem. Cabelo, roupa e capa são gravados em peças que o Boneco entorta a cada quadro, para balançarem.
public partial class Personagem
{
    public string Nome, Grupo, Bronca = "Nada de {0} agora!";
    public string Raio; // cor do raio que alcança a aba, para quem não arremessa nada
    public string Pele = "#FCE3CC", Iris = "#7A5233", IrisLonge, Cabelo = "#5A4640", Pelo, Traco = "#2C1410", Destaque = "#E8506A"; // Pelo: sobrancelha e barba; Destaque: teclas coloridas
    public string Camisa, Manga = "#FFFFFF", MangaD, Mao, MaoD, Luva, Calca = "#4B5470", Bota, Sapato = "#3A3640", Sola; // o D é do braço de perto; luva e bota sobem pelo braço e pela perna
    public bool Mulher, SemOrelha;
    public bool Metal; // a luz reflete em faixas
    public double AteOndeManga = 1, AteOndeMangaD = double.NaN, AteOndeCalca = 1, InicioLuva = 1.35, InicioBota = 1.25, Grosso = 1, BocaManga = 11, BocaCalca = 13.5; // 0.5 é manga curta ou bermuda; a boca é a largura na ponta
    public double Largo = 1, Alto = 1, Perna = 1; // largura e altura do tronco e comprimento das pernas; os braços acompanham
    public string Pose; // como fica parado: peito, cintura, quadril, alerta, cruza, junta, nuca, bolso, tomba, abraca, larga, explica, aconchega, atras ou examina
    public Andar Andar = new Andar();
    public Rect Olhada; // sem nada para ver, por onde os olhos passeiam: x e y de -1 a 1, negativo é para cima
    public double Demora; // segundos em cada ponto
    public bool MangaComprida; // a manga cobre a mão
    public double Sobrancelha = 1, Olhao = 1; // grossura; tamanho do olho, menor em quem é mais durão
    public double OlhoAlto = 1, OlhoCai, Testa, SobrancelhaPerto, Corado = 0.8; // olho mais aberto; canto de fora caído, em graus; canto de dentro da sobrancelha para baixo; sobrancelha de perto erguida; bochecha
    public string Batom; // cor dos lábios de quem usa
    public string Labio; // boca de quando está normal: firme, reta, torta, deboche, gato, tedio, timida, doce, aberta ou batom
    public double Palpebra; // 0 é olho bem aberto; 1, quase fechado
    public string FranjaSolta, RiscosSoltos, TomSombra; // TomSombra: cor da sombra entre as mechas; o cabelo do Gojo cai quando ele tira a venda
    public string Franja, Riscos, Sombras, Luzes, Tras, RiscosTras, SombrasTras; // cabelo: forma, fios, sombra e brilho entre as mechas
    public string FormaCabeca = Rosto, FormaTronco = Tronco;
    public Action<Tela> Nuca, Costas, Roupa, NaCabeca, Oculos, SobreFranja;
    public Action<Tela, bool> NoBraco, NoAntebraco, NaCoxa, NaCanela; // detalhes desenhados no osso deitado: x anda pelo osso, y atravessa; true é o lado de perto
    public string Saia; // a cor do pano, para quem usa saia ou vestido: sentada, ela é desenhada por cima das coxas
    public Action<Tela, Func<double, double, Point>> NaSaia; // a estampa dela sentada
    public Action<Tela, int> Olhar; // quem não tem olhos comuns desenha os seus

    // Jeito de cada um
    public string Mania = "come", Voo; // come, bebe, canta, toca, ergue, aponta ou mira; jato, martelo, vassoura ou flutua
    public string Armadura; // a outra forma da mesma pessoa: o Tony e o Homem de Ferro são um só e trocam de tempos em tempos
    public Personagem Outra { get { return Array.Find(Todos, p => p.Nome == Armadura || p.Armadura == Nome); } }
    public Personagem Pessoa { get { return Array.Find(Todos, p => p.Armadura == Nome) ?? this; } } // como aparece no menu e nos trios
    public static Personagem[] Pessoas { get { return Array.FindAll(Todos, p => p.Pessoa == p); } }
    public string Rotulo { get { return Armadura == null ? Nome : Nome + " / " + Armadura; } }
    public string Companhia; // quem aparece junto em algumas cenas
    public bool Capa, Volta; // Volta: o que ele arremessa retorna para a mão
    public Action<Tela, double> NoVoo, Arremesso; // o que usa para voar e o que atira na aba
    public Action<Tela, double> Objeto, Efeito; // o que segura na mania, com a origem na mão, e o que aparece em volta
    public int[] Humores = { Normal, Feliz, Sapeca }; // caretas de quando está à toa
    public int CaraNaMania = Feliz;
    public string[] Falas = { "Oi!" }; // o que diz quando é cutucado

    public const string Rosto = "M71,140 C69.4,152 67.6,161 69.4,170 C72.6,183 86,192 102,197 C111,199.8 122,200.4 131,199 C147,196 161,188 168,177 C173,168 174.6,155 174,140 C172,114 150,100 124,100 C96,100 74,116 71,140 Z";
    // O tronco tem origem no quadril: para cima é negativo.
    public const string Tronco = "M-9,-49 C-15,-47.6 -18,-43 -19,-36 C-20.4,-24 -21.4,-10 -22,3 C-12,7 11,7 22,3 C21.4,-10 20.4,-24 18.6,-36 C17.6,-43 15,-47.6 8,-49 C4,-46 -5,-46 -9,-49 Z";

    public const int Normal = 0, Fechado = 1, Feliz = 2, Bravo = 3, Susto = 4, Sapeca = 5, Surpreso = 6, Tonto = 7, Encantado = 8, Mastiga = 9, Boceja = 10, Caras = 11;

    public static readonly Rect AreaCabeca = new Rect(28, 20, 200, 240), AreaRosto = new Rect(60, 120, 122, 82), AreaMesa = new Rect(60, 256, 130, 44);

    // Uma linha do pano da saia: prega, da cintura à barra, ou volta, de lado a lado.
    public static string Fio(Func<double, double, Point> em, bool prega, double k)
    {
        return "M" + string.Join(" L", Enumerable.Range(0, 13).Select(i => { Point p = prega ? em(k, i / 12.0) : em(i / 12.0, k); return string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", p.X, p.Y); })) + " ";
    }

    public const double Pontos = 2.5; // pontos pintados por ponto de tela: o dobro do que a tela em 125% mostra, para as bordas saírem suaves
    double nitidez;

    public BitmapSource Pintar(Rect area, double escala, Action<Tela> pintura)
    {
        nitidez = escala * Pontos;
        var v = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(v, BitmapScalingMode.HighQuality);
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.PushTransform(new TranslateTransform(-area.X, -area.Y));
            pintura(new Tela(dc, Traco));
        }
        var b = new RenderTargetBitmap((int)Math.Ceiling(area.Width * nitidez), (int)Math.Ceiling(area.Height * nitidez), 96 * nitidez, 96 * nitidez, PixelFormats.Pbgra32);
        b.Render(v);
        b.Freeze();
        return b;
    }

    // ---------- partes que balançam ----------

    public List<Peca> Gravar(Action<Tela> pintura) { var fita = new List<Peca>(); pintura(new Tela(fita, Traco)); return fita; }

    public void DesenharTras(Tela t)
    {
        if (Tras != null) Cabelos(t, Tras, RiscosTras, SombrasTras, null, Tela.Tom(Cabelo, 0.86));
        if (Nuca != null) Nuca(t);
    }

    public void DesenharFranja(Tela t) { DesenharFranja(t, true); }

    public void DesenharFranja(Tela t, bool sobre)
    {
        if (Franja != null) Cabelos(t, Franja, Riscos, Sombras, Luzes, Cabelo);
        t.Duro = Franja == null;
        if (sobre && SobreFranja != null) SobreFranja(t);
    }

    public void DesenharFranjaSolta(Tela t) { Cabelos(t, FranjaSolta, RiscosSoltos, "M50,148 C58,138 66,138 72,150 M106,146 C112,142 118,136 122,130 M144,150 C150,144 156,148 161,158 M178,158 C184,150 190,142 192,134", null, Cabelo); }

    void Cabelos(Tela t, string forma, string riscos, string sombras, string luzes, string cor)
    {
        string tom = TomSombra ?? Tela.Tom(cor, 0.78);
        t.Lisa(forma, cor);
        if (sombras != null) t.Dentro(forma, d => d.Pincel(sombras, tom, 6));
        Borda(t, forma, tom, -4, -5.5);
        if (luzes != null) t.Pincel(luzes, Tela.Clarear(cor, 0.3), 5.4);
        if (riscos != null) t.Pincel(riscos, Tela.Risco(cor), 1.9);
        Iluminar(t, forma, cor);
        t.Contorno(Tela.Ler(forma), 3);
    }

    // Sombra chapada, como nas referências: a sobra da forma quando ela é empurrada para a luz.
    static void Borda(Tela t, string forma, string cor, double x, double y)
    {
        Geometry luz = Tela.Ler(forma).Clone();
        luz.Transform = new TranslateTransform(x, y);
        t.Banho(Geometry.Combine(Tela.Ler(forma), luz, GeometryCombineMode.Exclude, null), Tela.Tinta(Tela.Cor(cor)));
    }

    // A luz vem da frente e de cima. A tinta acompanha o tamanho da forma, então entorta junto com ela.
    void Iluminar(Tela t, string forma, string cor, double forca = 1) { t.Banho(Tela.Ler(forma), Luz(cor, forca, Metal)); }

    // A sombra é a própria cor, mais funda: na pele fica quente, no preto continua preto.
    public static Brush Luz(string cor, double forca = 1, bool metal = false)
    {
        Color c = Tela.Cor(cor);
        Func<byte, byte> f = x => (byte)(x * x / 255.0 * 0.5);
        Func<double, string> escuro = a => Color.FromArgb((byte)(a * forca), f(c.R), f(c.G), f(c.B)).ToString();
        if (metal) return Degrade(0.2, 0, 0.8, 1, "#00FFFFFF", 0.13, "#8CFFFFFF", 0.17, "#8CFFFFFF", 0.21, "#28FFFFFF", 0.24, "#00FFFFFF", 0.4, escuro(0), 0.45, escuro(150), 0.88, escuro(60), 1);
        return Degrade(0.2, 0, 0.8, 1, "#38FFF6E0", 0, "#00FFF6E0", 0.3, escuro(0), 0.55, escuro(50), 1);
    }

    public const string SombraDaPele = "#FFA684";
    static readonly Brush SombraQueixo = Degrade(0, 0, 0, 1, "#70000014", 0.06, "#00000014", 0.34);

    static Brush Degrade(double x1, double y1, double x2, double y2, params object[] cores)
    {
        var b = new LinearGradientBrush { StartPoint = new Point(x1, y1), EndPoint = new Point(x2, y2) };
        for (int i = 0; i < cores.Length; i += 2) b.GradientStops.Add(new GradientStop(Tela.Cor((string)cores[i]), Convert.ToDouble(cores[i + 1])));
        b.Freeze();
        return b;
    }

    public void DesenharCostas(Tela t) { t.Duro = !Capa; if (Costas != null) Costas(t); } // escudo e espada não balançam; capa, sim

    public static bool Virado; // gravando a roupa de quem olha para a direita: o que está escrito nela é desvirado

    public void DesenharTronco(Tela t)
    {
        t.Forma("M-7,-58 L6,-58 L7,-44 L-8,-44 Z", Pele, 1.8);
        t.Lisa("M-7,-58 L6,-58 L6.4,-50 C2,-47 -4,-47 -7.6,-51 Z", Tela.Tom(Pele, 0.8));
        t.Lisa(FormaTronco, Camisa ?? Manga);
        t.Dentro(FormaTronco, d =>
        {
            if (Roupa != null) Roupa(d);
            Borda(d, FormaTronco, "#38000014", -5, -2.5);
        });
        Iluminar(t, FormaTronco, Camisa ?? Manga);
        t.Banho(Tela.Ler(FormaTronco), SombraQueixo);
        t.Contorno(Tela.Ler(FormaTronco), 2.7);
    }

    // ---------- rosto ----------

    public void PintarCabeca(Tela t)
    {
        string sombra = Tela.Tom(Pele, 0.86);
        t.Lisa(FormaCabeca, Pele);
        t.Dentro(FormaCabeca, d =>
        {
            Borda(d, FormaCabeca, sombra, -5, -3.5);
            if (Franja != null) { d.Dc.PushTransform(new TranslateTransform(-1.5, 5)); d.Lisa(Franja, sombra); d.Dc.Pop(); } // sombra do cabelo na testa
            if (NaCabeca != null) NaCabeca(d);
        });
        Iluminar(t, FormaCabeca, Metal ? Pele : SombraDaPele, Metal ? 1 : 0.5); // na pele, a sombra é rosada
        t.Contorno(Tela.Ler(FormaCabeca), 3);
        if (SemOrelha) return;
        t.Forma("M168,150 C172,141 184,142 185,153 C185,164 179,174 171,175 C166,174 165,160 168,150 Z", Pele, 2);
        t.Lisa("M173,152 C177,147 182,150 181,156 C180,163 176,168 172,170 C170,164 170,157 173,152 Z", Tela.Tom(Pele, 0.78)); t.Linha("M174,154 C178,151 180,155 178,160", Tela.Tom(Pele, 0.5), 1.2);
    }

    public void PintarRosto(Tela t, int cara)
    {
        if (Olhar != null) { Olhar(t, cara); return; }
        Bochechas(t, cara);
        // O olho de longe é mais estreito: é isso que vira o rosto de lado.
        Olho(t, 91, 157, 0.8, true, cara);
        Olho(t, 134, 157, 1, false, cara);
        Boca(t, 110, 181, cara);
        if (Oculos != null && t.Camada == 2) Oculos(t);
    }

    public void Bochechas(Tela t, int cara)
    {
        if (t.Camada != 0) return;
        double forca = Math.Min(1, Corado * (cara == Encantado || cara == Feliz ? 1.25 : 0.85));
        t.Brilho(108, 171, 9, "#FF7F78", 0.4 * forca); // pontinha do nariz
        foreach (bool longe in new[] { true, false })
        {
            t.Dc.PushTransform(new MatrixTransform(longe ? 0.8 : 1, 0, 0, 0.56, longe ? 82 : 149, 175));
            t.Brilho(0, 0, 17, "#FF7F78", forca * 0.7); t.Oval(0, 0, 11, 10, Color.FromArgb((byte)(95 * forca), 255, 120, 112)); if (cara == Feliz || cara == Encantado) t.Linha("M-5,3 L-2.4,-4 M-0.6,3 L2,-4 M3.8,3 L6.4,-4", Color.FromArgb((byte)(170 * forca), 226, 84, 90).ToString(), 1.4);
            t.Dc.Pop();
        }
    }

    // x positivo é o canto de fora.
    public void Olho(Tela t, double x, double y, double largura, bool longe, int cara)
    {
        double Grande = 1.24 * Olhao; // olho grande, medido na referência do Leon
        if (cara == Boceja) cara = Fechado;
        y += 2;
        bool aberto = cara != Fechado && cara != Feliz && cara != Mastiga && cara != Susto && cara != Tonto;
        if (t.Camada != 2 && !aberto) return;
        t.Dc.PushTransform(new TranslateTransform(x, y)); t.Dc.PushTransform(new MatrixTransform(new Matrix(Grande, 0, 0, Grande, 0, 0) * Boneco.Encaixe(0, 0, OlhoCai) * new Matrix(longe ? -largura : largura, 0, 0, 1, 0, 0)));
        string dobra = Tela.Tom(Pele, 0.6);
        if (cara == Fechado) { t.Pincel("M-11,0 C-6,6.4 5,6.4 12.6,-0.6", Traco, 3.4); if (Mulher) t.Linha("M8,4 L10.6,7.4 M11.6,1 L15,3.4", Traco, 1.4); }
        else if (cara == Feliz || cara == Mastiga) { t.Pincel("M-10,6 C-8,-7.6 7,-8.6 11,5", Traco, 3.8); if (Mulher) t.Linha("M9.6,-1.6 L14,-3.6 M11,2 L15.4,1.4", Traco, 1.4); }
        else if (cara == Susto) t.Pincel("M11,-7 C5,-4 -1,-1.6 -8,0 C-1,1.6 5,4 11,7.4", Traco, 3.4);
        else if (cara == Tonto) t.Linha("M0,0 C2,-2 4,1 2,3 C-1,6 -6,3 -5,-2 C-4,-8 5,-9 8,-3 C10,3 6,9 0,9", Traco, 1.8);
        else
        {
            double fecha = Math.Min(0.85, Palpebra * 0.6 + (cara == Sapeca ? 0.34 : cara == Bravo ? 0.3 : cara == Surpreso || cara == Encantado ? -0.3 : 0)), alto = (11.6 - 8.6 * Math.Max(-0.3, fecha)) * OlhoAlto;
            double canto = cara == Bravo ? 0.05 : 0.72; // bravo, o canto de dentro desce
            string cima = string.Format(CultureInfo.InvariantCulture, "C-9.6,{0:0.##} -4,{1:0.##} 2,{1:0.##} C8,{1:0.##} 11.6,-4.6 13,0.6", -alto * canto, -alto);
            Geometry fenda = Tela.Ler("M-11,2.4 " + cima + " C11,6.4 6,8.6 0,8.6 C-6,8.6 -10,6.6 -11,2.4 Z");
            if (t.Camada == 0) t.Dc.DrawGeometry(Brushes.White, null, fenda);
            t.Dc.PushClip(fenda);
            if (t.Camada == 0) t.Lisa(string.Format(CultureInfo.InvariantCulture, "M-13,-14 L15,-14 L15,{0:0.##} C7,{1:0.##} -5,{1:0.##} -13,{0:0.##} Z", -alto + 6, -alto + 3.4), "#CBD3E4"); // sombra da pálpebra
            if (t.Camada == 1)
            {
                string cor = longe ? IrisLonge ?? Iris : Iris;
                double ix = longe ? 0.6 - t.Mira.X / largura : t.Mira.X - 0.6, iy = (cara == Surpreso ? 0 : -alto * 0.12 + 0.6) + t.Mira.Y, r = (cara == Surpreso ? 5.4 : cara == Encantado ? 8.6 : 7.8) * Math.Sqrt(OlhoAlto);
                t.Oval(ix, iy, r + 0.9, r + 1.9, Tela.Cor(Traco)); t.Oval(ix, iy, r, r + 1, Tela.Cor(cor));
                t.Oval(ix, iy - r * 0.45, r * 0.86, r * 0.6, Tela.Cor(Tela.Tom(cor, 0.72))); // em cima, a sombra do cílio; embaixo, a luz
                t.Oval(ix, iy + r * 0.6, r * 0.74, r * 0.5, Tela.Cor(Tela.Clarear(cor, 0.38)));
                t.Oval(ix, iy, r * 0.42, r * 0.54, Tela.Cor(Tela.Tom(cor, 0.3)));
                double luz = longe ? -1 : 1;
                double brilho = Math.Max(iy - 3, -alto + 4.6); // a pálpebra caída não esconde o brilho
                t.Oval(ix + 2.4 * luz, brilho, cara == Encantado ? 3.9 : 2.9, cara == Encantado ? 4.1 : 3.1, Colors.White);
                t.Oval(ix - 2.7 * luz, iy + 3.6, cara == Encantado ? 2.5 : 1.4, cara == Encantado ? 2.5 : 1.4, Colors.White);
                if (cara == Encantado) t.Oval(ix + 3 * luz, iy + 3, 1, 1, Colors.White);
            }
            t.Dc.Pop();
            if (t.Camada == 2)
            {
                t.Linha("M-7,7.4 C-3,9.2 4,9.4 8.6,7", Tela.Tom(Pele, 0.66), 0.9);
                t.Pincel("M-12,3.6 " + cima + " L15,2.4", Traco, 4.7);
                if (fecha > -0.2) t.Linha(string.Format(CultureInfo.InvariantCulture, "M-6,{0:0.##} C-1,{1:0.##} 5,{1:0.##} 10.6,{2:0.##}", -alto - 2, -alto - 4, -alto * 0.6 - 2.4), dobra, 1.1);
                if (Mulher) t.Linha("M12,-2.4 L17,-5.4 M9.4,-6 L13.4,-10", Traco, 1.7);
            }
        }
        t.Dc.Pop(); t.Dc.Pop();
        if (t.Camada != 2) return;
        // Sobrancelha nítida, da cor do cabelo com contorno: é ela que mais muda o humor.
        double dentro = cara == Bravo ? 6.5 : cara == Susto || cara == Surpreso || cara == Tonto ? -4 : cara == Encantado ? -2 : 0, sobe = cara == Surpreso ? -5 : cara == Encantado ? -3 : cara == Sapeca && !longe ? -4.5 : cara == Sapeca ? 2 : cara == Bravo ? 2 : 0;
        if (cara == Normal || cara == Fechado || cara == Feliz || cara == Sapeca) { dentro += Testa; if (!longe) sobe -= SobrancelhaPerto; }
        t.Dc.PushTransform(new TranslateTransform(x, y - 21 + sobe + Palpebra * 4)); t.Dc.PushTransform(new ScaleTransform(longe ? -largura : largura, 1));
        double g = (Mulher ? 2 : 2.8) * Sobrancelha;
        t.Forma(string.Format(CultureInfo.InvariantCulture, "M-10,{0:0.##} C-4,{1:0.##} 5,-3.4 13.6,1.6 C6,{2:0.##} -3,{3:0.##} -9.4,{4:0.##} Z", dentro, dentro * 0.5 - 3, g * 0.42 - 1.6, dentro * 0.5 + g * 0.5 - 1, dentro + g), Tela.Tom(Pelo ?? Cabelo, 0.62), 0);
        t.Dc.Pop(); t.Dc.Pop();
    }

    public void Boca(Tela t, double x, double y, int cara)
    {
        if (t.Camada != 0) return;
        t.Dc.PushTransform(new TranslateTransform(x, y));
        const string dentro = "#8E2B34", lingua = "#EE8088";
        if (cara == Feliz) // triângulo de quem ri, com dentes e língua
        {
            const string g = "M-10,-3.4 C-3,-1.6 5,-2 12,-4.6 C10,3.6 6,10.6 1.6,11.4 C-3,11 -8,3.6 -10,-3.4 Z";
            t.Lisa(g, dentro); t.Dentro(g, d => { d.Oval(1.6, 11, 5.4, 5, Tela.Cor(lingua)); d.Lisa("M-12,-6 L14,-7 L12,-0.6 C5,1.6 -4,1.8 -10,0 Z", "#FFFFFF"); }); Boca(t, g, 1.7);
        }
        else if (cara == Encantado) // boquinha aberta com um dentinho pontudo
        {
            const string g = "M-7,-2.6 C-2,-1.4 4,-1.6 9,-3.4 C9,3.4 5.6,7.4 1,7.4 C-3.6,7.4 -7,3.4 -7,-2.6 Z";
            t.Lisa(g, dentro); t.Dentro(g, d => { d.Oval(1, 7.4, 5, 3.6, Tela.Cor(lingua)); d.Lisa("M3.4,-3.4 L8,-4 L5.4,1.4 Z", "#FFFFFF"); }); Boca(t, g, 1.7);
        }
        else if (cara == Bravo) // dentes cerrados
        {
            const string g = "M-9,3.6 C-5,-1.6 6,-2.4 11,1.6 C11.6,4 10,6 8,6.2 C3,5 -3,5.6 -7,7 C-9,7 -10,5 -9,3.6 Z";
            t.Lisa(g, "#FFFFFF"); t.Dentro(g, d => d.Linha("M-10,3.4 C-4,1.6 5,1.2 12,3 M-5,-2 L-4.4,8 M-0.6,-2 L-0.4,8 M4,-2 L4,8 M8,-1 L7.6,8", "#8A8794", 0.9)); Boca(t, g, 1.6);
        }
        else if (cara == Susto)
        {
            const string g = "M-8,-1 C-5,-4.6 7,-5 10,-1.4 C11.4,4 8,10 1,10 C-6,10 -9.4,4 -8,-1 Z";
            t.Lisa(g, dentro); t.Dentro(g, d => { d.Oval(1, 10, 6, 4, Tela.Cor(lingua)); d.Lisa("M-9,-6 L11,-6 L9,-1.4 C4,0 -3,0 -7,-1.2 Z", "#FFFFFF"); }); Boca(t, g, 1.7);
        }
        else if (cara == Boceja)
        {
            const string g = "M1,-7 C8,-7 11,-1 11,5 C11,12 7,16.6 1,16.6 C-5,16.6 -9,12 -9,5 C-9,-1 -6,-7 1,-7 Z";
            t.Lisa(g, dentro); t.Dentro(g, d => { d.Oval(1, 15, 7.4, 6.4, Tela.Cor(lingua)); d.Lisa("M-7,-9 L9,-9 L7,-3 C3,-2 -1,-2 -5,-3 Z", "#FFFFFF"); }); Boca(t, g, 1.7);
            t.Bola(26, -20, 3, "#9FDCFF", 1.1); // lágrima de sono
        }
        else if (cara == Surpreso) t.Forma("M0.6,-2.4 C3.6,-2.4 4.4,0.4 4.4,2.4 C4.4,5.2 3,7 0.6,7 C-1.8,7 -3.2,5.2 -3.2,2.4 C-3.2,0.4 -2.4,-2.4 0.6,-2.4 Z", dentro, 1.6);
        else if (cara == Tonto) { t.Forma("M2,1.6 L8,1 C9,6 7.6,8.4 5.4,8.4 C3.2,8.4 2,6 2,1.6 Z", lingua, 1.3); t.Linha("M-9,1 C-7,-2 -4.6,-2 -2.4,1 C-0.4,3.6 2,3.4 4,1.4 C6,-0.4 8,-0.4 10.4,1", Traco, 1.8); }
        else if (cara == Mastiga) { t.Linha("M-4,0.4 C-2,2.6 0,-1 1.6,0.8 C3.4,2.6 5.4,0.6 6,-0.6", Traco, 1.8); t.Linha("M-10,-3 C-12.4,0.6 -11.4,4 -8.6,5.4 M12,-4 C15,-0.6 14.4,3.6 11.4,5", Tela.Tom(Pele, 0.6), 1.2); }
        else if (cara == Sapeca) { t.Pincel("M-9,3 C-3,3.4 5,1.6 12.6,-4.4", Traco, 2.2); t.Linha("M12.6,-7.4 C14.6,-6 15,-4 14,-2", Traco, 1.4); }
        else if (Labio == "firme") { t.Pincel("M-7,0.4 C-2,2.6 4,2 9,-1.8", Traco, 2.3); }
        else if (Labio == "reta") { t.Pincel("M-6.6,0.6 C-2,1.4 3,1.2 8,0", Traco, 2.3); t.Linha("M-1,5.4 L3,5.2", Tela.Tom(Pele, 0.72), 1.3); }
        else if (Labio == "torta") { t.Pincel("M-7.6,1.6 C-2,3.4 4.6,1.4 10,-3", Traco, 2.3); t.Linha("M9.6,-5.4 C11.4,-4.2 11.6,-2.6 10.8,-1", Traco, 1.3); }
        else if (Labio == "deboche") // sorrisão de canto a canto, com os dentes aparecendo
        {
            const string g = "M-11,-2.4 C-5,1.8 6,1.4 13.4,-5 C11.6,3.4 6,7.6 0,7.4 C-5.6,7 -9.6,3.4 -11,-2.4 Z";
            t.Lisa(g, "#FFFFFF"); t.Dentro(g, d => d.Linha("M-5,-1 L-4.4,7 M-0.4,0 L0,8 M4.4,-1 L4.8,7 M9,-3 L9,5", "#A9A6B4", 0.9)); Boca(t, g, 1.7); t.Linha("M-12.4,-3.6 L-10,-1.6 M12,-6.6 C14,-6 15,-4.6 14.6,-3", Traco, 1.4);
        }
        else if (Labio == "gato") t.Linha("M-7.4,-1.4 C-6.4,3 -1.4,3 0.2,-0.4 C1.8,3 7,3 8.2,-2", Traco, 2);
        else if (Labio == "tedio") { t.Pincel("M-6,1.8 C-2,-0.4 3,-0.4 7.4,1.6", Traco, 2.3); t.Linha("M-1.4,5.2 C0,6 2,6 3.4,5.2", Tela.Tom(Pele, 0.72), 1.4); }
        else if (Labio == "batom") { t.Lisa("M-7.4,-0.6 C-5,-3.4 -2,-4.4 0,-2.8 C2.4,-4.6 6,-4 9,-2 C6.6,3.6 3.4,5.6 0.8,5.4 C-2.6,5.2 -5.6,2.8 -7.4,-0.6 Z", Batom); t.Linha("M-7.4,-0.6 C-3,1.6 3.6,1.4 9.6,-2.6", Tela.Tom(Batom, 0.4), 1.7); t.Linha("M0,3.4 C1.4,3.8 2.8,3.6 4,2.8", Tela.Tom(Batom, 1.5), 1.1); }
        else if (Labio == "timida") t.Linha("M-3.8,0 C-1.4,2.4 2,2.2 5,-0.8", Traco, 1.9);
        else if (Labio == "doce") { t.Linha("M-6,-1.4 C-2.6,3.4 3.4,3.4 7,-2", Traco, 1.9); t.Linha("M-0.6,5.6 C0.4,6.2 1.6,6.2 2.4,5.6", "#D9707E", 1.5); }
        else if (Labio == "aberta") { const string g = "M-6,-2 C-1.6,-0.6 3.4,-0.8 8,-3 C7.4,3.4 4.6,6.4 1.2,6.4 C-2.4,6.2 -5.4,3 -6,-2 Z"; t.Lisa(g, dentro); t.Dentro(g, d => d.Oval(1.2, 6.6, 4.4, 3, Tela.Cor(lingua))); Boca(t, g, 1.7); }
        else t.Linha("M-6.4,-1.2 C-3,3 3.4,3 7.4,-2", Traco, 1.9);
        t.Dc.Pop();
    }

    void Boca(Tela t, string g, double contorno)
    {
        if (Batom != null) t.Linha(g, Batom, 5.4);
        t.Contorno(Tela.Ler(g), contorno);
    }

    public void PintarMesa(Tela t)
    {
        t.Forma("M81,262 C110,260.6 140,260.6 169,262 C173,262.4 174,264 174.6,266 L180,289 C180.6,293 179,295.6 175,296 C140,297.6 110,297.6 75,296 C71,295.6 69.4,293 70,289 L75.4,266 C76,264 77,262.4 81,262 Z", "#6A6580");
        for (int l = 0; l < 3; l++)
            for (int c = 0; c < 9; c++)
            {
                double largura = 86 + l * 5, um = largura / 9, x = 125 - largura / 2 + c * um, y = 266 + l * 9;
                string cor = (l * 9 + c) % 11 == 3 ? Destaque : "#FFF9EF";
                t.Dc.DrawRoundedRectangle(Tela.Tinta(Tela.Cor(Tela.Tom(cor, 0.74))), null, new Rect(x + 0.8, y, um - 1.6, 7.4), 2.6, 2.6);
                t.Dc.DrawRoundedRectangle(Tela.Tinta(Tela.Cor(cor)), null, new Rect(x + 0.8, y, um - 1.6, 5.8), 2.6, 2.6);
            }
    }

    // ---------- pincel ----------

    // Um pedaço gravado: forma, máscara (Tipo 1), fim de máscara (2) ou figura (3).
    public class Peca { public int Tipo; public bool Duro; public FillRule Regra; public Point[][] Pontos; public bool[] Fechada; public Brush Tinta; public Pen Traco; }

    public class Tela
    {
        public readonly DrawingContext Dc; // vazio quando está gravando
        readonly List<Peca> fita;
        readonly string traco;
        Matrix lugar = Matrix.Identity; // só quando está gravando
        public int Camada; // o rosto tem três: 0 é o fundo, 1 a íris, que se mexe, e 2 os cílios e o que fica por cima
        public Vector Mira; // quanto a íris saiu do centro
        public bool Duro; // gravando: o que vier não balança
        public const double Grossura = 2.2;
        public Tela(DrawingContext dc, string traco) { Dc = dc; this.traco = traco; }
        public Tela(List<Peca> fita, string traco) { this.fita = fita; this.traco = traco; }

        void Risca(Brush tinta, Pen caneta, Geometry g, int tipo = 0)
        {
            if (fita == null) { if (tipo == 1) Dc.PushClip(g); else Dc.DrawGeometry(tinta, caneta, g); return; }
            if (caneta != null) { caneta = caneta.Clone(); caneta.Thickness *= Math.Sqrt(Math.Abs(lugar.Determinant)); caneta.Freeze(); }
            var figuras = g.GetFlattenedPathGeometry(0.12, ToleranceType.Absolute).Figures;
            fita.Add(new Peca { Tipo = tipo, Duro = Duro, Regra = g is StreamGeometry ? ((StreamGeometry)g).FillRule : FillRule.EvenOdd, Tinta = tinta, Traco = caneta, Fechada = figuras.Select(f => f.IsClosed).ToArray(), Pontos = figuras.Select(f => new[] { f.StartPoint }.Concat(f.Segments.SelectMany(s => s is PolyLineSegment ? ((PolyLineSegment)s).Points : (IEnumerable<Point>)new[] { ((LineSegment)s).Point })).Select(q => lugar.Transform(q)).ToArray()).ToArray() });
        }

        public void Forma(string g, string cor, double contorno = Grossura) { Forma(Tela.Ler(g), cor, contorno); }
        public void Forma(Geometry g, string cor, double contorno = Grossura) { Risca(Tinta(Cor(cor)), contorno > 0 ? Caneta(traco, contorno) : null, g); }
        public void Lisa(string g, string cor) { Risca(Tinta(Cor(cor)), null, Tela.Ler(g)); }
        public void Banho(Geometry g, Brush tinta) { Risca(tinta, null, g); }
        public void Contorno(Geometry g, double grossura) { Risca(null, Caneta(traco, grossura), g); }
        public void Linha(string g, string cor, double grossura) { Risca(null, Caneta(cor, grossura), Tela.Ler(g)); }
        public void Dentro(string g, Action<Tela> pintura) { Risca(null, null, Tela.Ler(g), 1); pintura(this); if (fita == null) Dc.Pop(); else fita.Add(new Peca { Tipo = 2 }); }
        public static Pen Caneta(string cor, double grossura) { return canetas.De(cor + grossura.ToString("R"), () => { var p = new Pen(Tinta(Cor(cor)), grossura) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }; p.Freeze(); return p; }); }

        // Traço de pincel: cada linha do caminho começa fina, engrossa e termina fina. Sem cor, usa a do contorno.
        public void Pincel(string g, string cor, double grossura)
        {
            Risca(Tinta(Cor(cor ?? traco)), null, formas.De(g + "/" + grossura.ToString("R"), () => Pincelada(g, grossura)));
        }

        static Geometry Pincelada(string g, double grossura)
        {
            var tudo = new StreamGeometry { FillRule = FillRule.Nonzero };
            using (StreamGeometryContext s = tudo.Open())
                foreach (PathFigure f in Geometry.Parse(g).GetFlattenedPathGeometry(0.05, ToleranceType.Absolute).Figures)
                {
                    var um = new PathGeometry(new[] { f });
                    var ida = new List<Point>(); var volta = new List<Point>();
                    for (int i = 0; i <= 16; i++)
                    {
                        Point p, d;
                        um.GetPointAtFractionLength(i / 16.0, out p, out d);
                        var v = new Vector(-d.Y, d.X);
                        if (v.Length > 0) v.Normalize();
                        v *= grossura / 2 * Math.Pow(Math.Max(0, Math.Sin(Math.PI * i / 16)), 0.6);
                        ida.Add(p + v); volta.Insert(0, p - v);
                    }
                    s.BeginFigure(ida[0], true, true); s.PolyLineTo(ida, true, true); s.PolyLineTo(volta, true, true);
                }
            tudo.Freeze(); return tudo;
        }

        // Desenha em outro lugar, girado ou de outro tamanho; também vale para o que está sendo gravado.
        public void Em(double x, double y, double giro, double tamanho, Action pinta) { Em(new Matrix(tamanho, 0, 0, tamanho, 0, 0) * Boneco.Encaixe(x, y, giro), pinta); }
        public void Em(Matrix m, Action pinta)
        {
            if (fita == null) { Dc.PushTransform(new MatrixTransform(m)); pinta(); Dc.Pop(); return; }
            Matrix antes = lugar;
            lugar = m * lugar; pinta(); lugar = antes;
        }

        // Linha fina sobre uma cor: mais escura nas claras, mais clara nas escuras.
        public static string Risco(string cor) { return Clara(Cor(cor)) ? Tom(cor, 0.62) : Clarear(cor, 0.2); }
        public static string Clarear(string cor, double quanto) { Color c = Cor(cor); Func<byte, byte> f = x => (byte)(x + (255 - x) * quanto); return Color.FromRgb(f(c.R), f(c.G), f(c.B)).ToString(); }
        public void Cordao(string g, string cor, double grossura) { Linha(g, traco, grossura + 3.4); Linha(g, cor, grossura); }
        public void Bola(double x, double y, double raio, string cor, double contorno = Grossura) { Forma(new EllipseGeometry(new Point(x, y), raio, raio), cor, contorno); }
        public void Oval(double x, double y, double rx, double ry, Color cor) { Risca(Tinta(cor), null, new EllipseGeometry(new Point(x, y), rx, ry)); }

        public void Brilho(double x, double y, double raio, string cor, double forca = 1)
        {
            Clarao(x, y, raio, cor, Rect.Empty, forca);
        }

        // Brilho grande: cresce até a borda da janela e para nela, sem recorte reto. Não use dentro de Em.
        public void Clarao(double x, double y, double raio, string cor, Rect janela, double forca = 1)
        {
            var r = new Rect(x - raio, y - raio, raio * 2, raio * 2); if (!janela.IsEmpty) r.Intersect(janela);
            Color c = Cor(cor);
            var b = new RadialGradientBrush { GradientOrigin = new Point((x - r.X) / r.Width, (y - r.Y) / r.Height) };
            b.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(230 * forca), c.R, c.G, c.B), 0));
            b.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(110 * forca), c.R, c.G, c.B), 0.45));
            b.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1));
            Risca(b, null, new EllipseGeometry(r));
        }

        // O que o desenho usa em todo quadro é feito uma vez só. O que muda sempre também passa por aqui, por isso a lista recomeça quando enche.
        class Guarda<C, V> : Dictionary<C, V> { public V De(C chave, Func<V> faz) { V v; if (TryGetValue(chave, out v)) return v; v = faz(); if (Count >= 1500) Clear(); this[chave] = v; return v; } }
        static readonly Guarda<string, Geometry> formas = new Guarda<string, Geometry>();
        static readonly Guarda<string, Color> cores = new Guarda<string, Color>();
        static readonly Guarda<Color, Brush> tintas = new Guarda<Color, Brush>();
        static readonly Guarda<string, Pen> canetas = new Guarda<string, Pen>();
        public static Geometry Ler(string g) { return formas.De(g, () => { Geometry f = Geometry.Parse(g); f.Freeze(); return f; }); }
        public static Color Cor(string s) { return cores.De(s, () => (Color)ColorConverter.ConvertFromString(s)); }
        public static Brush Tinta(Color c) { return tintas.De(c, () => { var b = new SolidColorBrush(c); b.Freeze(); return b; }); }
        public static bool Clara(Color c) { return 0.3 * c.R + 0.59 * c.G + 0.11 * c.B > 120; }
        public static string Tom(string cor, double vezes)
        {
            Color c = Cor(cor);
            Func<byte, byte> f = x => (byte)Math.Max(0, Math.Min(255, x * vezes));
            return Color.FromRgb(f(c.R), f(c.G), f(c.B)).ToString();
        }
    }
}
