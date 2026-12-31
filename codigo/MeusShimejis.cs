using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

// Nome que o Windows mostra no Gerenciador de Tarefas e nas propriedades.
[assembly: AssemblyTitle("Meus Shimejis"), AssemblyProduct("Meus Shimejis")]

public class MeusShimejis : Window
{
    static readonly string Pasta = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string ArquivoSites = System.IO.Path.Combine(Pasta, "sites.txt");
    static readonly string ArquivoVistas = System.IO.Path.Combine(Pasta, "vistas.txt");
    static readonly string ArquivoPreferencias = System.IO.Path.Combine(Pasta, "preferencias.txt");
    const string SitesPadrao = "# Um site por linha. Durante o foco, a aba com um destes sites é fechada.\r\n# Dá para bloquear só uma parte: youtube.com/shorts deixa as aulas do YouTube livres.\r\n" +
        "instagram.com\r\nfacebook.com\r\ntiktok.com\r\nkwai.com\r\nx.com\r\ntwitter.com\r\nreddit.com\r\nyoutube.com/shorts\r\n";

    Personagem personagem = Personagem.Todos[0];
    Boneco boneco, par; // o par é a companhia que aparece em algumas cenas
    readonly Grid tudo = new Grid();
    readonly TextBlock fala = new TextBlock { FontFamily = new FontFamily("Segoe UI"), FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)) };
    readonly Border balao = new Border { Background = new SolidColorBrush(Color.FromArgb(0xB8, 0x1C, 0x1E, 0x26)), CornerRadius = new CornerRadius(10), Padding = new Thickness(9, 2, 9, 3), IsHitTestVisible = false,
        HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom };
    string[] linhas = { "" }; // a fala, uma linha por vez
    DateTime falaDesde;

    static readonly Dictionary<string, double> Tamanhos = new Dictionary<string, double> { { "Pequeno", 0.4 }, { "Médio", 0.55 }, { "Grande", 0.75 } };
    string tamanho = "Pequeno";
    readonly Window telaDoGolpe = JanelaTransparente(new Window());
    readonly Alcance golpe = new Alcance(); // raio ou objeto que ele atira na aba
    Point aba; // onde fica o X dela
    double alcance, rumo;

    readonly DispatcherTimer quadros = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
    // Pomodoro: foco, pausa curta e, a cada tantas rodadas, a pausa longa. Pausa zero é só foco.
    int minutos = 50, pausa = 10, longa = 20, rodadas = 4, feitas;
    bool descanso, emendar = true;
    TimeSpan resta;
    DateTime? fim;
    volatile bool focando;
    volatile bool atualizar = true; // no menu: Atualizar sozinho
    static bool renascer;

    readonly bool[] apertadas = new bool[256];
    readonly Random sorte = new Random();
    DateTime ultimaTecla, ultimoMouse, toqueE, toqueD, bravoAte, falaAte, piscaEm, ultimoCoracao, humorAte, tontoAte;
    Point cursorAntes;
    double alvoE = 108, alvoD = 146;
    bool atirando;

    // Passeio: anda, senta, escala, pula e cai quando a pessoa não está em foco.
    bool passear = true, querEscalar, perseguindo, festa, heroi;
    int focosHoje, pulosHoje, caraFala, qualDia; // focos e pausas puladas do dia; o rosto enquanto fala disso
    DateTime dia, comemoraEm = DateTime.MaxValue, proximoBocejo, proximaFrase = DateTime.Now.AddSeconds(30), caraAte, trocaVisual = DateTime.Now.AddSeconds(20), trocaForma;
    string dizNoFim; // a fala do último passo da cena
    Queue<string> frases = new Queue<string>();
    int humor, cutucadas, noPasso, qualQueda, quiques;
    double topo; // o ponto mais alto desde que foi jogado
    Passo[] cena;
    double tempoPasso;
    Point destino; // para onde está voando
    Estado estado = Estado.Caindo;
    double rapidez; // velocidade no chão, com sinal: arranca e freia aos poucos
    double tombo; // a batida mais forte desta queda; zero se ainda não bateu
    Rect piso0; // área de trabalho do monitor em que ele está
    double xAntes = double.NaN;
    bool jogado, flutuando; // quem voa, ao ser solto no ar, paira antes de bater no chão
    double faltaNoEstado, balanco; // segundos; graus
    int lado = -1;
    Vector veloc, velocCursor; // por segundo, na medida da janela
    DateTime quadroAntes = DateTime.Now, atentoAte;
    ContextMenu menu;
    // As janelas abertas, da mais à frente para a de trás. Serve: dá para ficar em cima dela.
    class Janela { public IntPtr H; public Rect R; public bool Serve, Parte; }
    // Caixas, painéis e botões largos dentro da janela da frente também são piso. Só a posição é lida, nunca o texto.
    class Pedaco { public IntPtr Id, Dona; public Rect R; public AutomationElement Parte; }
    volatile Pedaco[] pedacos = new Pedaco[0];
    volatile bool querPedacos, sobrePedaco;
    readonly Seguidor seguidor = new Seguidor(); // só o do principal trabalha
    IntPtr noPedaco; // o pedaço que está sendo acompanhado
    Vector noPedacoEm; double pedacoAntes, passouAgora; // onde ele aparece na janela; a última altura medida
    bool rolou; DateTime falaRolagem;
    long donaDosPedacos, janelaParaLer;
    List<Janela> janelas = new List<Janela>();
    DateTime olharJanelas;
    IntPtr pouso; // janela para onde está voando
    double ondePousa; // distância da borda esquerda dela
    IntPtr janelaPiso; // janela em cima da qual ele está; zero é o chão
    Rect pisoAntes, tela;
    bool telaCheia; // vídeo, jogo ou apresentação ocupando o monitor
    static readonly uint EsteProcesso = (uint)Process.GetCurrentProcess().Id;

    bool segurando, arrastando, cliqueNoRelogio;
    Point cursorInicio, janelaInicio, cliqueInicio; // o último é o ponto clicado, dentro da janela
    DateTime pegoEm, viradaEm, sacodeAte;
    int viradas, sentido, demoras, qualPegada;
    DateTime inicioClique;

    [STAThread]
    static void Main(string[] a)
    {
        if (Instalar.Garantir()) return; // cópia baixada solta: instala sem janela e abre a instalada
        bool meu;
        var trava = new Mutex(true, "MeusShimejis", out meu);
        if (a.Length > 0 && a[0] == "--trocar") herdado = a.Skip(1).ToArray();
        if (!meu && herdado == null) return; // já há um aberto
        // Janela pequena e transparente gasta menos sem a placa de vídeo.
        RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        var janela = new MeusShimejis();
        // Troca de versão: a antiga só fecha depois que esta já está desenhada no lugar dela.
        if (herdado != null) janela.ContentRendered += delegate
        {
            janela.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                Troca.Set();
                try { meu = meu || trava.WaitOne(TimeSpan.FromSeconds(15)); } catch (AbandonedMutexException) { meu = true; }
                if (!meu) Application.Current.Shutdown(); // a antiga desistiu de esperar e continuou
            }));
        };
        new Application().Run(janela);
        if (meu) trava.ReleaseMutex();
    }

    static string[] herdado; // na troca de versão: esquerda, alto e lado de cada um que estava na tela
    static readonly EventWaitHandle Troca = new EventWaitHandle(false, EventResetMode.AutoReset, "MeusShimejisTroca"); // a nova avisa que já apareceu

    void Herdar(int vez)
    {
        int x, y, l;
        if (herdado == null || vez * 3 + 2 >= herdado.Length || !int.TryParse(herdado[vez * 3], out x) || !int.TryParse(herdado[vez * 3 + 1], out y) || !int.TryParse(herdado[vez * 3 + 2], out l)) return;
        Left = x; Top = y; lado = l < 0 ? -1 : 1;
    }

    // Companhia: até dois bonecos que só passeiam. Relógio, sites e preferências ficam com o principal, que é o dono deles.
    const int MaximoDeAmigos = 2;
    readonly MeusShimejis dono;
    volatile MeusShimejis[] amigos = new MeusShimejis[0];
    string[] nomesSalvos = new string[0];

    MeusShimejis[] Turma { get { MeusShimejis d = dono ?? this; return new[] { d }.Concat(d.amigos).ToArray(); } }

    Personagem Quem { get { return personagem.Pessoa; } } // com ou sem a armadura, é a mesma pessoa

    // Pode ser alguém que já está na tela: é o mesmo, de outro universo.
    void Acompanhar(Personagem p)
    {
        if (amigos.Length == MaximoDeAmigos) return;
        var novo = new MeusShimejis(this, p);
        amigos = amigos.Concat(new[] { novo }).ToArray();
        novo.Show();
        Salvar();
    }

    void Dispensar(MeusShimejis quem) { amigos = amigos.Where(q => q != quem).ToArray(); quem.Close(); Salvar(); }

    // Os trios guardados no menu. Cada um é a lista de nomes, na ordem dos personagens.
    const int MaximoDeTrios = 5;
    List<string> trios = new List<string>();
    static string NomeDoTrio(IEnumerable<Personagem> quem) { return string.Join(";", quem.Select(p => p.Pessoa).OrderBy(p => Array.IndexOf(Personagem.Pessoas, p)).Select(p => p.Nome)); }
    static IEnumerable<Personagem> Achar(string nomes) { return nomes.Split(';').Select(n => Personagem.Todos.FirstOrDefault(p => p.Nome == n)).Where(p => p != null); }

    void Guardar(string trio)
    {
        if (!trios.Contains(trio) && trios.Count < MaximoDeTrios) { trios.Add(trio); Salvar(); }
    }

    // Quem já está na tela e faz parte do trio fica; os outros dão lugar.
    void ChamarTrio(string trio)
    {
        List<Personagem> falta = Achar(trio).Select(p => p.Pessoa).ToList();
        bool fico = falta.Remove(Quem);
        foreach (MeusShimejis a in amigos) if (!falta.Remove(a.Quem)) Dispensar(a);
        if (!fico) { Vestir(falta[0]); falta.RemoveAt(0); }
        foreach (Personagem p in falta) Acompanhar(p);
        Salvar();
    }

    void Trocar(MeusShimejis quem, Personagem p) { quem.Vestir(p); Salvar(); }

    public MeusShimejis(MeusShimejis dono = null, Personagem quem = null)
    {
        this.dono = dono;
        JanelaTransparente(this);
        Title = "Meus Shimejis";
        balao.Child = fala;
        telaDoGolpe.Content = golpe;
        Content = tudo;
        if (dono == null) { Roteiro.Memoria = ArquivoVistas; LerPreferencias(); }
        else
        {
            personagem = quem; tamanho = dono.tamanho;
            Left = dono.Left + (dono.Left > SystemParameters.WorkArea.Left + 300 ? -200 : 200) * (dono.amigos.Length + 1); Top = dono.Top;
        }
        resta = TimeSpan.FromMinutes(minutos);
        Vestir(personagem);
        if (double.IsNaN(Left)) { Left = SystemParameters.WorkArea.Right - Width - 12; Top = SystemParameters.WorkArea.Bottom - Height; }
        Herdar(dono == null ? 0 : dono.amigos.Length + 1);

        MouseLeftButtonDown += delegate
        {
            cliqueNoRelogio = boneco.Relogio.IsMouseOver; // antes da captura, que esconde o relógio do mouse
            segurando = CaptureMouse(); arrastando = false;
            cursorInicio = Cursor_(); janelaInicio = new Point(Left, Top); cliqueInicio = Mouse.GetPosition(this); inicioClique = DateTime.Now;
        };
        MouseLeftButtonUp += delegate
        {
            if (segurando && !arrastando && cliqueNoRelogio) Alternar();
            else if (segurando && !arrastando && DateTime.Now - inicioClique < TimeSpan.FromMilliseconds(250)) Cutucar();
            if (arrastando)
            {
                if (estado == Estado.Arrastado) { estado = Estado.Caindo; jogado = true; tombo = tempoPasso = quiques = 0; topo = double.MaxValue; veloc = new Vector(Prender(velocCursor.X, 1200), Prender(velocCursor.Y, 1200)); } // dá para arremessar
                Salvar();
            }
            segurando = false; ReleaseMouseCapture();
        };
        LostMouseCapture += delegate { segurando = false; if (estado == Estado.Arrastado) estado = Estado.Caindo; };
        MouseWheel += (s, e) => { if (fim == null && boneco.Relogio.IsMouseOver) MudarTempo(Math.Max(5, Math.Min(180, minutos + Math.Sign(e.Delta) * 5))); };
        MouseRightButtonUp += delegate { AbrirMenu(); };

        Loaded += delegate
        {
            quadros.Tick += delegate { if (encontro == null || vez == 0) Quadro(); }; // no encontro, quem conduz desenha todos
            quadros.Start();
            if (dono != null) return;
            new Thread(Vigiar) { IsBackground = true }.Start();
            new Thread(LerPedacos) { IsBackground = true }.Start();
            new Thread(seguidor.Rodar) { IsBackground = true }.Start();
            new Thread(() => Atualizacao.Vigiar(() => atualizar)) { IsBackground = true }.Start();
            if (herdado == null) Falar("Clique em mim! Para estudar: botão direito, Começar foco.", 9);
            foreach (Personagem salvo in Achar(string.Join(";", nomesSalvos)).ToArray()) Acompanhar(salvo);
            herdado = new string[0]; // quem entrar depois aparece no lugar de sempre
        };
        Closed += delegate
        {
            if (dono == null) { Application.Current.Shutdown(); return; }
            if (encontro != null) Separar();
            quadros.Stop(); telaDoGolpe.Close();
        };
    }

    static Window JanelaTransparente(Window j)
    {
        j.WindowStyle = WindowStyle.None; j.AllowsTransparency = true; j.Background = Brushes.Transparent;
        j.Topmost = true; j.ShowInTaskbar = false; j.ShowActivated = false; j.ResizeMode = ResizeMode.NoResize;
        // Sem isto, tocar no boneco tiraria o teclado do programa em que a pessoa está escrevendo.
        j.SourceInitialized += delegate
        {
            IntPtr h = new WindowInteropHelper(j).Handle;
            int atravessaClique = j is MeusShimejis ? 0 : WS_EX_TRANSPARENT;
            SetWindowLong(h, GWL_EXSTYLE, GetWindowLong(h, GWL_EXSTYLE) | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | atravessaClique);
        };
        return j;
    }

    public void Vestir(Personagem p)
    {
        if (encontro != null) Separar();
        if (boneco == null || personagem != p) trocaForma = DateTime.Now.AddMinutes(p.Armadura != null ? 18 + sorte.Next(11) : 12 + sorte.Next(9)); // fica mais tempo como Tony
        personagem = p;
        Point pes = boneco == null ? new Point(double.NaN, 0) : Pes;
        boneco = new Boneco(p, Escala) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, LayoutTransform = new ScaleTransform(Escala, Escala) };
        golpe.Quem = p; humor = p.Humores[0];
        par = p.Companhia == null ? null : new Boneco(Array.Find(Personagem.Todos, q => q.Nome == p.Companhia), Escala) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, LayoutTransform = new ScaleTransform(Escala, Escala), Opacity = 0, IsHitTestVisible = false };
        if (estado == Estado.Cena) Mudar(Estado.Parado, 2);
        golpe.RenderTransform = new ScaleTransform(Escala, Escala);
        tudo.Children.Clear(); if (par != null) tudo.Children.Add(par); tudo.Children.Add(boneco); tudo.Children.Add(balao);
        Width = Math.Max(200, (Boneco.Largura + Boneco.Folga) * Escala); Height = Boneco.Altura * Escala + 40; // o balão não encolhe junto, para dar para ler
        if (!double.IsNaN(pes.X)) { Pes = pes; if (estado == Estado.Mesa) Caber(); }
        Quadro();
    }

    double Escala { get { return Tamanhos[tamanho]; } }

    // Ponto entre os pés: é por ele que o boneco anda.
    Point Pes
    {
        get { return new Point(Left + Width - (Boneco.Largura - Boneco.Meio) * Escala, Top + Height - (Boneco.Altura - Boneco.Chao) * Escala); }
        set { Left = value.X - Width + (Boneco.Largura - Boneco.Meio) * Escala; Top = value.Y - Height + (Boneco.Altura - Boneco.Chao) * Escala; }
    }

    // ---------- animação ----------

    void Quadro()
    {
        DateTime agora = DateTime.Now;
        if (renascer) { if (dono == null) PassarAVez(agora); return; } // parados, para a nova aparecer no mesmo lugar
        double passou = Math.Min(0.1, (agora - quadroAntes).TotalSeconds), t = agora.TimeOfDay.TotalSeconds;
        quadroAntes = agora;

        Point cursor = Cursor_();
        Vector andou = cursor - cursorAntes;
        cursorAntes = cursor;
        if (andou.Length > 2) ultimoMouse = agora;
        if (passou > 0) velocCursor += (DaTela(andou) / passou - velocCursor) * 0.4;

        MoverSegurando(cursor);
        bool carinho = segurando && !arrastando && !cliqueNoRelogio && agora - inicioClique > TimeSpan.FromMilliseconds(250);
        if (carinho && agora - ultimoCoracao > TimeSpan.FromMilliseconds(700)) { ultimoCoracao = agora; SoltarCoracao(); }
        // Com o mouse em cima, ele para e espera; a gracinha termina antes.
        if (IsMouseOver && estado != Estado.Acenando && estado != Estado.Mania && estado != Estado.Vergonha && estado != Estado.Cena) atentoAte = agora.AddSeconds(1.5);
        bool atencao = agora < atentoAte || agora < falaAte || carinho || menu != null && menu.IsOpen;
        passouAgora = passou;
        if (IsLoaded) Passear(passou, atencao);
        if (dono == null && IsLoaded) Seguir();

        if (estado == Estado.Mesa) OlharTeclas(agora);
        bool noMouse = agora - ultimoMouse < TimeSpan.FromMilliseconds(500) && agora - ultimaTecla > TimeSpan.FromMilliseconds(700);
        double xMouse = 66 + (noMouse && andou.Length > 2 ? Math.Sign(andou.X) * 3 : 0);
        var maoE = noMouse ? new Point(xMouse, 275) : new Point(alvoE, agora < toqueE ? 282 : 272);
        // Atirando: leva o braço para trás e solta.
        var maoD = atirando ? alcance <= 0.1 && rumo > 0 ? new Point(186, 214) : new Point(100, 226) : new Point(alvoD, agora < toqueD ? 282 : 272);

        bool bravo = agora < bravoAte;
        if (agora > piscaEm.AddMilliseconds(130)) piscaEm = agora.AddMilliseconds(sorte.Next(2000, 6000));
        if (agora > humorAte) { humorAte = agora.AddSeconds(3 + sorte.NextDouble() * 6); humor = personagem.Humores[sorte.Next(personagem.Humores.Length)]; }
        if (estado == Estado.Arrastado) Segurado(agora);
        Point pes = Pes;
        double avancou = double.IsNaN(xAntes) ? 0 : Math.Abs(pes.X - xAntes) / Escala;
        xAntes = pes.X;
        bool noAr = estado == Estado.Caindo || estado == Estado.Voando;
        Passo passo = encontro != null ? encontro.De(vez) : estado == Estado.Cena ? cena[noPasso] : estado == Estado.Rolando ? tempoPasso < 0.8 ? Roteiro.Rolagens[personagem.Nome].Abala : Roteiro.Rolagens[personagem.Nome].Segue : estado == Estado.Caindo && jogado ? Reacao.NoAr : null;
        int cara = passo != null ? passo.Cara : Cara(bravo, carinho, agora);

        bool andando = estado == Estado.Andando || estado == Estado.Correndo || estado == Estado.Engatinhando || estado == Estado.Voando || estado == Estado.Escalando || estado == Estado.Caindo || estado == Estado.Cena;
        Vector v = !IsLoaded || andando || estado == Estado.Dormindo ? new Vector() : cursor - boneco.PointToScreen(new Point(Boneco.Meio, 160));
        if (reuniao == null && (estado == Estado.Parado || estado == Estado.Acenando) && Math.Abs(v.X) > 160) lado = Math.Sign(v.X); // vira para ver o mouse
        boneco.Andou = passo != null && avancou < 0.05 ? (double?)null : avancou;
        boneco.Sacudido = agora < sacodeAte;
        boneco.Queda = estado == Estado.Arrastado ? velocCursor : encontro == null && estado == Estado.Caindo ? veloc : new Vector(0, 1000);
        double giro = encontro == null && passo != null && passo.Rola != null ? passo.Rola(tempoPasso) % 360 : 0;
        if (encontro == null) boneco.RenderTransform = giro == 0 ? Transform.Identity : new MatrixTransform(new RotateTransform(giro * lado, Boneco.Meio * Escala, 205 * Escala).Value * new Matrix(1, 0, 0, 1, 0, -20 * Escala * (1 - Math.Cos(giro * Math.PI / 180)))); // de cabeça para baixo, sobe para não entrar no chão
        boneco.Voo = boneco.RenderTransform.Value.IsIdentity ? (encontro != null ? meio.Y - pes.Y : noAr ? ChaoAbaixo(pes, piso0) - pes.Y : 0) / Escala : double.PositiveInfinity;
        boneco.Passo = passo; boneco.NoPasso = encontro != null ? encontro.Tempo : tempoPasso; boneco.Atirando = atirando && personagem.Volta;
        boneco.Posar(passo != null ? passo.Pose : estado == Estado.Sentado && janelaPiso != IntPtr.Zero ? Estado.Beirada : estado, t, passou, lado, balanco, maoE, maoD,
            Mirar(agora, v), cara, bravo ? Math.Sin(t * 22) * 6 : 0, xMouse);
        MostrarPar(passo, t, passou);
        if (dono != null) tudo.Visibility = dono.focando ? Visibility.Hidden : Visibility.Visible; // no foco, a companhia não distrai
        tudo.Opacity = telaCheia ? 0 : 1; // passeando, some para não atrapalhar o filme
        MoverGolpe();
        MostrarFala(agora);
        AtualizarRelogio(agora);

        // Parado, 12 quadros por segundo bastam e gastam bem menos.
        bool ativo = segurando || noPedaco != IntPtr.Zero || atirando || boneco.Mexendo || bravo || andando || estado == Estado.Caiu
            || estado == Estado.Cena || estado == Estado.Rolando || estado == Estado.Heroi || estado == Estado.Mania || estado == Estado.Vergonha || estado == Estado.Acenando
            || estado == Estado.Mesa && (agora - ultimaTecla < TimeSpan.FromSeconds(1) || agora - ultimoMouse < TimeSpan.FromSeconds(1));
        bool sumido = telaCheia && encontro == null || dono != null && dono.focando; // ninguém está vendo: filme em tela cheia ou companhia no foco
        quadros.Interval = TimeSpan.FromMilliseconds(sumido ? 250 : estado == Estado.Rolando || rolou ? 16 : ativo ? 33 : 80);
    }

    Vector devaneio;
    DateTime devaneiaAte;

    // Para onde os olhos vão, de -1 a 1: quem fala, o caminho, o livro, quem passa, o mouse ou lugar nenhum.
    Vector Mirar(DateTime agora, Vector mouse)
    {
        if (encontro != null) return Ver(roda[encontro.Alvo(vez)]);
        switch (estado)
        {
            case Estado.Andando: case Estado.Correndo: return new Vector(lado * 0.8, 0.1);
            case Estado.Engatinhando: return new Vector(lado * 0.8, 0.4);
            case Estado.Voando: case Estado.Caindo: return new Vector(Prender(veloc.X / 300, 0.9), Prender(veloc.Y / 400, 0.9));
            case Estado.Escalando: return new Vector(lado * 0.3, -1);
            case Estado.Arrastado: return (agora - pegoEm).TotalSeconds < 1.4 ? new Vector((Preso.Onde.X - Boneco.Meio) / 80 * -lado, -0.6) : new Vector(); // vê quem puxou e depois encara você
            case Estado.Cena: return new Vector(cena[noPasso].Anda > 0 ? lado * 0.8 : 0, 0);
            case Estado.Lendo: return new Vector(lado * (0.2 + agora.TimeOfDay.TotalSeconds * 0.5 % 1 * 0.6), 0.9); // linha por linha
            case Estado.Mesa: if (agora - ultimaTecla < TimeSpan.FromSeconds(1)) return new Vector(lado * 0.4, 0.8); break;
        }
        MeusShimejis passa = Turma.FirstOrDefault(q => q != this && q.Visibility == Visibility.Visible && (q.estado == Estado.Andando || q.estado == Estado.Correndo || q.estado == Estado.Voando || q.estado == Estado.Arrastado) && (q.Pes - Pes).Length < 300 * Escala);
        if (passa != null) return Ver(passa);
        if (agora - ultimoMouse < TimeSpan.FromSeconds(3)) return new Vector(Prender(mouse.X / 160, 1), Prender(mouse.Y / 120, 1));
        if (agora > devaneiaAte) { devaneiaAte = agora.AddSeconds(personagem.Demora * (0.4 + sorte.NextDouble() * 1.2)); Rect r = personagem.Olhada; devaneio = new Vector(r.X + sorte.NextDouble() * r.Width, r.Y + sorte.NextDouble() * r.Height); }
        return devaneio;
    }

    Vector Ver(MeusShimejis outro)
    {
        Vector d = (outro.Pes - Pes) / Escala;
        return new Vector(Prender(d.X / 90, 1), Prender((d.Y - (outro.personagem.Alto - personagem.Alto) * 90) / 90, 1));
    }

    // A companhia entra correndo por trás e some no fim da cena.
    void MostrarPar(Passo passo, double t, double passou)
    {
        if (par == null) return;
        bool junto = passo != null && passo.Par != null;
        par.Opacity += ((junto ? 1 : 0) - par.Opacity) * Math.Min(1, passou * 6);
        par.Visibility = par.Opacity > 0.03 ? Visibility.Visible : Visibility.Hidden;
        if (par.Visibility != Visibility.Visible) return;
        par.RenderTransform = new TranslateTransform((94 + (1 - par.Opacity) * 45) * Escala, 0);
        par.Posar(junto ? passo.Par.Value : Estado.Parado, t + 0.4, passou, -1, 0, new Point(), new Point(), new Vector(), junto ? passo.CaraPar : Personagem.Feliz, 0, 0);
    }

    void Encenar()
    {
        lado = -1;
        Passo[] qual = Roteiro.Seguinte(personagem);
        bool presente = Turma.Any(q => q.personagem.Nome == personagem.Companhia); // com ela já na tela, apareceriam duas
        for (int i = 0; presente && i < 9 && qual.Any(p => p.Par != null); i++) qual = Roteiro.Seguinte(personagem);
        Interpretar(qual, null);
    }

    void Interpretar(Passo[] qual, string fala)
    {
        cena = qual; dizNoFim = fala; noPasso = -1;
        ProximoPasso();
    }

    // O dia de quem estuda vira às 5 da manhã, para a madrugada contar na véspera.
    void VerDia(DateTime agora)
    {
        DateTime hoje = agora.AddHours(-5).Date;
        if (hoje != dia) { dia = hoje; focosHoje = pulosHoje = 0; }
    }

    static bool Tarde(DateTime agora) { return agora.Hour >= 23 || agora.Hour < 5; }

    void ContarFoco(DateTime agora)
    {
        VerDia(agora);
        if (++focosHoje % 3 == 0) comemoraEm = agora.AddSeconds(10); // depois do aviso da pausa
        Salvar();
    }

    // De três em três focos no dia, comemora: com a cena, se estiver livre; na mesinha, só fala.
    void Comemorar(DateTime agora)
    {
        if (agora < comemoraEm) return;
        if (focando) { comemoraEm = DateTime.MaxValue; return; }
        bool mesa = estado == Estado.Mesa;
        if (!mesa && (encontro != null || reuniao != null || segurando || !Convidaveis.Contains(estado))) return; // espera ele ficar livre
        comemoraEm = DateTime.MaxValue; festa = false;
        Dia d = Roteiro.Dias[personagem.Nome];
        string f = string.Format(d.Focos[qualDia++ % d.Focos.Length], focosHoje);
        if (mesa) { Falar(f, 6); caraFala = Personagem.Feliz; caraAte = agora.AddSeconds(6); } else { lado = -1; Interpretar(d.Festa, f); }
    }

    void PularPausa(DateTime agora)
    {
        if (!descanso) return;
        VerDia(agora);
        if (feitas % rodadas == 0) feitas = 0;
        Etapa(false, true, agora);
        Dia d = Roteiro.Dias[personagem.Nome];
        string f = d.Pulou[Math.Min(pulosHoje++, d.Pulou.Length - 1)];
        Falar(f, 5); caraFala = d.CaraPulou; caraAte = agora.AddSeconds(5);
    }

    Queda Reacao { get { return Roteiro.Quedas[personagem.Nome]; } }

    string FalaDaQueda() { return Reacao.Falas[qualQueda++ % Reacao.Falas.Length]; }

    void ProximoPasso()
    {
        if (noPasso >= 0 && cena[noPasso].Gesto == "gelatina") boneco.Bater(-1300); // estica antes de voltar ao normal
        if (++noPasso == cena.Length)
        {
            if (personagem.Outra == null || cena[0] != Roteiro.Trocas[personagem.Nome].Sai) { Mudar(Estado.Parado, 2); return; }
            Vestir(personagem.Outra); (dono ?? this).Salvar();
            Troca f = Roteiro.Trocas[personagem.Nome]; lado = -1; Interpretar(new[] { f.Chega }, f.Chegou[sorte.Next(f.Chegou.Length)]);
            return;
        }
        Mudar(Estado.Cena, 0);
        tempoPasso = 0;
        if (dizNoFim != null && noPasso == cena.Length - 1) Falar(dizNoFim, Cena.Leitura(dizNoFim) + 1);
        if (cena[noPasso].Fala != null) Falar(cena[noPasso].Fala, cena[noPasso].Dura + 0.3);
    }

    // Põe ou tira a armadura. Na mesinha não há espaço para a cena: troca direto.
    void TrocarDeForma()
    {
        if (!Solto) { Vestir(personagem.Outra); (dono ?? this).Salvar(); return; }
        if (encontro != null) Separar();
        Troca f = Roteiro.Trocas[personagem.Nome]; lado = -1; Interpretar(new[] { f.Sai }, f.Saiu[sorte.Next(f.Saiu.Length)]);
    }

    // O humor aparece no rosto: é daqui que vem quase toda a personalidade.
    int Cara(bool bravo, bool carinho, DateTime agora)
    {
        if (bravo) return Personagem.Bravo;
        if (agora < caraAte) return caraFala;
        if (estado == Estado.Arrastado) return agora < sacodeAte ? Preso.CaraSacode : agora > piscaEm ? Personagem.Fechado : demoras > 0 ? Preso.CaraDemora : Preso.Cara;
        if (agora < tontoAte) return Personagem.Tonto;
        if (carinho) return Personagem.Encantado;
        int c = humor;
        switch (estado)
        {
            case Estado.Acenando: case Estado.Vergonha: case Estado.Deitado: return Personagem.Feliz;
            case Estado.Andando: if (c == Personagem.Fechado) c = Personagem.Normal; break; // andando, olha o caminho
            case Estado.Correndo: c = perseguindo ? Personagem.Encantado : Personagem.Feliz; break;
            case Estado.Caindo: return veloc.Y < 0 ? Personagem.Feliz : Personagem.Susto;
            case Estado.Caiu: case Estado.Dormindo: return Personagem.Fechado;
            case Estado.Mania: return personagem.CaraNaMania;
            case Estado.Voando: case Estado.Heroi: c = Personagem.Sapeca; break;
            case Estado.Mesa: case Estado.Lendo: if (c != Personagem.Sapeca) c = Personagem.Normal; break; // concentrado
        }
        return agora > piscaEm ? Personagem.Fechado : c;
    }

    // Um clique rápido: ele responde do jeito dele. Muitos cliques, e fica com vergonha.
    void Cutucar()
    {
        if (encontro != null || reuniao != null) return;
        cutucadas = DateTime.Now < falaAte ? cutucadas + 1 : 1;
        atentoAte = DateTime.Now;
        bool ocupado = estado == Estado.Mesa || estado == Estado.Caindo || estado == Estado.Escalando;
        if (cutucadas % 5 == 2 && !ocupado) { Encenar(); return; }
        Falar(cutucadas > 4 ? "Para, que vergonha!" : Frase(), 4);
        if (!ocupado) Mudar(cutucadas > 4 ? Estado.Vergonha : Estado.Acenando, 3);
    }

    // Uma das frases dele, sem repetir até passarem todas.
    string Frase()
    {
        if (frases.Count == 0 || !personagem.Falas.Contains(frases.Peek())) frases = new Queue<string>(personagem.Falas.OrderBy(f => sorte.Next()));
        return frases.Dequeue();
    }

    // Só olha se há tecla apertada, para mexer a mão, e só na mesa. Nada é guardado nem enviado.
    void OlharTeclas(DateTime agora)
    {
        for (int vk = 8; vk < 223; vk++)
        {
            if (vk >= 160 && vk <= 165) continue; // Shift, Ctrl e Alt já contam em 16 a 18
            short tecla = GetAsyncKeyState(vk); // o último bit pega o toque rápido, que já soltou entre um quadro e outro
            if (tecla != 0 && !apertadas[vk]) Bater(vk, agora);
            apertadas[vk] = (tecla & 0x8000) != 0;
        }
    }

    void Bater(int vk, DateTime agora)
    {
        ultimaTecla = agora;
        int i = "1234567890QWERTYUIOPASDFGHJKL;ZXCVBNM,./".IndexOf((char)vk);
        double x = vk == 32 ? 130 : i >= 0 ? 91 + i % 10 * 7.6 : vk == 13 || vk == 8 ? 163 : 89;
        if (x < Boneco.Meio) { alvoE = x; toqueE = agora.AddMilliseconds(110); }
        else { alvoD = x; toqueD = agora.AddMilliseconds(110); }
    }

    static double Prender(double x, double limite) { return Math.Max(-limite, Math.Min(limite, x)); }

    void MoverSegurando(Point cursor)
    {
        if (!segurando) return;
        Vector d = cursor - cursorInicio;
        if (d.Length > 6 && !arrastando) { arrastando = true; pegoEm = DateTime.Now; demoras = viradas = 0; if (estado != Estado.Mesa) DizerPego(Preso.Pegou); }
        if (!arrastando) return;
        if (encontro != null) Separar();
        if (estado != Estado.Mesa) estado = Estado.Arrastado;
        d = DaTela(d);
        if (estado == Estado.Arrastado) d += (cliqueInicio - Gancho) * Boneco.Suave((DateTime.Now - pegoEm).TotalSeconds / 0.2); // a peça vai para baixo da seta
        Left = janelaInicio.X + d.X; Top = janelaInicio.Y + d.Y;
        janelaPiso = IntPtr.Zero;
    }

    Pegada Preso { get { return Roteiro.Pegadas[personagem.Nome]; } }

    // Onde fica, dentro da janela, a peça por onde ele é puxado.
    Point Gancho { get { Point p = Preso.Onde; return new Point(Width - (Boneco.Largura - (lado > 0 ? 2 * Boneco.Meio - p.X : p.X)) * Escala, Height - (Boneco.Altura - p.Y) * Escala); } }

    void DizerPego(string[] falas) { string f = falas[qualPegada++ % falas.Length]; Falar(f, Cena.Leitura(f) + 1); }

    // Na mão de quem o pegou: sente quando é sacudido e comenta quando ninguém solta.
    void Segurado(DateTime agora)
    {
        double v = Math.Abs(velocCursor.X) > Math.Abs(velocCursor.Y) ? velocCursor.X : velocCursor.Y;
        if (Math.Abs(v) > 600 && Math.Sign(v) != sentido) { viradas = agora - viradaEm < TimeSpan.FromSeconds(0.5) ? viradas + 1 : 1; viradaEm = agora; sentido = Math.Sign(v); }
        if (viradas >= 4) { viradas = 0; if (agora > sacodeAte) DizerPego(Preso.Sacudiu); sacodeAte = agora.AddSeconds(2.2); tontoAte = agora.AddSeconds(3.5); }
        if (demoras < 2 && agora > falaAte && (agora - pegoEm).TotalSeconds > 7 + 12 * demoras) { demoras++; DizerPego(Preso.Demorou); }
    }

    void SoltarCoracao()
    {
        boneco.Coracao.BeginAnimation(Canvas.TopProperty, new DoubleAnimation(100, 55, TimeSpan.FromMilliseconds(680)));
        boneco.Coracao.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(680)));
    }

    void Falar(string texto, double segundos)
    {
        linhas = Linhas(Roteiro.NaVozDe(personagem, texto));
        fala.Text = ""; falaDesde = DateTime.Now; falaAte = falaDesde.AddSeconds(segundos);
    }

    // Cada linha fica na tela pelo tempo que o tamanho dela pede; a última some aos poucos.
    void MostrarFala(DateTime agora)
    {
        balao.Visibility = agora < falaAte ? Visibility.Visible : Visibility.Hidden;
        if (agora >= falaAte) return;
        double dura = (falaAte - falaDesde).TotalSeconds, volta = dura / Math.Max(1, Math.Floor(dura / (Cena.Leitura(string.Join(" ", linhas)) + 1))); // aviso demorado repete desde a primeira linha
        double foi = (agora - falaDesde).TotalSeconds % volta / volta * linhas.Sum(l => l.Length + 8);
        int i = 0; while (i < linhas.Length - 1 && foi >= linhas[i].Length + 8) foi -= linhas[i++].Length + 8;
        balao.Opacity = Math.Min(1, (falaAte - agora).TotalSeconds / 0.35);
        if (fala.Text == linhas[i]) return; // só mexe no lugar do balão quando a linha muda
        fala.Text = linhas[i];
        balao.Margin = new Thickness(); balao.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double cabeca = Width - (Boneco.Largura - Boneco.Meio) * Escala, largo = balao.DesiredSize.Width; // em cima da cabeça, sem sair da janela
        balao.Margin = new Thickness(Math.Max(0, Math.Min(Width - largo, cabeca - largo / 2)), 0, 0, Math.Min(Height - balao.DesiredSize.Height, (Boneco.Altura - Boneco.Chao + Roteiro.Topo(personagem) + 66) * Escala));
    }

    // Reparte a fala em linhas curtas: de preferência na pontuação, e sem deixar uma palavra sozinha.
    public static string[] Linhas(string texto)
    {
        const int Cabe = 28;
        string[] p = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); int n = p.Length;
        if (n == 0) return new[] { "" };
        var custo = new double[n + 1]; var ate = new int[n];
        for (int i = n - 1; i >= 0; i--)
        {
            custo[i] = double.MaxValue;
            for (int j = i + 1; j <= n; j++)
            {
                int tem = p.Skip(i).Take(j - i).Sum(w => w.Length + 1) - 1;
                if (tem > Cabe && j > i + 1) break;
                double c = 30 + Math.Pow(Math.Max(0, Cabe - tem), 2) / 10 + (j == n || ".,!?:;~".IndexOf(p[j - 1][p[j - 1].Length - 1]) >= 0 ? 0 : 25) + custo[j];
                if (c < custo[i]) { custo[i] = c; ate[i] = j; }
            }
        }
        var l = new List<string>();
        for (int i = 0; i < n; i = ate[i]) l.Add(string.Join(" ", p.Skip(i).Take(ate[i] - i)));
        return l.ToArray();
    }

    // ---------- passeio ----------

    const double Gravidade = 1900;
    const double Paira = 42; // altura em que flutua: a sombra ainda aparece
    const double Freio = 6; // quanto maior, mais em cima da hora ele freia

    // A primeira janela embaixo deste ponto, ou o fim da tela.
    double ChaoAbaixo(Point p, Rect area) { return janelas.Where(q => q.Serve && q.R.Top >= p.Y - 1 && AVista(q, p.X)).Select(q => q.R.Top).Concat(new[] { area.Bottom }).Min(); }

    void Passear(double passou, bool atencao)
    {
        balanco += (Prender(velocCursor.X * 0.045, 45) - balanco) * Math.Min(1, passou * 8);
        if (estado == Estado.Arrastado) return;
        if (encontro != null) { if (vez == 0) Conduzir(passou); return; }

        bool livre = dono != null || passear && !focando;
        querPedacos = (livre || amigos.Length > 0 && !focando) && !telaCheia; // a companhia usa a leitura do principal
        if (!livre && !flutuando && estado != Estado.Caindo && estado != Estado.Escalando)
        {
            if (estado != Estado.Mesa) { estado = Estado.Mesa; lado = -1; janelaPiso = IntPtr.Zero; Caber(); }
            telaCheia = false;
            return;
        }
        if (livre && estado == Estado.Mesa) Mudar(Estado.Parado, 3);
        if (!livre && estado == Estado.Escalando) Mudar(Estado.Caindo, 0);

        Point pes = Pes;
        Rect area = piso0 = AreaDeTrabalho(pes);
        VerJanelas(area);
        double beira = 58 * Escala, esquerda = area.Left + beira, direita = area.Right - beira;
        faltaNoEstado -= passou;
        if (reuniao != null) { if (Buscar(area)) return; pes = Pes; }

        if (estado == Estado.Caindo)
        {
            veloc.Y += Gravidade * passou;
            topo = Math.Min(topo, pes.Y);
            if (jogado && veloc.Y > 0) { tempoPasso += passou; if (veloc.Y > Reacao.Teto) veloc = new Vector(veloc.X * Math.Max(0, 1 - passou * 2), Math.Max(Reacao.Teto, veloc.Y - (Gravidade + 3000) * passou)); }
            if (Bateu(area)) return;
            Point novo = pes + veloc * passou;
            if (novo.X < esquerda || novo.X > direita) { novo.X = Math.Max(esquerda, Math.Min(direita, novo.X)); veloc.X = 0; }
            if (jogado && veloc.Y > 0 && personagem.Voo != null)
            {
                double chao = ChaoAbaixo(new Point(novo.X, pes.Y), area);
                if (chao - pes.Y > 30 * Escala && chao - Paira * Escala - pes.Y <= veloc.Y / Freio)
                {
                    destino = new Point(novo.X, chao - Paira * Escala);
                    veloc.Y = Math.Min(veloc.Y, Freio * (chao - pes.Y)); // jogado para baixo já perto do chão, não atravessa
                    if (livre && chao - topo > 90 * Escala) { string f = FalaDaQueda(); Falar(f, Cena.Leitura(f) + 1); }
                    Mudar(Estado.Voando, 4); flutuando = true;
                    return;
                }
            }
            Janela piso = veloc.Y <= 0 || descendo || reuniao != null ? null : janelas.Where(q => q.Serve && pes.Y <= q.R.Top + 1 && novo.Y >= q.R.Top && AVista(q, novo.X)).OrderBy(q => q.R.Top).FirstOrDefault();
            if (piso != null || novo.Y >= area.Bottom)
            {
                janelaPiso = piso != null ? piso.H : IntPtr.Zero;
                if (piso != null) pisoAntes = piso.R;
                novo.Y = piso != null ? piso.R.Top : area.Bottom;
                double velocidade = veloc.Y;
                boneco.Bater(velocidade * (jogado ? Reacao.Amassa : 1));
                bool quica = !heroi && (jogado ? quiques < Reacao.Quiques && velocidade > (quiques == 0 ? 700 : 260) : tombo == 0 && velocidade > 1500);
                Passo[] chegada = jogado && livre && novo.Y - topo > 90 * Escala ? Reacao.Chao : new Passo[0];
                tombo = Math.Max(tombo, velocidade);
                if (quica) { quiques++; veloc = new Vector(veloc.X * 0.45, -velocidade * (jogado ? Reacao.Volta : 0.2)); Pes = novo; return; }
                if (Math.Abs(veloc.X) > 60) lado = Math.Sign(veloc.X);
                veloc = new Vector();
                if (chegada.Length > 0) { heroi = false; Pes = novo; Interpretar(chegada, FalaDaQueda()); return; }
                if (tombo > 1500) tontoAte = DateTime.Now.AddSeconds(1.8);
                if (heroi) { tontoAte = DateTime.Now; Mudar(Estado.Heroi, 1.4); } else Mudar(Estado.Caiu, tombo > 1500 ? 1.1 : 0.22 + tombo / 5000);
                heroi = false;
            }
            Pes = novo;
            return;
        }

        if (estado == Estado.Escalando)
        {
            pes.X = lado < 0 ? esquerda : direita;
            pes.Y -= 75 * Escala * passou;
            Pes = pes;
            if (faltaNoEstado <= 0 || pes.Y - 200 * Escala < area.Top) { veloc = new Vector(-lado * 160, -200); Mudar(Estado.Caindo, 0); lado = -lado; }
            return;
        }

        if (estado == Estado.Voando && flutuando)
        {
            double dt = Math.Min(passou, 0.05); // com passo maior, o freio passaria do ponto
            veloc.X -= veloc.X * 2 * dt;
            veloc.Y += ((destino.Y + Math.Sin(faltaNoEstado * 2.6) * 6 * Escala - pes.Y) * Freio * Freio - 2 * Freio * veloc.Y) * dt;
            pes += veloc * dt;
            pes.X = Math.Max(esquerda, Math.Min(direita, pes.X));
            Pes = pes;
            if (Math.Abs(veloc.X) > 15) lado = Math.Sign(veloc.X);
            if (faltaNoEstado <= 0) { veloc = new Vector(); heroi = PousaDeHeroi; Mudar(Estado.Caindo, 0); }
            return;
        }

        if (estado == Estado.Voando)
        {
            Janela alvo = pouso == IntPtr.Zero ? null : janelas.FirstOrDefault(q => q.H == pouso && q.Serve && AVista(q, q.R.Left + ondePousa));
            if (alvo != null) destino = new Point(alvo.R.Left + ondePousa, alvo.R.Top - 14); // acompanha a janela se ela for movida
            else pouso = IntPtr.Zero;
            Vector falta = destino - pes;
            veloc += (falta / Math.Max(1, falta.Length) * 230 * Escala - veloc) * Math.Min(1, passou * 2.5);
            Pes = pes + (veloc + new Vector(0, Math.Sin(DateTime.Now.TimeOfDay.TotalSeconds * 2.6) * 14 * Escala)) * passou;
            if (Math.Abs(veloc.X) > 15) lado = Math.Sign(veloc.X);
            bool chegou = alvo != null && falta.Length < 30;
            if (chegou) { veloc = new Vector(); Pes = pes = destino; }
            else if (falta.Length < 30) destino = new Point(esquerda + sorte.NextDouble() * (direita - esquerda), area.Top + 200 * Escala + sorte.NextDouble() * (area.Height - 260 * Escala));
            if (chegou || faltaNoEstado <= 0 || atencao && IsMouseOver) { pouso = IntPtr.Zero; veloc.Y = Math.Max(0, veloc.Y); heroi = PousaDeHeroi; Mudar(Estado.Caindo, 0); }
            return;
        }

        // Em cima de uma janela, vai junto quando ela é movida e cai quando ela some.
        if (janelaPiso != IntPtr.Zero)
        {
            Janela piso = janelas.FirstOrDefault(q => q.H == janelaPiso);
            Rect janela;
            if (piso == null || !MedirPiso(piso, area, out janela)) { bool rolando = noPedaco != IntPtr.Zero; Soltar(); descendo = rolando; return; } // com a página rolando, as outras partes também já mudaram de lugar: vai direto ao chão
            piso.R = janela;
            pes = new Point(pes.X + janela.Left - pisoAntes.Left, janela.Top); // somando passinhos na altura, os arredondamentos da tela o tirariam de cima
            pisoAntes = janela;
            if (!AVista(piso, pes.X)) { Soltar(); return; } // saiu da borda ou outra janela cobriu
            esquerda = Math.Max(esquerda, janela.Left + 25 * Escala); direita = Math.Min(direita, janela.Right - 25 * Escala);
        }
        else if (Math.Abs(pes.Y - area.Bottom) > 1) { Soltar(); return; }
        else { rolou = false; noPedaco = IntPtr.Zero; }

        // A parte da janela rolou embaixo dele: perde o equilíbrio, vai junto e se firma.
        if (rolou && reuniao == null && estado != Estado.Cena && estado != Estado.Rolando)
        {
            Mudar(Estado.Rolando, 0); tempoPasso = 0;
            string[] ditas = Roteiro.Rolagens[personagem.Nome].Falas; string f = ditas[sorte.Next(ditas.Length)];
            if (DateTime.Now > falaRolagem && DateTime.Now > falaAte) { falaRolagem = DateTime.Now.AddSeconds(40); Falar(f, Cena.Leitura(f)); }
        }
        if (estado == Estado.Rolando)
        {
            tempoPasso += passou;
            if (rolou) faltaNoEstado = 0.7; else if (faltaNoEstado <= 0) Mudar(Estado.Parado, 2);
            Pes = pes;
            return;
        }

        bool anda = estado == Estado.Andando || estado == Estado.Correndo || estado == Estado.Engatinhando;
        if (atencao && reuniao == null && !perseguindo && (anda || IsMouseOver && (estado == Estado.Sentado || estado == Estado.Deitado || estado == Estado.Lendo || estado == Estado.Dormindo))) Mudar(Estado.Parado, 2);
        if (estado == Estado.Cena)
        {
            pes.X = Math.Max(esquerda, Math.Min(direita, pes.X + lado * cena[noPasso].Anda * Escala * passou));
            tempoPasso += passou;
            if (tempoPasso > cena[noPasso].Dura) ProximoPasso();
            Pes = pes;
            return;
        }
        boneco.Impulso *= Math.Max(0, 1 - passou * 7);
        if (!anda) rapidez = 0;
        if (anda)
        {
            // Arranca, freia antes de parar e, para virar, primeiro perde a velocidade.
            double quer = lado * (estado == Estado.Correndo ? Corrida : estado == Estado.Andando ? personagem.Andar.Ritmo : 55) * Math.Max(0.12, Math.Min(1, faltaNoEstado / 0.4)), pega = (reuniao != null ? 1000 : estado == Estado.Correndo ? 620 : 300) * passou;
            double muda = Prender(quer - rapidez, pega), antes = pes.X;
            rapidez += muda;
            if (Math.Abs(muda) > pega * 0.9) boneco.Impulso += (Math.Sign(muda) * lado - boneco.Impulso) * Math.Min(1, passou * 14);
            pes.X = Math.Max(Math.Min(esquerda, antes), Math.Min(Math.Max(direita, antes), antes + rapidez * Escala * passou));
            if (perseguindo)
            {
                double falta = DaTela(new Vector(cursorAntes.X, 0)).X - pes.X;
                if (Math.Abs(falta) < 30 * Escala) { Mudar(Estado.Acenando, 2.5); perseguindo = false; } // pegou
                else lado = Math.Sign(falta);
            }
            bool fimDaLinha = pes.X <= esquerda && lado < 0 || pes.X >= direita && lado > 0;
            if (fimDaLinha && querEscalar && janelaPiso == IntPtr.Zero) Mudar(Estado.Escalando, 3 + sorte.NextDouble() * 6);
            else if (fimDaLinha && perseguindo) Mudar(Estado.Parado, 2);
            else if (fimDaLinha) lado = -lado;
        }
        Pes = pes;
        if (reuniao == null && Cruzar(area)) return;
        // Levanta mesmo com o balão aberto; no fim do tempo, comemora do jeito dele.
        if (faltaNoEstado <= 0 && (estado == Estado.Caiu || estado == Estado.Heroi)) Mudar(Estado.Parado, 2);
        if (festa && estado == Estado.Parado) { festa = false; Mudar(Estado.Mania, 8); }
        bool sozinho = estado == Estado.Dormindo && DateTime.Now - ultimoMouse > TimeSpan.FromMinutes(2);
        if (faltaNoEstado <= 0 && !atencao && !sozinho && reuniao == null) Decidir(pes, area, esquerda, direita);
    }

    bool PousaDeHeroi { get { return personagem.Voo == "jato" || personagem.Voo == "martelo"; } }

    void Mudar(Estado novo, double segundos) { estado = novo; jogado = flutuando = descendo = false; tombo = quiques = 0; topo = double.MaxValue; faltaNoEstado = segundos; if (novo != Estado.Andando) querEscalar = false; if (novo != Estado.Correndo) perseguindo = false; }
    void Soltar() { janelaPiso = noPedaco = IntPtr.Zero; rolou = false; veloc = new Vector(); Mudar(Estado.Caindo, 0); }

    void Decidir(Point pes, Rect area, double esquerda, double direita)
    {
        if (estado != Estado.Parado) { Mudar(Estado.Parado, 2 + sorte.NextDouble() * 5); return; } // sempre descansa entre uma arte e outra
        if (DateTime.Now - ultimoMouse > TimeSpan.FromMinutes(2)) { Mudar(Estado.Dormindo, 5); return; } // ninguém por perto: cochila até o mouse mexer
        if (personagem.FranjaSolta != null && DateTime.Now > trocaVisual) // o Gojo alterna entre venda, sem nada e óculos
        {
            trocaVisual = DateTime.Now.AddSeconds(30 + sorte.Next(40));
            boneco.Visual = (boneco.Visual + 1 + sorte.Next(2)) % 3;
            Mudar(Estado.Parado, 3.4);
            return;
        }
        if (personagem.Outra != null && DateTime.Now > trocaForma) { TrocarDeForma(); return; }
        if (Tarde(DateTime.Now) && DateTime.Now > proximoBocejo && sorte.Next(4) == 0)
        {
            proximoBocejo = DateTime.Now.AddMinutes(8 + sorte.Next(8));
            Dia d = Roteiro.Dias[personagem.Nome];
            lado = -1; Interpretar(d.Noite, d.Boa[qualDia++ % d.Boa.Length]);
            return;
        }
        if (DateTime.Now > proximoEncontro && sorte.NextDouble() < 0.45 && IrAte(area)) return;
        Rotina rotina = Roteiro.Rotinas[personagem.Nome];
        bool naJanela = janelaPiso != IntPtr.Zero;
        switch (rotina.Sortear(sorte.NextDouble(), naJanela))
        {
            case Gesto.Corre: lado = sorte.Next(2) * 2 - 1; Mudar(Estado.Correndo, 1.5 + sorte.NextDouble() * 2); break;
            case Gesto.Engatinha: lado = sorte.Next(2) * 2 - 1; Mudar(Estado.Engatinhando, 3 + sorte.NextDouble() * 4); break;
            case Gesto.Persegue: Mudar(Estado.Correndo, 8); perseguindo = true; break; // corre atrás do mouse
            case Gesto.Mania: Mudar(Estado.Mania, 5 + sorte.NextDouble() * 4); break;
            case Gesto.Cena: Encenar(); break;
            case Gesto.Senta: Mudar(Estado.Sentado, 8 + sorte.NextDouble() * 10); break;
            case Gesto.Le: Mudar(Estado.Lendo, 10 + sorte.NextDouble() * 10); break;
            case Gesto.Deita: Mudar(Estado.Deitado, 6 + sorte.NextDouble() * 6); break;
            case Gesto.Dorme: Mudar(Estado.Dormindo, 15 + sorte.NextDouble() * 15); DizerSono(rotina); break;
            case Gesto.Voa: Voar(pes, area); break;
            case Gesto.Pula:
                if ((!naJanela || sorte.Next(2) == 0) && Pular(pes, area)) return; // para outra janela
                if (naJanela) { Descer(); break; }
                goto default; // sem janela por perto, anda
            case Gesto.Escala: lado = pes.X < area.Left + area.Width / 2 ? -1 : 1; Mudar(Estado.Andando, 60); querEscalar = true; break;
            default: lado = sorte.Next(2) * 2 - 1; Mudar(Estado.Andando, 2 + sorte.NextDouble() * 5); break;
        }
        if (DateTime.Now > proximaFrase && (estado == Estado.Andando || estado == Estado.Sentado))
        {
            proximaFrase = DateTime.Now.AddSeconds(50 + sorte.Next(70));
            string f = Frase(); Falar(f, Cena.Leitura(f) + 1);
        }
    }

    int qualSono;
    void DizerSono(Rotina rotina)
    {
        string f = rotina.Sono[qualSono++ % rotina.Sono.Length];
        Falar(f, Cena.Leitura(f) + 1);
        caraFala = Personagem.Boceja; caraAte = DateTime.Now.AddSeconds(1.8); // boceja antes de fechar os olhos
    }

    bool descendo; // vai até o chão: sem isso, cairia de volta na janela de onde pulou
    void Descer() { veloc = new Vector(lado * 120, -450); janelaPiso = IntPtr.Zero; Mudar(Estado.Caindo, 0); descendo = true; Pes += new Vector(0, 3); }

    // Quase sempre voa até uma janela e pousa em cima; às vezes, ou sem janela, só dá uma volta.
    void Voar(Point pes, Rect area)
    {
        Janela alvo = null; double x = 0;
        if (sorte.NextDouble() < 0.75) alvo = Escolher(area, janelaPiso, q => true, pes.X + sorte.Next(-500, 500), out x);
        pouso = alvo == null ? IntPtr.Zero : alvo.H;
        ondePousa = alvo == null ? 0 : x - alvo.R.Left;
        janelaPiso = IntPtr.Zero;
        destino = new Point(pes.X + sorte.Next(-300, 300), pes.Y - (150 + sorte.Next(300)));
        veloc = new Vector(0, -120);
        Mudar(Estado.Voando, alvo != null ? 25 : 7 + sorte.NextDouble() * 7);
    }

    // Pula para uma janela próxima, na velocidade certa para passar um pouco da borda e pousar nela.
    bool Pular(Point pes, Rect area)
    {
        double onde;
        Janela alvo = Escolher(area, janelaPiso, q => pes.X > q.R.Left - 350 && pes.X < q.R.Right + 350, pes.X + sorte.Next(-250, 250), out onde);
        if (alvo == null) return false;
        const double folga = 35;
        double sobe = Math.Max(folga, pes.Y - alvo.R.Top + folga), desce = sobe - (pes.Y - alvo.R.Top), tempo = Math.Sqrt(2 * sobe / Gravidade) + Math.Sqrt(2 * desce / Gravidade);
        veloc = new Vector((onde - pes.X) / tempo, -Math.Sqrt(2 * Gravidade * sobe));
        lado = veloc.X < 0 ? -1 : 1;
        janelaPiso = IntPtr.Zero;
        Mudar(Estado.Caindo, 0);
        return true;
    }

    // Sorteia uma janela com um pedaço livre da borda de cima e acha o ponto livre mais perto de onde ele quer ir.
    Janela Escolher(Rect area, IntPtr menos, Func<Janela, bool> vale, double perto, out double x)
    {
        double beira = 58 * Escala;
        foreach (Janela j in janelas.Where(q => q.Serve && q.H != menos && vale(q)).OrderBy(q => sorte.Next()))
        {
            var livres = new List<double>();
            for (double p = Math.Max(area.Left + beira, j.R.Left + 40); p <= Math.Min(area.Right - beira, j.R.Right - 40); p += 20) if (AVista(j, p)) livres.Add(p);
            if (livres.Count == 0) continue;
            x = livres.OrderBy(p => Math.Abs(p - perto)).First();
            return j;
        }
        x = 0;
        return null;
    }

    // A borda de cima da janela aparece neste ponto, sem outra janela na frente.
    bool AVista(Janela j, double x)
    {
        if (x < j.R.Left || x > j.R.Right) return false;
        var ponto = new Point(x, j.R.Top + 3);
        return !janelas.TakeWhile(q => q != j).Any(q => !q.Parte && q.R.Contains(ponto));
    }

    // ---------- encontros ----------

    // A cena nasce de um encontro: eles correm com as próprias pernas, se cruzam e só às vezes param para fazer algo. O primeiro da roda conduz: move e desenha todos no mesmo quadro.
    static DateTime proximoEncontro = DateTime.Now.AddSeconds(8);
    static readonly Estado[] Convidaveis = { Estado.Parado, Estado.Andando, Estado.Correndo, Estado.Engatinhando, Estado.Sentado, Estado.Deitado, Estado.Lendo, Estado.Mania };
    Encontro encontro;
    MeusShimejis[] roda;
    int vez; // o papel dele na cena
    Point meio; // chão, no centro da roda
    IntPtr pisoDaRoda; // janela em cima da qual a cena acontece; zero é o chão da tela
    Window palco; // camada dos efeitos; só quem conduz tem

    bool Solto { get { return dono != null ? !dono.focando : passear && !focando; } }

    // Quem já combinou uma cena e está correndo até o lugar dela.
    class Reuniao { public Cena Cena; public MeusShimejis[] Quem; public double[] Alvo; public Point Centro; public DateTime Ate = DateTime.Now.AddSeconds(30); }
    Reuniao reuniao;
    readonly List<MeusShimejis> perto = new List<MeusShimejis>(); // por quem já passou e de quem ainda não se afastou
    double Corrida { get { return reuniao != null ? 400 : 270; } }

    bool NoChao(Rect area) { return janelaPiso == IntPtr.Zero && Math.Abs(Pes.Y - area.Bottom) <= 1; }
    bool Livre(Rect area) { return Solto && !segurando && encontro == null && reuniao == null && Convidaveis.Contains(estado) && AreaDeTrabalho(Pes) == area; }
    double Borda(Rect area) { return Math.Min(area.Width / 2, 360 * Escala); }

    // Pelo menu: chama até quem está voando ou dormindo. Com três livres, metade das vezes vão só dois.
    bool Reunir()
    {
        foreach (MeusShimejis q in Turma) { if (q.encontro != null) q.Separar(); if (q.reuniao != null) Desistir(q.reuniao); }
        Rect area = AreaDeTrabalho(Pes);
        List<MeusShimejis> livres = Turma.Where(q => q.Solto && !q.segurando && q.AreaDeTrabalho(q.Pes) == area).ToList();
        if (livres.Count == 3 && sorte.Next(2) == 0) livres.RemoveAt(sorte.Next(3));
        if (livres.Count < 2) return false;
        foreach (MeusShimejis q in livres) if (q.estado == Estado.Cena) q.Mudar(Estado.Parado, 1);
        Combinar(livres, area);
        return true;
    }

    // Sorteia a cena e diz a cada um o lugar dele. Até lá, cada um vai com as próprias pernas.
    void Combinar(List<MeusShimejis> livres, Rect area)
    {
        Cena c = Roteiro.Sortear(livres.Select(q => q.personagem).ToArray(), sorte);
        MeusShimejis[] todos = c.Quem.Select(p => { MeusShimejis q = livres.First(x => x.personagem == p); livres.Remove(q); return q; }).ToArray(); // pode haver dois iguais
        double x0 = Math.Max(area.Left + Borda(area), Math.Min(area.Right - Borda(area), todos.Average(q => q.Pes.X)));
        Func<int, double[]> lugares = v => Enumerable.Range(0, todos.Length).Select(i => x0 + v * c.Casa(i) * Escala).ToArray();
        var r = new Reuniao { Cena = c, Quem = todos, Centro = new Point(x0, area.Bottom), Alvo = new[] { lugares(1), lugares(-1) }.OrderBy(l => l.Select((x, i) => Math.Abs(todos[i].Pes.X - x)).Sum()).First() }; // o lado que faz correr menos
        foreach (MeusShimejis q in todos) q.reuniao = r;
    }

    // Corre até o seu lugar; quem chega antes espera olhando. Devolve verdadeiro quando todos se encontraram e a cena começou.
    bool Buscar(Rect area)
    {
        Reuniao r = reuniao;
        double perto = 40 * Escala;
        if (telaCheia || DateTime.Now > r.Ate || r.Quem.Where((q, i) => !Turma.Contains(q) || q.reuniao != r || q.encontro != null || q.segurando || !q.Solto || q.estado == Estado.Cena || q.personagem != r.Cena.Quem[i]).Any()) { Desistir(r); return false; }
        if (r.Quem.Where((q, i) => !q.NoChao(area) || !Convidaveis.Contains(q.estado) || Math.Abs(q.Pes.X - r.Alvo[i]) > perto).Count() == 0) { Juntar(r.Cena, r.Quem, r.Centro); return true; }
        if (estado == Estado.Caindo || estado == Estado.Caiu || estado == Estado.Heroi) return false; // primeiro chega ao chão
        if (estado == Estado.Voando || estado == Estado.Escalando) { pouso = IntPtr.Zero; heroi = estado == Estado.Voando && PousaDeHeroi; Soltar(); return false; }
        double falta = r.Alvo[Array.IndexOf(r.Quem, this)] - Pes.X;
        if (janelaPiso != IntPtr.Zero) { lado = falta < 0 ? -1 : 1; Descer(); return false; }
        if (Math.Abs(falta) < 14 * Escala)
        {
            if (estado != Estado.Parado) Mudar(Estado.Parado, 1);
            faltaNoEstado = 1;
            lado = r.Quem.Where(q => q != this).Average(q => q.Pes.X) < Pes.X ? -1 : 1;
            return false;
        }
        lado = falta < 0 ? -1 : 1;
        if (estado != Estado.Correndo) Mudar(Estado.Correndo, 1);
        perseguindo = false;
        faltaNoEstado = Math.Abs(falta) / (Corrida * Escala); // freia ao chegar
        return false;
    }

    static void Desistir(Reuniao r) { foreach (MeusShimejis q in r.Quem) if (q.reuniao == r) { q.reuniao = null; if (q.estado == Estado.Correndo) q.faltaNoEstado = 0.4; } }

    // Passou por alguém no chão: às vezes os dois param e fazem uma cena; nas outras, cada um segue o seu caminho.
    bool Cruzar(Rect area)
    {
        perto.RemoveAll(q => !Turma.Contains(q) || Math.Abs(q.Pes.X - Pes.X) > 230 * Escala);
        if (perseguindo || rapidez == 0 || !NoChao(area) || !Livre(area)) return false;
        foreach (MeusShimejis q in Turma)
        {
            if (q == this || perto.Contains(q) || !q.NoChao(area) || !q.Livre(area)) continue;
            double falta = q.Pes.X - Pes.X, fecha = (rapidez - q.rapidez) * Math.Sign(falta);
            if (fecha <= 0 || Math.Abs(falta) > (136 + fecha * 0.15) * Escala) continue;
            perto.Add(q); q.perto.Add(this);
            double x = (q.Pes.X + Pes.X) / 2;
            if (DateTime.Now < proximoEncontro || sorte.NextDouble() > 0.6 || x < area.Left + Borda(area) || x > area.Right - Borda(area)) continue;
            var livres = new List<MeusShimejis> { this, q };
            livres.AddRange(Turma.Where(o => o != this && o != q && o.Livre(area) && sorte.Next(2) == 0)); // às vezes o terceiro vê e vem correndo
            Combinar(livres, area);
            return Buscar(area);
        }
        return false;
    }

    // Vê alguém da turma e corre na direção dele; às vezes o outro também vem. Quem está numa janela desce antes.
    bool IrAte(Rect area)
    {
        MeusShimejis q = Turma.Where(o => o != this && o.Livre(area)).OrderBy(o => sorte.Next()).FirstOrDefault();
        if (q == null) return false;
        double falta = q.Pes.X - Pes.X;
        if (janelaPiso != IntPtr.Zero) { lado = falta < 0 ? -1 : 1; Descer(); return true; }
        if (q.janelaPiso != IntPtr.Zero) { q.lado = falta < 0 ? 1 : -1; q.Descer(); Mudar(Estado.Acenando, 2); return true; }
        if (Math.Abs(falta) < 240 * Escala) return false;
        double tempo = Math.Abs(falta) / (Corrida * Escala) + 0.6 + sorte.NextDouble();
        lado = falta < 0 ? -1 : 1; Mudar(Estado.Correndo, tempo);
        if (sorte.Next(2) == 0) { q.lado = -lado; q.Mudar(Estado.Correndo, tempo); }
        return true;
    }

    // Jogado em cima de alguém: pouco antes de encostar, os dois entram numa cena que continua a queda.
    bool Bateu(Rect area)
    {
        if (!jogado || veloc.Y <= 0 || telaCheia || !Solto) return false;
        foreach (MeusShimejis q in Turma)
        {
            Janela piso = q.janelaPiso == IntPtr.Zero ? null : janelas.FirstOrDefault(j => j.H == q.janelaPiso);
            if (q == this || q.encontro != null || q.segurando || !q.Solto || piso == null && Math.Abs(q.Pes.Y - area.Bottom) > 1 || q.estado != Estado.Cena && q.estado != Estado.Acenando && !Convidaveis.Contains(q.estado)) continue;
            double falta = q.Pes.Y - Roteiro.Topo(q.personagem) * Escala - Pes.Y, teto = Reacao.Teto;
            if (falta <= 0) continue;
            double t = veloc.Y >= teto * 0.9 ? falta / veloc.Y : (Math.Sqrt(veloc.Y * veloc.Y + 2 * Gravidade * falta) - veloc.Y) / Gravidade;
            if (t > 0.4 || Math.Abs(Pes.X + veloc.X * t - q.Pes.X) > 70 * Escala || ChaoAbaixo(Pes, area) < q.Pes.Y - 1) continue;
            bool vira = Math.Abs(veloc.X) > 60 ? veloc.X < 0 : Pes.X < q.Pes.X;
            double beira = 230 * Escala;
            MeusShimejis vizinho = Turma.FirstOrDefault(o => o != this && o != q && Math.Abs(o.Pes.Y - q.Pes.Y) < 60 * Escala && Math.Abs(o.Pes.X - q.Pes.X) < beira);
            if (vizinho != null) vira = vizinho.Pes.X > q.Pes.X; // cai do lado em que não há ninguém
            double fimE = piso == null ? area.Left : Math.Max(area.Left, piso.R.Left), fimD = piso == null ? area.Right : Math.Min(area.Right, piso.R.Right);
            if (fimD - q.Pes.X < beira) vira = true; else if (q.Pes.X - fimE < beira) vira = false;
            if (piso != null && (vira ? q.Pes.X - fimE : fimD - q.Pes.X) < beira) continue; // janela estreita: não há onde cair
            Juntar(Roteiro.Bater(q.personagem, personagem, Math.Max(0.12, t), veloc.Y >= teto * 0.9 ? 0 : Gravidade * t * t / 8 / Escala, vira, sorte), new[] { q, this }, new Point(q.Pes.X, piso == null ? area.Bottom : q.Pes.Y), q.janelaPiso);
            return true;
        }
        return false;
    }

    void Juntar(Cena c, MeusShimejis[] todos, Point centro, IntPtr piso = default(IntPtr))
    {
        var e = new Encontro(c, todos.Select(q => (q.Pes - centro) / Escala).ToArray());
        for (int i = 0; i < todos.Length; i++)
        {
            MeusShimejis q = todos[i];
            q.reuniao = null; q.encontro = e; q.roda = todos; q.vez = i; q.meio = centro; q.pisoDaRoda = piso; q.noPasso = -1;
            q.janelaPiso = q.pouso = IntPtr.Zero; q.veloc = new Vector(); q.heroi = false;
            q.Mudar(Estado.Cena, 0);
        }
        Window efeitos = todos[0].palco = JanelaTransparente(new Window { Width = Cenario.Largura * Escala, Height = Cenario.Altura * Escala, Left = centro.X - Cenario.Largura / 2 * Escala, Top = centro.Y - Cenario.Chao * Escala,
            Content = new Cenario(e) { LayoutTransform = new ScaleTransform(Escala, Escala) } });
        efeitos.Show();
        foreach (MeusShimejis q in todos.Reverse()) Subir(q);
        Subir(efeitos);
    }

    void Conduzir(double passou)
    {
        Rect area = AreaDeTrabalho(meio);
        VerJanelas(area); // para saber se um vídeo ocupou a tela
        if (pisoDaRoda != IntPtr.Zero) // a cena vai junto com a janela e acaba se ela sumir
        {
            Janela piso = janelas.FirstOrDefault(q => q.H == pisoDaRoda);
            Rect r;
            if (piso == null || !MedirPiso(piso, area, out r)) { Separar(); return; }
            piso.R = r;
            Vector foi = r.TopLeft - pisoAntes.TopLeft;
            pisoAntes = r;
            foreach (MeusShimejis q in roda) q.meio += foi;
            palco.Left += foi.X; palco.Top += foi.Y;
            if (!AVista(piso, meio.X)) { Separar(); return; }
        }
        if (telaCheia || roda.Any(q => !q.Solto) || !encontro.Andar(passou)) { Separar(); return; }
        bool novo = noPasso != encontro.No;
        noPasso = encontro.No;
        for (int i = 0; i < roda.Length; i++)
        {
            MeusShimejis q = roda[i];
            double giro = encontro.Giro(i);
            q.Pes = meio + encontro.Onde(i) * Escala;
            q.lado = encontro.Lado(i);
            q.boneco.RenderTransform = giro % 360 == 0 ? Transform.Identity : new RotateTransform(giro, Boneco.Meio * Escala, 205 * Escala);
            string dito = novo ? encontro.De(i).Fala : null;
            if (dito == null) continue;
            foreach (MeusShimejis outro in roda) outro.falaAte = DateTime.MinValue; // um fala de cada vez
            q.Falar(dito, Cena.Leitura(dito) + 0.4);
            Subir(q); Subir(palco);
        }
        if (novo || encontro.Agora.Palco != null) ((Cenario)palco.Content).InvalidateVisual();
        for (int i = 1; i < roda.Length; i++) roda[i].Quadro();
    }

    // Fim da cena, ou interrupção: arrastar, trocar, fechar, começar o foco ou abrir um vídeo.
    void Separar()
    {
        roda[0].palco.Close();
        proximoEncontro = DateTime.Now.AddSeconds(12 + sorte.Next(18));
        Janela piso = pisoDaRoda == IntPtr.Zero ? null : roda[0].janelas.FirstOrDefault(j => j.H == pisoDaRoda);
        foreach (MeusShimejis q in roda)
        {
            q.encontro = null;
            q.boneco.RenderTransform = Transform.Identity;
            if (meio.Y - q.Pes.Y > 1) { q.Soltar(); continue; }
            if (piso != null && roda[0].AVista(piso, q.Pes.X)) { q.janelaPiso = piso.H; q.pisoAntes = piso.R; } // fora da beirada, cai
            q.Mudar(Estado.Parado, 2 + sorte.NextDouble() * 3);
        }
    }

    // Passa para a frente das outras janelas do programa, sem tirar o teclado de ninguém.
    static void Subir(Window j) { SetWindowPos(new WindowInteropHelper(j).Handle, IntPtr.Zero, 0, 0, 0, 0, 0x13); }

    // A mesinha e o relógio ficam inteiros dentro da tela.
    void Caber()
    {
        if (!IsLoaded) return;
        Rect a = AreaDeTrabalho(Pes);
        Left = Math.Max(a.Left - Width + Boneco.Largura * Escala, Math.Min(a.Right - Width, Left));
        Top = Math.Max(a.Top - 40, Math.Min(a.Bottom - Height + (Boneco.Altura - 297) * Escala, Top));
    }

    Rect AreaDeTrabalho(Point p)
    {
        Point d = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.Transform(p);
        var m = new MONITORINFO { Tamanho = 40 };
        GetMonitorInfo(MonitorFromPoint(new POINT { X = (int)d.X, Y = (int)d.Y - 5 }, 2), ref m);
        tela = DaTela(m.Tudo);
        return DaTela(m.Trabalho);
    }

    void VerJanelas(Rect area)
    {
        if (DateTime.Now < olharJanelas) return;
        olharJanelas = DateTime.Now.AddMilliseconds(200); // a janela em que ele está é medida a cada quadro
        var novas = new List<Janela>();
        EnumWindows((h, nada) =>
        {
            RECT q; int escondida; uint pid;
            if (!IsWindowVisible(h) || IsIconic(h) || GetWindowTextLength(h) == 0 || (GetWindowLong(h, GWL_EXSTYLE) & (WS_EX_TRANSPARENT | WS_EX_NOACTIVATE)) != 0) return true;
            GetWindowThreadProcessId(h, out pid);
            var classe = new StringBuilder(80);
            GetClassName(h, classe, 80);
            if (pid == EsteProcesso || new[] { "Progman", "WorkerW", "Shell_TrayWnd", "Windows.UI.Core.CoreWindow" }.Contains(classe.ToString())) return true;
            if (DwmGetWindowAttribute(h, 14, out escondida, 4) == 0 && escondida != 0) return true; // aplicativo suspenso ou em outra área de trabalho
            if (DwmGetWindowAttribute(h, 9, out q, 16) != 0) return true;
            Rect r;
            bool serve = Medir(h, area, out r);
            novas.Add(new Janela { H = h, R = DaTela(q), Serve = serve });
            return true;
        }, IntPtr.Zero);
        // Os pedaços entram logo à frente da janela deles: ela não os cobre, mas as que estão por cima sim.
        Interlocked.Exchange(ref janelaParaLer, novas.Count == 0 ? 0 : novas[0].H.ToInt64());
        int dona = novas.FindIndex(q => q.H.ToInt64() == Interlocked.Read(ref (dono ?? this).donaDosPedacos));
        if (dona >= 0 && querPedacos)
            novas.InsertRange(dona, Partes(novas[dona].R.TopLeft, novas[dona].H).Select(p => new Janela { H = p.Key, R = p.Value, Parte = true, Serve = Cabe(p.Value, area) }).ToList());
        janelas = novas;
        sobrePedaco = janelas.Any(q => q.Parte && (q.H == janelaPiso || q.H == pouso));

        IntPtr f = GetForegroundWindow();
        RECT t;
        Janela frente = janelas.FirstOrDefault(q => q.H == f);
        telaCheia = frente != null && !IsZoomed(f) && DwmGetWindowAttribute(f, 9, out t, 16) == 0 && DaTela(t).Contains(tela);
    }

    // As partes da janela da frente. A que está sendo acompanhada vale mais do que a última leitura geral, que pode estar atrasada.
    Dictionary<IntPtr, Rect> Partes(Point canto, IntPtr janela)
    {
        var partes = new Dictionary<IntPtr, Rect>();
        foreach (Pedaco p in (dono ?? this).pedacos) partes[p.Id] = new Rect(DaTela(p.R.TopLeft), DaTela(p.R.BottomRight));
        foreach (Seguidor.Medida m in (dono ?? this).seguidor.Medidas.Where(m => m.Dona == janela && (m.Sumiu || !m.R.Size.IsEmpty && m.R.Width > 0)))
            if (m.Sumiu) partes.Remove(m.Id); else partes[m.Id] = new Rect(canto + DaTela(new Vector(m.R.X, m.R.Y)), (Size)DaTela(new Vector(m.R.Width, m.R.Height)));
        return partes;
    }

    // Dá para ficar em cima se não estiver maximizada, minimizada nem encostada no alto.
    bool Medir(IntPtr h, Rect area, out Rect r)
    {
        RECT q;
        r = Rect.Empty;
        if (!IsWindowVisible(h) || IsIconic(h) || IsZoomed(h) || DwmGetWindowAttribute(h, 9, out q, 16) != 0) return false;
        r = DaTela(q);
        return Cabe(r, area);
    }

    bool Cabe(Rect r, Rect area) { return r.Width > 150 && r.Top - 200 * Escala > area.Top && r.Top < area.Bottom - 30; }

    bool MedirPiso(Janela piso, Rect area, out Rect r)
    {
        rolou = false;
        if (!piso.Parte) { noPedaco = IntPtr.Zero; return Medir(piso.H, area, out r); }
        r = piso.R;
        Seguidor.Medida m = (dono ?? this).seguidor.Medidas.FirstOrDefault(q => q.Id == piso.H);
        if (m == null) { noPedaco = IntPtr.Zero; return piso.Serve; }
        RECT j;
        if (m.Sumiu || DwmGetWindowAttribute(m.Dona, 9, out j, 16) != 0) return false;
        // Vai atrás da medida em vez de pular para ela; com a janela arrastada, vai junto na hora.
        Point canto = DaTela(new Point(j.Esquerda, j.Cima));
        Vector certo = DaTela(new Point(j.Esquerda + m.R.X, j.Cima + m.R.Y)) - canto;
        if (noPedaco != piso.H) { noPedaco = piso.H; noPedacoEm = pisoAntes.TopLeft - canto; pedacoAntes = m.R.Y; }
        rolou = Math.Abs(m.R.Y - pedacoAntes) > 1.5; pedacoAntes = m.R.Y;
        noPedacoEm += (certo - noPedacoEm) * ((certo - noPedacoEm).Length < 0.6 ? 1 : 1 - Math.Exp(-passouAgora * 70));
        r = new Rect(canto + noPedacoEm, (Size)DaTela(new Vector(m.R.Width, m.R.Height)));
        return Cabe(new Rect(canto + certo, r.Size), area);
    }

    // Diz ao seguidor em que partes de janela há alguém e onde estão os personagens.
    void Seguir()
    {
        Pedaco[] sabidos = pedacos; Seguidor.Alvo[] antes = seguidor.Alvos;
        seguidor.Alvos = Turma.Select(q => q.encontro != null ? q.pisoDaRoda : q.janelaPiso).Where(h => h.ToInt64() < 0).Distinct()
            .Select(h => antes.FirstOrDefault(a => a.Id == h) ?? sabidos.Where(p => p.Id == h).Select(p => new Seguidor.Alvo { Id = h, Dona = p.Dona, Parte = p.Parte }).FirstOrDefault()).Where(a => a != null).ToArray();
        if (seguidor.Alvos.Length == 0) return;
        Matrix m = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
        seguidor.Nossas = Turma.Select(q => new Rect(m.Transform(new Point(q.Left, q.Top)), m.Transform(new Point(q.Left + q.Width, q.Top + q.Height)))).ToArray();
    }

    void LerPedacos()
    {
        var pedido = new CacheRequest { AutomationElementMode = AutomationElementMode.Full }; // completo, para o Seguidor continuar perguntando
        foreach (var p in new[] { AutomationElement.BoundingRectangleProperty, AutomationElement.ControlTypeProperty, AutomationElement.IsOffscreenProperty, AutomationElement.RuntimeIdProperty }) pedido.Add(p);
        var tipos = new OrCondition(new[] { ControlType.Edit, ControlType.Group, ControlType.List, ControlType.Button, ControlType.Image, ControlType.Table, ControlType.Pane, ControlType.Custom, ControlType.ListItem }
            .Select(c => (System.Windows.Automation.Condition)new PropertyCondition(AutomationElement.ControlTypeProperty, c)).ToArray());
        while (true)
        {
            var tempo = Stopwatch.StartNew();
            if (querPedacos)
            {
                long h = Interlocked.Read(ref janelaParaLer);
                Pedaco[] achados = new Pedaco[0];
                try
                {
                    if (h != 0)
                    {
                        AutomationElement janela = AutomationElement.FromHandle(new IntPtr(h));
                        Rect toda = janela.Current.BoundingRectangle;
                        AutomationElementCollection lidos;
                        using (pedido.Activate()) lidos = janela.FindAll(TreeScope.Descendants, tipos);
                        achados = Filtrar(lidos.Cast<AutomationElement>().Where(e => !e.Cached.IsOffscreen)
                            .Select(e => new Pedaco { Dona = new IntPtr(h), Parte = e, Id = Marca((int[])e.GetCachedPropertyValue(AutomationElement.RuntimeIdProperty)), R = e.Cached.BoundingRectangle }), toda);
                    }
                }
                // A janela fechou ou não informa as partes: fica só com a borda dela.
                catch (ElementNotAvailableException) { }
                catch (COMException) { }
                catch (InvalidOperationException) { }
                catch (ArgumentException) { }
                catch (TimeoutException) { }
                pedacos = achados;
                Interlocked.Exchange(ref donaDosPedacos, h);
            }
            // Página pesada é lida menos vezes; em cima de um pedaço, olha mais, porque a página pode rolar.
            Thread.Sleep((int)Math.Min(30000, Math.Max(sobrePedaco || amigos.Any(q => q.sobrePedaco) ? 600 : 2000, tempo.ElapsedMilliseconds * 15)));
        }
    }

    // Número próprio do pedaço, negativo para não se confundir com janela.
    static IntPtr Marca(int[] id) { int n = 17; foreach (int i in id) n = unchecked(n * 31 + i); return new IntPtr(-1L - (n & 0x7fffffff)); }

    // Fica com o que parece um piso: largo, sem ocupar a janela toda, e um só por altura.
    static Pedaco[] Filtrar(IEnumerable<Pedaco> todos, Rect janela)
    {
        var bons = new List<Pedaco>();
        foreach (Pedaco p in todos.Where(p => !p.R.IsEmpty && p.R.Width >= 220 && p.R.Height >= 28 && p.R.Height < janela.Height * 0.6 && janela.Contains(new Point(p.R.X + p.R.Width / 2, p.R.Top)))
            .OrderByDescending(p => p.R.Width))
            if (!bons.Any(b => Math.Abs(b.R.Top - p.R.Top) < 24 && b.R.Left < p.R.Right && p.R.Left < b.R.Right)) bons.Add(p);
        return bons.Take(60).ToArray();
    }

    // ---------- cronômetro ----------

    int Duracao { get { return !descanso ? minutos : feitas % rodadas == 0 ? longa : pausa; } }

    void Alternar()
    {
        if (fim == null) { fim = DateTime.Now + resta; Falar(descanso ? "Hora de descansar!" : "Bora estudar!", 3); }
        else { resta = fim.Value - DateTime.Now; fim = null; }
        focando = fim != null && !descanso; // na pausa, os sites ficam liberados
    }

    // Volta para a primeira rodada, parado.
    void Recomecar() { fim = null; focando = descanso = false; feitas = 0; resta = TimeSpan.FromMinutes(minutos); }

    void MudarTempo(int novo) { minutos = novo; Recomecar(); Salvar(); }

    void Etapa(bool pausar, bool comecar, DateTime agora)
    {
        descanso = pausar;
        resta = TimeSpan.FromMinutes(Duracao);
        fim = comecar ? agora + resta : (DateTime?)null;
        focando = comecar && !pausar;
    }

    void AcabarEtapa(DateTime agora)
    {
        if (descanso)
        {
            bool fechouCiclo = feitas % rodadas == 0;
            Etapa(false, emendar && !fechouCiclo, agora);
            if (fechouCiclo) feitas = 0;
            Falar(fim != null ? "Acabou a pausa. Bora voltar!" : "Acabou a pausa. Quando quiser, começa de novo!", fim != null ? 5 : 60);
            return;
        }
        festa = true;
        ContarFoco(agora);
        if (pausa == 0) { Etapa(false, false, agora); Falar("Acabou! Agora descanse um pouco.", 60); return; }
        feitas++;
        Etapa(true, true, agora);
        Falar(string.Format(Roteiro.NaVozDe(personagem, feitas % rodadas == 0 ? "Ciclo completo! Descanse {0} minutos." : "Acabou! Descanse {0} minutos."), Duracao), 10);
    }

    // Abrir de novo zera o pomodoro e corta a cena: só vale sem foco nem pausa no meio, sem ninguém interagindo e sem menu aberto ou personagem na mão.
    bool PodeRenascer { get { return dono == null && fim == null && !descanso && feitas == 0 && resta == TimeSpan.FromMinutes(minutos) && encontro == null && Mouse.Captured == null; } }

    static readonly Estado[] TrocaCalma = { Estado.Parado, Estado.Mesa, Estado.Andando, Estado.Correndo, Estado.Sentado }; // no ar, escalando ou dormindo, a troca daria na vista
    static DateTime desiste, tenta;
    void PassarAVez(DateTime agora)
    {
        if (Troca.WaitOne(0)) Close();
        else if (agora > desiste) { renascer = false; tenta = agora.AddHours(1); } // a nova não apareceu: sigo com esta
    }

    void AtualizarRelogio(DateTime agora)
    {
        if (Atualizacao.Pronta && agora > tenta && PodeRenascer && Turma.All(q => TrocaCalma.Contains(q.estado)))
        {
            Salvar(); Troca.Reset();
            try { Process.Start(new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, "--trocar " + string.Join(" ", Turma.Select(q => (int)q.Left + " " + (int)q.Top + " " + q.lado)))); }
            catch (System.ComponentModel.Win32Exception) { tenta = agora.AddHours(1); return; } // não abriu: fico com esta
            renascer = true; desiste = agora.AddSeconds(20);
        }
        if (fim != null && agora >= fim) { AcabarEtapa(agora); SystemSounds.Exclamation.Play(); }
        Comemorar(agora);
        TimeSpan falta = fim == null ? resta : fim.Value - agora;
        int s = (int)Math.Ceiling(falta.TotalSeconds);
        boneco.Tempo.Text = string.Format("{0:00}:{1:00}", s / 60, s % 60);
        boneco.Barra.Width = 72 * Math.Max(0, Math.Min(1, falta.TotalMinutes / Math.Max(1, Duracao)));
        boneco.Barra.Fill = descanso ? Brushes.MediumSeaGreen : CorDoFoco;
    }

    static readonly Brush CorDoFoco = new SolidColorBrush(Color.FromRgb(0xFF, 0x7F, 0x93));

    // ---------- guarda de foco ----------

    void Vigiar()
    {
        while (true)
        {
            Thread.Sleep(700);
            if (!focando) continue;
            try
            {
                IntPtr janela = GetForegroundWindow();
                AutomationElement barra = BarraDeEndereco(janela);
                string site = Bloqueado(Endereco(barra), LerSites());
                if (site == null) continue;

                Rect alvo = AbaAtiva(janela);
                Dispatcher.Invoke(new Action(() => Atirar(alvo)));
                Thread.Sleep(430); // o tempo de o objeto chegar lá
                // Confere tudo de novo: o Ctrl+W vai para a janela da frente, e com Shift fecharia todas as abas.
                bool fechar = focando && GetForegroundWindow() == janela && !new[] { 16, 17, 18, 91, 92 }.Any(Apertada)
                    && Bloqueado(Endereco(barra), LerSites()) != null;
                if (fechar) CtrlW();
                Dispatcher.Invoke(new Action(() => Recolher(fechar ? site : null)));
            }
            // Aba ou janela sumiu no meio da leitura, ou sites.txt está sendo salvo: tenta na próxima volta.
            catch (ElementNotAvailableException) { }
            catch (COMException) { }
            catch (InvalidOperationException) { }
            catch (ArgumentException) { }
            catch (IOException) { }
        }
    }

    static AutomationElement BarraDeEndereco(IntPtr janela)
    {
        uint pid;
        GetWindowThreadProcessId(janela, out pid);
        using (Process p = Process.GetProcessById((int)pid))
            if (!new[] { "msedge", "chrome", "brave", "opera", "vivaldi" }.Contains(p.ProcessName.ToLowerInvariant())) return null;
        return AutomationElement.FromHandle(janela).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.ClassNameProperty, "OmniboxViewViews"));
    }

    // Com o cursor na barra, o texto ainda está sendo digitado e não é o site aberto.
    static string Endereco(AutomationElement barra)
    {
        if (barra == null || barra.Current.HasKeyboardFocus) return null;
        return ((ValuePattern)barra.GetCurrentPattern(ValuePattern.Pattern)).Current.Value;
    }

    static Rect AbaAtiva(IntPtr janela)
    {
        AutomationElement raiz = AutomationElement.FromHandle(janela);
        AutomationElement aba = raiz.FindFirst(TreeScope.Descendants, new AndCondition(
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem),
            new PropertyCondition(SelectionItemPattern.IsSelectedProperty, true)));
        Rect r = (aba ?? raiz).Current.BoundingRectangle;
        return new Rect(r.Left, r.Top, r.Width, Math.Min(r.Height, 50));
    }

    static string[] LerSites()
    {
        if (!File.Exists(ArquivoSites)) File.WriteAllText(ArquivoSites, SitesPadrao, Encoding.UTF8);
        return File.ReadAllLines(ArquivoSites);
    }

    public static string Bloqueado(string endereco, IEnumerable<string> sites)
    {
        if (endereco == null) return null;
        string url = Limpar(endereco), host = url.Split('/', '?', '#', ':')[0];
        foreach (string linha in sites)
        {
            string site = Limpar(linha), dominio = site.Split('/')[0];
            if (dominio == "" || dominio[0] == '#') continue;
            bool mesmoSite = host == dominio || host.EndsWith("." + dominio);
            if (mesmoSite && url.Substring(host.Length).StartsWith(site.Substring(dominio.Length))) return site;
        }
        return null;
    }

    static string Limpar(string s)
    {
        s = s.Trim().ToLowerInvariant();
        foreach (string inicio in new[] { "https://", "http://", "www." }) if (s.StartsWith(inicio)) s = s.Substring(inicio.Length);
        return s.TrimEnd('/');
    }

    void Atirar(Rect abaNaTela)
    {
        // shortcut: supõe todos os monitores com a mesma escala; se um dia forem diferentes, o objeto erra a mira (a aba fecha igual).
        telaDoGolpe.Left = SystemParameters.VirtualScreenLeft; telaDoGolpe.Top = SystemParameters.VirtualScreenTop;
        telaDoGolpe.Width = SystemParameters.VirtualScreenWidth; telaDoGolpe.Height = SystemParameters.VirtualScreenHeight;
        aba = DaTela(new Point(abaNaTela.Right - Math.Min(36, abaNaTela.Width / 2), abaNaTela.Top + abaNaTela.Height / 2));
        alcance = -0.4; rumo = 0.13; atirando = true; golpe.Bateu = false; bravoAte = DateTime.Now.AddSeconds(1.8);
        MoverGolpe();
        telaDoGolpe.Show();
    }

    void Recolher(string site)
    {
        if (site != null) Falar(string.Format(personagem.Bronca, site), 4);
        golpe.Bateu = site != null; rumo = -0.07;
        if (golpe.Bateu) alcance = 1;
    }

    void MoverGolpe()
    {
        if (!atirando) return;
        alcance = Math.Min(1, alcance + rumo);
        if (alcance <= 0 && rumo < 0) { telaDoGolpe.Hide(); atirando = false; return; }
        Point mao = boneco.TranslatePoint(boneco.PontaDireita, this);
        golpe.De = new Point((Left + mao.X - telaDoGolpe.Left) / Escala, (Top + mao.Y - telaDoGolpe.Top) / Escala);
        golpe.Alvo = new Point((aba.X - telaDoGolpe.Left) / Escala, (aba.Y - telaDoGolpe.Top) / Escala);
        golpe.Onde = Math.Max(0, alcance);
        golpe.InvalidateVisual();
    }

    // ---------- menu e preferências ----------

    void AbrirMenu() { (dono ?? this).MontarMenu(this); }

    // O menu é o mesmo em todos. Quem monta é o principal, que guarda o relógio e as preferências; clicado é quem recebeu o clique.
    void MontarMenu(MeusShimejis clicado)
    {
        ContextMenu menu = clicado.menu = new ContextMenu();
        double faltam = Math.Ceiling((fim == null ? resta : fim.Value - DateTime.Now).TotalMinutes);
        menu.Items.Add(Item((fim != null ? "Parar o relógio" : descanso ? "Continuar a pausa" : "Começar foco") + " (" + faltam + " min)", Alternar));
        if (descanso) menu.Items.Add(Item("Pular a pausa", () => PularPausa(DateTime.Now)));
        menu.Items.Add(Item("Voltar ao início", Recomecar));
        var pomo = Grupo("Pomodoro");
        if (pausa > 0) { pomo.Items.Add(new MenuItem { Header = descanso ? "Agora: pausa" : "Agora: foco " + (feitas + 1) + " de " + rodadas, IsEnabled = false }); pomo.Items.Add(new Separator()); }
        foreach (var r in new[] { new[] { 25, 5, 15 }, new[] { 50, 10, 20 }, new[] { 90, 20, 30 } })
        {
            var q = r;
            pomo.Items.Add(Item(q[0] + " de foco, " + q[1] + " de pausa", () => { pausa = q[1]; longa = q[2]; MudarTempo(q[0]); }, minutos == q[0] && pausa == q[1] && longa == q[2]));
        }
        pomo.Items.Add(new Separator());
        pomo.Items.Add(Opcoes("Foco", " min", minutos, new[] { 15, 20, 25, 30, 40, 50, 60, 90, 120 }, MudarTempo));
        pomo.Items.Add(Opcoes("Pausa curta", " min", pausa, new[] { 0, 3, 5, 10, 15, 20 }, n => { pausa = n; if (n == 0 && descanso) Recomecar(); Salvar(); }));
        pomo.Items.Add(Opcoes("Pausa longa", " min", longa, new[] { 10, 15, 20, 30, 45 }, n => { longa = n; Salvar(); }));
        pomo.Items.Add(Opcoes("Pausa longa a cada", " focos", rodadas, new[] { 2, 3, 4, 5, 6 }, n => { rodadas = n; Recomecar(); Salvar(); }));
        pomo.Items.Add(Item("Voltar ao foco sozinho depois da pausa", () => { emendar = !emendar; Salvar(); }, emendar));
        menu.Items.Add(pomo);
        menu.Items.Add(Turmas("Personagem", q => q == clicado.Quem, q => Trocar(clicado, q)));
        if (clicado.personagem.Outra != null) menu.Items.Add(clicado.ItemArmadura());
        if (clicado != this) menu.Items.Add(Item("Tirar da tela", () => Dispensar(clicado)));
        MenuItem companhia = Turmas("Companhia: " + amigos.Length + " de " + MaximoDeAmigos, q => amigos.Any(a => a.Quem == q), Acompanhar, q => amigos.Length < MaximoDeAmigos);
        companhia.Items.Insert(0, Item("Ninguém", () => { foreach (MeusShimejis a in amigos) Dispensar(a); }, amigos.Length == 0));
        for (int i = 0; i < amigos.Length; i++) { MeusShimejis a = amigos[i]; companhia.Items.Insert(i + 1, Item("Tirar " + a.personagem.Nome, () => Dispensar(a))); }
        companhia.Items.Insert(amigos.Length + 1, new Separator());
        menu.Items.Add(companhia);
        menu.Items.Add(MenuDosTrios(menu));
        if (amigos.Length > 0) menu.Items.Add(clicado.ItemInteragir()); // reúne quem está no monitor de quem foi clicado
        menu.Items.Add(Item("Passear pela tela", () => { passear = !passear; Salvar(); }, passear));
        var quanto = Grupo("Tamanho");
        foreach (string nome in Tamanhos.Keys) { string n = nome; quanto.Items.Add(Item(n, () => { foreach (MeusShimejis q in Turma) { q.tamanho = n; q.Vestir(q.personagem); } Salvar(); }, n == tamanho)); }
        menu.Items.Add(quanto);
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Sites bloqueados...", () => { LerSites(); Process.Start("notepad.exe", "\"" + ArquivoSites + "\""); }));
        menu.Items.Add(Item("Atualizar sozinho", () => { atualizar = !atualizar; Salvar(); }, atualizar));
        menu.Items.Add(Item("Fechar", Close));
        // Sem ficar na frente, o menu não some ao clicar fora dele.
        SetForegroundWindow(new WindowInteropHelper(clicado).Handle);
        menu.IsOpen = true;
    }

    // O fundo do menu é sempre claro; sem cor própria, a letra fica branca quando o Windows usa tema escuro.
    static MenuItem Grupo(string texto, bool marcado = false) { return new MenuItem { Header = texto, IsChecked = marcado, Foreground = Brushes.Black }; }

    MenuItem MenuDosTrios(ContextMenu menu)
    {
        var g = Grupo("Meus trios: " + trios.Count + " de " + MaximoDeTrios);
        string naTela = Turma.Length == 3 ? NomeDoTrio(Turma.Select(q => q.personagem)) : null;
        Func<string, string> bonito = t => { string[] n = t.Split(';'); return n[0] + ", " + n[1] + " e " + n[2]; };
        foreach (string trio in trios) { string t = trio; g.Items.Add(Item(bonito(t), () => ChamarTrio(t), t == naTela)); }
        if (trios.Count > 0) g.Items.Add(new Separator());
        bool cheio = trios.Count == MaximoDeTrios;
        var montar = Grupo(cheio ? "Montar um trio (apague um antes)" : "Montar um trio: clique em três (pode repetir)");
        var marcados = new List<Personagem>();
        foreach (Personagem p in Personagem.Pessoas)
        {
            Personagem q = p;
            MenuItem item = Grupo(q.Rotulo);
            item.StaysOpenOnClick = true; // o menu só fecha no terceiro
            item.Click += delegate
            {
                marcados.Add(q);
                item.IsChecked = true; item.Header = q.Rotulo + (marcados.Count(x => x == q) > 1 ? "  x" + marcados.Count(x => x == q) : "");
                if (marcados.Count < 3) return;
                string novo = NomeDoTrio(marcados);
                menu.IsOpen = false;
                Guardar(novo); ChamarTrio(novo);
            };
            montar.Items.Add(item);
        }
        g.Items.Add(Travar(montar, cheio));
        if (naTela != null && !trios.Contains(naTela)) g.Items.Add(Travar(Item("Guardar o trio que está na tela", () => Guardar(naTela)), cheio));
        if (trios.Count > 0)
        {
            var apagar = Grupo("Apagar um trio");
            foreach (string trio in trios) { string t = trio; apagar.Items.Add(Item(bonito(t), () => { trios.Remove(t); Salvar(); })); }
            g.Items.Add(apagar);
        }
        return g;
    }

    MenuItem ItemArmadura() { return Item(personagem.Armadura != null ? "Vestir a armadura" : "Tirar a armadura", TrocarDeForma); }

    MenuItem ItemInteragir()
    {
        bool da = Turma.Count(q => q.Solto) > 1;
        return Travar(Item(da ? "Interagir agora" : "Interagir agora (ligue Passear pela tela)", () => Reunir()), !da);
    }

    static MenuItem Travar(MenuItem item, bool travado) { if (travado) { item.IsEnabled = false; item.Opacity = 0.45; } return item; }

    static MenuItem Turmas(string nome, Func<Personagem, bool> marcado, Action<Personagem> escolher, Func<Personagem, bool> pode = null)
    {
        var g = Grupo(nome);
        foreach (var turma in Personagem.Pessoas.GroupBy(p => p.Grupo))
        {
            MenuItem sub = g;
            foreach (string parte in turma.Key.Split('/')) // "Marvel/Vingadores": um menu dentro do outro
            {
                MenuItem dentro = sub.Items.OfType<MenuItem>().FirstOrDefault(i => (string)i.Header == parte);
                if (dentro == null) sub.Items.Add(dentro = Grupo(parte));
                dentro.IsChecked |= turma.Any(marcado);
                sub = dentro;
            }
            foreach (Personagem p in turma) { Personagem q = p; sub.Items.Add(Travar(Item(q.Rotulo, () => escolher(q), marcado(q)), pode != null && !pode(q))); }
        }
        return g;
    }

    static MenuItem Opcoes(string nome, string unidade, int atual, int[] valores, Action<int> mudar)
    {
        var g = Grupo(nome + ": " + (atual == 0 ? "sem pausa" : atual + unidade));
        foreach (int v in valores) { int n = v; g.Items.Add(Item(n == 0 ? "Sem pausa" : n + unidade, () => mudar(n), n == atual)); }
        return g;
    }

    static MenuItem Item(string texto, Action acao, bool marcado = false)
    {
        MenuItem item = Grupo(texto, marcado);
        item.Click += delegate { acao(); };
        return item;
    }

    void Salvar()
    {
        if (dono != null) return;
        File.WriteAllText(ArquivoPreferencias, string.Join("|", ((int)Left).ToString(), ((int)Top).ToString(), minutos.ToString(), personagem.Nome, tamanho, passear ? "passeia" : "quieto", pausa.ToString(), longa.ToString(), rodadas.ToString(), emendar ? "emenda" : "espera", string.Join(";", amigos.Select(q => q.personagem.Nome)), dia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" + focosHoje, string.Join(",", trios), atualizar ? "atualiza" : "fica"), Encoding.UTF8);
    }

    void LerPreferencias()
    {
        if (!File.Exists(ArquivoPreferencias)) return;
        string[] p = File.ReadAllText(ArquivoPreferencias).Split('|');
        int x, y, m;
        if (p.Length < 5 || !int.TryParse(p[0], out x) || !int.TryParse(p[1], out y) || !int.TryParse(p[2], out m)) return;
        minutos = Math.Max(5, Math.Min(180, m));
        personagem = Personagem.Todos.FirstOrDefault(q => q.Nome == p[3]) ?? personagem;
        if (Tamanhos.ContainsKey(p[4].Trim())) tamanho = p[4].Trim();
        passear = p.Length < 6 || p[5].Trim() != "quieto";
        int a, b, c; // arquivo antigo não tem o pomodoro
        if (p.Length > 9 && int.TryParse(p[6], out a) && int.TryParse(p[7], out b) && int.TryParse(p[8], out c))
        {
            pausa = Math.Max(0, Math.Min(60, a)); longa = Math.Max(1, Math.Min(120, b)); rodadas = Math.Max(1, Math.Min(12, c)); emendar = p[9].Trim() != "espera";
        }
        if (p.Length > 10) nomesSalvos = p[10].Trim().Split(';');
        string[] f = p.Length > 11 ? p[11].Trim().Split(';') : new string[0];
        if (f.Length == 2 && DateTime.TryParseExact(f[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dia)) int.TryParse(f[1], out focosHoje);
        if (p.Length > 12) trios = p[12].Trim().Split(',').Select(t => NomeDoTrio(Achar(t))).Where(t => t.Split(';').Length == 3).Distinct().Take(MaximoDeTrios).ToList();
        atualizar = p.Length < 14 || p[13].Trim() != "fica";
        // Se o monitor onde ele estava foi desligado, fica na posição padrão.
        var telas = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        if (telas.Contains(new Point(x + 100, y + 120))) { Left = x; Top = y; }
    }

    // ---------- Windows ----------

    // Pontos da tela para a medida da janela, que muda com a escala do Windows.
    Point DaTela(Point p) { PresentationSource f = PresentationSource.FromVisual(this); return f == null ? p : f.CompositionTarget.TransformFromDevice.Transform(p); }
    Vector DaTela(Vector v) { return DaTela(new Point(v.X, v.Y)) - new Point(); }
    Rect DaTela(RECT r) { return new Rect(DaTela(new Point(r.Esquerda, r.Cima)), DaTela(new Point(r.Direita, r.Baixo))); }
    static bool Apertada(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }
    static Point Cursor_() { POINT p; GetCursorPos(out p); return new Point(p.X, p.Y); }

    static void CtrlW()
    {
        keybd_event(0x11, 0, 0, UIntPtr.Zero); keybd_event(0x57, 0, 0, UIntPtr.Zero);
        keybd_event(0x57, 0, 2, UIntPtr.Zero); keybd_event(0x11, 0, 2, UIntPtr.Zero);
    }

    const int GWL_EXSTYLE = -20, WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
    struct POINT { public int X, Y; }
    struct RECT { public int Esquerda, Cima, Direita, Baixo; }
    struct MONITORINFO { public int Tamanho; public RECT Tudo, Trabalho; public int Opcoes; }
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(POINT p, int opcoes);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")] static extern bool GetMonitorInfo(IntPtr m, ref MONITORINFO i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int max);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int qual, out RECT r, int tamanho);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int qual, out int valor, int tamanho);
    delegate bool CadaJanela(IntPtr h, IntPtr nada);
    [DllImport("user32.dll")] static extern bool EnumWindows(CadaJanela f, IntPtr nada);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowTextLength(IntPtr h);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr depois, int x, int y, int largura, int altura, uint opcoes);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
}
