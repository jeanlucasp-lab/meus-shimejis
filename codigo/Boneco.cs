using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

public enum Estado { Mesa, Parado, Acenando, Andando, Correndo, Engatinhando, Sentado, Beirada, Lendo, Vergonha, Deitado, Dormindo, Mania, Voando, Heroi, Cena, Rolando, Escalando, Caindo, Caiu, Arrastado }

// O personagem montado: um esqueleto simples (quadril, tronco, cabeça, mãos e pés) com cotovelos e joelhos calculados.
public class Boneco : Canvas
{
    // Números da pose; um quadro se aproxima do outro aos poucos, e assim toda troca de movimento sai suave.
    const int QuadrilX = 0, QuadrilY = 1, Tronco = 2, Cabeca = 3, MaoEX = 4, MaoEY = 5, MaoDX = 6, MaoDY = 7, PeEX = 8, PeEY = 9, PeDX = 10, PeDY = 11, GiroPeE = 12, GiroPeD = 13,
        CotoveloE = 14, CotoveloD = 15, JoelhoE = 16, JoelhoD = 17, Giro = 18, Solto = 19, CabecaX = 20, CabecaY = 21, Achata = 22, Abre = 23, Nuca = 24, Quantos = 25; // Abre: cabelo e capa se espalham na queda; Nuca: mãos atrás da cabeça
    const double OssoBraco = 19.5, OssoPerna = 20.5, TamanhoCabeca = 0.9; // os ossos só esticam com as mãos na nuca: a cabeça é grande e esconderia os braços
    static readonly Point Pescoco = new Point(118, 197); // onde a cabeça encaixa no tronco
    public const double Largura = 320, Altura = 345, Chao = 290, Meio = 125;
    public const double Folga = 60; // à esquerda, para o que passa do corpo: carro, armário, ajudante. Virado, o que está à direita vem para cá
    public static readonly Rect Janela = new Rect(0, 0, 2 * Meio, Altura); // o que cabe na janela virado para qualquer lado

    public readonly Personagem Quem;
    public readonly Border Relogio;
    public readonly TextBlock Tempo, Coracao;
    public readonly Rectangle Barra;
    public Passo Passo; // o pedaço de cena que está fazendo, se houver
    public double NoPasso; // segundos desde que ele começou
    public bool Atirando;

    readonly BitmapSource cabeca, teclado;
    readonly List<Personagem.Peca> tras, costas, tronco, troncoVirado, franja, franjaSolta;
    readonly Cabeleira fios; // só quem tem o cabelo em mechas
    readonly Pontas curtoTras, curto, curtoSolto; // o cabelo de quem não tem mechas
    double subiu = double.NaN;
    readonly Balanco capa = new Balanco(-46, 34, 48, 6), roupa = new Balanco(-34, 14, 95, 9);
    readonly BitmapSource[] expressoes = new BitmapSource[Personagem.Caras], cilios = new BitmapSource[Personagem.Caras];
    readonly Pen contorno, risco;
    double[] pose;
    Estado estado;
    double tempo, xMouse;
    int lado = -1, expressao, sinal; // sinal: a emoção que ganha símbolo na cabeça, há quantos segundos
    double sinalHa = 99;
    bool ComSinal { get { return sinalHa < (sinal == Personagem.Tonto ? 60 : sinal == Personagem.Bravo ? 2.6 : 1.7) && !(estado == Estado.Mania && Passo == null) && Personagem.TemSimbolo(sinal); } }
    Vector olhos, olhando; // os olhos chegam primeiro; a cabeça vai atrás
    double espera; // antes de virar o corpo, ele olha
    Point ombroE, ombroD, pescoco, pescocoAntes;
    Matrix tron, cab;
    // A venda do Gojo: caida vai de 0, nos olhos, a 1, no pescoço; puxa é quanto a mão está nela; topete, quanto o cabelo caiu.
    double caida, espia, puxa, topete, velozTopete;
    // As três versões dele: 0 com a venda, 1 sem nada, 2 de óculos. guardada: a venda sumiu na gola; oculos vai de 0, no bolso, a 1, no rosto.
    public int Visual;
    double guardada, oculos;
    Vector levaOculos;
    // Corpo de gelatina na transfiguração do Mahito: 1 é todo afundado, abaixo de 0 é esticado.
    double mole, velozMole;
    readonly double nitidez;
    RenderTargetBitmap molde, moldado, borda;
    bool semVenda, serio, espiando, puxaLonge;
    public bool Mexendo { get { return ComSinal || fios != null && fios.Mexendo || curto != null && (curto.Mexendo || curtoTras.Mexendo) || puxa > 0 || guardada > 0 && guardada < 1 || oculos > 0 && oculos < 1 || Math.Abs(velozTopete) > 0.05 || Math.Abs(baque) > 0.004 || Math.Abs(vira - lado) > 0.01 || (olhos - olhando).Length > 0.12 || poeira < 0.6; } }

    // O peso: quem move o boneco conta o que está acontecendo com ele.
    public double Voo; // altura dos pés até o chão; infinito esconde a sombra
    public double? Andou; // quanto o corpo avançou neste quadro; sem isso, o passo segue o relógio
    public double Impulso; // de -1, freando, a 1, arrancando
    public Vector Queda = new Vector(0, 1000); // velocidade no ar ou na mão de quem o pegou
    public bool Sacudido;
    Point eixo = new Point(Meio, 105); // em volta de que ponto ele gira
    static readonly Random acaso = new Random();
    readonly Brush luzDoSapato;
    readonly double desvio = acaso.NextDouble() * 40, ritmo = 0.9 + acaso.NextDouble() * 0.2; // cada um respira no seu tempo
    double fase, vira = -1, baque, velozBaque, poeira = 9, sombraX = Meio, sombraL = 30;

    // Bateu no chão: o corpo amassa, passa do ponto e assenta. Forte, levanta poeira.
    public void Bater(double velocidade) { velozBaque = -Math.Min(8, velocidade * 0.006); if (velocidade > 600) poeira = 0; }

    public Boneco(Personagem p, double escala)
    {
        Quem = p; nitidez = escala * Personagem.Pontos;
        Width = Largura; Height = Altura;
        luzDoSapato = Personagem.Luz(p.Sapato, 1, p.Metal);
        tras = p.Gravar(p.DesenharTras); costas = p.Gravar(p.DesenharCostas); tronco = p.Gravar(p.DesenharTronco); Personagem.Virado = true; troncoVirado = p.Gravar(p.DesenharTronco); Personagem.Virado = false; franja = p.Gravar(p.DesenharFranja); if (p.FranjaSolta != null) franjaSolta = p.Gravar(p.DesenharFranjaSolta);
        if (p.Mechas != null) fios = new Cabeleira(p, tras, escala);
        else { curtoTras = new Pontas(p.Tras, tras); curto = new Pontas(p.Franja, franja); if (franjaSolta != null) curtoSolto = new Pontas(p.FranjaSolta, franjaSolta); }
        cabeca = p.Pintar(Personagem.AreaCabeca, escala, p.PintarCabeca); teclado = p.Pintar(Personagem.AreaMesa, escala, p.PintarMesa);
        for (int i = 0; i < Personagem.Caras; i++) { int e = i; expressoes[i] = p.Pintar(Personagem.AreaRosto, escala, t => p.PintarRosto(t, e)); cilios[i] = p.Pintar(Personagem.AreaRosto, escala, t => { t.Camada = 2; p.PintarRosto(t, e); }); }
        contorno = new Pen(Tinta(p.Traco), 2.7) { LineJoin = PenLineJoin.Round };
        risco = new Pen(contorno.Brush, 2.7) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        contorno.Freeze();

        Relogio = (Border)XamlReader.Parse(ModeloRelogio);
        Tempo = (TextBlock)Relogio.FindName("tempo"); Barra = (Rectangle)Relogio.FindName("barra");
        Coracao = new TextBlock { Text = "\u2665", FontSize = 34, Foreground = Tinta("#FF5C7A"), Opacity = 0, IsHitTestVisible = false };
        SetLeft(Coracao, 178);
        Children.Add(Relogio); Children.Add(Coracao);
    }

    static Brush Tinta(string cor) { return Personagem.Tela.Tinta(Personagem.Tela.Cor(cor)); }

    // Espelhado quando olha para a direita.
    Point NaTela(Point p) { return lado > 0 ? new Point(2 * Meio - p.X, p.Y) : p; }
    public Point PontaDireita { get { return NaTela(new Point(pose[MaoDX], pose[MaoDY])); } }

    // Todas as poses olham para a esquerda. t em segundos; pendurado em graus.
    double[] Alvo(Estado e, double t, double pendurado, Point teclaE, Point teclaD)
    {
        var a = new double[Quantos];
        double respira = Math.Sin(t * 2.1), p;
        Andar j = Quem.Andar;
        a[QuadrilX] = 125; a[QuadrilY] = 247; a[Cabeca] = Math.Sin(t * 1.1) * 2; a[CabecaY] = -respira * 0.7; a[Achata] = e == Estado.Parado ? 1 + respira * 0.007 : 1;
        Mao(a, 101, 244 + respira, 152, 245 + respira); Pe(a, 113, 284, 138, 284, 0, 0);
        a[CotoveloE] = 0.45; a[CotoveloD] = -0.45; a[JoelhoE] = a[JoelhoD] = 0.25;
        a[Solto] = Math.Sin(t * 2.2) * 5;
        switch (e)
        {
            case Estado.Parado: Descansar(a, t); Pesar(a, t); break;
            case Estado.Mesa:
                bool mouse = teclaE.X < 80; // para alcançar o mouse, inclina o corpo em vez de esticar o braço
                a[QuadrilY] = 270 + 39 * (Quem.Alto - 1); a[QuadrilX] = mouse ? 114 : 125 + (teclaE.X + teclaD.X - 250) * 0.12; a[Tronco] = mouse ? -9 : 0; a[Cabeca] = Math.Sin(t * 0.9) * 2.5 + (mouse ? 5 : 0);
                Mao(a, teclaE.X, teclaE.Y, teclaD.X, teclaD.Y);
                break;
            case Estado.Acenando:
                Mao(a, 101, 244, 171 + Math.Sin(t * 11) * 7, 186); a[CotoveloD] = -1; a[Cabeca] = 5 + Math.Sin(t * 5.5) * 2;
                break;
            case Estado.Andando:
                p = fase; a[JoelhoE] = a[JoelhoD] = 1;
                Passada(a, p, j.Passo, j.Levanta);
                double solta = Math.Cos(p - j.Mole), aberto = Math.Abs(Math.Cos(p)), braco = Math.Abs(solta) * 4 + j.MaoAlta;
                a[QuadrilX] += Math.Sin(p) * j.Ginga * 0.4; a[QuadrilY] = 248.5 + j.Baixo - (1 - aberto) * j.Sobe;
                a[Tronco] = j.Tronco - Impulso * 7 + Math.Sin(p) * j.Ginga;
                a[Cabeca] = j.Cabeca - Math.Sin(p - j.Mole) * j.Ginga * (0.5 + j.Mole) + Math.Sin(p * 2) * j.Aceno + Math.Sin(t * 1.3) * j.Vigia; a[CabecaX] = Math.Sin(t * 1.3) * j.Vigia * 0.7;
                a[Solto] = Math.Sin(p) * (7 + j.Ginga) + 5;
                if (Quem.Pose == "bolso") Maos(a, -16, -2, 17, -2, 1, -0.9); // passeia de mão no bolso ou na nuca
                else if (Quem.Pose == "nuca") MaosNaNuca(a);
                else Maos(a, -18 - solta * j.Bracos, -4 - braco, 18 + solta * j.Bracos, -3 - braco, -1, -1);
                break;
            case Estado.Correndo:
                p = fase; a[JoelhoE] = a[JoelhoD] = 1;
                Passada(a, p, 30, 18); a[QuadrilY] = 243 - Math.Abs(Math.Sin(p)) * 9; a[Tronco] = -13 - Impulso * 9 + Math.Sin(p * 2) * 2.5 + (j.Tronco + 4) * 0.7 + Math.Sin(p) * j.Ginga * 0.6;
                a[Cabeca] = 6 + Math.Sin(p * 2 + 0.8) * 4.5 - Math.Sin(p - j.Mole) * j.Ginga * (0.3 + j.Mole); a[CabecaY] = Math.Cos(p * 2) * 2.5;
                // cada braço vai para a frente quando a perna do mesmo lado vai para trás, com o cotovelo dobrado
                double vai = Math.Cos(p - j.Mole), largo = 25 * Math.Max(0.5, Math.Min(1.2, j.Bracos / 17));
                Mao(a, 101 + vai * largo, 222 - Math.Max(0, -vai) * 14, 131 - vai * largo, 221 - Math.Max(0, vai) * 14);
                a[CotoveloE] = a[CotoveloD] = -1; a[Solto] = 34 + Math.Sin(p * 2) * 16;
                break;
            case Estado.Engatinhando:
                p = fase; a[JoelhoE] = a[JoelhoD] = 1;
                a[QuadrilX] = 164; a[QuadrilY] = 251 + Math.Sin(p * 2) * 1.5; a[Tronco] = -70 + Math.Sin(p) * 2; a[Cabeca] = -3 + Math.Sin(p * 2) * 2; a[CabecaX] = -7; a[CabecaY] = 4;
                Mao(a, 96 + Math.Cos(p) * 11, 285 - Math.Max(0, Math.Sin(p)) * 6, 126 - Math.Cos(p) * 11, 286 - Math.Max(0, -Math.Sin(p)) * 6);
                Pe(a, 186 - Math.Cos(p) * 8, 283, 192 + Math.Cos(p) * 8, 284, -70, -70);
                a[CotoveloE] = a[CotoveloD] = -0.6; a[Solto] = Math.Sin(p) * 10;
                break;
            case Estado.Sentado:
                a[JoelhoE] = a[JoelhoD] = 0.8; a[QuadrilX] = 138; a[QuadrilY] = 279; a[Tronco] = 5; a[Cabeca] = Math.Sin(t * 1.4) * 4;
                Pe(a, 96, 281, 108, 284, 58 + Math.Sin(t * 2.6) * 9, 58 - Math.Sin(t * 2.6) * 9);
                Mao(a, 113, 262, 165, 283); a[CotoveloE] = -1;
                break;
            case Estado.Beirada:
                a[QuadrilX] = 132; a[QuadrilY] = 283; a[Cabeca] = Math.Sin(t * 1.4) * 4;
                a[JoelhoE] = a[JoelhoD] = 0.8; Pe(a, 104 + Math.Sin(t * 3) * 6, 317, 130 - Math.Sin(t * 3 + 0.7) * 6, 320, 8 + Math.Sin(t * 3) * 12, 8 - Math.Sin(t * 3) * 12);
                Mao(a, 108, 284, 158, 286); a[CotoveloE] = -1;
                break;
            case Estado.Lendo:
                a[QuadrilX] = 134; a[QuadrilY] = 279; a[Cabeca] = -6 + Math.Sin(t * 0.8) * 2; a[CabecaY] = 2;
                Pe(a, 98, 283, 112, 285, 58, 58); Mao(a, 96, 264, 151, 264); a[CotoveloE] = 1; a[CotoveloD] = -1;
                break;
            case Estado.Vergonha:
                a[QuadrilX] = 130; a[QuadrilY] = 279; a[Cabeca] = Math.Sin(t * 9) * 3; a[CabecaY] = 3;
                p = Math.Sin(t * 13) * 8;
                Pe(a, 88, 276 + p, 104, 280 - p, 58, 58); Mao(a, 100, 205, 140, 204); a[CotoveloE] = 1; a[CotoveloD] = -1;
                break;
            case Estado.Mania: Manha(a, t); break;
            case Estado.Heroi: // pouso de herói: um joelho e um punho no chão
                a[JoelhoE] = 1; a[JoelhoD] = 1; a[QuadrilX] = 146; a[QuadrilY] = 268; a[Tronco] = -36; a[Cabeca] = 6; a[CabecaY] = 5;
                Mao(a, 92, 286, 184, 226); Pe(a, 122, 284, 178, 284, 0, -30); a[CotoveloE] = -0.5; a[CotoveloD] = -0.8;
                break;
            case Estado.Voando:
                p = Math.Sin(t * 2.6);
                a[Solto] = 34 + Math.Sin(t * 12) * 6;
                if (Quem.Voo == "vassoura") { a[QuadrilX] = 138; a[QuadrilY] = 262 + p * 2; a[Tronco] = -20; a[Cabeca] = 8 + p * 2; Mao(a, 92, 262 + p * 2, 103, 263 + p * 2); Pe(a, 134, 286 + p * 2, 152, 288 + p * 2, -35, -40); }
                else if (Quem.Voo == "martelo") { a[QuadrilX] = 150; a[QuadrilY] = 246; a[Tronco] = -48; a[Cabeca] = 12 + p * 2; Mao(a, 52, 208 + p * 2, 158, 226 + p * 4); Pe(a, 184, 266 + p * 3, 190, 256 - p * 3, -75, -80); }
                else if (Quem.Voo == "jato") { a[QuadrilX] = 142; a[QuadrilY] = 246; a[Tronco] = -34; a[Cabeca] = 10 + p * 2; Mao(a, 136, 252 + p, 160, 238 + p); Pe(a, 160, 278 + p * 2, 172, 272 - p * 2, -42, -48); a[CotoveloE] = a[CotoveloD] = 0; a[JoelhoE] = a[JoelhoD] = 0.4; }
                else { a[QuadrilY] = 258 + p * 4; a[Cabeca] = -3 + p * 2; Pe(a, 138, 270 + p * 4, 108, 272 + p * 4, 70, 50); Mao(a, 98, 212 + p * 3, 154, 256 + p * 4); a[Solto] = p * 8; a[CotoveloD] = 1; } // de pernas cruzadas no ar
                break;
            case Estado.Deitado:
                a[QuadrilX] = 174; a[QuadrilY] = 269; a[Tronco] = -84; a[Cabeca] = Math.Sin(t * 1.6) * 5; a[CabecaX] = -12; a[CabecaY] = 15;
                Pe(a, 206 + Math.Sin(t * 3.2) * 7, 249, 214 - Math.Sin(t * 3.2) * 7, 253, 105, 105);
                Mao(a, 97, 285, 128, 286); a[CotoveloD] = 1;
                break;
            case Estado.Dormindo:
                a[QuadrilX] = 112; a[QuadrilY] = 264 + respira * 0.8; a[Tronco] = 62; a[Cabeca] = 14 + respira; a[CabecaX] = 2; a[CabecaY] = 0;
                Pe(a, 74, 246, 82, 243, 70, 60); Mao(a, 122, 250, 128, 252 + respira); a[Giro] = Math.Sin(t * 0.8) * 1.6; a[Solto] = 0;
                break;
            case Estado.Escalando:
                p = Math.Sin(t * 6);
                a[JoelhoE] = a[JoelhoD] = 1; a[QuadrilX] = 122; a[QuadrilY] = 243 - p * 1.5; a[Tronco] = 3; a[Cabeca] = 5;
                Mao(a, 69, 192 + p * 12, 69, 219 - p * 12); Pe(a, 77, 272 - p * 9, 78, 254 + p * 9, 82, 82);
                a[CotoveloE] = a[CotoveloD] = -1; a[Solto] = p * 6;
                break;
            case Estado.Caindo:
                a[Tronco] = Math.Sin(t * 9) * 5; a[QuadrilY] = 243; a[JoelhoE] = a[JoelhoD] = 1;
                Mao(a, 78 + Math.Sin(t * 19) * 6, 180, 178 + Math.Cos(t * 19) * 6, 182); Pe(a, 103 + Math.Sin(t * 15) * 7, 276, 152 + Math.Cos(t * 15) * 7, 274, -25, -35);
                a[CotoveloE] = -1; a[CotoveloD] = 1; a[Abre] = 66;
                if (Queda.Y < 0) // subindo, encolhe as pernas e os braços ficam para baixo
                {
                    a[Tronco] = -7; a[Abre] = 0; a[Solto] = 14; a[QuadrilY] = 247;
                    Mao(a, 92, 226, 160, 228); Pe(a, 112, 272, 146, 270, -30, -42);
                }
                a[Giro] = Math.Max(-24, Math.Min(24, Queda.X * 0.02)) * -lado; // as pernas ficam para trás
                break;
            case Estado.Caiu:
                a[QuadrilX] = 130; a[QuadrilY] = 272; a[Tronco] = -8; a[Cabeca] = 6; a[Achata] = 0.93;
                Pe(a, 106, 284, 148, 284, 0, 0); Mao(a, 96, 279, 164, 274);
                break;
            case Estado.Arrastado:
                p = Math.Sin(t * 7);
                a[Giro] = pendurado * Pego.Solta * (pendurado * Pego.Torto > 0 ? 0.6 : 1) + Pego.Torto; a[Solto] = p * 4; a[Abre] = 6; a[Cabeca] = -Pego.Torto * 0.45 - pendurado * 0.12 + respira;
                Pendurar(a, t, pendurado);
                break;
        }
        // Perna mais curta ou mais longa: o quadril desce ou sobe, e o que não está no chão vai junto.
        double perna = Quem.Perna, quadril = a[QuadrilY];
        if (e == Estado.Mesa || perna == 1) return a;
        if (e == Estado.Arrastado) { a[PeEY] = quadril + (a[PeEY] - quadril) * perna; a[PeDY] = quadril + (a[PeDY] - quadril) * perna; return a; }
        a[QuadrilY] = 284 - (284 - quadril) * (e == Estado.Engatinhando ? Math.Min(1, perna) : perna); // de quatro, a mão precisa alcançar o chão
        foreach (int m in new[] { MaoEY, MaoDY }) a[m] += (a[QuadrilY] - quadril) * Math.Max(0, Math.Min(1, (284 - a[m]) / 40));
        foreach (int q in new[] { PeEX, PeDX }) { a[q] = a[QuadrilX] + (a[q] - a[QuadrilX]) * (0.4 + 0.6 * perna); a[q + 1] = 284 - (284 - a[q + 1]) * perna; }
        return a;
    }

    double OssoDoBraco { get { return OssoBraco * (1 + Quem.Perna) / 2 * (1 + pose[Nuca]); } }
    Pegada Pego { get { return Roteiro.Pegadas[Quem.Nome]; } }

    // Preso por uma peça de roupa ou acessório, o corpo pende dela. As pernas chegam por último no balanço.
    void Pendurar(double[] a, double t, double pendurado)
    {
        double p = Math.Sin(t * 5), q = Math.Cos(t * 5), corre = Math.Sin(t * 13), calmo = Math.Sin(t * 1.7);
        Pe(a, 115 + p * 3, 286, 134 - p * 3, 287, -30, -30);
        switch (Pego.Jeito)
        {
            case "capacete": Mao(a, 86, 184, 164, 184); a[CotoveloE] = -1; a[CotoveloD] = 1; Pe(a, 108 + p * 6, 284, 142 + p * 6, 285, -24, -34); break; // segura o capacete para ele não sair
            case "firme": Maos(a, -16, -8, 16, -8, 1.2, -1.2); Pe(a, 117, 288, 134, 288, -14, -14); break; // em posição de sentido, mesmo pendurado
            case "festa": Mao(a, 80, 196 + p * 5, 164, 240 + q * 3); a[CotoveloE] = -1; a[CotoveloD] = -1; Pe(a, 98 + p * 7, 280, 150 - p * 7, 282, 10, -34); break;
            case "agente": Mao(a, 90, 226, 118, 230); a[CotoveloE] = a[CotoveloD] = -1; a[Tronco] = -4; Pe(a, 100, 272 + calmo * 2, 124, 280 - calmo * 2, -8, -26); a[JoelhoE] = a[JoelhoD] = 1; break; // joelhos recolhidos, lanterna na frente
            case "palco": Mao(a, 108, 238, Pego.Onde.X, Pego.Onde.Y); a[CotoveloE] = 1.2; a[CotoveloD] = 0; Pe(a, 128 + calmo * 4, 286, 118 + calmo * 4, 288, -28, -8); break;
            case "corda": Mao(a, 78, 188, 96, 194); a[CotoveloE] = -1; a[CotoveloD] = -1; Pe(a, 110 + corre * 9, 281, 138 - corre * 9, 281, -20 - corre * 14, -20 + corre * 14); break; // segura o cachecol como corda e corre no ar
            case "rede": MaosNaNuca(a); a[Cabeca] += calmo * 2; Pe(a, 112 + calmo * 3, 282, 124 + calmo * 3, 286, 16, -12); break;
            case "lotus": a[QuadrilY] = 252; Pe(a, 138, 264 + calmo * 2, 108, 266 + calmo * 2, 70, 50); Mao(a, 98, 206 + calmo * 3, 150, 252); a[CotoveloE] = -1; a[CotoveloD] = 1; break;
            case "boneco": Mao(a, 74, 208 + p * 16, 176, 208 - p * 16); a[CotoveloE] = -0.3; a[CotoveloD] = 0.3; Pe(a, 102 + p * 9, 282, 148 + p * 9, 282, -34, -34); break;
            case "calma": Maos(a, -7, -6, 3, -7, 1, -1); Pe(a, 119 + calmo * 4, 287, 130 + calmo * 4, 288, -30, -38); break;
            case "gato": Mao(a, 96 + calmo, 226, 118 + calmo, 230); a[CotoveloE] = 0.2; a[CotoveloD] = 0.2; a[Cabeca] = -13 + calmo; a[CabecaY] = 5; Pe(a, 104 + calmo * 2, 279, 122 + calmo * 2, 282, -46, -50); break; // mole, como filhote pego pela nuca
            case "bancada": Mao(a, 82, 212 + p * 6, 112, 226 - p * 4); a[CotoveloE] = -1; a[CotoveloD] = -1; Pe(a, 112 + p * 11, 283, 136 - p * 11, 283, -16 - p * 12, -16 + p * 12); break; // continua andando de uma bancada para a outra
            case "debate": Mao(a, 80, 208 + corre * 10, 166, 226 + Math.Cos(t * 13) * 12); a[CotoveloE] = -1; a[CotoveloD] = 1; a[Cabeca] += corre * 3; Pe(a, 110 + corre * 13, 279, 140 - corre * 13, 279, -24 - corre * 16, -24 + corre * 16); break;
            case "aba": Mao(a, 62, 240 + p * 3, 162, 185); a[CotoveloE] = -1; a[CotoveloD] = 1; Pe(a, 113 + p * 9, 284, 138 - p * 9, 284, -18 - p * 10, -26 + p * 10); break; // uma mão na placa, a outra no boné
            case "fone": Mao(a, 92, 226 + calmo * 2, 166, 187); a[CotoveloE] = -1; a[CotoveloD] = 1; Pe(a, 128 + calmo * 3, 286, 119 + calmo * 3, 288, -34, -14); break; // tornozelos cruzados, o planner na mão e a outra segurando o fone
            case "drama": Mao(a, 84, 206 + calmo * 2, 166, 186); a[CotoveloE] = -1; a[CotoveloD] = 0.3; a[Cabeca] += 6; Pe(a, 114, 287, 148 + calmo * 3, 274, -22, -62); break;
        }
        a[PeEX] -= pendurado * 0.45; a[PeDX] -= pendurado * 0.45;
        if (!Sacudido) return;
        double s = Math.Sin(t * 31), c = Math.Cos(t * 27);
        a[MaoEY] += s * 6; a[MaoEX] += c * 4; if (Pego.Jeito != "palco") { a[MaoDY] -= s * 6; a[MaoDX] += c * 4; }
        a[PeEX] += c * 9; a[PeDX] -= s * 9; a[Cabeca] += s * 6;
    }

    double OssoDaPerna { get { return OssoPerna * Quem.Perna; } }
    Matrix Tronear(double[] a) { return new Matrix(Quem.Largo, 0, 0, Quem.Alto, 0, 0) * Encaixe(a[QuadrilX], a[QuadrilY], a[Tronco]); }

    void Maos(double[] a, double ex, double ey, double dx, double dy, double ce, double cd)
    {
        Matrix m = Tronear(a); Point e = m.Transform(new Point(ex, ey)), d = m.Transform(new Point(dx, dy));
        Mao(a, e.X, e.Y, d.X, d.Y); a[CotoveloE] = ce; a[CotoveloD] = cd;
    }

    // Só a dobra do cotovelo aparece, de cada lado do rosto.
    void MaosNaNuca(double[] a) { Maos(a, -28, -94, 34, -94, -1, 1); a[Nuca] = 1; }

    // Parado, cada um tem a sua postura. As mãos são dadas na medida do tronco, com origem no quadril.
    void Descansar(double[] a, double t)
    {
        double ar = Math.Sin(t * 2.1) * 0.8, lento = Math.Sin(t * 1.1);
        Action<double, double, double, double, double, double> maos = (ex, ey, dx, dy, ce, cd) => { Maos(a, ex, ey, dx, dy, ce, cd); a[MaoEY] += ar; a[MaoDY] += ar; };
        switch (Quem.Pose)
        {
            case "peito": a[QuadrilX] = 124; a[Tronco] = 5 + ar; a[Cabeca] = -3 + lento; Pe(a, 105, 284, 148, 284, 0, 0); maos(-25, -5, 26, -5, 1, -1); break;
            case "cintura": a[Tronco] = 2; Pe(a, 107, 284, 144, 284, 0, 0); maos(-16, -7, 16, -7, 1.2, -1.2); break;
            case "quadril": a[QuadrilX] = 128; a[Tronco] = -4; a[Cabeca] = 4 + lento * 2; Pe(a, 108, 284, 141, 284, 0, 0); maos(-22, -3, 15, -6, 0.5, -1.2); break;
            case "alerta": a[QuadrilX] = 126; a[Tronco] = 2; a[Cabeca] = -2 + lento * 1.5; a[JoelhoE] = 0.6; Pe(a, 105, 284, 142, 284, 0, 0); maos(-21, -4, 8, -9, 0.5, -1.2); break;
            case "cruza": a[QuadrilX] = 127; a[Tronco] = 5; a[Cabeca] = 4 + lento * 1.5; Pe(a, 107, 284, 143, 284, 0, 0); maos(13, -21, -13, -24, 1.2, -1.2); break;
            case "explica": a[QuadrilX] = 127; a[Tronco] = 4; a[Cabeca] = -3 + lento * 2.4; Pe(a, 107, 284, 145, 284, 0, 0); maos(-30, -27 + lento * 2, 17, -5, 0.9, -1.2); break; // mão aberta à frente, contando a ideia
            case "junta": a[Cabeca] = -3 + lento * 2; a[CabecaY] += 1; Pe(a, 116, 284, 135, 284, 0, 0); maos(-6, -10, 1, -11, 1, -1); break;
            case "nuca": a[Tronco] = 5; a[Cabeca] = 4 + lento * 2; Pe(a, 112, 284, 140, 284, 0, 0); MaosNaNuca(a); break;
            case "bolso": a[Tronco] = 5; a[Cabeca] = -2 + lento * 2; Pe(a, 113, 284, 141, 284, 0, 0); maos(-16, -2, 17, -2, 1, -0.9); break;
            case "tomba": a[QuadrilX] = 129; a[Tronco] = -5; a[Cabeca] = 15 + lento * 3; a[CabecaX] = 3; Pe(a, 109, 284, 143, 284, 0, 0); maos(-22, 1, 20, 0, 0.4, -0.5); break;
            case "abraca": a[Cabeca] = -4 + lento * 2; a[Tronco] = 1; Pe(a, 115, 284, 136, 284, 0, 0); maos(-17, -3, -12, -18, 0.3, -1.2); break;
            case "larga": a[QuadrilX] = 121; a[QuadrilY] = 249; a[Tronco] = 9; a[Cabeca] = -9 + lento * 2; a[CabecaX] = -4; a[CabecaY] += 2; a[JoelhoE] = 0.7; a[JoelhoD] = 0.5; Pe(a, 107, 284, 143, 284, 0, 0); maos(-22, 1, 21, 2, 0.4, -0.4); break;
            case "aconchega": a[Cabeca] = 4 + lento * 2; a[Tronco] = 1; Pe(a, 115, 284, 135, 284, 0, 0); maos(3, -18, -7, -29, 1.2, -1.2); break; // uma mão no lenço, a outra cruzada embaixo
            case "atras": a[QuadrilX] = 128; a[Tronco] = -3; a[Cabeca] = 5 + lento * 2.4; Pe(a, 108, 284, 141, 284, 0, 0); maos(-5, -21, 16, -5, 1.2, -1.2); break; // uma mão na cintura e a outra atrás
            case "pondera": a[QuadrilX] = 126; a[Tronco] = 1; a[Cabeca] = 1 + lento * 1.2; Pe(a, 110, 284, 142, 284, 0, 0); maos(8, -11, -13, -23, 1.2, -1.2); break; // um braço dobrado apoia o outro, ouvindo e pensando
            case "examina": a[QuadrilX] = 130; a[Tronco] = -7; a[Cabeca] = -5 + lento * 2.4; a[CabecaX] = -3; a[JoelhoE] = 0.5; Pe(a, 108, 284, 144, 284, 0, 0); maos(-19, 1, 21, -8, 0.6, -1.2); break; // curvado para a frente, examinando a peça
        }
    }

    // De tempos em tempos, passa o peso de uma perna para a outra: os pés ficam e o corpo vai.
    static void Pesar(double[] a, double t)
    {
        double peso = Math.Tanh(Math.Sin(t * 0.42) * 3);
        foreach (int i in new[] { QuadrilX, MaoEX, MaoDX }) a[i] += peso * 3.2;
        a[Cabeca] += peso * 1.6;
    }

    string Gesto { get { return Passo != null && Passo.Gesto != null ? Passo.Gesto : Quem.Mania; } }

    const double GoleDe = 86, GoleAte = 113; // a mão da caneca: descansada e na boca

    // A mania de cada um: comer, beber, cantar, tocar guitarra, erguer o martelo...
    void Manha(double[] a, double t)
    {
        double p = Math.Sin(t * 5);
        a[JoelhoE] = a[JoelhoD] = 1;
        switch (Gesto)
        {
            case "come":
                double desce = Math.Max(0, Math.Min(1, Math.Sin(t * 1.5) * 3 - 1)) * 20; // dá umas mordidas, abaixa e saboreia
                a[QuadrilX] = 134; a[QuadrilY] = 279; a[Cabeca] = Math.Sin(t * 8) * 2.4; a[CabecaY] = 2 + Math.Abs(Math.Sin(t * 8));
                Pe(a, 94, 281, 108, 284, 58 + p * 8, 58 - p * 8); Mao(a, 108, 237 + desce + Math.Sin(t * 8) * 1.5, 134, 241 + desce + Math.Sin(t * 8) * 1.5); a[CotoveloE] = -1; a[CotoveloD] = -1;
                break;
            case "bebe": // caneca à frente do corpo e, de vez em quando, um gole
                double gole = Suave(Math.Max(0, Math.Min(1, Math.Sin(t * 1.3 - 1.2) * 4 - 2.6)));
                a[Tronco] = -1 + gole * 5; a[Cabeca] = Math.Sin(t * 2.2) * 1.6 + gole * 7; Mao(a, GoleDe + (GoleAte - GoleDe) * gole, 222 + p * 0.8 - gole * 5, 150, 239); a[CotoveloE] = -0.9; a[CotoveloD] = -1.1;
                break;
            case "mira": // dois braços à frente, pronto para proteger
                p = Passo == null || Passo.Objeto == Personagem.PistolaAtirando ? Math.Max(0, 0.16 - (Passo == null ? t : NoPasso) % 0.6) * 40 : 0;
                a[QuadrilX] = 132; a[QuadrilY] = 249; a[Tronco] = -5; a[Cabeca] = 2; Pe(a, 104, 284, 156, 284, 0, 0);
                Mao(a, 70 + p, 218 - p, 80 + p, 221 - p); a[CotoveloE] = -0.6; a[CotoveloD] = -0.6;
                break;
            case "sela": // sinal de mão com os dedos na frente do rosto
                a[Tronco] = 2; Mao(a, 98, 214, 160, 236); a[CotoveloE] = -1; a[CotoveloD] = -1; Pe(a, 110, 284, 142, 284, 0, 0);
                break;
            case "canta":
                a[QuadrilX] = 125 + Math.Sin(t * 3) * 3; a[Tronco] = Math.Sin(t * 3) * 5; a[Cabeca] = Math.Sin(t * 3 + 0.5) * 8;
                Mao(a, 99, 212 + p, 170, 216 + Math.Sin(t * 3) * 8); Pe(a, 113, 284, 140, 284, 0, Math.Max(0, p) * 16); a[CotoveloE] = -1; a[CotoveloD] = -1;
                break;
            case "toca":
                p = Math.Sin(t * 11);
                a[QuadrilY] = 249 + p * 1.5; a[Tronco] = 5; a[Cabeca] = Math.Sin(t * 5.5) * 9;
                Mao(a, 80, 228, 134, 238 + p * 8); Pe(a, 103, 284, 150, 284, 0, Math.Max(0, p) * 14); a[CotoveloE] = -1; a[CotoveloD] = 1;
                break;
            case "alma": // a palma no próprio peito
                a[Tronco] = 3; a[Cabeca] = 4 + p; Mao(a, 92, 236 + p, 128, 224 + p); Pe(a, 108, 284, 144, 284, 0, 0); a[CotoveloE] = 1; a[CotoveloD] = -1.2;
                break;
            case "ergue":
                a[Tronco] = 5; a[Cabeca] = -5 + p; a[QuadrilY] = 246; Mao(a, 101, 231, 193, 192 + p * 2); Pe(a, 106, 284, 148, 284, 0, 0); a[CotoveloE] = 1.2; a[CotoveloD] = -0.6;
                break;
            // Daqui até "estrela", as reações de quem foi jogado.
            case "escudo": // agachado em cima dele
                a[QuadrilY] = 259; a[Tronco] = -6; a[Cabeca] = 4 + p; Mao(a, 80, 250 + p, 172, 248 - p); Pe(a, 103, 274, 149, 274, 0, 0); a[CotoveloE] = -0.6; a[CotoveloD] = 0.6;
                break;
            case "enrola": a[QuadrilX] = 132; a[QuadrilY] = 266; a[Tronco] = -20; a[Cabeca] = -16; Mao(a, 94, 262, 112, 266); Pe(a, 104, 280, 120, 283, 10, 0); a[CotoveloE] = a[CotoveloD] = -1; break;
            case "gelatina": a[Achata] = 0.4 + Math.Sin(t * 20) * 0.04; Mao(a, 76, 258, 174, 258); Pe(a, 94, 284, 158, 284, 0, 0); a[CotoveloE] = -1; a[CotoveloD] = 1; break;
            case "folga": // no ar como se estivesse numa rede
                a[Tronco] = 12; a[Cabeca] = 6 + p; MaosNaNuca(a); Pe(a, 98, 268, 112, 276, 20, -10);
                break;
            case "senta": a[QuadrilX] = 134; a[QuadrilY] = 266; a[Cabeca] = Math.Sin(t * 2) * 3; Mao(a, 108, 256, 158, 262); Pe(a, 92, 271, 106, 276, 40, 40); a[CotoveloE] = 0.6; a[CotoveloD] = -0.6; break;
            case "casaco": a[Tronco] = Math.Sin(t * 2.4) * 5; a[Cabeca] = -2; Mao(a, 82, 178, 168, 178); Pe(a, 115, 283, 135, 285, -20, -24); a[CotoveloE] = -0.3; a[CotoveloD] = 0.3; a[Solto] = Math.Sin(t * 2.4) * 8; break;
            case "estrela": a[Tronco] = 7; a[Cabeca] = -6 + p * 2; Mao(a, 72, 182, 180, 214); Pe(a, 90, 270, 162, 268, 24, -36); a[CotoveloE] = -0.3; a[CotoveloD] = 0.4; a[Abre] = 34; break;
            case "calcula": a[Tronco] = 7 + p; a[Cabeca] = -2 + p; Mao(a, 76, 200 + Math.Sin(t * 7) * 6, 158, 234); Pe(a, 106, 276, 142, 270, 16, -20); a[CotoveloE] = -0.8; a[CotoveloD] = -1.1; break; // caindo e fazendo a conta
            case "boceja": a[Tronco] = 5; a[Cabeca] = -7; Mao(a, 93, 200 + p, 156, 240); a[CotoveloE] = -0.9; a[CotoveloD] = -0.4; break;
            case "aponta":
                a[Tronco] = 4; a[Cabeca] = 3 + p; Mao(a, 66, 212 + p, 154, 230); Pe(a, 104, 284, 146, 284, 0, 0); a[CotoveloD] = -1.2;
                break;
            // Daqui para baixo, os gestos dos encontros: quem está na frente fica à esquerda.
            case "fala": // conversa mexendo a mão
                a[Tronco] = -2 + p; a[Cabeca] = Math.Sin(t * 3.1) * 4; Mao(a, 86 + p * 5, 219 - Math.Abs(p) * 9, 150, 240); a[CotoveloE] = -1; a[CotoveloD] = -1.1;
                break;
            case "toque": a[Tronco] = -3; a[Cabeca] = -3; Mao(a, 80, 184, 156, 236); a[CotoveloE] = -0.8; a[CotoveloD] = -1; break;
            case "abraco": a[Tronco] = -7; a[Cabeca] = 6 + p * 2; Mao(a, 72, 214, 102, 222); a[CotoveloE] = 0.6; a[CotoveloD] = 0.8; break;
            case "dirige": a[QuadrilX] = 128; a[Tronco] = 1; a[Cabeca] = Math.Sin(t * 1.7) * 3; Mao(a, 72, 227 + Math.Sin(t * 2.2) * 3, 86, 243 - Math.Sin(t * 2.2) * 4); a[CotoveloE] = a[CotoveloD] = -0.5; break; // mãos no volante
            case "empurra": a[QuadrilX] = 131; a[Tronco] = -13; a[Cabeca] = 6; Mao(a, 68, 214 + p, 98, 219 + p); Pe(a, 108, 284, 160, 284, 0, -18); a[CotoveloE] = a[CotoveloD] = -0.4; break;
            case "soco": // um braço de cada vez
                double jab = Math.Sin(t * 17);
                a[QuadrilY] = 250; a[Tronco] = -6 - jab * 4; a[Cabeca] = 3; Mao(a, 88 - jab * 18, 215 - jab * 4, 118 + jab * 17, 217 + jab * 4); Pe(a, 104, 284, 152, 284, 0, -12); a[CotoveloE] = a[CotoveloD] = -0.8;
                break;
            case "chute": a[QuadrilX] = 132; a[Tronco] = 15; a[Cabeca] = -8; Mao(a, 98, 222, 172, 226); Pe(a, 84, 243, 136, 284, 62, 0); a[JoelhoE] = 0.2; break;
            case "defende": a[QuadrilY] = 254; a[Tronco] = 5; a[Cabeca] = 4; Mao(a, 85, 208 + p, 104, 201 + p); Pe(a, 106, 284, 150, 284, 0, 0); a[CotoveloE] = -1; a[CotoveloD] = 1; break;
            case "levanta": a[QuadrilY] = 249 + p; Mao(a, 82, 179 + p, 170, 180 - p); Pe(a, 104, 284, 148, 284, 0, 0); a[CotoveloE] = -1; a[CotoveloD] = 1; break;
            case "danca":
                p = Math.Sin(t * 7);
                a[QuadrilX] = 125 + p * 7; a[Tronco] = p * 8; a[Cabeca] = -p * 10; Mao(a, 88 - p * 5, 206 - p * 22, 164 - p * 5, 206 + p * 22); Pe(a, 110, 284 - Math.Max(0, p) * 11, 142, 284 - Math.Max(0, -p) * 11, 0, 0);
                a[CotoveloE] = -1; a[CotoveloD] = 1; a[Solto] = p * 16;
                break;
            case "puxa": a[QuadrilX] = 138; a[QuadrilY] = 254; a[Tronco] = 17 + Math.Sin(t * 13) * 2; a[Cabeca] = -8; Mao(a, 84, 224, 110, 228); Pe(a, 98, 284, 136, 284, 14, 14); a[CotoveloE] = a[CotoveloD] = -0.5; break;
            case "cafune": a[Tronco] = -4; a[Cabeca] = 4; Mao(a, 77, 188 + Math.Sin(t * 9) * 5, 152, 240); a[CotoveloE] = -0.7; break;
            case "joga": // leva o braço para trás e solta
                bool soltou = NoPasso > 0.25;
                a[Tronco] = soltou ? -9 : 9; a[Cabeca] = soltou ? 4 : -4; Mao(a, soltou ? 74 : 122, soltou ? 208 : 176, soltou ? 160 : 150, soltou ? 224 : 240); Pe(a, 104, 284, 148, 284, 0, soltou ? -16 : 0); a[CotoveloE] = -0.8;
                break;
            case "braco": a[QuadrilX] = 134; a[QuadrilY] = 257; a[Tronco] = -9 + Math.Sin(t * 15) * 1.6; a[Cabeca] = 5; Mao(a, 74, 224, 156, 254); Pe(a, 112, 284, 158, 284, 0, -10); a[CotoveloE] = 1; break;
            case "selfie": a[Tronco] = 3; a[Cabeca] = 7; Mao(a, 80, 187, 158, 226); a[CotoveloE] = -0.6; a[CotoveloD] = -1; break;
            case "cocega": a[QuadrilX] = 130; a[Tronco] = -13; a[Cabeca] = 8 + p; Mao(a, 70, 228 + Math.Sin(t * 27) * 6, 98, 232 - Math.Sin(t * 27) * 6); Pe(a, 108, 284, 156, 284, 0, -14); a[CotoveloE] = a[CotoveloD] = -0.6; break;
            case "brinda": a[Tronco] = -3; a[Cabeca] = -4 + p; Mao(a, 82, 201 + p, 152, 240); a[CotoveloE] = -0.8; a[CotoveloD] = -1; break;
            case "assusta": a[Tronco] = -9; a[Cabeca] = 5 + Math.Sin(t * 20) * 3; Mao(a, 76, 187 + p * 3, 172, 187 - p * 3); Pe(a, 102, 284, 150, 284, 0, 0); a[CotoveloE] = -1; a[CotoveloD] = 1; break;
            // Em cima de uma parte de janela que está rolando.
            case "balanca": // moinho com os braços, um pé de cada vez
                p = Math.Sin(t * 13);
                a[QuadrilX] = 125 + p * 5; a[Tronco] = p * 11; a[Cabeca] = -p * 9; Mao(a, 80 + Math.Cos(t * 13) * 12, 204 + p * 24, 170 + Math.Cos(t * 13) * 12, 204 - p * 24);
                Pe(a, 106, 284 - Math.Max(0, p) * 15, 146, 284 - Math.Max(0, -p) * 15, Math.Max(0, p) * 18, -Math.Max(0, -p) * 18); a[CotoveloE] = -0.6; a[CotoveloD] = 0.6; a[Solto] = p * 14; a[Abre] = 10;
                break;
            case "firma": a[QuadrilY] = 257 + p; a[Tronco] = -4 + Math.Sin(t * 3.4) * 2; a[Cabeca] = 3; Mao(a, 80, 232 + p * 2, 172, 232 - p * 2); Pe(a, 98, 284, 154, 284, 0, 0); a[CotoveloE] = -0.6; a[CotoveloD] = 0.6; break; // agachado, de braços abertos
            case "surfa": a[QuadrilX] = 129; a[QuadrilY] = 255 + p * 2; a[Tronco] = -10 + p * 2; a[Cabeca] = 6; Mao(a, 70, 206 + p * 4, 176, 200 - p * 4); Pe(a, 92, 284, 158, 284, 0, -6); a[CotoveloE] = -0.5; a[CotoveloD] = 0.5; a[Abre] = 12; break;
            case "bone": a[QuadrilY] = 255 + p; a[Tronco] = -5 + Math.Sin(t * 3.4) * 2; a[Cabeca] = 5; Mao(a, 78, 226 + p * 3, 160, 183); a[CotoveloE] = -0.6; a[CotoveloD] = 1; Pe(a, 98, 284, 152, 284, 0, 0); break; // segura o boné contra o vento
            case "agarra": a[QuadrilX] = 134; a[QuadrilY] = 266; a[Tronco] = -18 + p; a[Cabeca] = -4 + p; Mao(a, 86, 283, 112, 284); Pe(a, 126, 284, 158, 284, 0, -10); a[CotoveloE] = a[CotoveloD] = -0.4; break; // segura no chão
            case "umpe": a[Tronco] = Math.Sin(t * 3) * 5; a[Cabeca] = -Math.Sin(t * 3) * 4; MaosNaNuca(a); Pe(a, 122, 284, 140, 262, 0, 24); break; // num pé só, mãos atrás da cabeça
        }
    }

    static readonly string[] MaoAberta = { "balanca", "firma", "surfa", "sela", "aponta", "fala", "toque", "abraco", "empurra", "levanta", "danca", "cafune", "cocega", "assusta" };
    static void Mao(double[] a, double ex, double ey, double dx, double dy) { a[MaoEX] = ex; a[MaoEY] = ey; a[MaoDX] = dx; a[MaoDY] = dy; }
    static void Pe(double[] a, double ex, double ey, double dx, double dy, double ge, double gd) { a[PeEX] = ex; a[PeEY] = ey; a[PeDX] = dx; a[PeDY] = dy; a[GiroPeE] = ge; a[GiroPeD] = gd; }
    static void Passada(double[] a, double p, double abre, double levanta)
    {
        Func<double, double> sobe = f => Math.Max(0, Math.Sin(f)), bico = f => -Math.Max(0, Math.Sin(f + 0.6)) * (20 + 26 * Math.Cos(f)); // atrás, o calcanhar sobe primeiro
        Pe(a, 124 + Math.Cos(p) * abre, 284 - sobe(p) * levanta, 127 - Math.Cos(p) * abre, 284 - sobe(p + Math.PI) * levanta, bico(p), bico(p + Math.PI));
    }

    public void Posar(Estado e, double t, double passou, int paraOnde, double pendurado, Point teclaE, Point teclaD, Vector olhar, int cara, double tremor, double mouse)
    {
        var ator = Passo as Papel;
        if (ator == null) t = t * ritmo % 100000 + desvio; // nas interações, todos seguem o mesmo compasso
        estado = e; tempo = t; expressao = cara; xMouse = mouse;
        if (cara != Personagem.Fechado && cara != sinal) { sinal = cara; sinalHa = 0; } else sinalHa += passou; // piscar não conta
        bool vai = e == Estado.Correndo || e == Estado.Andando;
        espera = lado != paraOnde && (ator == null || !vai && !ator.Rodopia) ? 0.13 : espera - passou;
        lado = paraOnde;
        double viraAntes = vira;
        if (pose == null || ator != null && ator.Rodopia) vira = lado;
        else if (espera <= 0) vira = Math.Max(-1, Math.Min(1, vira + lado * passou / 0.09));
        if (vira > 0 != viraAntes > 0) { olhos.X = -olhos.X; olhando.X = -olhando.X; } // o desenho espelha, o olhar continua no mesmo lugar
        bool corre = e == Estado.Correndo, quatro = e == Estado.Engatinhando;
        // O pé que está no chão recua o mesmo tanto que o corpo avança; assim ele não desliza.
        double faseAntes = fase;
        fase += Andou != null ? Andou.Value * Math.PI / 2 / ((corre ? 30 : quatro ? 11 : Quem.Andar.Passo) * (quatro ? 1 : 0.4 + 0.6 * Quem.Perna)) : passou * (corre ? 15 : quatro ? 6.5 : 8.5);
        if ((corre || e == Estado.Andando) && Math.Floor(fase / Math.PI) != Math.Floor(faseAntes / Math.PI)) velozBaque -= Quem.Andar.Pisa; // o pé bateu no chão
        poeira += passou;
        for (int i = 0; i < 3; i++) { velozBaque += (-baque * 480 - velozBaque * 13) * passou / 3; baque = Math.Max(-0.26, baque + velozBaque * passou / 3); }
        var mira = new Vector(olhar.X * (vira > 0 ? -1 : 1) + (e == Estado.Andando ? Math.Sin(t * 1.3 + 0.5) * Quem.Andar.Vigia * 0.2 : 0), olhar.Y);
        olhos += (mira - olhos) * (1 - Math.Exp(-passou * 24)); olhando += (mira - olhando) * (1 - Math.Exp(-passou * 5));
        double[] alvo = Alvo(e, t, lado > 0 ? -pendurado : pendurado, teclaE, teclaD);
        double k = pose == null ? 1 : 1 - Math.Exp(-passou * (e == Estado.Andando || e == Estado.Correndo || e == Estado.Mesa ? 26 : 13));
        if (pose == null) pose = alvo;
        for (int i = 0; i < Quantos; i++) pose[i] += (alvo[i] - pose[i]) * k;
        pose[Cabeca] += tremor;
        // Mãos e pés nunca passam do comprimento dos ossos.
        tron = Tronear(pose);
        ombroE = tron.Transform(new Point(-14, -39)); ombroD = tron.Transform(new Point(15, -38));
        Alcancar(ombroE, MaoEX, OssoDoBraco); Alcancar(ombroD, MaoDX, OssoDoBraco);
        Alcancar(tron.Transform(new Point(-8, -2)), PeEX, OssoDaPerna); Alcancar(tron.Transform(new Point(9, -2)), PeDX, OssoDaPerna);
        pescoco = tron.Transform(new Point(-1, -47)) + new Vector(pose[CabecaX], pose[CabecaY]);
        cab = Matrix.Identity;
        cab.Translate(-Pescoco.X, -Pescoco.Y); cab.Scale(TamanhoCabeca, TamanhoCabeca); cab.Rotate(pose[Cabeca] - olhando.Y * 4); cab.Translate(pescoco.X, pescoco.Y);
        if (Quem.FranjaSolta != null) MexerVenda(e, passou);
        // Cabelo e pano pendem para baixo, ficam para trás no movimento e passam do ponto antes de parar.
        double arrasto = passou > 0 && pescocoAntes.X > 0 ? Math.Max(-22, Math.Min(22, (pescocoAntes.X - pescoco.X) / passou * 0.14)) : 0, vento = pose[Solto] + pose[Giro] * 0.8 + arrasto;
        pescocoAntes = pescoco;
        double frente = Andou != null && passou > 0 ? Math.Min(420, Andou.Value / passou) : e == Estado.Correndo ? 230 : e == Estado.Andando ? 90 : 0;
        if (e != Estado.Andando && e != Estado.Correndo && e != Estado.Engatinhando) frente = 0;
        bool preso = e == Estado.Arrastado;
        double topo = -140 * (pose[Achata] + baque), sobe = passou > 0 && !double.IsNaN(subiu) ? Math.Max(-120, Math.Min(120, (topo - subiu) / Math.Min(0.1, passou) * 0.5)) : 0; subiu = topo; // o corpo que amassa leva a cabeça junto
        var ar = new Vector(e == Estado.Caindo ? -Queda.X * lado : preso ? Math.Max(-500, Math.Min(500, Queda.X * -lado)) : -frente * (1 - Math.Max(0, -Impulso) * 0.5), (e == Estado.Caindo ? Queda.Y : preso ? Math.Max(-500, Math.Min(500, Queda.Y)) : 0) + sobe);
        double torta = pose[Cabeca] - olhando.Y * 4 + pose[Giro]; int virado = vira > 0 ? 1 : -1;
        if (fios != null) fios.Puxada = preso ? Pego.Onde : (Point?)null;
        if (fios != null) fios.Passar(cab, ar, torta, e == Estado.Beirada || e == Estado.Arrastado ? 340 : 286, virado, passou);
        else foreach (Pontas q in new[] { curtoTras, curto, curtoSolto }) if (q != null) q.Passar(ar, torta, virado, passou);
        capa.Passar(Math.Max(-12, vento + pose[Tronco] * 0.8), pose[Abre], passou, t); roupa.Passar(vento * 0.45 + pose[Tronco] * 0.25, pose[Abre] * 0.1, passou, t);
        if (Passo != null && (Passo.Molenga || Passo.Sozinho)) { velozMole = 0; mole = Passo.Sozinho ? 1 : Math.Pow(Math.Min(1, NoPasso / Passo.Dura * 1.1), 1.7); }
        else for (int i = 0; i < 3; i++) { velozMole += (-mole * 210 - velozMole * 11) * passou / 3; mole += velozMole * passou / 3; } // solta, estica e assenta
        // A sombra vai de uma ponta à outra do que está apoiado.
        double de = Math.Min(pose[QuadrilX], Math.Min(pose[PeEX], pose[PeDX])), ate = Math.Max(pose[QuadrilX], Math.Max(pose[PeEX], pose[PeDX]));
        if (pose[MaoEY] > 272) de = Math.Min(de, pose[MaoEX]);
        if (pose[MaoDY] > 272) ate = Math.Max(ate, pose[MaoDX]);
        sombraX += ((de + ate) / 2 - sombraX) * Math.Min(1, passou * 14); sombraL += ((ate - de) / 2 + 20 - sombraL) * Math.Min(1, passou * 14);
        Relogio.Visibility = e == Estado.Mesa ? Visibility.Visible : Visibility.Hidden;
        SetLeft(Relogio, 193);
        pintadoHa += passou;
        if (Igual()) return;
        vista = (double[])pose.Clone(); passoVisto = Passo; caraVista = expressao; pintadoHa = 0;
        InvalidateVisual();
    }

    double[] vista; Passo passoVisto; int caraVista; double pintadoHa; // como ele estava na última vez que foi pintado
    static readonly Estado[] Quietos = { Estado.Parado, Estado.Sentado, Estado.Beirada, Estado.Lendo, Estado.Deitado };

    // Quem só escuta quase não sai do lugar. Se nada andou um quarto de ponto da tela, vale a pintura anterior, por no máximo três quadros.
    bool Igual()
    {
        if (vista == null || pintadoHa > 0.11 || Mexendo || Passo != passoVisto || expressao != caraVista || !Quietos.Contains(estado)) return false;
        if (Passo != null && (Passo.Fundo != null || Passo.Palco != null || Passo.Objeto != null || Passo.Carne != null || Passo.Falha || Passo.Sozinho || Passo.Esconde > 0) || Math.Abs(mole) > 0.001) return false;
        for (int i = 0; i < Quantos; i++) if (Math.Abs(pose[i] - vista[i]) * (i == Achata ? 140 : 1) > 0.25 / nitidez) return false;
        return true;
    }

    public static double Suave(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

    // Sério ou encantado, ele puxa a venda para o pescoço e o cabelo cai; depois puxa de volta. Sapeca, levanta um canto e espia.
    void MexerVenda(Estado e, double passou)
    {
        if (expressao != Personagem.Fechado) { serio = expressao == Personagem.Bravo || expressao == Personagem.Encantado; espiando = expressao == Personagem.Sapeca; } // piscar não mexe na venda
        Func<double, bool, double, double> ir = (x, sim, dura) => Math.Max(0, Math.Min(1, x + (sim ? passou : -passou) / dura));
        // Uma coisa de cada vez: tira os óculos, puxa a venda da gola e só então sobe.
        semVenda = Visual != 0 || serio;
        oculos = ir(oculos, Visual == 2 && !serio && caida == 1, 1.1);
        guardada = ir(guardada, Visual != 0 && caida == 1, 0.4);
        caida = ir(caida, semVenda || oculos > 0 || guardada > 0, 0.95); espia = ir(espia, espiando, 0.7);
        for (int i = 0; i < 3; i++) { velozTopete += (((caida > 0.42 ? 1 : 0) - topete) * 190 - velozTopete * 13) * passou / 3; topete += velozTopete * passou / 3; }

        bool apoiado = e == Estado.Engatinhando || e == Estado.Deitado || e == Estado.Dormindo || e == Estado.Escalando || e == Estado.Caindo || e == Estado.Arrastado || e == Estado.Vergonha;
        Func<double, double> vai = x => Suave(x / 0.28) * Suave((1 - x) / 0.24); // a mão chega, puxa e larga
        puxa = apoiado ? 0 : Math.Max(vai(caida), Math.Max(vai(espia), vai(oculos)));
        levaOculos = new Vector();
        if (puxa == 0) return;
        puxaLonge = Atirando || e == Estado.Mania && Gesto == "ergue"; // a mão de perto está ocupada
        int mao = puxaLonge ? MaoEX : MaoDX, cotovelo = puxaLonge ? CotoveloE : CotoveloD;
        Point pega = cab.Transform(Personagem.PegaVenda(caida, espia, puxaLonge));
        if (oculos > 0)
        {
            Point aba = cab.Transform(puxaLonge ? new Point(75, 174 + espia * 6) : new Point(147, 174 + espia * 6));
            pega = aba + (tron.Transform(new Point(puxaLonge ? -19 : 19, -3)) - aba) * (1 - Suave((oculos - 0.28) / 0.48));
            levaOculos = pega - aba;
        }
        pose[mao] += (pega.X - pose[mao]) * puxa; pose[mao + 1] += (pega.Y + 4 - pose[mao + 1]) * puxa; pose[cotovelo] += ((puxaLonge ? 1 : -1) - pose[cotovelo]) * puxa;
        Alcancar(puxaLonge ? ombroE : ombroD, mao, OssoDoBraco);
    }

    Matrix Encolhido() // perto do bolso, os óculos estão fechados na mão
    {
        double k = 0.5 + 0.5 * Suave((oculos - 0.28) / 0.48); Matrix m = Matrix.Identity;
        m.ScaleAt(k, k, puxaLonge ? 75 : 147, 174); return m;
    }

    void PorOculos(DrawingContext dc, Personagem.Tela t)
    {
        if (oculos < (puxa > 0 ? 0.28 : 0.5)) return; // ainda no bolso
        dc.PushTransform(new TranslateTransform(0, espia * 6)); Personagem.OculosRedondos(t); dc.Pop(); // sapeca, olha por cima deles
    }

    void Alcancar(Point de, int qual, double osso)
    {
        Vector d = new Point(pose[qual], pose[qual + 1]) - de;
        double limite = osso * 1.97;
        if (d.Length <= limite) return;
        pose[qual] = de.X + d.X / d.Length * limite; pose[qual + 1] = de.Y + d.Y / d.Length * limite;
    }

    // ---------- desenho ----------

    public static Matrix Encaixe(double x, double y, double graus) { Matrix m = Matrix.Identity; m.Rotate(graus); m.Translate(x, y); return m; }

    protected override void OnRender(DrawingContext dc)
    {
        if (pose == null) return;
        Matrix tudo = Matrix.Identity;
        double alto = pose[Achata] + baque;
        tudo.ScaleAt(2 - alto, alto, Meio, Chao);
        // Pendurado, gira em volta do ponto em que a pessoa segura; na rede, em volta das cordas. Solto, só troca de eixo quando já está reto, para não dar um pulo.
        if (estado == Estado.Arrastado) eixo = Pego.Onde; else if (estado == Estado.Dormindo) eixo = new Point(Meio, 170); else if (Math.Abs(pose[Giro]) < 1) eixo = new Point(Meio, 105);
        tudo.RotateAt(pose[Giro], eixo.X, eixo.Y);
        tudo.ScaleAt((vira > 0 ? -1 : 1) * (0.62 + 0.38 * Math.Abs(vira)), 1, Meio, 0); // ao virar, estreita e passa de frente
        Apoiar(dc);

        Point quadrilE = tron.Transform(new Point(-8, -2)), quadrilD = tron.Transform(new Point(9, -2));
        Point maoE = new Point(pose[MaoEX], pose[MaoEY]), maoD = new Point(pose[MaoDX], pose[MaoDY]);
        bool naMesa = estado == Estado.Mesa, rede = estado == Estado.Dormindo, mania = estado == Estado.Mania, voando = estado == Estado.Voando, acenando = estado == Estado.Acenando || estado == Estado.Caindo, preso = estado == Estado.Arrastado;
        bool maosNaFrente = pose[Nuca] < 0.5 && (naMesa || preso || acenando || mania || estado == Estado.Escalando || estado == Estado.Lendo || estado == Estado.Vergonha || estado == Estado.Parado && (Quem.Pose == "cruza" || Quem.Pose == "junta")),
            pernasNaFrente = (estado == Estado.Sentado || estado == Estado.Beirada || estado == Estado.Lendo || estado == Estado.Vergonha || mania && (Gesto == "come" || Gesto == "senta") || voando && Quem.Voo == "flutua" || preso && Pego.Jeito == "lotus");

        var t = new Personagem.Tela(dc, Quem.Traco);
        Action<Personagem.Tela, double> coisa = preso ? Pego.Objeto : Passo == null ? Quem.Objeto : Passo.Objeto;
        if (Passo != null && Passo.Falha) // imagem falhando, como um holograma
        {
            double f = Math.Sin(tempo * 47) + Math.Sin(tempo * 31);
            tudo.Translate(f > 1.1 ? 9 : f < -1.2 ? -7 : 0, 0);
            for (int i = 0; i < 4; i++) dc.DrawRectangle(Personagem.Tela.Tinta(i % 2 == 0 ? Color.FromArgb(150, 80, 230, 255) : Color.FromArgb(150, 255, 60, 90)), null, new Rect(50 + i * 13 + f * 14, 90 + (i * 53 + tempo * 90) % 200, 70 + f * 20, 3));
        }
        dc.PushTransform(new MatrixTransform(tudo));
        if (Passo != null && Passo.Fundo != null) Passo.Fundo(t, NoPasso);
        if (Passo != null && Passo.Sozinho) { dc.Pop(); return; } // a cena desenha o corpo
        bool some = Passo != null && Passo.Esconde > 0;
        if (some) { dc.PushClip(new RectangleGeometry(new Rect(-300, -300, 900, 300 + Passo.Esconde))); dc.PushTransform(new ScaleTransform(Passo.Encolhe, Passo.Encolhe, 125, 110)); }
        double carne = Passo != null && Passo.Carne != null ? Math.Max(0, Math.Min(1, Passo.Carne(NoPasso))) : 0;
        DrawingContext fora = dc;
        DrawingVisual solto = Math.Abs(mole) > 0.015 && !naMesa ? new DrawingVisual() : null; // o corpo é pintado à parte para depois entortar
        if (solto != null) { RenderOptions.SetBitmapScalingMode(solto, BitmapScalingMode.HighQuality); dc = solto.RenderOpen(); dc.PushTransform(new TranslateTransform(-AreaMole.X, -AreaMole.Y)); t = new Personagem.Tela(dc, Quem.Traco); }
        if (rede) Rede(dc, false);
        if (voando && Quem.Voo == "jato") foreach (Point j in new[] { maoE, maoD, new Point(pose[PeEX], pose[PeEY]), new Point(pose[PeDX], pose[PeDY]) }) Chama(t, j, j == maoE || j == maoD ? 0.7 : 1);
        if (voando && Quem.Voo == "flutua") t.Brilho(125, 292, 34, "#A46BFF", 0.45);
        if (preso && Pego.Jeito == "capacete") foreach (Point j in new[] { new Point(pose[PeEX], pose[PeEY]), new Point(pose[PeDX], pose[PeDY]) }) if (Math.Sin(tempo * 7 + j.X * 0.1) > -0.2) Chama(t, j, 0.5 + 0.2 * Math.Sin(tempo * 23)); // os jatos falham
        // Sentado, a capa se junta no chão; deitado, o cabelo comprido também.
        Matrix panos = Matrix.Identity, atras = Matrix.Identity;
        if (Quem.Capa && pernasNaFrente && estado != Estado.Beirada) panos.ScaleAt(1.08, 0.82, 0, -46);
        if (estado == Estado.Deitado) atras.ScaleAt(1.04, 0.62, Meio, 150);
        if (Quem.Capa && estado == Estado.Deitado) panos.ScaleAt(0.5, 0.95, -4, -46); // de bruços, a capa cai sobre as costas em vez de ficar em pé
        Geometry limite = rede ? NaRede : estado == Estado.Beirada || estado == Estado.Arrastado ? null : NoChao; // nada atravessa o chão nem o pano da rede
        if (limite != null) dc.PushClip(limite);
        var papel = Passo as Papel;
        bool sacou = !Quem.Capa && (Atirando || (papel != null ? papel.Sacou : mania && (Gesto == "escudo" || coisa != null && Quem.Volta && Gesto != "come" && coisa != Personagem.Caneca && coisa != Personagem.CanecaAtras))); // escudo e espada saem das costas quando vão para a mão
        if (preso) { sacou = Quem.Capa; panos.Translate(Pego.Leva.X, Pego.Leva.Y); }
        if (!sacou) capa.Desenhar(dc, costas, panos * tron);
        bool pende = fios != null && rede; // as mechas pendem para fora da rede; o pano da frente cobre o resto
        if (pende) dc.Pop();
        if (fios != null) fios.DesenharAtras(dc, cab); else curtoTras.Desenhar(dc, atras * cab);
        if (limite != null && !pende) dc.Pop();
        if (preso && !Pego.PorCima) Roteiro.Puxar(t, Pego, tron, maoD, tempo);
        if (voando && Quem.NoVoo != null) Segura(dc, t, maoE, Quem.NoVoo);
        int gesto = acenando || estado == Estado.Vergonha ? 1 : voando && Quem.NoVoo != null || estado == Estado.Parado && Quem.Pose == "peito" ? 2 : mania && papel != null && MaoAberta.Contains(Gesto) ? 1 : Quem.Pose == "bolso" && (estado == Estado.Parado || estado == Estado.Andando) && puxa < 0.1 ? 3 : 0;
        bool puxaE = puxa > 0.02 && puxaLonge, puxaD = puxa > 0.02 && !puxaLonge;
        if ((!maosNaFrente || acenando) && !puxaE) Braco(dc, ombroE, maoE, pose[CotoveloE], false, gesto, false);
        if (!naMesa && !pernasNaFrente) Pernas(dc, quadrilE, quadrilD, false);
        if (limite != null) dc.PushClip(limite);
        bool sentada = pernasNaFrente && Quem.Saia != null;
        if (sentada) dc.PushClip(new RectangleGeometry(new Rect(-60, -80, 120, 82), 0, 0, new MatrixTransform(tron))); // a saia de quando está em pé não aparece por baixo
        // Quem nasce por cima da roupa tem o contorno por baixo dela: só aparece onde passa do corpo.
        double rBraco = 6.5 * Quem.Grosso * 1.1, rCoxa = Quem.AteOndeCalca > 0 ? 8.7 * Quem.Grosso * 1.1 : 6.5;
        dc.DrawEllipse(null, contorno, ombroD, rBraco, rBraco); if (maosNaFrente && !acenando || puxaE) dc.DrawEllipse(null, contorno, ombroE, rBraco, rBraco);
        if (pernasNaFrente) { dc.DrawEllipse(null, contorno, quadrilE, rCoxa, rCoxa); dc.DrawEllipse(null, contorno, quadrilD, rCoxa, rCoxa); }
        roupa.Desenhar(dc, lado > 0 ? troncoVirado : tronco, tron);
        if (sentada) dc.Pop();
        if (limite != null) dc.Pop();
        if (pernasNaFrente) Pernas(dc, quadrilE, quadrilD, true);
        if (sentada) SaiaSentada(dc, t, tron, quadrilE, quadrilD);
        if (!maosNaFrente && !puxaD) Braco(dc, ombroD, maoD, pose[CotoveloD], true, gesto, true);
        if (rede) Rede(dc, true);
        Imagem(dc, cabeca, Personagem.AreaCabeca, cab);
        Matrix rosto = Matrix.Identity;
        rosto.Translate(olhando.X * 2.2, olhando.Y * 2);
        bool temVenda = Quem.FranjaSolta != null, abaixada = temVenda && caida < 0.8 && (caida > 0.2 || semVenda); // só abre os olhos quando a venda já passou
        int visto = abaixada ? Personagem.Fechado : expressao;
        Imagem(dc, expressoes[visto], Personagem.AreaRosto, rosto * cab);
        dc.PushTransform(new MatrixTransform(rosto * cab)); Quem.PintarRosto(new Personagem.Tela(dc, Quem.Traco) { Camada = 1, Mira = new Vector(olhos.X * 3.4, olhos.Y * 2.2) }, visto); dc.Pop();
        Imagem(dc, cilios[visto], Personagem.AreaRosto, rosto * cab);
        Pontas frente = curto;
        Matrix cai = Matrix.Identity;
        if (temVenda)
        {
            dc.PushTransform(new MatrixTransform(rosto * cab)); if (guardada < 1) { dc.PushOpacity(1 - guardada); Personagem.Venda(t, caida, oculos > 0 ? 0 : espia); dc.Pop(); } if (levaOculos.Length < 1) PorOculos(dc, t); dc.Pop();
            // O cabelo em pé abaixa até a altura do cabelo solto, troca, e as mechas terminam de cair.
            if (topete > 0.5) { frente = curtoSolto; cai.ScaleAt(0.86 + 0.14 * topete, 0.1 + 0.9 * topete, 122, 84); } else cai.ScaleAt(1, 1 - 0.66 * topete, 122, 142);
        }
        if (estado == Estado.Deitado) dc.PushClip(NoChao);
        if (fios != null) fios.DesenharFrente(dc, cab); else frente.Desenhar(dc, cai * cab);
        if (estado == Estado.Deitado) dc.Pop();
        if (naMesa)
        {
            dc.Pop();
            dc.PushTransform(new ScaleTransform(0.86, 0.86, 131, 296));
            dc.DrawImage(teclado, Personagem.AreaMesa);
            dc.Pop();
            dc.DrawGeometry(Brushes.White, contorno, Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M{0},282 C{0},272 {1},272 {1},282 C{1},290 {0},290 {0},282 Z", xMouse - 8, xMouse + 8)));
            dc.PushTransform(new MatrixTransform(tudo));
        }
        if (temVenda && levaOculos.Length >= 1) { dc.PushTransform(new MatrixTransform(Encolhido() * cab * Encaixe(levaOculos.X, levaOculos.Y, 0))); PorOculos(dc, t); dc.Pop(); }
        if (preso && Pego.PorCima) Roteiro.Puxar(t, Pego, tron, maoD, tempo);
        bool segura = (mania || preso) && coisa != null, naDireita = !preso && (Gesto == "ergue" || Gesto == "toca");
        if (segura && puxa < 0.5) Segura(dc, t, naDireita ? maoD : maoE, coisa);
        if (estado == Estado.Lendo) Livro(t);
        if (maosNaFrente && !acenando || puxaE) Braco(dc, ombroE, maoE, pose[CotoveloE], false, puxaE && puxa > 0.6 || segura && Gesto != "ergue" ? 2 : mania && MaoAberta.Contains(Gesto) ? 1 : gesto, true); // o de trás primeiro
        if (maosNaFrente || puxaD) Braco(dc, ombroD, maoD, pose[CotoveloD], true, puxaD && puxa > 0.6 || segura && (naDireita || Gesto == "mira" || Gesto == "come") ? 2 : gesto, true);
        if (ComSinal) { dc.PushTransform(new MatrixTransform(cab)); Personagem.Simbolo(t, sinal, sinalHa); dc.Pop(); }
        if (solto != null) { dc.Pop(); dc.Close(); dc = fora; t = new Personagem.Tela(dc, Quem.Traco); Entortar(t, solto, carne); }
        if (some) { dc.Pop(); dc.Pop(); }
        if (Passo != null && Passo.Palco != null) Passo.Palco(t, NoPasso);
        else if (mania && Passo == null && Quem.Efeito != null) Quem.Efeito(t, tempo);
        dc.Pop();
        if (rede) for (int i = 0; i < 3; i++)
        {
            double f = (tempo * 0.35 + i / 3.0) % 1; // zzz sobe e some
            var z = new FormattedText("z", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), 14 + f * 16,
                new SolidColorBrush(Color.FromArgb((byte)(230 * (1 - f)), 90, 110, 190)), 1);
            dc.DrawText(z, new Point((lado > 0 ? 60 : 180) + Math.Sin(f * 5) * 5 - lado * f * 14, 128 - f * 62));
        }
    }

    static readonly Brush noPiso = Sombrear();
    static Brush Sombrear()
    {
        var b = new RadialGradientBrush(Color.FromArgb(150, 10, 8, 30), Color.FromArgb(0, 10, 8, 30));
        b.GradientStops.Insert(1, new GradientStop(Color.FromArgb(115, 10, 8, 30), 0.5)); b.Freeze(); return b;
    }

    // Sombra e poeira ficam no piso. Subindo, a sombra encolhe e clareia até sumir.
    void Apoiar(DrawingContext dc)
    {
        const double Some = 52; // abaixo disso a janela do boneco acaba
        if (Voo < Some && estado != Estado.Mesa && estado != Estado.Escalando && estado != Estado.Beirada && estado != Estado.Arrastado && (Passo == null || Passo.Esconde == 0))
        {
            double longe = Math.Max(0, Voo) / Some, x = vira > 0 ? 2 * Meio - sombraX : sombraX;
            dc.PushOpacity(Math.Sqrt(1 - longe));
            dc.DrawEllipse(noPiso, null, new Point(x, 287 + Math.Max(0, Voo)), sombraL * (1 - 0.35 * longe), 7.5 * (1 - 0.35 * longe));
            dc.Pop();
        }
        if (poeira >= 0.6 || double.IsInfinity(Voo)) return; // rolando, a poeira giraria junto
        double s = poeira / 0.6;
        dc.PushOpacity(0.85 * (1 - s));
        for (int i = 0; i < 6; i++) { double r = (8 - i / 2 * 2) * (0.6 + s * 0.7); dc.DrawEllipse(Personagem.Tela.Tinta(Color.FromRgb(0xEC, 0xE5, 0xD8)), null, new Point(Meio + (i % 2 * 2 - 1) * (26 + i / 2 * 13 + s * 34), 285 - i / 2 * 3 - s * 12), r, r * 0.8); }
        dc.Pop();
    }

    static readonly Rect AreaMole = new Rect(-30, -20, 330, 330);

    // Desenha o corpo em faixas finas, cada uma mais larga, mais baixa ou mais para o lado que a outra: ele incha, entorta e afunda. A carne se espalha a partir do peito.
    void Entortar(Personagem.Tela t, Visual corpo, double carne)
    {
        DrawingContext dc = t.Dc;
        if (molde == null)
        {
            Func<RenderTargetBitmap> folha = () => new RenderTargetBitmap((int)Math.Ceiling(AreaMole.Width * nitidez), (int)Math.Ceiling(AreaMole.Height * nitidez), 96 * nitidez, 96 * nitidez, PixelFormats.Pbgra32);
            molde = folha(); moldado = folha(); borda = folha();
        }
        molde.Clear(); molde.Render(corpo);
        BitmapSource pronto = molde;
        var tudo = new Rect(0, 0, AreaMole.Width, AreaMole.Height);
        if (carne > 0)
        {
            var v = new DrawingVisual();
            using (DrawingContext d = v.RenderOpen())
            {
                d.DrawImage(molde, tudo);
                d.PushOpacityMask(new ImageBrush(molde) { ViewportUnits = BrushMappingMode.Absolute, Viewport = tudo }); d.PushTransform(new TranslateTransform(-AreaMole.X, -AreaMole.Y));
                d.DrawGeometry(Tinta(Quem.Pele), Personagem.Tela.Caneta("#E3BE9A", 5), Roteiro.Mancha(carne, NoPasso));
                d.Pop(); d.Pop();
            }
            moldado.Clear(); moldado.Render(v);
            pronto = moldado;
            // A carne apaga o contorno do corpo; este fica por fora dele, atrás da massa, e os dois viram uma forma só.
            using (DrawingContext d = v.RenderOpen())
                for (int i = 0; i < 8; i++) { double g = 2.4 * Math.Min(1, carne * 5); d.PushTransform(new TranslateTransform(Math.Cos(i * Math.PI / 4) * g, Math.Sin(i * Math.PI / 4) * g)); d.PushOpacityMask(new ImageBrush(molde)); d.DrawRectangle(contorno.Brush, null, tudo); d.Pop(); d.Pop(); }
            borda.Clear(); borda.Render(v);
            EmFaixas(dc, borda, carne);
            Roteiro.Massa(t, carne, NoPasso);
        }
        EmFaixas(dc, pronto, carne);
    }

    void EmFaixas(DrawingContext dc, ImageSource pronto, double carne)
    {
        const double faixa = 2, ombro = 92;
        double treme = Math.Min(1, Math.Abs(mole) * 4), some = Math.Max(0, (carne - 0.75) / 0.25);
        Func<double, double> altura = h => Math.Min(h, ombro) * (1 - 0.72 * mole) + Math.Max(0, h - ombro) * (1 - 0.34 * mole - 0.3 * some);
        dc.PushOpacity(1 - some * some); // a largura muda aos poucos de uma faixa para a outra: de repente, a borda do cabelo vira serrilha
        for (double h = -8; h < 300; h += faixa)
        {
            double de = altura(h), k = (altura(h + faixa) - de) / faixa, y = Chao - h - faixa;
            double largo = (1 + mole * (0.52 - 0.37 * Suave((h - 20) / 160)) + treme * 0.1 * Math.Sin(h * 0.055 - tempo * 13)) * (1 - 0.35 * some), vai = treme * 9 * Math.Sin(h * 0.022 + tempo * 7) * Math.Min(1, Math.Max(0, h) / 90);
            dc.PushTransform(new MatrixTransform(largo, 0, 0, k, Meio - Meio * largo + vai, Chao - de - (Chao - h) * k));
            dc.PushClip(new RectangleGeometry(new Rect(AreaMole.X, y - 0.5, AreaMole.Width, faixa + 1)));
            dc.DrawImage(pronto, AreaMole);
            dc.Pop(); dc.Pop();
        }
        dc.Pop();
    }

    void Segura(DrawingContext dc, Personagem.Tela t, Point mao, Action<Personagem.Tela, double> coisa)
    {
        dc.PushTransform(new TranslateTransform(mao.X, mao.Y));
        dc.PushTransform(new RotateTransform(estado == Estado.Mania && Gesto == "bebe" ? Math.Max(0, (mao.X - GoleDe) / (GoleAte - GoleDe)) * 24 : 0)); // vira para beber
        coisa(t, Passo == null ? tempo : NoPasso);
        dc.Pop(); dc.Pop();
    }

    void Chama(Personagem.Tela t, Point de, double tamanho)
    {
        double f = 1 + Math.Sin(tempo * 38 + de.X) * 0.18;
        t.Dc.PushTransform(new MatrixTransform(new Matrix(tamanho, 0, 0, tamanho, 0, 0) * Encaixe(de.X, de.Y, -42)));
        t.Brilho(0, 14, 17, "#FFB13B", 0.8);
        string g = string.Format(CultureInfo.InvariantCulture, "M-6,4 C-9,14 -4,{0} 0,{1} C4,{0} 9,14 6,4 Z", 22 * f, 34 * f);
        t.Forma(g, "#FF9A2E", 1.4); t.Forma(string.Format(CultureInfo.InvariantCulture, "M-3,4 C-5,11 -2,{0} 0,{1} C2,{0} 5,11 3,4 Z", 14 * f, 21 * f), "#FFF3B8", 0);
        t.Dc.Pop();
    }

    void Livro(Personagem.Tela t)
    {
        t.Forma("M123,250 C116,245 106,245 98,248 L95,271 C104,268 115,268 123,273 C131,268 142,268 151,271 L148,248 C140,245 130,245 123,250 Z", Quem.Destaque);
        t.Linha("M123,251 L123,272 M101,252 C107,249.6 113,250 118,252 M128,252 C133,250 139,249.6 145,252", "#66000000", 1.3);
    }

    static void Imagem(DrawingContext dc, ImageSource i, Rect area, Matrix m)
    {
        dc.PushTransform(new MatrixTransform(m));
        dc.DrawImage(i, area);
        dc.Pop();
    }

    void Pernas(DrawingContext dc, Point quadrilE, Point quadrilD, bool nasce)
    {
        Perna(dc, quadrilE, new Point(pose[PeEX], pose[PeEY]), pose[JoelhoE], pose[GiroPeE], false, nasce);
        Perna(dc, quadrilD, new Point(pose[PeDX], pose[PeDY]), pose[JoelhoD], pose[GiroPeD], true, nasce);
    }

    // Sentada, a saia sai da cintura, cobre as coxas e termina antes do joelho. "em" acha um ponto do pano: u atravessa, de cima para baixo; v vai da cintura à barra.
    void SaiaSentada(DrawingContext dc, Personagem.Tela t, Matrix tron, Point quadrilE, Point quadrilD)
    {
        const double piso = 287.6;
        Func<Point, double, double, double, Point> naCoxa = (q, pe, y, lado) =>
        {
            Vector d = Junta(q, new Point(pose[(int)pe], pose[(int)pe + 1]), OssoDaPerna, pose[(int)y]) - q;
            var cima = new Vector(d.Y, -d.X); cima.Normalize(); if (cima.Y > 0) cima = -cima;
            return q + d * 0.86 + cima * lado;
        };
        Point frente = tron.Transform(new Point(-15.5, -13)), meio = tron.Transform(new Point(18, -14)), atras = tron.Transform(new Point(22, 9)), alto = naCoxa(quadrilE, PeEX, JoelhoE, 10.5), baixo = naCoxa(quadrilD, PeDX, JoelhoD, -10.5);
        if (estado != Estado.Beirada) { atras.Y = piso; baixo.Y = piso; } // no chão, o pano assenta
        Func<Point, Point, Point, double, Point> curva = (a, b, c, k) => new Point((1 - k) * (1 - k) * a.X + 2 * k * (1 - k) * b.X + k * k * c.X, (1 - k) * (1 - k) * a.Y + 2 * k * (1 - k) * b.Y + k * k * c.Y);
        var barra = new Point((alto.X + baixo.X) / 2 - 7, (alto.Y + baixo.Y) / 2);
        Func<double, double, Point> em = (u, v) =>
        {
            Point a = curva(frente, meio, atras, u), b = curva(alto, barra, baixo, u);
            return a + (b - a) * v + new Vector(0, -4 * Math.Sin(Math.PI * v) * (1 - u)); // o pano arredonda por cima da coxa
        };
        Geometry forma = Geometry.Parse(Personagem.Fio(em, true, 0) + Personagem.Fio(em, false, 1).Replace('M', 'L') + Personagem.Fio((u, v) => em(1, 1 - v), true, 1).Replace('M', 'L') + Personagem.Fio((u, v) => em(1 - u, 0), false, 0).Replace('M', 'L') + "Z");
        dc.DrawGeometry(Tinta(Quem.Saia), null, forma);
        dc.PushClip(forma);
        Quem.NaSaia(t, em);
        dc.DrawGeometry(null, new Pen(sombra, 15), Geometry.Parse(Personagem.Fio(em, true, 1)));
        dc.Pop();
        dc.DrawGeometry(null, contorno, forma);
    }

    void Perna(DrawingContext dc, Point quadril, Point pe, double dobra, double giro, bool perto, bool nasce)
    {
        Point joelho = Junta(quadril, pe, OssoDaPerna, dobra);
        var t = new Personagem.Tela(dc, Quem.Traco);
        double g = Quem.Grosso * 1.1, b = Quem.BocaCalca, ate = Quem.AteOndeCalca * 2;
        bool curta = ate <= 1, fechada = Fechada(quadril, joelho, pe);
        Action<bool> calca = cima => Parte(dc, quadril, joelho, pe, 0, ate, Quem.Calca, cima, nasce, 0, 17.4 * g, 16.4 * g, 15 * g, 13.8 * g + (b - 12) * 0.5, b * g);
        Action<bool> pano = cima =>
        {
            if (ate < 2) Parte(dc, quadril, joelho, pe, 0, 2, Quem.Pele, cima, nasce, curta ? 0 : ate, 13, 12, 10.4, 10.6, 8.4);
            if (ate > 0 && (!curta || cima && fechada)) calca(cima);
            if (Quem.Bota != null) Parte(dc, quadril, joelho, pe, Quem.InicioBota, 2, Quem.Bota, cima, nasce, 0, 16.4 * g, 16 * g, 14.6 * g, 13.4);
        };
        pano(true); if (fechada) NoOsso(t, quadril, joelho, Quem.NaCoxa, perto);
        dc.PushTransform(new MatrixTransform(Encaixe(pe.X, pe.Y, giro)));
        t.Lisa(Sapato, Quem.Sapato); t.Lisa("M7.4,-2 C8.6,1 8.4,4 7.6,6 L-3,6 C2,4 5,1 5,-5 Z", "#30000014");
        t.Lisa("M-17.4,3 L9.4,3 L8.6,6.2 L-14,6.2 C-16.4,6 -17.6,4.6 -17.4,3 Z", Quem.Sola ?? Personagem.Tela.Tom(Quem.Sapato, 0.62)); t.Linha("M-17.2,2.8 L9.2,2.8", Quem.Traco, 1.1);
        t.Banho(Personagem.Tela.Ler(Sapato), luzDoSapato);
        t.Linha("M-9,-4.4 L-6.6,-1.6 M-11.8,-3.2 L-9.6,-0.6", Quem.Traco, 1.2); t.Contorno(Personagem.Tela.Ler(Sapato), 2);
        dc.Pop();
        pano(false); if (ate > 0 && curta && !fechada) calca(true);
        if (!fechada) NoOsso(t, quadril, joelho, Quem.NaCoxa, perto);
        NoOsso(t, joelho, pe, Quem.NaCanela, perto);
    }

    void Braco(DrawingContext dc, Point ombro, Point mao, double dobra, bool perto, int gesto, bool nasce)
    {
        Point cotovelo = Junta(ombro, mao, OssoDoBraco, dobra);
        var t = new Personagem.Tela(dc, Quem.Traco);
        string manga = perto && Quem.MangaD != null ? Quem.MangaD : Quem.Manga;
        double ate = perto && !double.IsNaN(Quem.AteOndeMangaD) ? Quem.AteOndeMangaD : Quem.AteOndeManga, g = Quem.Grosso * 1.1, b = Quem.BocaManga;
        Vector fim = mao - cotovelo;
        bool coberta = Quem.MangaComprida && gesto == 0;
        if (coberta && fim.Length > 0) mao += fim / fim.Length * 6;
        bool curta = ate * 2 <= 1, fechada = Fechada(ombro, cotovelo, mao);
        Action<bool> veste = cima => Parte(dc, ombro, cotovelo, mao, 0, ate * 2, manga, cima, nasce, 0, 13 * g, 12.6 * g, 11.6 * g, 11 * g + Math.Max(0, b - 11) * 0.6, b);
        Action<bool> pano = cima =>
        {
            if (ate < 1) Parte(dc, ombro, cotovelo, mao, 0, 2, Quem.Pele, cima, nasce, curta ? 0 : ate * 2, 11.4 * g, 11.6 * g, 9.6 * g, 10 * g, 8);
            if (ate > 0 && (!curta || cima && fechada)) veste(cima);
            if (Quem.Luva != null) Parte(dc, ombro, cotovelo, mao, Quem.InicioLuva, 2, Quem.Luva, cima, nasce, 0, 13.4 * g, 12.6 * g, 10.4);
        };
        pano(true); if (fechada) NoOsso(t, ombro, cotovelo, Quem.NoBraco, perto);
        dc.PushTransform(new MatrixTransform(Encaixe(mao.X, mao.Y, Math.Atan2(fim.Y, fim.X) * 180 / Math.PI)));
        string cor = perto && Quem.MaoD != null ? Quem.MaoD : Quem.Mao ?? Quem.Pele;
        if (gesto == 3) { } // no bolso
        else if (coberta) t.Forma("M-3,-5 C3,-6 5,-4.6 5,-2.6 C7,-2 7,0.6 5.4,1.2 C6,3 4,5 -3,5 Z", cor, 1.6);
        else if (gesto == 1)
        {
            dc.DrawGeometry(null, new Pen(contorno.Brush, 7.6) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, Dedos);
            t.Forma("M-3,-4.4 C0,-6 5,-6 7,-4 C9,-1.6 9,2 7,4.2 C4,6.4 0,6 -3,4.2 Z", cor, 2);
            dc.DrawGeometry(null, new Pen(Tinta(cor), 3.8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, Dedos);
            t.Linha("M1.6,2.6 C3.6,2 4.6,0.4 4.4,-1.6", Personagem.Tela.Tom(cor, 0.68), 1.1);
        }
        else if (gesto == 2) { t.Forma("M-3,-4.6 C1,-6.6 7,-6.2 8.6,-3.4 C10,0 9.4,4 6.8,5.4 C3,6.8 -1,5.8 -3,4.6 Z", cor, 2); t.Linha("M8.8,-1.8 L4.4,-1.6 M9.2,0.8 L4.6,1 M8,3.4 L4.4,3.4 M4.4,-4.4 C3.4,-1.6 3.4,1.6 4,4.4", Quem.Traco, 1.1); }
        else { t.Forma("M-3,-4.2 C2,-5.4 7,-5 9.6,-2.8 C11.6,-0.6 10.8,2.8 8.2,4 C5.6,5 0,4.8 -3,4.2 Z", cor, 2); t.Forma("M0.4,1.6 C2,5.4 4.4,8 6.8,7.4 C8.4,6.4 7,3.8 5,1.4", cor, 1.4); t.Linha("M6.6,-3.4 L9.8,-1.4 M6,-1 L10.2,0.8", Quem.Traco, 1.1); }
        dc.Pop();
        pano(false); if (ate > 0 && curta && !fechada) veste(true);
        if (!fechada) NoOsso(t, ombro, cotovelo, Quem.NoBraco, perto);
        NoOsso(t, cotovelo, mao, Quem.NoAntebraco, perto);
        if (gesto != 3) return;
        dc.PushTransform(new MatrixTransform(Encaixe(mao.X, mao.Y, Math.Atan2(fim.Y, fim.X) * 180 / Math.PI))); // a boca do bolso, por cima do punho
        t.Forma("M-5,-5.4 L1,-4.6 L1,4.6 L-5,5.4 Z", Quem.Pele, 1.6); t.Lisa("M-0.6,-8 L7,-8 L7,8 L-0.6,8 Z", Quem.Calca); t.Pincel("M-1.6,-8 C0,-3 0,3 -1.6,8", Quem.Traco, 2.2);
        dc.Pop();
    }

    // Dobrado de verdade, o antebraço e a mão passam na frente do braço.
    static bool Fechada(Point a, Point junta, Point b) { return Math.Abs(Vector.AngleBetween(junta - a, b - junta)) > 115; }

    // Detalhes de um osso: deitado, x vai de 0 à ponta e y atravessa.
    static void NoOsso(Personagem.Tela t, Point de, Point ate, Action<Personagem.Tela, bool> detalhe, bool perto)
    {
        if (detalhe == null) return;
        Vector d = ate - de;
        t.Dc.PushTransform(new MatrixTransform(Encaixe(de.X, de.Y, Math.Atan2(d.Y, d.X) * 180 / Math.PI)));
        detalhe(t, perto);
        t.Dc.Pop();
    }

    // Onde fica o cotovelo ou o joelho, com dois ossos iguais. dobra diz o lado; perto de zero, a dobra aponta para quem olha.
    static Point Junta(Point de, Point ate, double osso, double dobra)
    {
        Vector d = ate - de;
        double sobra = osso * osso - d.LengthSquared / 4;
        Point meio = de + d / 2;
        if (sobra <= 0 || d.Length < 0.1) return meio;
        var lado = new Vector(-d.Y, d.X);
        lado.Normalize();
        return meio + lado * Math.Sqrt(sobra) * Math.Max(-1, Math.Min(1, dobra * 2.2));
    }

    // Metade de um braço ou perna: a de cima vai até a junta, a de baixo passa por cima dela. de e ate vão de 0 (ombro) a 2 (mão), e as larguras se espalham entre os dois.
    // Por fora, a dobra faz ponta; por dentro, o contorno de baixo entra um pouco no de cima e vira o vinco. nasce: o ombro ou o quadril sai do corpo, sem contorno em volta.
    void Parte(DrawingContext dc, Point a, Point junta, Point b, double de, double ate, string cor, bool cima, bool nasce, double desde, params double[] larguras)
    {
        if (cima ? Math.Max(de, desde) >= 1 : ate <= 1) return;
        double u0 = Math.Max(desde, cima ? de : Math.Max(1, de)), u1 = cima ? Math.Min(1, ate) : ate, giro = Vector.AngleBetween(junta - a, b - junta), fora = giro > 0 ? -1 : 1, osso = (cima ? junta - a : b - junta).Length;
        Vector d = osso < 0.01 ? new Vector(0, 1) : (cima ? junta - a : b - junta) / osso, n = new Vector(-d.Y, d.X);
        Func<double, double> meia = u => { double k = (u - de) / (ate - de) * (larguras.Length - 1); int m = Math.Max(0, Math.Min((int)k, larguras.Length - 2)); return (larguras[m] + (larguras[m + 1] - larguras[m]) * (k - m)) / 2; };
        Func<double, double, Point> em = (u, lado) => (cima ? a + (junta - a) * u : junta + (b - junta) * (u - 1)) + n * meia(u) * lado;
        const int Q = 5;
        Func<double, double, double, IEnumerable<Point>> fio = (de1, ate1, lado) => Enumerable.Range(0, Q + 1).Select(q => em(de1 + (ate1 - de1) * q / Q, lado));
        // A ponta do cotovelo ou do joelho: uma curva por fora, que começa um pouco antes da junta e acaba um pouco depois.
        bool acaba = !cima || ate <= 1, segue = de < 1 && ate > 1 && desde < 1, dobra = segue && !cima;
        const double Canto = 0.26;
        double abre = Math.Min(Math.Abs(giro), 178) * Math.PI / 360, corta = segue ? cima ? Math.Max(u0, 1 - Canto) : Math.Min(u1, 1 + Canto) : cima ? u1 : u0;
        Vector dCima = (junta - a) / Math.Max(0.01, (junta - a).Length), bico = dCima - d; if (bico.Length > 0.02) bico.Normalize(); else bico = n * fora;
        Func<double, IEnumerable<Point>> ponta = lado =>
        {
            double antes = Math.Max(de, 1 - Canto); Point p0 = a + (junta - a) * antes + new Vector(-dCima.Y, dCima.X) * meia(antes) * fora * lado, p1 = junta + bico * Math.Min(1.7, 1 / Math.Cos(abre)) * meia(1) * lado, p2 = em(corta, fora * lado);
            return Enumerable.Range(0, Q + 3).Select(q => { double v = q / (Q + 2.0), w = 1 - v; return new Point(w * w * p0.X + 2 * v * w * p1.X + v * v * p2.X, w * w * p0.Y + 2 * v * w * p1.Y + v * v * p2.Y); });
        };
        double emenda = meia(1) * Math.Tan(abre) / Math.Max(1, osso); // por dentro, as duas metades se encontram no meio da dobra; dobrada demais, a de baixo passa por cima
        Func<double, double, Geometry> faixa = (lo, hi) =>
        {
            var g = new StreamGeometry { FillRule = FillRule.Nonzero };
            using (StreamGeometryContext s = g.Open())
            {
                // o lado de fora para antes da junta, onde a ponta assume
                Func<double, double[]> vai = k => segue && k * fora > 0 ? cima ? new[] { u0, corta } : new[] { corta, u1 } : new[] { dobra && emenda < 0.8 ? Math.Min(u1, u0 + emenda * Math.Abs(k)) : u0, u1 };
                double[] x = vai(hi), y = vai(lo); bool inteira = lo * hi < 0; var meio = segue && inteira ? new[] { cima ? junta + bico * meia(1) * 0.5 : junta } : new Point[0];
                // sombra e luz nascem finas no ombro; na boca, tudo acompanha a curva do punho
                double borda1 = Math.Abs(hi) > Math.Abs(lo) ? hi : lo; bool afina = !inteira && cima && de == 0;
                Func<double, double, double, IEnumerable<Point>> lado = (de1, ate1, k) => Enumerable.Range(0, Q + 1).Select(q => { double u = de1 + (ate1 - de1) * q / Q; return em(u, afina ? borda1 + (k - borda1) * Math.Min(1, u / 0.4) : k); });
                var boca1 = acaba ? Enumerable.Range(1, Q).Select(q => { double k = hi + (lo - hi) * q / (Q + 1); return em(u1, k) + d * meia(u1) * 0.34 * Math.Sqrt(1 - k * k); }) : new Point[0];
                IEnumerable<Point> volta1 = boca1.Concat(lado(y[1], y[0], lo)); Point[] l = (cima ? lado(x[0], x[1], hi).Concat(meio).Concat(volta1) : lado(x[0], x[1], hi).Concat(volta1).Concat(meio)).ToArray();
                s.BeginFigure(l[0], true, true); s.PolyLineTo(l, false, false);
                if (dobra && (inteira || lo * fora > 0))
                {
                    double perto = Math.Min(Math.Abs(lo), Math.Abs(hi)), longe = Math.Max(Math.Abs(lo), Math.Abs(hi));
                    Point[] p = ponta(longe).Concat(inteira ? new[] { junta } : ponta(perto).Reverse()).ToArray(); s.BeginFigure(p[0], true, true); s.PolyLineTo(p, false, false);
                }
            }
            g.Freeze(); return g;
        };
        Brush tinta = Tinta(cor); double raio = meia(u0), boca = meia(u1);
        if (de == 0 && cima) dc.DrawEllipse(tinta, null, a, raio, raio);
        dc.DrawGeometry(tinta, null, faixa(-1, 1));
        dc.DrawGeometry(sombra, null, faixa(-1, -0.36));
        dc.DrawGeometry(Quem.Metal ? reflexo : luz, null, Quem.Metal ? faixa(0.42, 0.72) : faixa(0.66, 1));
        double vinco = !dobra ? 0 : u0 + emenda > u1 ? u1 - u0 : Math.Min(emenda, raio * (0.4 + 0.12 * Math.Max(0, 1 - emenda * osso / raio)) / Math.Max(1, osso)); // dobra leve não faz vinco
        var borda = new StreamGeometry();
        using (StreamGeometryContext s = borda.Open())
        {
            // sai pelo lado de dentro da dobra, dá a volta na boca e retorna pelo de fora
            s.BeginFigure(em(Math.Min(u1, u0 + vinco), -fora), false, false); s.PolyLineTo(fio(Math.Min(u1, u0 + vinco), u1, -fora).ToArray(), true, true);
            if (acaba) s.ArcTo(em(u1, fora), new Size(boca, boca * 0.34), Math.Atan2(n.Y, n.X) * 180 / Math.PI, false, fora < 0 ? SweepDirection.Counterclockwise : SweepDirection.Clockwise, true, true);
            else s.BeginFigure(em(corta, fora), false, false);
            s.PolyLineTo((cima ? fio(segue ? corta : u1, u0, fora) : fio(u1, corta, fora)).ToArray(), true, true);
            if (dobra) s.PolyLineTo(ponta(1).Reverse().ToArray(), true, true);
            if (de > 0 && (cima || de >= 1)) s.LineTo(em(u0, -fora), true, true);
        }
        borda.Freeze(); dc.DrawGeometry(null, risco, borda);
        if (de > 0 || !cima) return;
        var volta = new StreamGeometry();
        using (StreamGeometryContext s = volta.Open()) { s.BeginFigure(em(0, 1), false, false); s.ArcTo(em(0, -1), new Size(raio, raio), 0, false, SweepDirection.Clockwise, true, true); }
        volta.Freeze(); dc.DrawGeometry(null, nasce ? costura : risco, volta);
    }

    static readonly Brush sombra = Tinta("#3C000014"), luz = Tinta("#26FFF6E0"), reflexo = Tinta("#70FFFFFF");
    static readonly Pen costura = new Pen(Tinta("#C81E0E14"), 1.5);

    // A rede de dormir: a parte de trás e as estacas antes do corpo, o pano da frente depois.
    void Rede(DrawingContext dc, bool frente)
    {
        var t = new Personagem.Tela(dc, Quem.Traco);
        if (!frente)
        {
            t.Cordao("M48,206 L45,288", "#8A6248", 4); t.Cordao("M226,206 L230,288", "#8A6248", 4);
            t.Forma("M50,216 C84,238 190,238 224,216 C214,262 176,276 137,276 C98,276 60,262 50,216 Z", "#D9C489");
        }
        else
        {
            const string pano = "M50,217 C78,262 196,264 224,217 C218,268 180,287 137,287 C94,287 56,268 50,217 Z";
            t.Forma(pano, "#F3E3AE");
            t.Dentro(pano, d => d.Linha("M56,238 C90,274 184,274 218,238 M64,254 C96,282 178,282 210,254 M84,236 L92,290 M110,246 L113,290 M137,248 L137,290 M164,246 L161,290 M190,236 L182,290", "#D9C489", 1.6));
        }
    }

    const string Sapato = "M7.4,-7.4 C9.4,-3 9.8,2.6 8.6,6.2 L-14,6.2 C-18.6,5.6 -19,-0.6 -14.6,-3 C-11.4,-4.8 -8.6,-5.4 -7,-7.8 Z";
    static Geometry Fixa(string s) { Geometry g = Geometry.Parse(s); g.Freeze(); return g; }
    static readonly Geometry NoChao = Fixa("M-100,-200 L420,-200 L420,291 L-100,291 Z"), NaRede = Fixa("M-100,-200 L420,-200 L420,217 L224,217 C218,268 180,286 137,286 C94,286 56,268 50,217 L-100,217 Z");
    static readonly Geometry Dedos = Fixa("M5,-3.6 L10.6,-8.4 M6,-1.4 L13.4,-3.2 M6.4,0.8 L13.6,1.8 M5.6,2.8 L11.4,6.4 M0.4,3.4 L2.8,9.6");

    const string ModeloRelogio = @"
<Border xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Canvas.Left='193' Canvas.Top='242' Width='96' Height='54' CornerRadius='18' Background='#FFFDF6' BorderBrush='#2B2028' BorderThickness='2.2' Cursor='Hand' ToolTip='Clique ou role'>
  <StackPanel VerticalAlignment='Center'>
    <TextBlock x:Name='tempo' FontFamily='Segoe UI' FontWeight='Bold' FontSize='28' LineHeight='30' LineStackingStrategy='BlockLineHeight' Foreground='#4A3A44' HorizontalAlignment='Center'/>
    <Border Height='7' Width='72' CornerRadius='3.5' Background='#F0E4D8' HorizontalAlignment='Center' Margin='0,2,0,0'><Rectangle x:Name='barra' RadiusX='3.5' RadiusY='3.5' Width='72' Fill='#FF7F93' HorizontalAlignment='Left'/></Border>
  </StackPanel>
</Border>";
}

// Capa ou barra da roupa: uma corrente de quatro pedaços. Cada um segue o de cima com atraso, e é esse atraso que parece peso.
public class Balanco
{
    const int Passos = 16;
    readonly double raiz, ponta, forca, freio;
    readonly double[] graus = new double[4], veloz = new double[4];
    readonly Vector[] esquerda = new Vector[Passos + 1], direita = new Vector[Passos + 1], viraE = new Vector[Passos + 1], viraD = new Vector[Passos + 1]; // onde vai o meio de cada metade e quanto ela gira
    double tempo;

    public Balanco(double raiz, double ponta, double forca, double freio) { this.raiz = raiz; this.ponta = ponta; this.forca = forca; this.freio = freio; }

    // Graus: positivo leva as pontas para trás. abre separa os dois lados, como na queda.
    public void Passar(double alvo, double abre, double passou, double t)
    {
        tempo = t;
        for (int vez = 0; vez < 3; vez++)
            for (int i = 0; i < 4; i++)
            {
                double dt = Math.Min(0.1, passou) / 3;
                veloz[i] += (((i == 0 ? alvo * 0.7 : graus[i - 1] * 1.12) - graus[i]) * forca * (1.3 - i * 0.15) - veloz[i] * freio) * dt;
                graus[i] = Math.Max(-80, Math.Min(80, graus[i] + veloz[i] * dt));
            }
        double um = (ponta - raiz) / Passos, curto = 1 - Math.Min(0.36, abre / 180);
        esquerda[0] = direita[0] = new Vector();
        for (int i = 1; i <= Passos; i++)
        {
            double k = Math.Min(2.999, (i - 0.5) / Passos * 3), g = graus[(int)k] + (graus[(int)k + 1] - graus[(int)k]) * (k - (int)k), f = Math.Min(1, i / 5.0);
            double curva = abre * (0.25 + 1.3 * i / Passos), e = (g - curva) * f * Math.PI / 180, d = (g + curva) * f * Math.PI / 180;
            esquerda[i] = esquerda[i - 1] + new Vector(Math.Sin(e) * um * curto, (Math.Cos(e) * curto - 1) * um); direita[i] = direita[i - 1] + new Vector(Math.Sin(d) * um * curto, (Math.Cos(d) * curto - 1) * um);
            viraE[i] = new Vector(Math.Cos(e) - 1, -Math.Sin(e)); viraD[i] = new Vector(Math.Cos(d) - 1, -Math.Sin(d));
        }
    }

    Point Levar(Point p)
    {
        double u = Math.Max(0, (p.Y - raiz) / (ponta - raiz)), k = Math.Min(1, u) * (Passos - 0.001), f = k - (int)k, lado = Math.Max(0, Math.Min(1, 0.5 + p.X / 90));
        Vector e = esquerda[(int)k] + (esquerda[(int)k + 1] - esquerda[(int)k]) * f, d = direita[(int)k] + (direita[(int)k + 1] - direita[(int)k]) * f;
        const double meia = 14;
        e += (viraE[(int)k] * (1 - f) + viraE[(int)k + 1] * f) * (p.X + meia); d += (viraD[(int)k] * (1 - f) + viraD[(int)k + 1] * f) * (p.X - meia);
        // Uma onda leve percorre o pano.
        return p + e * (1 - lado) + d * lado + new Vector(Math.Sin(tempo * 2.3 - p.Y * 0.045 + p.X * 0.05) * u * 1.5, 0);
    }

    public void Desenhar(DrawingContext dc, List<Personagem.Peca> pecas, Matrix m) { Pintar(dc, pecas, (p, peca, figura, ponto) => Levar(p), m); }

    static readonly List<Point> linha = new List<Point>(256);

    // Pinta as peças gravadas, com cada ponto no lugar que levar diz.
    public static void Pintar(DrawingContext dc, List<Personagem.Peca> pecas, Func<Point, int, int, int, Point> levar, Matrix m) // além do ponto, o número da peça, da figura e dele
    {
        dc.PushTransform(new MatrixTransform(m));
        for (int n = 0; n < pecas.Count; n++)
        {
            Personagem.Peca p = pecas[n];
            if (p.Tipo == 2) { dc.Pop(); continue; }
            var g = new StreamGeometry { FillRule = p.Regra };
            using (StreamGeometryContext s = g.Open())
                for (int i = 0; i < p.Pontos.Length; i++)
                {
                    Point[] de = p.Pontos[i]; IList<Point> a = de;
                    if (!p.Duro) { linha.Clear(); for (int j = 0; j < de.Length; j++) linha.Add(levar(de[j], n, i, j)); a = linha; }
                    s.BeginFigure(a[0], true, p.Fechada[i]); s.PolyLineTo(a, true, true);
                }
            g.Freeze();
            if (p.Tipo == 1) dc.PushClip(g); else dc.DrawGeometry(p.Tinta, p.Traco, g);
        }
        dc.Pop();
    }
}

// O que ele atira na aba do site bloqueado: um objeto girando em arco ou um raio. Onde vai de 0, na mão, a 1, na aba.
public class Alcance : FrameworkElement
{
    public Personagem Quem;
    public Point De, Alvo;
    public double Onde;
    public bool Bateu;

    protected override void OnRender(DrawingContext dc)
    {
        if (Quem == null) return;
        Vector d = Alvo - De;
        var t = new Personagem.Tela(dc, Quem.Traco);
        double depois = 1 - Onde;
        if (Quem.Raio != null)
        {
            Point ponta = De + d * (Bateu ? 1 : Onde), pe = De + d * (Bateu ? depois : 0);
            Color c = Personagem.Tela.Cor(Quem.Raio);
            string reta = string.Format(CultureInfo.InvariantCulture, "M{0:0.#},{1:0.#} L{2:0.#},{3:0.#}", pe.X, pe.Y, ponta.X, ponta.Y);
            t.Linha(reta, Color.FromArgb(70, c.R, c.G, c.B).ToString(), 20); t.Linha(reta, Quem.Raio, 10); t.Linha(reta, "#FFFFFF", 4.4);
            t.Brilho(ponta.X, ponta.Y, 40, Quem.Raio); t.Brilho(ponta.X, ponta.Y, 18, "#FFFFFF");
        }
        else
        {
            bool cai = Bateu && !Quem.Volta;
            Point p = cai ? Alvo + new Vector(depois * 46, depois * depois * 210 - depois * 50) : De + d * Onde + new Vector(0, -Math.Sin(Onde * Math.PI) * Math.Min(90, d.Length * 0.16));
            dc.PushOpacity(cai ? Math.Min(1, Onde * 2) : 1);
            dc.PushTransform(new MatrixTransform(Boneco.Encaixe(p.X, p.Y, (cai ? 720 + depois * 260 : Onde * 720) * Math.Sign(d.X == 0 ? 1 : d.X))));
            Quem.Arremesso(t, Onde);
            dc.Pop(); dc.Pop();
        }
        if (!Bateu) return;
        dc.PushOpacity(Onde); // a batida
        for (int i = 0; i < 9; i++)
        {
            double a = i * Math.PI * 2 / 9 + 0.3, r = 16 + depois * 34;
            t.Linha(string.Format(CultureInfo.InvariantCulture, "M{0:0.#},{1:0.#} L{2:0.#},{3:0.#}", Alvo.X + Math.Cos(a) * r, Alvo.Y + Math.Sin(a) * r, Alvo.X + Math.Cos(a) * (r + 16 * Onde), Alvo.Y + Math.Sin(a) * (r + 16 * Onde)), i % 2 == 0 ? "#FFD45E" : "#FF7A5C", 5);
        }
        dc.Pop();
    }
}
