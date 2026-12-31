using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;

// O que cada um faz quando a parte da janela em que ele está começa a rolar: perde o equilíbrio e depois se firma do jeito dele.
public class Rolagem { public Passo Abala, Segue; public string[] Falas; }

// Acompanha de perto as partes de janela em que há alguém. O navegador só informa a posição nova a cada meio segundo;
// no meio-tempo, compara a imagem da própria parte entre um quadro e outro para saber quanto ela subiu ou desceu.
// A imagem fica só na memória até o quadro seguinte: nada é guardado, e nenhum texto é lido.
public class Seguidor
{
    public class Alvo { public IntPtr Id, Dona; public AutomationElement Parte; }
    public class Medida { public IntPtr Id, Dona; public Rect R; public bool Sumiu; } // R conta a partir do canto da janela, em pontos da tela
    public volatile Alvo[] Alvos = new Alvo[0];
    public volatile Medida[] Medidas = new Medida[0];
    public volatile Rect[] Nossas = new Rect[0]; // as janelas dos personagens, que não podem entrar na comparação

    class Item
    {
        public Alvo A;
        public AutomationElement Limite; // a área que rola; fora dela, a parte não aparece
        public Rect Lido, R, Area, Janela;
        public DateTime Arrastou, Leu, LeuLimite, Mexeu, Viu, Fotografou;
        public double Ritmo; // quantos pontos anda por milésimo de segundo
        public Foto Antes;
    }
    class Foto { public int X, Y, Colunas, Linhas; public short[] Tons; public bool[] Coberta; }

    const int Celula = 16, Alcance = 420;
    static readonly CacheRequest pedido = Pedir();
    static CacheRequest Pedir() { var p = new CacheRequest(); p.Add(AutomationElement.BoundingRectangleProperty); p.Add(AutomationElement.IsOffscreenProperty); return p; }

    public void Rodar()
    {
        var itens = new Dictionary<IntPtr, Item>();
        while (true)
        {
            Alvo[] quais = Alvos;
            foreach (IntPtr id in itens.Keys.Where(k => quais.All(a => a.Id != k)).ToArray()) itens.Remove(id);
            if (quais.Length == 0) { Medidas = new Medida[0]; Thread.Sleep(100); continue; }
            DateTime agora = DateTime.UtcNow;
            // Sem mouse nem teclado, a página quase nunca rola: basta uma foto de vez em quando, para comparar quando ela rolar.
            bool atento = SemMexer() < 1500 || itens.Values.Any(i => agora - i.Mexeu < TimeSpan.FromMilliseconds(500));
            var novas = new List<Medida>();
            foreach (Alvo a in quais)
            {
                Item i;
                if (!itens.TryGetValue(a.Id, out i)) itens[a.Id] = i = new Item { A = a };
                bool ficou = false;
                try { ficou = Medir(i, agora, atento); }
                // A janela fechou ou a parte saiu da página.
                catch (ElementNotAvailableException) { }
                catch (COMException) { }
                catch (InvalidOperationException) { }
                catch (ArgumentException) { }
                catch (TimeoutException) { }
                novas.Add(new Medida { Id = a.Id, Dona = a.Dona, R = i.R, Sumiu = !ficou });
            }
            Medidas = novas.ToArray();
            Thread.Sleep(itens.Values.Any(i => agora - i.Mexeu < TimeSpan.FromMilliseconds(300)) ? 1 : atento ? 12 : 20);
        }
    }

    bool Medir(Item i, DateTime agora, bool atento)
    {
        RECT q;
        if (DwmGetWindowAttribute(i.A.Dona, 9, out q, 16) != 0) return false;
        var janela = new Rect(q.Esquerda, q.Cima, Math.Max(0, q.Direita - q.Esquerda), Math.Max(0, q.Baixo - q.Cima));
        var canto = new Vector(-janela.X, -janela.Y);
        // Arrastando a janela, a parte vai junto com ela: as medidas de dentro esperam, porque chegariam desencontradas.
        if (janela != i.Janela && i.Leu != default(DateTime)) { i.Arrastou = agora; i.Antes = null; }
        i.Janela = janela;
        if (agora - i.Arrastou < TimeSpan.FromMilliseconds(300)) return true;
        if (agora - i.LeuLimite > TimeSpan.FromSeconds(1))
        {
            if (i.LeuLimite == default(DateTime)) i.Limite = QuemRola(i.A.Parte);
            i.LeuLimite = agora;
            Rect area = janela;
            if (i.Limite != null) { Rect l = i.Limite.Current.BoundingRectangle; if (!l.IsEmpty) area.Intersect(l); }
            if (area.IsEmpty) return false;
            i.Area = Rect.Offset(area, canto);
        }
        if (agora - i.Leu > TimeSpan.FromMilliseconds(100))
        {
            bool primeira = i.Leu == default(DateTime);
            AutomationElement lido = i.A.Parte.GetUpdatedCache(pedido);
            i.Leu = agora;
            Rect r = lido.Cached.BoundingRectangle;
            bool quieto = agora - i.Mexeu > TimeSpan.FromMilliseconds(900);
            if (r.IsEmpty || quieto && lido.Cached.IsOffscreen) return false;
            r.Offset(canto);
            // O que o navegador diz pode estar atrasado: só vale na chegada, sem imagem para comparar ou com tudo parado.
            bool mudou = Math.Abs(r.Y - i.Lido.Y) > 1;
            if (mudou && quieto && !primeira) { Comparar(i, janela, agora, r.Y - i.R.Y); quieto = agora - i.Mexeu > TimeSpan.FromMilliseconds(900); } // começou a rolar: a última foto ainda mostra de onde ele saiu
            bool cego = agora - i.Viu > TimeSpan.FromMilliseconds(300);
            double y = primeira || quieto || mudou && cego ? r.Y : i.R.Y;
            if (Math.Abs(y - i.R.Y) > 1.5) i.Antes = null;
            i.Lido = r; i.R = new Rect(r.X, y, r.Width, r.Height);
        }
        if (atento || agora - i.Fotografou > TimeSpan.FromMilliseconds(500)) Comparar(i, janela, agora);
        return i.R.Top >= i.Area.Top - 2 && i.R.Top <= i.Area.Bottom - 6;
    }

    static AutomationElement QuemRola(AutomationElement parte)
    {
        int passos = 0;
        while ((parte = TreeWalker.ControlViewWalker.GetParent(parte)) != null && passos++ < 80)
            if ((bool)parte.GetCurrentPropertyValue(AutomationElement.IsScrollPatternAvailableProperty)) return parte;
        return null;
    }

    // dica: quanto o navegador diz que andou.
    void Comparar(Item i, Rect janela, DateTime agora, double dica = double.NaN)
    {
        double tempo = Math.Max(5, (agora - i.Fotografou).TotalMilliseconds), embalo = Math.Round(double.IsNaN(dica) ? i.Ritmo * tempo : dica);
        i.Fotografou = agora;
        Rect faixa = i.Area; faixa.Intersect(new Rect(i.R.X, i.Area.Y, Math.Min(640, i.R.Width), i.Area.Height));
        Foto antes = i.Antes, nova = i.Antes = faixa.IsEmpty ? null : Fotografar(faixa, janela);
        if (antes == null || nova == null || antes.X != nova.X || antes.Y != nova.Y || antes.Colunas != nova.Colunas || antes.Linhas != nova.Linhas) return;
        int[] livres = Enumerable.Range(0, nova.Colunas).Where(c => !antes.Coberta[c] && !nova.Coberta[c]).ToArray();
        int de = Math.Max(0, (int)Math.Round(i.R.Y) + 2 - nova.Y), ate = Math.Min(nova.Linhas, (int)Math.Round(i.R.Y + Math.Min(120, i.R.Height)) - nova.Y);
        if (livres.Length < 2 || ate - de < 16 || !TemDesenho(antes, livres, de, ate)) return;
        int achou = Deslocou(antes.Tons, nova.Tons, nova.Colunas, nova.Linhas, livres, de, ate, (int)Math.Max(-Alcance, Math.Min(Alcance, embalo)));
        // Saindo pela beirada, a parte some da imagem, e uma vizinha igual a ela enganaria: vale o embalo.
        double vai = i.R.Y + embalo;
        if (Math.Abs(embalo) >= 4 && (vai < i.Area.Top + 16 || vai > i.Area.Bottom - 32) && (achou == int.MaxValue || Math.Abs(achou - embalo) > 40)) achou = (int)embalo;
        if (achou == int.MaxValue) return;
        i.Viu = agora; i.Ritmo = achou / tempo;
        if (achou != 0) { i.R.Y += achou; i.Mexeu = agora; }
    }

    // Um pedaço liso, de uma cor só, não diz se andou.
    static bool TemDesenho(Foto f, int[] livres, int de, int ate)
    {
        for (int y = de + 1; y < ate; y++) foreach (int c in livres) if (Math.Abs(f.Tons[y * f.Colunas + c] - f.Tons[(y - 1) * f.Colunas + c]) > 48) return true;
        return false;
    }

    // Quantas linhas o trecho de..ate andou entre as duas fotos; MaxValue se não deu para saber. Em caso de empate, fica o mais perto do embalo.
    public static int Deslocou(short[] antes, short[] agora, int colunas, int linhas, int[] livres, int de, int ate, int embalo)
    {
        double parado = Diferenca(antes, agora, colunas, linhas, livres, de, ate, 0, double.MaxValue);
        if (parado < 5) return 0; // os tons vão de 0 a 2040
        double melhor = double.MaxValue; int qual = int.MaxValue;
        for (int k = 0; k <= Alcance * 2; k++)
        {
            int d = embalo + (k % 2 == 0 ? k / 2 : -(k + 1) / 2);
            if (d == 0 || Math.Abs(d) > Alcance) continue;
            double x = Diferenca(antes, agora, colunas, linhas, livres, de, ate, d, melhor) + Math.Abs(d - embalo) * 0.06; // numa lista de partes iguais, a mais perto é a certa
            if (x < melhor) { melhor = x; qual = d; }
        }
        return melhor < 24 && melhor < parado * 0.4 ? qual : int.MaxValue;
    }

    static double Diferenca(short[] antes, short[] agora, int colunas, int linhas, int[] livres, int de, int ate, int d, double teto)
    {
        int a = Math.Max(de, -d), b = Math.Min(ate, linhas - d), n = (b - a) * livres.Length;
        if (b - a < Math.Max(14, (ate - de) * 0.4)) return double.MaxValue;
        long soma = 0; double limite = teto == double.MaxValue ? teto : teto * n;
        for (int y = a; y < b; y++)
        {
            int p = y * colunas, q = (y + d) * colunas;
            foreach (int c in livres) soma += Math.Abs(antes[p + c] - agora[q + c]);
            if (soma >= limite) return double.MaxValue;
        }
        return (double)soma / n;
    }

    byte[] pontos = new byte[0];

    Foto Fotografar(Rect faixa, Rect janela)
    {
        var f = new Foto { X = (int)faixa.X, Y = (int)faixa.Y, Colunas = (int)faixa.Width / Celula, Linhas = (int)faixa.Height };
        if (f.Colunas < 2 || f.Linhas < 30) return null;
        int largura = f.Colunas * Celula, x0 = f.X + (int)janela.X, y0 = f.Y + (int)janela.Y;
        IntPtr tela = GetDC(IntPtr.Zero), dc = CreateCompatibleDC(tela), dados, velho;
        var info = new BITMAPINFO { Tamanho = 40, Largura = largura, Altura = -f.Linhas, Planos = 1, Bits = 32 };
        IntPtr bmp = CreateDIBSection(tela, ref info, 0, out dados, IntPtr.Zero, 0);
        try
        {
            if (bmp == IntPtr.Zero) return null;
            velho = SelectObject(dc, bmp);
            bool deu = BitBlt(dc, 0, 0, largura, f.Linhas, tela, x0, y0, 0x00CC0020);
            SelectObject(dc, velho);
            if (!deu) return null;
            if (pontos.Length < largura * f.Linhas * 4) pontos = new byte[largura * f.Linhas * 4];
            Marshal.Copy(dados, pontos, 0, largura * f.Linhas * 4);
        }
        finally { if (bmp != IntPtr.Zero) DeleteObject(bmp); DeleteDC(dc); ReleaseDC(IntPtr.Zero, tela); }
        f.Tons = new short[f.Colunas * f.Linhas];
        for (int k = 0, p = 1; k < f.Tons.Length; k++) { int s = 0; for (int j = 0; j < Celula / 2; j++, p += 8) s += pontos[p]; f.Tons[k] = (short)s; } // só o verde, um ponto sim e um não
        Rect[] nossas = Nossas;
        f.Coberta = Enumerable.Range(0, f.Colunas).Select(c => nossas.Any(n => n.IntersectsWith(new Rect(x0 + c * Celula, y0, Celula, f.Linhas)))).ToArray();
        return f;
    }

    static long SemMexer() { var u = new ULTIMO { Tamanho = 8 }; return GetLastInputInfo(ref u) ? unchecked((uint)Environment.TickCount - u.Quando) : 0; }

    struct ULTIMO { public uint Tamanho, Quando; }
    struct RECT { public int Esquerda, Cima, Direita, Baixo; }
    struct BITMAPINFO { public int Tamanho, Largura, Altura; public short Planos, Bits; public int Compressao, Bytes, X, Y, Usadas, Importantes, Cor; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref ULTIMO u);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int qual, out RECT r, int tamanho);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc, ref BITMAPINFO b, uint uso, out IntPtr dados, IntPtr secao, uint inicio);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr para, int x, int y, int largura, int altura, IntPtr de, int x1, int y1, int modo);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
}

public static partial class Roteiro
{
    static Passo Bal(int cara, string gesto = "balanca") { return new Passo { Pose = Estado.Mania, Gesto = gesto, Cara = cara }; }

    public static readonly Dictionary<string, Rolagem> Rolagens = new Dictionary<string, Rolagem>
    {
        // Solta um jato em cada mão, para se equilibrar.
        { "Homem de Ferro", new Rolagem { Abala = Bal(Personagem.Bravo), Segue = new Passo { Pose = Estado.Mania, Gesto = "firma", Cara = Personagem.Normal, Fundo = (t, s) => { foreach (int x in new[] { 80, 172 }) t.Brilho(x, 242, 20 + Math.Sin(s * 30 + x) * 4, "#6FE4FF"); } },
            Falas = new[] { "Epa! Quem mexeu no chão? Eu não assinei isso!", "Tá tranquilo. Estabilizador. De nada, aliás." } } },
        { "Capitão América", new Rolagem { Abala = Bal(Personagem.Bravo), Segue = new Passo { Pose = Estado.Mania, Gesto = "escudo", Cara = Personagem.Bravo, Fundo = NoEscudo },
            Falas = new[] { "Segurem-se! O bonde andou, filho!", "No meu tempo, página se virava com o dedo. Molhado." } } },
        { "Thor", new Rolagem { Abala = Bal(Personagem.Encantado), Segue = Bal(Personagem.Feliz, "surfa"),
            Falas = new[] { "O CHÃO GALOPA! UPA! UPA, BICHO!", "QUE FERA É ESSA?! ...Tem nome? QUERO UMA!" } } },
        { "Leon", new Rolagem { Abala = Bal(Personagem.Bravo, "firma"), Segue = Bal(Personagem.Bravo, "agarra"),
            Falas = new[] { "Maravilha. Agora até o chão foge de mim.", "Tranquilo. Já andei em elevador pior." } } },
        { "Johnny Silverhand", new Rolagem { Abala = Bal(Personagem.Bravo), Segue = new Passo { Pose = Estado.Mania, Gesto = "toca", Cara = Personagem.Sapeca, Objeto = Personagem.Guitarra },
            Falas = new[] { "Palco que anda! Até que enfim gastaram dinheiro.", "Rola mais, mané! Eu não caio, eu surfo!" } } },
        { "Harry Potter", new Rolagem { Abala = Bal(Personagem.Susto), Segue = Bal(Personagem.Surpreso, "firma"),
            Falas = new[] { "Caramba! É igual às escadas da escola!", "Não olha pra baixo. Não olha... Putz. Olhei." } } },
        { "Meliodas", new Rolagem { Abala = Bal(Personagem.Normal, "umpe"), Segue = Bal(Personagem.Feliz, "umpe"),
            Falas = new[] { "Opa! Igualzinho à taverna quando o chão dá na telha!", "Num pé só, ó! Hehe. ...Opa." } } },
        // O Infinito: o chão corre embaixo, e ele nem encosta.
        { "Satoru Gojo", new Rolagem { Abala = new Passo { Pose = Estado.Voando, Cara = Personagem.Normal }, Segue = new Passo { Pose = Estado.Voando, Cara = Personagem.Sapeca },
            Falas = new[] { "Rola aí, vai. Nem tô encostando mesmo~", "O chão se esforça tanto... Tadinho." } } },
        { "Mahito", new Rolagem { Abala = Bal(Personagem.Encantado), Segue = Bal(Personagem.Encantado, "gelatina"),
            Falas = new[] { "Ué, o chão é vivo? Oi, chão! Quer brincar?", "Se eu amolecer o joelho... ó! Hihi! Gruda!" } } },
        { "Sam", new Rolagem { Abala = Bal(Personagem.Normal, "firma"), Segue = new Passo { Pose = Estado.Mania, Gesto = "senta", Cara = Personagem.Sapeca, Fundo = (t, s) => Almofada(t, 0) },
            Falas = new[] { "Ai, é, aqui você rola. Eu ia sentar bem agora.", "Tá, eu lembro: desce, sobe e volta. Viu?" } } },
        { "Billie Eilish", new Rolagem { Abala = Bal(Personagem.Normal), Segue = Bal(Personagem.Fechado, "senta"),
            Falas = new[] { "Tá. Eu sento, então.", "O chão tem pressa. Eu não." } } },
        { "Tony Stark", new Rolagem { Abala = Bal(Personagem.Susto), Segue = Bal(Personagem.Sapeca, "surfa"),
            Falas = new[] { "Opa, opa, opa! Tá. Sola magnética. Pra ontem.", "Sem jato, sem freio, só cafeína. Vai dar certo." } } },
        { "Ashley", new Rolagem { Abala = Bal(Personagem.Susto, "assusta"), Segue = Bal(Personagem.Susto, "agarra"),
            Falas = new[] { "LEEEON! O CHÃO TÁ ANDANDO!", "Não solto! Pode rolar! NÃO SOLTO!" } } },
        { "Olivia Rodrigo", new Rolagem { Abala = Bal(Personagem.Susto), Segue = new Passo { Pose = Estado.Mania, Gesto = "canta", Cara = Personagem.Encantado, Objeto = Personagem.Megafone },
            Falas = new[] { "Ninguém me falou que o palco ANDAVA!", "Tô ótima! Faz parte do show! NÃO FAZ!" } } },
        { "1155 do ET", new Rolagem { Abala = Bal(Personagem.Susto), Segue = Bal(Personagem.Surpreso, "bone"),
            Falas = new[] { "Deu gap no chão! DEU GAP NO CHÃO!", "Rolagem a quinze FPS. Eu senti cada um deles." } } },
        { "Ana Jords", new Rolagem { Abala = Bal(Personagem.Surpreso), Segue = Bal(Personagem.Normal, "firma"),
            Falas = new[] { "Rolando a tela sem parar? Dopamina barata, né?", "Já passaram quarenta posts, tá? Eu contei daqui." } } },
    };
}
