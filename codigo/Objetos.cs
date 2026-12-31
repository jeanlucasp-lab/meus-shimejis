using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// O que eles seguram, vestem nas costas ou atiram. A origem de cada desenho é a mão.
public partial class Personagem
{
    // Símbolos de emoção, na medida da cabeça: veia de raiva, galo com estrelas, gota de susto, risquinhos de surpresa e brilhos de encanto.
    public static bool TemSimbolo(int cara) { return cara == Bravo || cara == Tonto || cara == Susto || cara == Surpreso || cara == Encantado; }

    public static void Simbolo(Tela t, int cara, double s)
    {
        double salta = s < 0.12 ? s / 0.12 * 1.25 : s < 0.22 ? 1.25 - (s - 0.12) * 2.5 : 1; // aparece com um pulinho
        if (cara == Bravo) t.Em(80, 94, -8, salta * (1 + 0.07 * Math.Sin(s * 13)), () => t.Cordao("M-9,-17 C-7,-7.4 7,-7.4 9,-17 M-9,17 C-7,7.4 7,7.4 9,17 M-17,-9 C-7.4,-7 -7.4,7 -17,9 M17,-9 C7.4,-7 7.4,7 17,9", "#E2434A", 6));
        else if (cara == Tonto)
        {
            t.Em(92, 88, -28, salta, () => { t.Forma("M-14,8 C-14,-10 -8,-17 0,-17 C8,-17 14,-10 14,8 C6,12 -6,12 -14,8 Z", "#F0606A", 2.6); t.Oval(-4, -9, 3.4, 4, Tela.Cor("#FFC2C2")); t.Linha("M-7,3 L7,-4 M-6,-4 L7,4", "#FFF3DC", 4.4); });
            for (int i = 0; i < 3; i++) { double a = s * 4.4 + i * Math.PI * 2 / 3; t.Em(122 + Math.Cos(a) * 56, 66 + Math.Sin(a) * 13, s * 60, salta * (0.85 + 0.2 * Math.Sin(a)), () => t.Forma("M0,-9 L2.7,-3 L9,-2.4 L4.2,2 L5.6,8.4 L0,5 L-5.6,8.4 L-4.2,2 L-9,-2.4 L-2.7,-3 Z", "#FFD45E", 2)); }
        }
        else if (cara == Susto) t.Em(190, 112 + Math.Min(1, s) * 9, 0, salta, () => { t.Forma("M0,-15 C4,-7 9,-1 9,5 C9,11 5,15 0,15 C-5,15 -9,11 -9,5 C-9,-1 -4,-7 0,-15 Z", "#8FD6FA", 2.4); t.Oval(-3, 6, 2, 3.4, Colors.White); });
        else if (cara == Surpreso) t.Em(70, 104, 0, salta, () => { foreach (int i in new[] { -1, 0, 1 }) t.Em(0, 0, i * 30 - 48, 1, () => t.Forma("M-3.4,-24 L3.4,-24 L2.2,-11 L-2.2,-11 Z", "#FFCB3D", 1.8)); });
        else foreach (int i in new[] { 0, 1, 2 }) { double b = salta * (0.75 + 0.35 * Math.Sin(s * 7 + i * 2)); t.Em(new[] { 60, 188, 176 }[i], new[] { 112, 96, 74 }[i], 0, b, () => t.Forma("M0,-11 C1.4,-3 3,-1.4 10,0 C3,1.4 1.4,3 0,11 C-1.4,3 -3,1.4 -10,0 C-3,-1.4 -1.4,-3 0,-11 Z", "#FFE37A", 1.7)); }
    }

    public static void Estrela(Tela t, double x, double y, double raio, string cor) { t.Em(x, y, 0, raio, () => t.Lisa("M0,-1 L0.25,-0.25 L1,0 L0.25,0.25 L0,1 L-0.25,0.25 L-1,0 L-0.25,-0.25 Z", cor)); }

    static void Estrela5(Tela t, double x, double y, double r)
    {
        string g = "";
        for (int i = 0; i < 10; i++) { double a = i * Math.PI / 5 - Math.PI / 2, q = i % 2 == 0 ? r : r * 0.42; g += G("{0}{1:0.##},{2:0.##} ", i == 0 ? "M" : "L", x + Math.Cos(a) * q, y + Math.Sin(a) * q); }
        t.Lisa(g + "Z", "#FFFFFF");
    }

    public static void Nota(Tela t, double x, double y, string cor) { t.Em(x, y, 0, 1, () => { t.Cordao("M0,0 L0,-15 L8,-18 L8,-4", cor, 1.6); t.Bola(-3, 0, 3.4, cor, 1.4); t.Bola(5, -4, 3.4, cor, 1.4); }); }

    // Coisinhas que sobem e somem em volta: notas, pétalas, cruzes de cura.
    public static Action<Tela, double> Subindo(int quantas, double x, double y, double sobe, Action<Tela, double, double> coisa)
    {
        return (t, s) =>
        {
            for (int i = 0; i < quantas; i++)
            {
                double f = (s * 0.45 + (double)i / quantas) % 1;
                t.Dc.PushOpacity(Math.Min(1, 4 * f * (1 - f) * 1.4));
                coisa(t, x + i * 23 % 40 + Math.Sin(f * 6 + i * 2) * 8, y - f * sobe);
                t.Dc.Pop();
            }
        };
    }

    public static void Raios(Tela t, double x, double y, double s)
    {
        if (Math.Sin(s * 9) < -0.3) return;
        t.Em(new Matrix(Math.Sin(s * 23) > 0 ? 1 : -1, 0, 0, 1, x, y), () =>
        {
            const string raio = "M0,-4 L-9,-20 L2,-26 L-7,-46 L4,-52 L-2,-74 M8,-6 L20,-14 L18,-24 L30,-32 M-8,0 L-22,-4 L-26,-16";
            t.Brilho(0, 0, 34, "#9FD0FF", 0.7); t.Linha(raio, "#6FB4FF", 5); t.Linha(raio, "#F4FAFF", 2.2);
        });
    }

    // Mjolnir: bloco de metal chanfrado, com a frente, o alto e o lado, e cabo enrolado em couro.
    public static void Martelo(Tela t, double giro)
    {
        t.Em(0, 0, giro, 1, () =>
        {
            t.Linha("M0,17 C5,20 5,26 0,27 C-4,26 -4,21 0,17", "#17131A", 3); t.Linha("M0,17 C5,20 5,26 0,27 C-4,26 -4,21 0,17", "#7A5236", 1.4);
            t.Cordao("M0,13 L0,-14", "#5E3E2A", 5); t.Linha("M-2.6,11 L2.6,8 M-2.6,6.6 L2.6,3.6 M-2.6,2.2 L2.6,-0.8 M-2.6,-2.2 L2.6,-5.2 M-2.6,-6.6 L2.6,-9.6", "#B08A5C", 1.5); t.Forma("M-3.8,12 L3.8,12 L3.4,17 L-3.4,17 Z", "#A9B0BC", 1.5);
            t.Forma("M-22,-38 L20,-38 L25,-33 L25,-18 L20,-13 L-22,-13 L-27,-18 L-27,-33 Z", "#B4BAC4", 2);
            t.Lisa("M-22,-38 L20,-38 L16,-33.6 L-18,-33.6 Z", "#E6EAF0"); t.Lisa("M-22,-13 L20,-13 L16,-17.4 L-18,-17.4 Z", "#838B9A"); t.Lisa("M20,-38 L25,-33 L25,-18 L20,-13 L16,-17.4 L16,-33.6 Z", "#949CAA"); t.Lisa("M-22,-38 L-27,-33 L-27,-18 L-22,-13 L-18,-17.4 L-18,-33.6 Z", "#D3D8E0");
            t.Linha("M-18,-33.6 L16,-33.6 L16,-17.4 L-18,-17.4 Z M-22,-38 L-18,-33.6 M20,-38 L16,-33.6 M-22,-13 L-18,-17.4 M20,-13 L16,-17.4", "#5F6776", 1.2);
            t.Linha("M-9.6,-25.4 C-9.6,-31 7.6,-31 7.6,-25.4 C7.6,-20 -9.6,-20 -9.6,-25.4 Z M-5,-25.4 C-3,-29 1,-22 3,-25.4 C1,-29 -3,-22 -5,-25.4", "#6F7786", 1.2);
            t.Contorno(Tela.Ler("M-22,-38 L20,-38 L25,-33 L25,-18 L20,-13 L-22,-13 L-27,-18 L-27,-33 Z"), 2);
        });
    }

    public static void Escudo(Tela t, double raio)
    {
        t.Bola(0, 0, raio, "#C8303B"); t.Bola(0, 0, raio * 0.77, "#EDEFF3", 1.1); t.Bola(0, 0, raio * 0.55, "#C8303B", 1.1); t.Bola(0, 0, raio * 0.35, "#2E62AE", 1.1);
        t.Em(0, 0, 0, raio, () => { t.Lisa("M-0.94,-0.2 C-0.8,-0.7 -0.4,-0.96 0,-0.96 L0,-0.78 C-0.3,-0.78 -0.6,-0.56 -0.76,-0.16 Z", "#60FFFFFF"); t.Lisa("M0.95,0.1 C0.9,0.6 0.5,0.95 0,0.96 L0,0.78 C0.4,0.76 0.7,0.5 0.77,0.1 Z", "#30000014"); });
        Estrela5(t, 0, 0, raio * 0.3);
    }

    // A Alça do Dragão: cabo de escamas com a cabeça na ponta, aro com barbatanas, colar dourado e a lâmina quebrada. Deitada, com a cabeça à direita.
    public static void EspadaDragao(Tela t, bool bainha)
    {
        const string escama = "#2F7A46", clara = "#5FB56C", funda = "#17482A";
        if (bainha)
        {
            const string couro = "M-6,-6 L-56,-5.4 C-60,-3 -60,3 -56,5.4 L-6,6 Z";
            t.Lisa(couro, "#B5562C"); t.Dentro(couro, d => { d.Lisa("M-62,1.6 L-4,1.6 L-4,8 L-62,8 Z", "#8A3C1B"); d.Lisa("M-62,-8 L-50,-8 L-50,8 L-62,8 Z M-13,-8 L-4,-8 L-4,8 L-13,8 Z", "#E3AE3C"); d.Linha("M-50,-8 L-50,8 M-13,-8 L-13,8 M-34,-8 L-34,8 M-30,-8 L-30,8", "#4A1E0C", 1.4); }); t.Contorno(Tela.Ler(couro), 2);
        }
        else { t.Forma("M-4,-5 L-26,-6 L-20,-2 L-29,1 L-21,2.6 L-25,5.6 L-4,5 Z", "#D9DFE8", 1.9); t.Lisa("M-4,0.4 L-24,0.6 L-21,2.6 L-25,5.6 L-4,5 Z", "#A3ACBC"); }
        t.Forma("M-7,-7 L3,-6 L3,6 L-7,7 Z", "#E3AE3C", 1.7); t.Oval(-3.6, -3, 1.2, 1.2, Tela.Cor("#7A5210")); t.Oval(-3.6, 3, 1.2, 1.2, Tela.Cor("#7A5210"));
        // barbatanas pontudas em volta do aro
        t.Forma("M4,-6 L1,-13 L8,-10 L10,-17 L14,-10 L21,-14 L19,-6 Z M4,6 L0,12 L7,10 L8,18 L13,11 L19,16 L19,7 Z", clara, 1.6);
        // a cauda dá a volta e termina enrolada
        const string cauda = "M16,7 C22,14 30,13 39,12.4"; t.Linha(cauda, "#0F0E13", 8.4); t.Linha(cauda, escama, 5); t.Linha("M22,9.6 L20.6,14 M27,11 L26.4,15.2 M32,11 L32,15 M37,10.6 L37.4,14.8", funda, 1.1); t.Bola(42, 11.6, 4.4, clara, 1.8); t.Linha("M40,11 C41,9 45,9.6 44.4,12", funda, 1.1);
        // cabo de escamas
        const string cabo = "M17,-5.6 L46,-6.6 L46,1.4 L17,3.6 Z"; t.Lisa(cabo, escama); t.Dentro(cabo, d => { d.Lisa("M16,-1 L48,-2 L48,4 L16,5 Z", "#235C34"); for (int i = 0; i < 9; i++) d.Linha(G("M{0:0.#},-7 L{1:0.#},4 M{1:0.#},-7 L{0:0.#},4", 15 + i * 4, 20 + i * 4), funda, 1); d.Linha("M18,-4.6 L45,-5.4", "#86D08E", 1.2); }); t.Contorno(Tela.Ler(cabo), 1.9);
        t.Bola(11, 0, 9.6, escama, 1.9); t.Linha("M4.4,-4 C6,-7 9,-8 12,-7.6", "#86D08E", 1.6); t.Linha("M18,-3 L15,-2 M18.4,2 L15.4,1.4 M14,8 L12.6,5 M8,8.4 L9,5.2 M4,5 L6.6,3.2", funda, 1.2); t.Bola(11, 0, 4, "#3E6FB0", 0); t.Contorno(new EllipseGeometry(new Point(11, 0), 4, 4), 1.7);
        // cabeça: chifres, focinho aberto, dentes e olho vermelho
        t.Forma("M47,-7 L42,-16 L51,-10.6 L51,-19 L57,-10 Z", "#E8DFC0", 1.5);
        t.Forma("M44,-6.6 C46,-11.6 53,-12.6 58,-10.6 C62,-10.4 66,-9 69,-6 L66,-3.6 L58,-3 L67,-0.4 L65,3 C59,5.6 50,5.4 45,1.6 Z", clara, 1.9); t.Lisa("M58,-3 L67,-0.4 L65,3 C59,5.6 50,5.4 45,1.6 L46,-1 C50,1 54,0.4 58,-3 Z", escama);
        t.Lisa("M58.6,-3.2 L66,-3.8 L64.6,-1.6 L63,-3 L61.4,-1 L60,-2.8 Z", "#FFFFFF"); t.Bola(54.6, -7, 2, "#E22B36", 1.1); t.Oval(54, -7.6, 0.7, 0.7, Colors.White); t.Oval(65.6, -7, 0.8, 0.7, Tela.Cor("#17131A")); t.Linha("M51,-9.6 L57.6,-9", funda, 1.4);
    }

    public static void Erva(Tela t, double s)
    {
        t.Forma("M-8,2 L8,2 L6,13 L-6,13 Z", "#B5673A", 1.8); t.Forma("M-9,-2 L9,-2 L9,3 L-9,3 Z", "#D0804E", 1.8); t.Forma("M0,-2 C-4,-12 -16,-14 -20,-8 C-14,-2 -6,0 0,-2 Z M0,-2 C4,-12 15,-15 20,-9 C15,-2 6,0 0,-2 Z", "#4FA03E", 1.6); t.Forma("M0,-2 C-6,-12 -4,-22 1,-25 C6,-21 6,-11 0,-2 Z", "#6FC257", 1.6); t.Linha("M0,-3 L1,-20 M-2,-3 L-15,-8 M2,-3 L15,-9", "#2F6B24", 1.1);
    }

    public static void Guitarra(Tela t, double s)
    {
        t.Em(0, 0, 20, 1, () =>
        {
            t.Cordao("M-8,0 L-60,0", "#6E4428", 5); t.Linha("M-20,-2.6 L-20,2.6 M-28,-2.6 L-28,2.6 M-36,-2.6 L-36,2.6 M-44,-2.6 L-44,2.6 M-52,-2.6 L-52,2.6", "#D9C489", 1); t.Forma("M-58,-4.6 L-73,-8 L-77,-3 L-75,4 L-58,4.6 Z", "#1D191F", 1.8); foreach (double x in new[] { -63.0, -68, -73 }) t.Oval(x, -6.4 + (x + 63) * 0.06, 1.3, 1.7, Tela.Cor("#C9D2E0"));
            t.Forma("M-14,-6 C-10,-15 -2,-15 3,-11 C10,-15 22,-19 30,-12 C24,-8 24,8 31,14 C22,20 10,17 4,12 C-3,16 -11,14 -14,6 Z", "#C8202B", 2.2); t.Lisa("M-10,-9 C-7,-13 -2,-13 2,-9 C10,-12 18,-15 24,-12 C18,-10 10,-8 2,-6 Z", "#F0727A");
            t.Forma("M-6,-5 L13,-7 L17,8 L-3,6 Z", "#1D191F", 1.2); t.Lisa("M-2,-4 L2,-4 L2,4.4 L-2,4.4 Z M7,-4.6 L11,-4.6 L11,5 L7,5 Z", "#C9D2E0"); t.Linha("M-70,-1.6 L16,-1.6 M-70,0 L16,0 M-70,1.6 L16,1.6", "#F4F4F8", 0.6); t.Bola(22, 7, 1.8, "#E3B65A", 0.8); t.Bola(25, 2, 1.8, "#E3B65A", 0.8);
        });
    }

    // Um desenho de luz flutuando em cima da mão.
    public static void Projetar(Tela t, double s, Action pinta)
    {
        t.Lisa("M-3,-5 L5,-4 L40,-20 L-8,-20 Z", "#606FE4FF"); t.Brilho(0, -4, 9, "#CFF6FF");
        t.Em(new Matrix(0.8 + 0.2 * Math.Cos(s * 1.6), 0, 0, 1, 16, -40 + Math.Sin(s * 2.4) * 2), pinta);
        t.Dc.DrawEllipse(null, new Pen(Tela.Tinta(Tela.Cor("#C01B7FB4")), 1.5), new Point(16, -20), 24, 5);
    }

    public static void Holograma(Tela t, double s) { Projetar(t, s, () => CapaceteDeLuz(t, 0)); }

    // solta: de 0 a 1, as peças se afastam.
    public static void CapaceteDeLuz(Tela t, double solta)
    {
        const string casco = "M-15,-6 C-15,-22 15,-22 15,-6 L13,10 L6,18 L-6,18 L-13,10 Z", rosto = "M-10,-6 L-5,-9 L5,-9 L10,-6 L9,9 L4,14 L-4,14 L-9,9 Z";
        t.Em(-9 * solta, -12 * solta, 0, 1, () => { t.Lisa(casco, "#B08DECFF"); t.Linha(casco, "#1B7FB4", 2.2); t.Linha("M-15,-4 L-5,-8 L5,-8 L15,-4 M0,-18 L0,-8 M-6,18 L-4,10 L4,10 L6,18", "#1B7FB4", 1.4); });
        t.Em(13 * solta, 5 * solta, 0, 1, () => { if (solta > 0) { t.Lisa(rosto, "#D0B8F4FF"); t.Linha(rosto, "#1B7FB4", 1.8); } t.Lisa("M-10,-1 L-3,1 L-4,4 L-9,3 Z M10,-1 L3,1 L4,4 L9,3 Z", "#F4FEFF"); });
    }

    public static void TrofeuDeLuz(Tela t, double s)
    {
        Projetar(t, s, () =>
        {
            const string taca = "M-13,-20 L13,-20 C13,-4 8,2 3,4 L3,11 L9,16 L-9,16 L-3,11 L-3,4 C-8,2 -13,-4 -13,-20 Z";
            t.Linha("M-13,-16 C-23,-17 -21,-3 -10,-4 M13,-16 C23,-17 21,-3 10,-4", "#1B7FB4", 2.2); t.Lisa(taca, "#B08DECFF"); t.Linha(taca, "#1B7FB4", 2.2); Estrela(t, 0, -10, 7, "#F4FEFF");
        });
    }

    public static void Chave(Tela t, double s) { t.Forma("M-4,22 L-3.4,-6 C-10,-9 -11,-18 -5,-23 L-4,-14 L4,-14 L5,-23 C11,-18 10,-9 3.4,-6 L4,22 C3,27 -3,27 -4,22 Z", "#B9C2D0", 2); t.Linha("M-0.4,-4 L-0.4,17", "#8792A4", 1.8); t.Linha("M-2,-7 C-6,-9 -7,-13 -6,-17", "#EEF2F7", 1.6); }

    public static void Varinha(Tela t, double s) { t.Forma("M6,4 L3,-0.6 L-28,-11 L-28.6,-9.4 L1,3.4 Z", "#6E4428", 1.5); t.Linha("M4,3 L-2,0.6 M0,2.6 L1,-1", "#C79A6A", 1.1); t.Brilho(-29, -10.4, 12, "#FFD98A"); }

    static void Vassoura(Tela t, double s)
    {
        t.Cordao("M-30,-6 L80,8", "#6E4428", 4.4); t.Linha("M-24,-5.8 L40,2.2", "#A67A50", 1.2);
        t.Forma("M78,1 C92,-7 112,-8 130,-4 L122,2 L133,5 L122,9 L132,15 L121,17 L128,24 C110,26 92,23 77,14 Z", "#C99A3E", 2); t.Pincel("M84,5 C96,0 108,-2 122,-2 M84,8 C98,5 112,4 128,5 M84,10 C98,11 112,13 128,15 M84,12 C96,16 108,19 122,22", "#7E5A16", 1.6); t.Linha("M79,1 L77,15 M84,0.4 L82,16", "#3A2218", 3); t.Linha("M79,1 L77,15 M84,0.4 L82,16", "#C9D2E0", 1.2);
    }

    // Segura pela alça: o ponto zero é a mão, e a caneca fica à frente dela. CanecaAtras é a da mão do outro lado.
    public static void Caneca(Tela t, double s)
    {
        t.Cordao("M-10,-9 C7,-13 7,13 -10,9", "#C9B894", 3.6);
        t.Forma("M-39,-15 L-8,-15 L-9.6,17 C-16,20.6 -31,20.6 -37.4,17 Z", "#9A6638", 2); t.Lisa("M-16.4,-14 L-9,-14 L-10.4,16.4 C-12,17.4 -14.4,18.2 -16.6,18.6 Z", "#7A4B28"); t.Lisa("M-36.6,-14 L-32.4,-14 L-31.6,18 C-33.4,17.6 -35,17 -36,16.4 Z", "#B8814C");
        t.Linha("M-31.4,-14 L-30.6,18.4 M-23.6,-14 L-23.4,19.4 M-15.8,-14 L-16.4,18.4", "#4E2F18", 1.3);
        t.Linha("M-38.4,-5 C-30,-2 -17,-2 -8.8,-5 M-37.6,10 C-30,13.4 -17,13.4 -9.4,10", "#17131A", 5); t.Linha("M-38.4,-5 C-30,-2 -17,-2 -8.8,-5 M-37.6,10 C-30,13.4 -17,13.4 -9.4,10", "#C9D2E0", 3);
        t.Forma("M-42,-15 C-45,-22 -38,-27 -32.6,-24.6 C-30,-31 -19,-30.6 -16.6,-24.6 C-9,-27 -2.6,-21 -6,-15 C-7.4,-11 -11,-11.6 -13.4,-13.4 C-15,-5 -21,-5 -22.6,-13 C-26,-10 -29,-10.6 -31,-12.6 C-33,-6 -40.6,-7 -42,-15 Z", "#FFF9EC", 1.9); t.Linha("M-36,-19 C-34.4,-22 -31.6,-21.6 -30.4,-19 M-22,-25 C-19.4,-26.4 -17.6,-24.6 -17.4,-22.4", "#D9C9A6", 1.3);
    }

    public static void CanecaAtras(Tela t, double s) { t.Em(new Matrix(-1, 0, 0, 1, 0, 0), () => Caneca(t, s)); }

    // A venda do Gojo. caida: 0 nos olhos, 1 no pescoço. espia: 1 com o canto de perto levantado.
    static double[] FormaVenda(double caida, double espia)
    {
        double[] olhos = { 64, 139, 88, 135, 146, 134, 176, 139, 177, 160, 152, 182, 88, 188, 66, 162 }, canto = { 64, 147, 90, 141, 138, 130, 176, 132, 177, 145, 144, 134, 106, 177, 66, 171 },
            pescoco = { 96, 195.6, 104, 200, 128, 200.6, 140, 195, 142, 203, 131, 214.6, 105, 215.4, 94, 204 };
        double levanta = Boneco.Suave((espia - 0.25) / 0.45);
        for (int i = 0; i < olhos.Length; i++)
        {
            double desce = Boneco.Suave((caida - (i > 3 && i < 12 ? 0.28 : 0.35)) / 0.38); // o lado que a mão puxa vai na frente
            olhos[i] += (canto[i] - olhos[i]) * levanta;
            olhos[i] += (pescoco[i] - olhos[i]) * desce;
        }
        return olhos;
    }

    public static void Venda(Tela t, double caida, double espia)
    {
        double[] v = FormaVenda(caida, espia);
        Func<double, double, double, string> curva = (k, de, ate) => // linha que acompanha a faixa; k vai da borda de cima à de baixo
        {
            Func<int, int, double> em = (a, b) => v[a] + (v[b] - v[a]) * k;
            double x0 = em(0, 14), x3 = em(6, 8), y0 = em(1, 15), y3 = em(7, 9);
            return G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#}", x0 + (x3 - x0) * de, y0, em(2, 12), em(3, 13), em(4, 10), em(5, 11), x0 + (x3 - x0) * ate, y3);
        };
        string faixa = G("M{0:0.#},{1:0.#} C{2:0.#},{3:0.#} {4:0.#},{5:0.#} {6:0.#},{7:0.#} L{8:0.#},{9:0.#} ", v.Cast<object>().ToArray());
        // A borda de baixo sobe no nariz: a curva é partida ali e o ponto do meio levanta.
        Func<int, Point> em2 = i => new Point(v[i], v[i + 1]);
        Func<Point, Point, Point> meio = (a, b) => a + (b - a) * 0.66;
        Point p1 = meio(em2(8), em2(10)), p2 = meio(em2(10), em2(12)), p3 = meio(em2(12), em2(14)), q1 = meio(p1, p2), q2 = meio(p2, p3), n = meio(q1, q2);
        double nariz = 11 * (1 - Boneco.Suave(caida * 2.5));
        faixa += G("C{0:0.#},{1:0.#} {2:0.#},{3:0.#} {4:0.#},{5:0.#} C{6:0.#},{7:0.#} {8:0.#},{9:0.#} {10:0.#},{11:0.#} Z", p1.X, p1.Y + nariz * 0.3, q1.X, q1.Y - nariz * 0.8, n.X, n.Y - nariz, q2.X, q2.Y - nariz * 0.8, p3.X, p3.Y + nariz * 0.5, v[14], v[15]);
        t.Lisa(faixa, "#17182B");
        t.Dentro(faixa, d => { d.Linha(curva(0.12, 0, 1), "#2C2E4E", 6); d.Linha(curva(0.62, 0.1, 0.94), "#3E4169", 1.4); if (caida > 0.4) d.Linha(curva(0.36, 0.2, 0.8), "#3E4169", 1.2); });
        t.Contorno(Tela.Ler(faixa), 2);
    }

    // Os óculos redondos do Gojo: baixos no nariz, com os olhos aparecendo por cima.
    public static void OculosRedondos(Tela t)
    {
        t.Linha("M101,163 C105,159 111,159 116,163 M146,164 L170,157", "#17131A", 2.6);
        foreach (bool longe in new[] { true, false })
        {
            double x = longe ? 88 : 132, l = longe ? 12 : 14;
            t.Oval(x, 167, l + 1.2, 14.8, Tela.Cor("#17131A")); t.Oval(x, 167, l - 0.6, 13, Tela.Cor("#3A3A4E"));
            t.Oval(x, 171, l * 0.72, 7, Tela.Cor("#2A2A3A"));
            t.Linha(G("M{0:0.#},164 C{1:0.#},159 {2:0.#},157 {3:0.#},156.6", x - l * 0.66, x - l * 0.6, x - l * 0.3, x), "#A9ACC8", 1.8);
        }
    }

    // Onde a mão segura a venda: na borda de baixo, do lado dela.
    public static Point PegaVenda(double caida, double espia, bool longe)
    {
        double[] v = FormaVenda(caida, espia);
        double k = longe ? 0.8 : 0.24, w = 1 - k;
        Func<int, double> em = i => w * w * w * v[8 + i] + 3 * w * w * k * v[10 + i] + 3 * w * k * k * v[12 + i] + k * k * k * v[14 + i];
        return new Point(em(0), em(1));
    }

    // A mão do Mahito incha de um jeito errado, com costuras.
    public static void MaoGrande(Tela t, double s)
    {
        double g = Math.Min(1, s * 1.6) * (0.96 + 0.1 * Math.Sin(s * 6));
        t.Em(0, 4, 8 + Math.Sin(s * 4) * 3, Math.Max(0.1, g), () =>
        {
            t.Forma("M-7,2 C-13,-4 -25,-14 -28,-22 C-28,-28 -21,-28 -18,-24 L-11,-15 C-14,-28 -17,-40 -15,-46 C-12,-51 -6,-50 -5,-44 L-2,-26 C-2,-38 -2,-48 1,-54 C5,-58 11,-56 11,-50 L10,-26 C13,-36 16,-45 20,-48 C25,-50 29,-46 27,-41 L20,-21 C24,-27 29,-32 33,-32 C38,-31 38,-26 35,-22 C28,-12 20,-2 10,4 Z", "#FBE3C8", 2.2);
            t.Lisa("M35,-22 C28,-12 20,-2 10,4 L2,3 C14,-6 22,-14 28,-22 Z", "#E0BE9C"); t.Linha("M-12.6,-46 C-11.6,-47.6 -9,-47.6 -8,-46 M3.6,-53 C5,-54.6 8,-54 8.6,-52.4 M20,-45 C22,-46.6 24.6,-45.6 24.6,-43.6", "#B08D70", 1.4);
            t.Linha("M-10,-6 C0,-12 10,-12 20,-8 M-5,-12 L-4,-5 M4,-14 L4.6,-7 M12,-13 L12,-6 M-14,-30 L-6,-32 M-2,-38 L10,-38 M17,-34 L25,-31 M-10,-34 L-9,-28 M4,-41 L4,-35 M21,-36 L20,-29", "#B08D70", 1.5);
        });
    }

    // O braço estica e vira lâmina: sai da mão, engrossa e afia.
    public static void Lamina(Tela t, double s)
    {
        double g = Math.Min(1, s * 1.8);
        t.Em(new Matrix(0.5 + 0.5 * g, 0, 0, Math.Max(0.08, g + Math.Sin(s * 14) * 0.05 * (1 - Math.Min(1, s))), 0, 6), () =>
        {
            t.Forma("M-8,6 C-18,-6 -20,-20 -14,-34 L-22,-44 L-10,-44 C-2,-62 14,-76 34,-84 C24,-66 22,-50 22,-38 L32,-34 L20,-26 C18,-12 14,-2 9,7 Z", "#FBE3C8", 2.2);
            t.Lisa("M34,-84 C24,-66 22,-50 22,-38 L32,-34 L20,-26 C18,-12 14,-2 9,7 L2,6 C10,-20 8,-46 34,-84 Z", "#DCE4EA"); t.Linha("M28,-78 C14,-54 10,-28 5,5", "#8FA3AE", 1.4); t.Linha("M-13,-20 C-7,-17 -2,-17 4,-19 M-10,-23 L-9.4,-15 M-4,-22 L-4,-14 M-10,-4 C-6,-1 -1,-1 4,-3 M-6,-6 L-6,1", "#B08D70", 1.4);
        });
    }

    // Alma transfigurada: gente que ele encolheu e deformou, assustada e meio cômica.
    static void Alma(Tela t, double s)
    {
        t.Forma("M-15,2 C-20,-10 -10,-20 1,-18 C13,-20 21,-8 16,3 C20,8 18,15 13,13 C10,18 4,17 3,13 C-1,18 -7,17 -8,12 C-14,15 -19,9 -15,2 Z", "#9FB8A8", 2); t.Lisa("M16,3 C20,8 18,15 13,13 C10,18 4,17 3,13 C10,10 14,2 12,-8 C17,-6 18,-2 16,3 Z", "#7C9686");
        t.Bola(-6, -6, 4.6, "#FFFFFF", 1.4); t.Bola(6, -7, 3.6, "#FFFFFF", 1.4); t.Oval(-6.6, -5.4, 1.4, 1.4, Tela.Cor("#17131A")); t.Oval(5.4, -6.4, 1.2, 1.2, Tela.Cor("#17131A")); t.Forma("M-7,3 C-3,1.6 4,1.6 8,3 C7,9 -5,9.6 -7,3 Z", "#6E2A34", 1.4); t.Linha("M-3,2.4 L-3,4.4 M2,2.2 L2,4.2", "#FFFFFF", 1.6); t.Linha("M-13,-12 L-19,-17 M0,-18 L1,-24", "#17131A", 1.6);
    }

    public static void Rosa(Tela t, double s)
    {
        t.Cordao("M3,24 C1,10 -2,0 -5,-8", "#4E8A44", 2); t.Forma("M0,8 C8,2 14,4 17,9 C10,13 4,12 0,8 Z", "#5E9E54", 1.5); t.Linha("M3,8.4 L14,8.6", "#3A6B34", 1); t.Forma("M-14,-10 C-12,-5 -8,-3 -4,-6 C0,-3 3,-6 4,-11 Z", "#5E9E54", 1.3);
        t.Forma("M-15,-17 C-16,-9 -11,-5 -5,-5 C1,-5 5,-10 4,-17 C1,-20 -2,-19 -3,-17 C-5,-21 -9,-20 -10,-17 C-12,-19 -14,-19 -15,-17 Z", "#D8425E", 1.8); t.Forma("M-11,-18 C-11,-24 0,-24 0,-18 C0,-12 -11,-12 -11,-18 Z", "#E9627A", 1.4); t.Linha("M-8.6,-18 C-8,-21 -3,-21 -2.6,-18 C-3,-15.4 -7,-15.6 -7,-18", "#8E1F38", 1.3);
    }

    public static void Microfone(Tela t, double s)
    {
        t.Em(0, 0, -28, 1, () => { t.Forma("M-3.4,-6 L3.4,-6 L2.4,16 L-2.4,16 Z", "#2B2730", 1.7); t.Lisa("M0.8,-6 L3.4,-6 L2.4,16 L0.8,16 Z", "#17131A"); t.Oval(-0.6, 2, 1, 1.8, Tela.Cor("#7ED63C")); t.Forma("M-5,-9 L5,-9 L4,-5 L-4,-5 Z", "#7ED63C", 1.4); t.Bola(0, -14.6, 6.6, "#AEB7C6", 1.8); t.Linha("M-5.4,-17 L5.4,-12 M-5.4,-12 L5.4,-17 M-6.2,-14.6 L6.2,-14.6 M0,-21 L0,-9", "#616B7C", 1); t.Oval(-2.4, -17.6, 1.6, 1.3, Tela.Cor("#F0F4FA")); });
    }

    // Aponta para a esquerda.
    public static void Pistola(Tela t, double s)
    {
        t.Forma("M-5,-7 L7,-8 L12,9 L2,11 L-1,1 L-5,1 Z", "#4A3428", 1.9); t.Linha("M3,-3 L6,-3.6 M4,1 L7.4,0.4 M5,5 L8.6,4.4", "#8A6A50", 1.1); t.Forma("M-32,-16 L8,-16 L10,-7 L-32,-7 Z", "#444B5A", 1.9); t.Lisa("M-31,-15 L8,-15 L8.4,-12.4 L-31,-12.4 Z", "#7D879A"); t.Linha("M-2,-15 L-2,-8 M1,-15 L1,-8 M4,-15 L4,-8", "#17131A", 1.1); t.Forma("M-30,-19 L-26,-19 L-26,-16 L-30,-16 Z M4,-19 L8,-19 L8,-16 L4,-16 Z", "#2B2F3A", 1.1); t.Linha("M-12,-6.4 C-12,1 -5,2 -4,-2 M-8,-6 L-7,-2.6", "#17131A", 1.7); t.Oval(-32, -11.6, 1.4, 1.8, Tela.Cor("#0C0C10"));
    }

    public static void Lanterna(Tela t, double s)
    {
        double treme = Math.Sin(s * 2) * 5;
        t.Lisa(string.Format(CultureInfo.InvariantCulture, "M-22,-13 L-110,{0:0.#} L-110,{1:0.#} L-22,-3 Z", -52 + treme, 34 + treme), "#66FFF0B0"); t.Brilho(-24, -8, 18, "#FFF6C8");
        t.Forma("M-14,-12 L10,-11 L10,-4 L-14,-3 Z", "#2B2F3A", 1.8); t.Forma("M-23,-15 L-14,-12 L-14,-3 L-23,0 Z", "#5A6272", 1.8); t.Linha("M-6,-11 L-6,-4 M-2,-11 L-2,-4 M2,-11 L2,-4", "#5A6272", 1.2);
    }

    // O lampião de luz azul da Ashley. A alça fica na mão e ele pende, balançando de leve.
    // O cabo fica na mão e o bocal, na altura da boca. Aponta para a esquerda.
    public static void Megafone(Tela t, double s)
    {
        t.Forma("M-4,-22 L4,-22 L3,7 L-3,7 Z", "#3A3142", 1.8); t.Linha("M-4.4,-10 L-1,-10", "#8FE0E6", 2);
        t.Forma("M6,-33 L-8,-36 L-36,-50 L-36,-8 L-8,-21 L6,-23 Z", "#8E63D0", 2.3); t.Lisa("M4,-31.6 L-8,-34.4 L-34,-46.8 L-34,-40 L-8,-31 L4,-29.4 Z", "#B998EA");
        t.Forma("M-36,-51 C-43,-46 -43,-12 -36,-7 C-31,-12 -31,-46 -36,-51 Z", "#F3EEFB", 2.2); t.Forma("M-36.4,-44 C-40,-40 -40,-18 -36.4,-14 C-34,-18 -34,-40 -36.4,-44 Z", "#4A3868", 1.2);
        t.Forma("M5,-35 L10,-34 L10,-22 L5,-21 Z", "#3A3142", 1.8); Adesivo(t, -16, -28, 5, 0);
    }

    // Os adesivos dela: estrela, borboleta, flor e carinha.
    public static void Adesivo(Tela t, double x, double y, double r, int qual)
    {
        t.Em(x, y, 0, r / 6, () =>
        {
            if (qual == 0) t.Forma("M0,-6.4 L1.9,-2.2 L6.4,-1.8 L3,1.3 L4,5.8 L0,3.4 L-4,5.8 L-3,1.3 L-6.4,-1.8 L-1.9,-2.2 Z", "#FFD34D", 1.1);
            else if (qual == 1) { t.Forma("M0,-1 C2,-7 8,-6 7,-1.4 C6.6,0.6 5,1 3.6,1 C6,2.4 5.6,6 2.8,6 C1,6 0.2,4 0,2.4 C-0.2,4 -1,6 -2.8,6 C-5.6,6 -6,2.4 -3.6,1 C-5,1 -6.6,0.6 -7,-1.4 C-8,-6 -2,-7 0,-1 Z", "#4F9BF0", 1.1); t.Linha("M0,-3 L0,4.6", "#1E3A78", 1.3); }
            else if (qual == 2) { for (int i = 0; i < 6; i++) t.Bola(Math.Cos(i * Math.PI / 3) * 4, Math.Sin(i * Math.PI / 3) * 4, 2.7, "#F06FB4", 0.8); t.Oval(0, 0, 2.7, 2.7, Tela.Cor("#FFE27A")); }
            else { t.Bola(0, 0, 5.8, "#FFE14A", 1.1); t.Oval(-2, -1.4, 0.8, 1.2, Tela.Cor("#3A2A20")); t.Oval(2, -1.4, 0.8, 1.2, Tela.Cor("#3A2A20")); t.Linha("M-3,1.4 C-1.4,3.8 1.4,3.8 3,1.4", "#3A2A20", 1.1); }
        });
    }

    // Placa de vídeo velha do 1155 do ET, com a ventoinha girando. Desenho próprio, sem marca.
    public static void PlacaDeVideo(Tela t, double s)
    {
        t.Em(19, -14, -8, 0.84, () =>
        {
            t.Forma("M-34,10 L20,10 L20,17 L-34,17 Z", "#2F7D54", 1.7); t.Linha("M-28,14.6 L-8,14.6 M-3,14.6 L13,14.6", "#E6C25A", 3);
            t.Forma("M-38,-17 L26,-17 L29,-13 L29,11 L-38,11 Z", "#3A3D49", 2.2); t.Lisa("M-36.6,-15.6 L25,-15.6 L27,-12.4 L-36.6,-12.4 Z", "#646979"); t.Lisa("M24,-11 L27.6,-11 L27.6,9.6 L24,9.6 Z", "#D8493E");
            t.Forma("M-43,-21 L-38,-21 L-38,19 L-43,19 Z", "#C3CAD6", 1.7);
            foreach (double x in new[] { -21.0, 7 })
            {
                t.Bola(x, -2, 11.6, "#1F2129", 1.6);
                for (int i = 0; i < 5; i++) t.Em(x, -2, s * 420 + i * 72, 1, () => t.Lisa("M0,-2 C4,-4 6,-8 4,-10.4 C0,-10.6 -3,-7 -2,-2 Z", "#8E96A8"));
                t.Bola(x, -2, 3, "#C3CAD6", 1);
            }
        });
    }

    // Planner da Ana Jords: capa preta com uma caverna acesa, elástico e fita. Desenho próprio, sem marca.
    public static void Planner(Tela t, double s)
    {
        t.Em(15, -21, 9, 1, () =>
        {
            t.Lisa("M4,22 L9,22 L10,33 L6.4,30 L3,33 Z", "#F0913F");
            t.Forma("M-17,-24 L19,-24 L19,25 L-17,25 Z", "#F6F1E6", 1.8); t.Linha("M18,-20 L18,22", "#C9C0AE", 1.4);
            t.Forma("M-20,-26 L15,-26 C17,-26 17,-25 17,-24 L17,22 C17,24 16,24 15,24 L-20,24 Z", "#30313A", 2.2); t.Lisa("M-19,-25 L-14.6,-25 L-14.6,23 L-19,23 Z", "#1F2027");
            t.Forma("M-11,10 C-11,-8 -6,-14 0,-14 C6,-14 10,-8 10,10 Z", "#6B6470", 1.6); t.Forma("M-6,10 C-6,-3 -3.6,-7.6 0,-7.6 C3.6,-7.6 5.6,-3 5.6,10 Z", "#FFB65C", 1.3); t.Lisa("M-3,10 C-3,2 -1.6,-1 0,-1 C1.6,-1 2.8,2 2.8,10 Z", "#FFE6A8");
            t.Linha("M12.6,-25 L12.6,23", "#F0913F", 2);
        });
    }

    // O celular que ela joga para longe.
    public static void CelularLonge(Tela t, double s)
    {
        t.Forma("M-11,-21 L11,-21 C13.6,-21 14,-20 14,-18 L14,18 C14,20.6 13,21 11,21 L-11,21 C-13.6,21 -14,20 -14,18 L-14,-18 C-14,-20.6 -13,-21 -11,-21 Z", "#2A2B34", 2.2); t.Lisa("M-11,-16 L11,-16 L11,16 L-11,16 Z", "#7FB6F2");
        t.Forma("M-8,-12 L8,-12 L8,-5 L-8,-5 Z", "#FFFFFF", 1); t.Forma("M-8,-2 L8,-2 L8,5 L-8,5 Z", "#FFFFFF", 1); t.Bola(10, -17, 5.4, "#E8454F", 1.4);
    }

    public static void Memoria(Tela t, double s)
    {
        t.Forma("M-26,-8 L26,-8 L26,8 L3,8 L3,5 L-1,5 L-1,8 L-26,8 Z", "#2F8F5B", 2); foreach (double x in new[] { -21.0, -10, 2, 13 }) t.Forma(G("M{0:0.#},-5 L{1:0.#},-5 L{1:0.#},2 L{0:0.#},2 Z", x, x + 8), "#24262E", 1); t.Linha("M-23,6 L-3,6 M6,6 L23,6", "#E6C25A", 2.6);
    }

    public static void Lampiao(Tela t, double s)
    {
        t.Em(0, 0, Math.Sin(s * 2.2) * 5, 1, () =>
        {
            t.Linha("M-9,17 C-11,4 -5,-1 0,-1 C5,-1 11,4 9,17", "#2B2430", 2.4);
            t.Forma("M-8,16 C-6,10 6,10 8,16 L10,19 L-10,19 Z", "#5A4A44", 1.8); t.Forma("M-8,19 L8,19 L9,38 L-9,38 Z", "#BFE4FF", 1.8);
            t.Brilho(0, 29, 13, "#4FA8FF"); t.Lisa("M0,22 C4,27 4,33 0,35 C-4,33 -4,27 0,22 Z", "#FFFFFF"); t.Linha("M-3.6,19 L-4,38 M3.6,19 L4,38", "#3A3038", 1.2);
            t.Forma("M-10,38 L10,38 L11,43 L-11,43 Z", "#5A4A44", 1.8);
        });
    }

    public static void PistolaAtirando(Tela t, double s)
    {
        double f = s % 0.6;
        t.Em(0, 0, Math.Max(0, 0.2 - f) * 70, 1, () =>
        {
            Pistola(t, s);
            if (f < 0.13) { t.Brilho(-42, -11, 26, "#FFD45E"); Estrela(t, -43, -11, 17, "#FFF3B8"); }
        });
        if (f < 0.5) t.Em(8 + f * 60, -16 - f * 70 + f * f * 200, f * 900, 1, () => t.Forma("M-3,-1.4 L3,-1.4 L3,1.4 L-3,1.4 Z", "#E3B65A", 0.9)); // cápsula
    }

    public static void Faca(Tela t, double s) { t.Forma("M-3.4,3 L4,3 L5,20 L-4,20 Z", "#2B2730", 1.9); t.Linha("M-3,8 L4,8 M-3.4,12 L4.4,12 M-3.6,16 L4.6,16", "#6A6470", 1.2); t.Forma("M-7,0 L7,0 L7,3.4 L-7,3.4 Z", "#6A6470", 1.5); t.Forma("M-5,0 L-5,-24 C-3,-30 2,-34 5.4,-35 L5.4,0 Z", "#D3DAE4", 1.9); t.Lisa("M0,0 L0,-26 C2,-30 4,-33 5.4,-35 L5.4,0 Z", "#98A3B4"); t.Linha("M-5,-4 L-3,-6 L-5,-8 L-3,-10 L-5,-12", "#17131A", 1.1); }

    // Estampa da camiseta do Johnny: fogo, uma palheta e um raio. Desenho próprio, no lugar do logotipo do jogo.
    static void Estampa(Tela t)
    {
        t.Lisa("M-1,-2 C-12,-3 -16,-12 -12,-21 C-11,-17 -9,-16 -8,-17 C-11,-24 -7,-29 -4,-35 C-4,-29 -1,-28 0,-25 C2,-28 3,-31 2,-34 C8,-29 7,-23 7,-19 C9,-20 9,-23 9,-25 C15,-16 13,-4 -1,-2 Z", "#D3202C");
        t.Lisa("M-7.4,-15.6 C-5,-18.6 4,-18.6 6.4,-15.6 C6.2,-10 3,-5.6 -0.5,-3.6 C-4,-5.6 -7.2,-10 -7.4,-15.6 Z", "#E8E6EA");
        t.Lisa("M1.6,-16.4 L-4,-10.4 L-0.8,-10.4 L-2.2,-5.6 L3.4,-11.8 L0.4,-11.8 Z", "#17131A");
    }
}
