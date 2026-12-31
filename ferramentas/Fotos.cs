using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// uso: Fotos cena <nome> <indice da cena> <saida.png> <colunas> <escala> t1 t2 ...
//      Fotos caras <nome> <saida.png> <colunas> <escala> estado:cara:duracao[,...] t1 t2 ...
public static class Fotos
{
    const double Dt = 1 / 30.0;
    static double N(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }
    static readonly Personagem[] Quem = Personagem.Todos.Concat(Personagem.Novos).ToArray(); // nas fotos, também quem ainda espera aprovação

    static RenderTargetBitmap Turma()
    {
        typeof(Boneco).GetField("acaso", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).SetValue(null, new Random(1)); // olhar e respiração sempre iguais, para dar para comparar
        var quem = Quem; int alto = (quem.Length + 6) / 7 * 440;
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, 2450, alto));
            for (int i = 0; i < quem.Length; i++)
            {
                var b = new Boneco(quem[i], 1.35);
                for (double t = 0; t <= 2; t += Dt) b.Posar(Estado.Parado, 100 + t, Dt, -1, 0, new Point(), new Point(), new Vector(), 0, 0, 66);
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                double x = i % 7 * 350, y = i / 7 * 440;
                dc.PushTransform(new MatrixTransform(1.35, 0, 0, 1.35, x + 175 - 125 * 1.35, y + 376 - 290 * 1.35)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop();
                var f = new FormattedText(quem[i].Nome, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), 23, new SolidColorBrush(Color.FromRgb(0x26, 0x30, 0x4A)), 1);
                dc.DrawText(f, new Point(x + 175 - f.Width / 2, y + 398));
            }
        }
        var r = new RenderTargetBitmap(2450, alto, 96, 96, PixelFormats.Pbgra32); r.Render(v);
        return r;
    }

    static void Gravar(BitmapSource r, string saida)
    {
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(r));
        using (var s = File.Create(saida)) enc.Save(s);
    }

    static byte[] Pontos(BitmapSource r) { var c = new FormatConvertedBitmap(r, PixelFormats.Bgr32, null, 0); var px = new byte[r.PixelWidth * r.PixelHeight * 4]; c.CopyPixels(px, r.PixelWidth * 4, 0); return px; }

    // Fotos retrato-confere <personagens.png>: a foto da turma guardada ainda é igual ao desenho de hoje?
    static void ConferirRetrato(string guardada)
    {
        BitmapSource agora = Turma(), antes = BitmapFrame.Create(new Uri(Path.GetFullPath(guardada)), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        var velhos = new List<string>();
        if (antes.PixelWidth != agora.PixelWidth || antes.PixelHeight != agora.PixelHeight) velhos.Add("o tamanho (entrou ou saiu alguém)");
        else
        {
            byte[] x = Pontos(antes), y = Pontos(agora);
            for (int i = 0; i < (Quem.Length + 6) / 7 * 7; i++)
            {
                int mudou = 0;
                for (int l = i / 7 * 440; l < i / 7 * 440 + 440; l++) for (int c = i % 7 * 350; c < i % 7 * 350 + 350; c++) { int o = (l * 2450 + c) * 4; if (Math.Abs(x[o] - y[o]) + Math.Abs(x[o + 1] - y[o + 1]) + Math.Abs(x[o + 2] - y[o + 2]) > 90) mudou++; }
                if (mudou > 60) velhos.Add((i < Quem.Length ? Quem[i].Nome : "lugar vazio") + " (" + mudou + " pontos)"); // letra e borda variam um pouco de um Windows para outro
            }
        }
        Console.WriteLine(velhos.Count == 0 ? "personagens.png em dia" : "personagens.png está velho: " + string.Join(", ", velhos) + ". Rode: fotos.exe retrato personagens.png");
        Environment.ExitCode = velhos.Count;
    }

    // Fotos animar <A+B> <qual das 10 cenas da dupla> <pasta> <escala>: a cena com as falas, como na tela, um PNG por quadro, 15 por segundo.
    static void Animar(string[] a)
    {
        var quem = a[1].Split('+').Select(nn => Quem.First(pp => pp.Nome.StartsWith(nn))).ToArray(); double esc = N(a[4]);
        var grupos = (Cena[][])typeof(Roteiro).GetMethod("Cenas3", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, new object[] { quem, new Random(1) });
        var cena = grupos[0].Concat(grupos[2]).ElementAt(int.Parse(a[2])); quem = cena.Quem;
        var e = new Encontro(cena, quem.Select((p, i) => new Vector(cena.Sinal(i) * 190 + (i == 0 ? 1 : 0), 0)).ToArray());
        var bs = quem.Select(p => new Boneco(p, esc)).ToArray(); var dita = new string[quem.Length]; var desde = new double[quem.Length];
        const double L = 900, A = 440; Directory.CreateDirectory(a[3]); int n = 0; bool vivo = true;
        for (int q = 0; vivo; q++)
        {
            double t = q * Dt; vivo = e.Andar(Dt);
            for (int i = 0; i < bs.Length; i++)
            {
                Papel p = e.De(i); bs[i].Passo = p; bs[i].NoPasso = e.Tempo; bs[i].Posar(p.Pose, 100 + t, Dt, e.Lado(i), 0, new Point(), new Point(), new Vector(), p.Cara, 0, 66);
                if (p.Fala != null && p.Fala != dita[i]) { dita[i] = p.Fala; desde[i] = t; }
            }
            if (q % 2 == 1) continue;
            var v = new DrawingVisual();
            using (DrawingContext dc = v.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, L, A)); dc.PushTransform(new TranslateTransform(L / 2, A - 30));
                for (int i = bs.Length - 1; i >= 0; i--)
                {
                    bs[i].Measure(new Size(320, 345)); bs[i].Arrange(new Rect(0, 0, 320, 345)); bs[i].UpdateLayout(); Vector o = e.Onde(i);
                    dc.PushTransform(new TranslateTransform(o.X - Boneco.Meio, o.Y - Boneco.Chao)); dc.PushTransform(new RotateTransform(e.Giro(i), Boneco.Meio, 205)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(bs[i])); dc.Pop(); dc.Pop();
                }
                e.Pintar(dc);
                for (int i = 0; i < bs.Length; i++)
                {
                    if (dita[i] == null || t - desde[i] > Cena.Leitura(dita[i])) continue;
                    string[] ls = MeusShimejis.Linhas(dita[i]); double foi = (t - desde[i]) / Cena.Leitura(dita[i]) * ls.Sum(l => l.Length + 8); int k = 0; while (k < ls.Length - 1 && foi >= ls[k].Length + 8) foi -= ls[k++].Length + 8;
                    var ft = new FormattedText(ls[k], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 25, new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)));
                    double x = Math.Max(-L / 2 + 26, Math.Min(L / 2 - 26 - ft.Width, e.Onde(i).X - ft.Width / 2)), y = Math.Max(-A + 42, e.Onde(i).Y - Roteiro.Topo(quem[i]) - 104);
                    dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(0xD8, 0x1C, 0x1E, 0x26)), null, new Rect(x - 18, y - 5, ft.Width + 36, ft.Height + 11), 18, 18); dc.DrawText(ft, new Point(x, y));
                }
                dc.Pop();
            }
            var r = new RenderTargetBitmap((int)(L * esc), (int)(A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); r.Render(v); Gravar(r, Path.Combine(a[3], (n++).ToString("0000") + ".png"));
        }
        Console.WriteLine(n + " quadros em " + a[3]);
    }

    // Fotos encontro <coreografia[:coisa]> <A+B[+C]> <saida> <colunas> <escala> <quantas fotos> [espelha]
    static void Encontrar(string[] a)
    {
        string[] cn = a[1].Split(':');
        var quem = a[2].Split('+').Select(nn => Quem.First(pp => pp.Nome.StartsWith(nn))).ToArray();
        int col = int.Parse(a[4]), quantas = int.Parse(a[6]); double esc = N(a[5]);
        Func<int, Fala> f = i => new Fala { Quem = i % quem.Length, Cara = i == 0 ? 3 : 2, Jeito = ' ', Texto = "Fala " + i };
        var cena = new Cena { Nome = cn[0], Coisa = cn.Length > 1 ? cn[1] : null, Quem = quem, Falas = Enumerable.Range(0, quem.Length == 3 ? 4 : 3).Select(f).ToArray() };
        bool vira = a.Length > 7, bate = cn[0] == "batida";
        if (bate) cena = Roteiro.Bater(quem[0], quem[1], 0.4, 0, vira, new Random(cn.Length > 1 ? int.Parse(cn[1]) : 1));
        var e = new Encontro(cena, quem.Select((p, i) => new Vector((vira ? -1 : 1) * cena.Sinal(i) * 140 + (i == 0 ? 1 : 0), i == 1 && bate ? -400 : i == 1 && a.Length > 8 ? -150 : 0)).ToArray());
        var bs = quem.Select(p => new Boneco(p, 1)).ToArray();
        double total = 0; { var c2 = new Cena { Nome = cena.Nome, Coisa = cena.Coisa, Quem = quem, Falas = cena.Falas, NoAr = cena.NoAr, Vira = cena.Vira }; var e2 = new Encontro(c2, quem.Select((p, i) => new Vector((vira ? -1 : 1) * cena.Sinal(i) * 140 + (i == 0 ? 1 : 0), i == 1 && bate ? -400 : i == 1 && a.Length > 8 ? -150 : 0)).ToArray()); while (e2.Andar(Dt)) total += Dt; }
        const double L = 800, A = 500; int lin = (quantas + col - 1) / col, n = 0;
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, col * L, lin * A));
            for (double t = 0; n < quantas; t += Dt)
            {
                bool vivo = e.Andar(Dt);
                for (int i = 0; i < bs.Length; i++) { Papel p = e.De(i); bs[i].Passo = p; bs[i].NoPasso = e.Tempo; bs[i].Posar(p.Pose, 100 + t, Dt, e.Lado(i), 0, new Point(), new Point(), new Vector(), p.Cara, 0, 66); }
                if (t < total * (n + 0.5) / quantas && vivo) continue;
                var o = new Rect(n % col * L, n / col * A, L, A);
                dc.PushClip(new RectangleGeometry(o)); dc.DrawRectangle(null, new Pen(Brushes.White, 2), o);
                dc.PushTransform(new TranslateTransform(o.X + L / 2, o.Y + A - 40));
                for (int i = bs.Length - 1; i >= 0; i--)
                {
                    bs[i].Measure(new Size(320, 345)); bs[i].Arrange(new Rect(0, 0, 320, 345)); bs[i].UpdateLayout();
                    Vector q = e.Onde(i);
                    dc.PushTransform(new TranslateTransform(q.X - Boneco.Meio, q.Y - Boneco.Chao)); dc.PushTransform(new RotateTransform(e.Giro(i), Boneco.Meio, 205));
                    dc.DrawDrawing(VisualTreeHelper.GetDrawing(bs[i])); dc.Pop(); dc.Pop();
                }
                e.Pintar(dc); dc.Pop();
                var ft = new FormattedText(t.ToString("0.0", CultureInfo.InvariantCulture) + "s #" + e.No + "  " + string.Join(" / ", e.Agora.Quem.Select((p, i) => p.Fala == null ? null : quem[i].Nome + ": " + p.Fala).Where(x => x != null)), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 26, Brushes.Black, 1);
                dc.DrawText(ft, new Point(o.X + 8, o.Y + 4)); dc.Pop(); n++;
            }
        }
        var r = new RenderTargetBitmap((int)(col * L * esc), (int)(lin * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); r.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(r)); using (var s = File.Create(a[3])) enc.Save(s);
        Console.WriteLine(a[3] + " " + total.ToString("0.0", CultureInfo.InvariantCulture) + "s");
    }

    // Fotos pegar <saida> <escala> <de> <quantos>: preso pela peça, parado, balançando para os dois lados, sacudido e virado. A cruz é a seta do mouse.
    static void Pegar(string[] a)
    {
        var quem = Quem.Skip(int.Parse(a[3])).Take(int.Parse(a[4])).ToArray(); double esc = N(a[2]), L = 290, A = 350; var v = new DrawingVisual();
        double[] balanca = { 0, 40, -40, 25, 0 };
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, 5 * L, quem.Length * A));
            for (int i = 0; i < quem.Length; i++) for (int j = 0; j < 5; j++)
            {
                var b = new Boneco(quem[i], 1); Pegada p = Roteiro.Pegadas[quem[i].Nome]; int lado = j == 4 ? 1 : -1;
                for (double t = 0; t <= 1.6; t += Dt) { b.Sacudido = j == 3; b.Queda = new Vector(balanca[j] * 9, 0); b.Posar(Estado.Arrastado, 100 + t, Dt, lado, balanca[j], new Point(), new Point(), new Vector(), j == 3 ? p.CaraSacode : j == 4 ? p.CaraDemora : p.Cara, 0, 66); }
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                dc.PushTransform(new TranslateTransform(j * L + 20, i * A)); dc.DrawRectangle(null, new Pen(Brushes.White, 0.5), new Rect(0, 0, 250, 345));
                dc.DrawDrawing(VisualTreeHelper.GetDrawing(b));
                double x = lado > 0 ? 250 - p.Onde.X : p.Onde.X, y = p.Onde.Y; dc.DrawGeometry(Brushes.White, new Pen(Brushes.Black, 1.2), Geometry.Parse(string.Format(CultureInfo.InvariantCulture, "M{0},{1} l0,17 l4,-4 l3,7 l3,-1 l-3,-7 l6,0 Z", x, y)));
                dc.Pop();
            }
        }
        var f = new RenderTargetBitmap((int)(5 * L * esc), (int)(quem.Length * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); f.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var s = File.Create(a[1])) enc.Save(s); Console.WriteLine(a[1]);
    }

    // Fotos custo: quanto custa um quadro de cada um andando, no tamanho Pequeno: contas, montagem do desenho e pintura, em milésimos de segundo.
    static void Custo()
    {
        var pinta = typeof(Boneco).GetMethod("OnRender", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var r = new RenderTargetBitmap(128, 138, 96, 96, PixelFormats.Pbgra32); double todo = 0;
        foreach (Personagem p in Quem)
        {
            var b = new Boneco(p, 0.4); var w = new System.Diagnostics.Stopwatch[3]; for (int i = 0; i < 3; i++) w[i] = new System.Diagnostics.Stopwatch(); double t = 100;
            for (int i = 0; i < 330; i++)
            {
                if (i == 30) foreach (var x in w) x.Reset(); // os primeiros esquentam
                b.Andou = 3; w[0].Start(); b.Posar(Estado.Andando, t += Dt, Dt, -1, 0, new Point(108, 272), new Point(146, 272), new Vector(), 0, 0, 66); w[0].Stop();
                var v = new DrawingVisual(); w[1].Start(); using (DrawingContext dc = v.RenderOpen()) { dc.PushTransform(new ScaleTransform(0.4, 0.4)); pinta.Invoke(b, new object[] { dc }); } w[1].Stop();
                w[2].Start(); r.Clear(); r.Render(v); w[2].Stop();
            }
            var ms = w.Select(x => x.Elapsed.TotalMilliseconds / 300).ToArray(); todo += ms.Sum(); Console.WriteLine("{0,-18} contas {1:0.00}  monta {2:0.00}  pinta {3:0.00}", p.Nome, ms[0], ms[1], ms[2]);
        }
        Console.WriteLine("soma " + todo.ToString("0.0"));
    }

    // Fotos cortes <pular> <quantos>: o que sai da janela em cada cena, no tamanho em que ela é mais justa, virado para os dois lados.
    static IEnumerable<string> CenasCortadas(int de, int quantos)
    {
        const int M = 80, L = 480, A = 430; var px = new byte[L * A * 4]; var r = new RenderTargetBitmap(L, A, 96, 96, PixelFormats.Pbgra32);
        foreach (Personagem p in Quem.Skip(de).Take(quantos))
        {
            var rola = Roteiro.Rolagens[p.Nome]; var dia = Roteiro.Dias[p.Nome];
            var cenas = Roteiro.Cenas[p.Nome].Select((c, i) => Tuple.Create("cena " + i, c)).Concat(new[] { Tuple.Create("noite", dia.Noite), Tuple.Create("festa", dia.Festa), Tuple.Create("rola", new[] { rola.Abala, rola.Segue }) });
            foreach (var c in cenas) foreach (int lado in new[] { -1, 1 })
            {
                var b = new Boneco(p, 1); double t = 100;
                for (int i = 0; i < c.Item2.Length; i++)
                {
                    Passo x = c.Item2[i]; b.Passo = x; int e = 0, d = 0, cima = 0; double prox = 0.2;
                    for (double no = 0; no < x.Dura; no += Dt)
                    {
                        b.NoPasso = no; b.Posar(x.Pose, t += Dt, Dt, lado, 0, new Point(108, 272), new Point(146, 272), new Vector(), x.Cara, 0, 66);
                        if (no < prox) continue; prox += 0.35;
                        b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                        var v = new DrawingVisual(); using (DrawingContext dc = v.RenderOpen()) { dc.PushTransform(new TranslateTransform(M, M)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); }
                        r.Clear(); r.Render(v); r.CopyPixels(px, L * 4, 0); int e2 = 0, d2 = 0, c2 = 0;
                        for (int yy = 0; yy < A; yy++) for (int xx = 0; xx < L; xx++) if (px[(yy * L + xx) * 4 + 3] > 40) { if (xx < M - Boneco.Folga - 1) e2++; if (xx > M + 320) d2++; if (yy < M - 1) c2++; }
                        e = Math.Max(e, e2); d = Math.Max(d, d2); cima = Math.Max(cima, c2);
                    }
                    if (e + d + cima > 15) yield return p.Nome + " " + c.Item1 + "." + i + (lado > 0 ? " virado" : "") + ": esquerda " + e + ", direita " + d + ", em cima " + cima;
                }
            }
        }
    }

    // Fotos cenas <nome> <saida> <escala>: todos os passos de todas as cenas dele, com a noite, a festa e a rolagem, cada um no começo e perto do fim. Branco é o limite da janela.
    static void TodasAsCenas(string[] a)
    {
        Personagem p = Quem.First(q => q.Nome == a[1]); double esc = N(a[3]), L = 330, A = 350; var v = new DrawingVisual(); int n = 0; const int Col = 8;
        var cenas = Roteiro.Cenas[p.Nome].Select((c, i) => Tuple.Create(i.ToString(), c)).ToList(); var dia = Roteiro.Dias[p.Nome]; var rola = Roteiro.Rolagens[p.Nome];
        cenas.Add(Tuple.Create("noite", dia.Noite)); cenas.Add(Tuple.Create("festa", dia.Festa)); cenas.Add(Tuple.Create("rola", new[] { rola.Abala, rola.Segue }));
        if (p.Outra != null) cenas.Add(Tuple.Create("troca", new[] { Roteiro.Trocas[p.Nome].Sai, Roteiro.Trocas[p.Nome].Chega }));
        int lin = (cenas.Sum(c => c.Item2.Length) * 2 + Col - 1) / Col;
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, Col * L, lin * A));
            foreach (var c in cenas)
            {
                var b = new Boneco(p, 1); double t = 100; for (int k = 0; k < 20; k++) b.Posar(Estado.Parado, t += Dt, Dt, -1, 0, new Point(), new Point(), new Vector(), 0, 0, 66);
                for (int i = 0; i < c.Item2.Length; i++)
                {
                    Passo x = c.Item2[i]; b.Passo = x; int foto = 0;
                    for (double no = 0; foto < 2; no += Dt)
                    {
                        b.NoPasso = no; b.Posar(x.Pose, t += Dt, Dt, -1, 0, new Point(108, 272), new Point(146, 272), new Vector(), x.Cara, 0, 66);
                        if (no < x.Dura * (foto == 0 ? 0.35 : 0.85)) continue;
                        b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                        double ox = n % Col * L, oy = n / Col * A; dc.PushClip(new RectangleGeometry(new Rect(ox, oy, L, A))); dc.PushTransform(new TranslateTransform(ox + 40, oy)); dc.DrawRectangle(null, new Pen(Brushes.White, 0.8), new Rect(0, 0, 250, 345));
                        dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop();
                        dc.DrawText(new FormattedText(c.Item1 + "." + i, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 22, Brushes.Black, 1), new Point(ox + 4, oy)); dc.Pop(); foto++; n++;
                    }
                }
            }
        }
        var f = new RenderTargetBitmap((int)(Col * L * esc), (int)(lin * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); f.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var s = File.Create(a[2])) enc.Save(s); Console.WriteLine(a[2] + " " + lin);
    }

    // Fotos matriz <saida> <escala> <de> <ate> estado estado...
    static void Matriz(string[] a)
    {
        var quem = Quem.Skip(int.Parse(a[3])).Take(int.Parse(a[4])).ToArray();
        double esc = N(a[2]); var es = a.Skip(5).ToArray(); double L = 270, A = 290;
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, es.Length * L, quem.Length * A));
            for (int i = 0; i < quem.Length; i++) for (int j = 0; j < es.Length; j++)
            {
                var b = new Boneco(quem[i], 1);
                var e = (Estado)Enum.Parse(typeof(Estado), es[j]);
                int cara = e == Estado.Dormindo || e == Estado.Caiu ? 1 : e == Estado.Mania ? quem[i].CaraNaMania : e == Estado.Voando ? 5 : e == Estado.Caindo ? 4 : 0;
                for (double t = 0; t <= 1.3; t += Dt) b.Posar(e, 100 + t, Dt, -1, 0, new Point(101, 272), new Point(146, 272), new Vector(), cara, 0, 66);
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                var o = new Rect(j * L, i * A, L, A);
                dc.PushClip(new RectangleGeometry(o)); dc.PushTransform(new TranslateTransform(o.X, o.Y - 45));
                dc.DrawDrawing(VisualTreeHelper.GetDrawing(b));
                dc.Pop(); dc.Pop();
            }
        }
        var f = new RenderTargetBitmap((int)(es.Length * L * esc), (int)(quem.Length * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32);
        f.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f));
        using (var s = File.Create(a[1])) enc.Save(s);
        Console.WriteLine(a[1]);
    }

    // maos <png> <escala> gesto[:objeto]...: uma linha por gesto, uma coluna por personagem, para achar braço ou objeto torto
    static void Maos(string[] a)
    {
        double esc = N(a[2]), L = 230, A = 270; var gs = a.Skip(3).ToArray(); var quem = Quem; var v = new DrawingVisual();
        var coisas = (Dictionary<string, Action<Personagem.Tela, double>>)typeof(Roteiro).GetField("Coisas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, quem.Length * L, gs.Length * A));
            for (int i = 0; i < gs.Length; i++) for (int j = 0; j < quem.Length; j++)
            {
                string[] g = gs[i].Split(':'); var b = new Boneco(quem[j], 1);
                var faz = (Papel)typeof(Roteiro).GetMethod("Faz", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { g[0], 2, 0.0, g.Length > 1 && coisas.ContainsKey(g[1]) ? g[1] : null });
                b.Passo = new Papel { Pose = Estado.Mania, Gesto = g[0], Cara = 2, Sacou = g.Length > 1 && (g[1] == "escudo" || g[1] == "espada"), Objeto = g.Length < 2 ? null : g[1] == "rosa" ? Personagem.Rosa : g[1] == "lanterna" ? Personagem.Lanterna : faz.Objeto };
                for (double t = 0; t <= 0.8; t += Dt) { b.NoPasso = t; b.Posar(Estado.Mania, 100 + t, Dt, -1, 0, new Point(), new Point(), new Vector(), 2, 0, 66); }
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                var o = new Rect(j * L, i * A, L, A);
                dc.PushClip(new RectangleGeometry(o)); dc.PushTransform(new TranslateTransform(o.X - 10, o.Y - 40)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop();
                if (j == 0) dc.DrawText(new FormattedText(gs[i], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 22, Brushes.Black, 1), new Point(o.X + 4, o.Y + 2));
                dc.Pop();
            }
        }
        var f = new RenderTargetBitmap((int)(quem.Length * L * esc), (int)(gs.Length * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32);
        f.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var q = File.Create(a[1])) enc.Save(q);
    }

    // Fotos todos <saida> <colunas> <escala> <estado> <cara> t [recorte]
    // marcha <png> <estado> <pula> <quantos> <escala> [fotos]: uma passada completa de cada um, em 8 fotos
    // cabelo <pasta> <nome> <escala>: anda, corre, freia, vira, cai e assenta, um quadro a cada 1/30 s.
    static void Cabelo(string[] a)
    {
        var p = Quem.First(q => q.Nome.StartsWith(a[2]));
        double esc = N(a[3]), x = 0, vel = 0; Directory.CreateDirectory(a[1]);
        var b = new Boneco(p, esc); int n = 0; int lado = -1;
        var roteiro = new[] { new { E = Estado.Parado, Dura = 1.2, V = 0.0, L = -1 }, new { E = Estado.Andando, Dura = 2.2, V = 98.0, L = -1 }, new { E = Estado.Correndo, Dura = 1.9, V = 270.0, L = -1 }, new { E = Estado.Parado, Dura = 1.7, V = 0.0, L = -1 }, new { E = Estado.Parado, Dura = 1.3, V = 0.0, L = 1 }, new { E = Estado.Caindo, Dura = 0.8, V = 0.0, L = 1 }, new { E = Estado.Caiu, Dura = 0.7, V = 0.0, L = 1 }, new { E = Estado.Parado, Dura = 1.6, V = 0.0, L = 1 } };
        double t = 100, fim = 0, dt = 1 / 30.0;
        foreach (var r in roteiro)
        {
            double comeco = fim; fim += r.Dura; lado = r.L; double cai = 0;
            if (r.E == Estado.Caiu) b.Bater(1100);
            for (double s = comeco; s < fim - 1e-6; s += dt, t += dt)
            {
                double antes = vel; vel += (r.V - vel) * Math.Min(1, dt * 7); if (vel < 4) vel = 0; b.Impulso = Math.Max(-1, Math.Min(1, (vel - antes) / dt / 900)); x += vel * dt * -lado;
                cai = r.E == Estado.Caindo ? Math.Min(1100, (s - comeco) * 1500 + 150) : 0;
                double alto = r.E == Estado.Caindo ? Math.Max(0, 150 * (1 - (s - comeco) / r.Dura)) : 0;
                b.Andou = vel * dt; b.Queda = new Vector(0, cai); b.Voo = alto;
                b.Posar(r.E, t, dt, lado, 0, new Point(), new Point(), new Vector(), r.E == Estado.Caindo ? 4 : 0, 0, 66); b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                var v = new DrawingVisual();
                using (DrawingContext dc = v.RenderOpen())
                {
                    dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, 300, 330)); dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x8F, 0xA8, 0xC8)), null, new Rect(0, 304, 300, 26));
                    for (int i = -1; i < 6; i++) dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x7A, 0x95, 0xB8)), null, new Rect(((i * 60 + x) % 360 + 360) % 360 - 30, 310, 26, 5));
                    dc.PushTransform(new TranslateTransform(25, 14 - alto)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop();
                }
                var f = new RenderTargetBitmap((int)(300 * esc), (int)(330 * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); f.Render(v);
                var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var w = File.Create(System.IO.Path.Combine(a[1], n++.ToString("000") + ".png"))) enc.Save(w);
            }
        }
    }

    static void Marcha(string[] a)
    {
        var quem = Quem.Skip(int.Parse(a[3])).Take(int.Parse(a[4])).ToArray(); var e = (Estado)Enum.Parse(typeof(Estado), a[2]); int F = a.Length > 6 ? int.Parse(a[6]) : 8; double esc = N(a[5]), L = 190, A = 270;
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, F * L, quem.Length * A));
            for (int i = 0; i < quem.Length; i++)
            {
                double vel = e == Estado.Correndo ? 270 : quem[i].Andar.Ritmo, volta = 4 * (e == Estado.Correndo ? 30 : quem[i].Andar.Passo) * (0.4 + 0.6 * quem[i].Perna) / vel, prox = volta * 2; int n = 0;
                var b = new Boneco(quem[i], 1); b.Andou = vel * Dt;
                for (double t = 0; n < F; t += Dt)
                {
                    b.Posar(e, 100 + t, Dt, -1, 0, new Point(), new Point(), new Vector(), 0, 0, 66);
                    if (t < prox) continue;
                    prox += volta / F; b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                    dc.PushClip(new RectangleGeometry(new Rect(n * L, i * A, L, A))); dc.PushTransform(new TranslateTransform(n * L - 30, i * A - 45)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop(); dc.Pop(); n++;
                }
            }
        }
        var f = new RenderTargetBitmap((int)(F * L * esc), (int)(quem.Length * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); f.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var s = File.Create(a[1])) enc.Save(s);
    }

    // olhar <png> <pula> <quantos> <escala>: o rosto olhando para os lados, para cima e para baixo, e em cada careta; no fim, uma virada
    static void Olhar(string[] a)
    {
        var quem = Quem.Skip(int.Parse(a[2])).Take(int.Parse(a[3])).ToArray(); double esc = N(a[4]), L = 150, A = 150; const int C = 14;
        var miras = new[] { new Vector(), new Vector(-1, 0), new Vector(1, 0), new Vector(0, -1), new Vector(0, 1) }; int[] caras = { 0, 0, 0, 0, 0, 3, 5, 8, 2, 4 };
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, C * L, quem.Length * A));
            for (int i = 0; i < quem.Length; i++) for (int c = 0; c < C; c++)
            {
                var b = new Boneco(quem[i], 1.35); double fim = c < 10 ? 1.2 : 1.2 + (c - 9) * 0.07;
                for (double t = 0; t <= fim; t += Dt) b.Posar(Estado.Parado, 100 + t, Dt, t > 1.2 ? 1 : -1, 0, new Point(), new Point(), c < 10 ? miras[Math.Min(c, 5) % 5] : new Vector(t > 1.2 ? 0.8 : -0.8, 0), c < 10 ? caras[c] : 0, 0, 66);
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                dc.PushClip(new RectangleGeometry(new Rect(c * L, i * A, L, A))); dc.PushTransform(new TranslateTransform(c * L - 50, i * A - 75)); dc.DrawDrawing(VisualTreeHelper.GetDrawing(b)); dc.Pop(); dc.Pop();
            }
        }
        var f = new RenderTargetBitmap((int)(C * L * esc), (int)(quem.Length * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32); f.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f)); using (var s = File.Create(a[1])) enc.Save(s);
    }

    static void Todos(string[] a)
    {
        var quem = Quem;
        int colunas = int.Parse(a[2]); double esc = N(a[3]); var e = (Estado)Enum.Parse(typeof(Estado), a[4]); int cara = int.Parse(a[5]); double t0 = N(a[6]);
        Rect rec = a.Length > 7 ? Rect.Parse(a[7]) : new Rect(-20, 30, 300, 310);
        var v = new DrawingVisual(); int n = 0;
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, colunas * rec.Width, (quem.Length + colunas - 1) / colunas * rec.Height));
            foreach (var p in quem)
            {
                var b = new Boneco(p, 1.5);
                for (double t = 0; t <= t0; t += Dt) b.Posar(e, 100 + t, Dt, -1, 0, new Point(108, 272), new Point(146, 272), new Vector(), cara, 0, 66);
                b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                var o = new Rect(n % colunas * rec.Width, n / colunas * rec.Height, rec.Width, rec.Height);
                dc.PushClip(new RectangleGeometry(o)); dc.PushTransform(new TranslateTransform(o.X - rec.X, o.Y - rec.Y));
                dc.DrawDrawing(VisualTreeHelper.GetDrawing(b));
                dc.Pop(); dc.Pop(); n++;
            }
        }
        var f = new RenderTargetBitmap((int)(colunas * rec.Width * esc), (int)((quem.Length + colunas - 1) / colunas * rec.Height * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32);
        f.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(f));
        using (var s = File.Create(a[1])) enc.Save(s);
        Console.WriteLine(a[1]);
    }

    // Uma lista de caixas iguais, em que só o número muda: o seguidor tem de achar quanto ela andou, e dizer que não sabe quando a imagem é outra.
    static IEnumerable<string> Seguindo()
    {
        const int C = 12, L = 600; var livres = Enumerable.Range(0, C).ToArray();
        Func<int, short[]> foto = rolou => { var f = new short[C * L]; for (int y = 0; y < L; y++) for (int c = 0; c < C; c++) { int d = y + rolou + 6000, n = d / 187, r = d % 187; f[y * C + c] = (short)(r > 75 ? 1900 : r < 2 || r > 73 ? 300 : c == 5 && r > 20 && r < 50 ? 400 + n * 137 % 900 : 1500); } return f; };
        foreach (int d in new[] { 0, 1, -7, 40, -90, 130, -130 }) { int x = Seguidor.Deslocou(foto(0), foto(d), C, L, livres, 360, 434, 0); if (x != -d) yield return "rolou " + d + " e o seguidor disse " + -x; }
        foreach (int d in new[] { 150, -170 }) { int x = Seguidor.Deslocou(foto(0), foto(d), C, L, livres, 360, 434, -d + 20); if (x != -d) yield return "rolou " + d + " depressa e o seguidor disse " + -x; }
        var outra = new short[C * L]; var sorte = new Random(3); for (int i = 0; i < outra.Length; i++) outra[i] = (short)sorte.Next(2040);
        if (Seguidor.Deslocou(foto(0), outra, C, L, livres, 360, 434, 0) != int.MaxValue) yield return "a imagem mudou toda e o seguidor achou que a caixa andou";
    }

    // Os clarões de um personagem só têm de sumir antes da borda da janela, virado para os dois lados. Se não, aparece um recorte reto.
    static IEnumerable<string> Cortados()
    {
        foreach (string nome in new[] { "Clarao", "Lampejo" }) foreach (bool virado in new[] { false, true }) for (double s = 0; s < 0.95; s += 0.1)
        {
            var v = new DrawingVisual();
            using (DrawingContext dc = v.RenderOpen())
            {
                dc.PushTransform(new TranslateTransform(300, 300)); if (virado) dc.PushTransform(new ScaleTransform(-1, 1, Boneco.Meio, 0));
                typeof(Roteiro).GetMethod(nome, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, new object[] { new Personagem.Tela(dc, "#000000"), s });
            }
            var r = new RenderTargetBitmap(920, 945, 96, 96, PixelFormats.Pbgra32); r.Render(v); var px = new byte[920 * 945 * 4]; r.CopyPixels(px, 920 * 4, 0);
            bool vazou = false, acendeu = false;
            for (int y = 0; y < 945; y++) for (int x = 0; x < 920; x++) { int forte = px[(y * 920 + x) * 4 + 3]; if (forte > 100 * (1 - s)) acendeu = true; if (forte > 8 && (x < 301 || y < 301 || x >= 299 + Boneco.Largura || y >= 299 + Boneco.Altura)) vazou = true; }
            if (vazou || !acendeu) yield return nome + (virado ? " virado" : "") + " em " + s.ToString("0.0") + (vazou ? ": passa da janela" : ": apagado");
        }
    }

    [STAThread]
    static void Main(string[] a)
    {
        if (Escondido.Precisa(a[0])) { Environment.ExitCode = Escondido.Rodar(); return; }
        if (a[0] == "conferir") { var e = Roteiro.Conferir().Concat(Cortados()).Concat(Seguindo()).ToArray(); foreach (string x in e) Console.WriteLine(x); Console.WriteLine(e.Length + " erros"); Environment.ExitCode = Math.Min(1, e.Length); return; }
        if (a[0] == "encontro") { Encontrar(a); return; }
        if (a[0] == "filme") { Vivo.Filme(a); return; }
        if (a[0] == "rolar") { if (!a.Contains("visivel")) { Console.WriteLine("Este teste lê a imagem da tela e aparece na frente de tudo por até 48 segundos. Combine com quem usa o computador e acrescente: visivel"); Environment.ExitCode = 1; return; } Vivo.Rolar(a); return; }
        if (a[0] == "baguncar") { Vivo.Baguncar(int.Parse(a[1]), double.Parse(a[2])); return; }
        if (a[0] == "dia") { Vivo.Dia(); return; }
        if (a[0] == "atualizar") { Vivo.Atualizar(); return; }
        if (a[0] == "balao") { Vivo.Balao(a[1]); return; }
        if (a[0] == "puxar") { Vivo.Puxar(); return; }
        if (a[0] == "bater") { Vivo.Bater(a.Length > 1 ? int.Parse(a[1]) : 0, a.Length > 2 ? int.Parse(a[2]) : a.Length > 1 ? 4 : 1); return; }
        if (a[0] == "jogar") { Vivo.Jogar(a.Length > 1 ? int.Parse(a[1]) : 0, a.Length > 2 ? int.Parse(a[2]) : a.Length > 1 ? 4 : 1); return; }
        if (a[0] == "vivo") { Vivo.Rodar(a); return; }
        if (a[0] == "marcha") { Marcha(a); return; }
        if (a[0] == "cabelo") { Cabelo(a); return; }
        if (a[0] == "olhar") { Olhar(a); return; }
        if (a[0] == "retrato") { Gravar(Turma(), a[1]); Console.WriteLine(a[1]); return; }
        if (a[0] == "retrato-confere") { ConferirRetrato(a[1]); return; }
        if (a[0] == "animar") { Animar(a); return; }
        if (a[0] == "trios") { Vivo.Trios(); return; }
        if (a[0] == "cruzar") { Vivo.Cruzar(); return; }
        if (a[0] == "maos") { Maos(a); return; }
        if (a[0] == "matriz") { Matriz(a); return; }
        if (a[0] == "pegar") { Pegar(a); return; }
        if (a[0] == "cortes") { foreach (string x in CenasCortadas(int.Parse(a[1]), int.Parse(a[2]))) Console.WriteLine(x); return; }
        if (a[0] == "custo") { Custo(); return; }
        if (a[0] == "cenas") { TodasAsCenas(a); return; }
        if (a[0] == "todos") { Todos(a); return; }
        Personagem p = Quem.First(q => q.Nome == a[1]);
        int k; List<Passo> passos;
        if (a[0] == "cena") { passos = (a[2] == "noite" ? Roteiro.Dias[p.Nome].Noite : a[2] == "festa" ? Roteiro.Dias[p.Nome].Festa : a[2] == "rola" ? new[] { Roteiro.Rolagens[p.Nome].Abala, Roteiro.Rolagens[p.Nome].Segue } : a[2] == "sai" ? new[] { Roteiro.Trocas[p.Nome].Sai } : a[2] == "chega" ? new[] { Roteiro.Trocas[p.Nome].Chega } : Roteiro.Cenas[p.Nome][int.Parse(a[2])]).ToList(); k = 3; }
        else { k = 2; passos = null; }
        string saida = a[k]; int colunas = int.Parse(a[k + 1]); double esc = N(a[k + 2]); k += 3;
        List<Tuple<Estado, int, double, Passo>> linha;
        if (passos == null) { linha = a[k].Split(',').Select(x => x.Split(':')).Select(x => Tuple.Create((Estado)Enum.Parse(typeof(Estado), x[0]), int.Parse(x[1]), N(x[2]), (Passo)null)).ToList(); k++; }
        else { linha = passos.Select(x => Tuple.Create(x.Pose, x.Cara, x.Dura, x)).ToList(); linha.Insert(0, Tuple.Create(Estado.Parado, 0, 1.0, (Passo)null)); linha.Add(Tuple.Create(Estado.Parado, 0, 2.0, (Passo)null)); }
        int[] visuais = passos != null ? null : a[k - 1].Split(',').Select(x => x.Split(':')).Select(x => x.Length > 3 ? int.Parse(x[3]) : 0).ToArray(); // Estado:cara:segundos:versão, só o Gojo tem versões
        double[] ts = a.Skip(k).Select(N).ToArray();
        var b = new Boneco(p, 1);
        const int L = 330, A = 345; const int margem = 60;
        int linhas = (ts.Length + colunas - 1) / colunas;
        var v = new DrawingVisual();
        using (DrawingContext dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), null, new Rect(0, 0, colunas * L, linhas * A));
            int foto = 0, passo = 0; double no = 0, t = 100;
            for (int f = 0; foto < ts.Length; f++)
            {
                double agora = f * Dt;
                while (passo < linha.Count - 1 && no > linha[passo].Item3) { passo++; no = 0; }
                var x = linha[passo];
                b.Passo = x.Item4; b.NoPasso = no; if (visuais != null) b.Visual = visuais[passo];
                b.Posar(x.Item1, t + agora, Dt, -1, 0, new Point(108, 272), new Point(146, 272), new Vector(), x.Item2, 0, 66);
                if (agora >= ts[foto] - 1e-6)
                {
                    b.Measure(new Size(320, 345)); b.Arrange(new Rect(0, 0, 320, 345)); b.UpdateLayout();
                    var r = new RenderTargetBitmap((int)((320 + margem) * 2), 345 * 2, 192, 192, PixelFormats.Pbgra32);
                    var dv = new DrawingVisual();
                    using (var d2 = dv.RenderOpen()) d2.DrawRectangle(new VisualBrush(b) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(-margem, 0, 320 + margem, 345), ViewportUnits = BrushMappingMode.Absolute, Viewport = new Rect(0, 0, 320 + margem, 345) }, null, new Rect(0, 0, 320 + margem, 345));
                    r.Render(dv); r.Freeze();
                    double ox = foto % colunas * L, oy = foto / colunas * A;
                    dc.PushClip(new RectangleGeometry(new Rect(ox, oy, L, A)));
                    dc.DrawImage(r, new Rect(ox - 20, oy, 320 + margem, 345));
                    dc.DrawText(new FormattedText(agora.ToString("0.00", CultureInfo.InvariantCulture) + "s  #" + passo, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 15, Brushes.Black, 1), new Point(ox + 8, oy + 6));
                    dc.Pop();
                    foto++;
                }
                no += Dt;
            }
        }
        var final = new RenderTargetBitmap((int)(colunas * L * esc), (int)(linhas * A * esc), 96 * esc, 96 * esc, PixelFormats.Pbgra32);
        final.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(final));
        using (var s = File.Create(saida)) enc.Save(s);
        Console.WriteLine(saida);
    }
}

// Fotos vivo <A+B+C> <Tamanho> <saida>: abre as janelas de verdade, faz encontros e interrompe de todos os jeitos.
static class Vivo
{
    const System.Reflection.BindingFlags Tudo = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
    static object Le(object o, string n) { var f = typeof(MeusShimejis).GetField(n, Tudo); return f != null ? f.GetValue(o) : typeof(MeusShimejis).GetProperty(n, Tudo).GetValue(o, null); }
    static object Faz(object o, string n, params object[] a) { return typeof(MeusShimejis).GetMethod(n, Tudo).Invoke(o, a); }
    static void Poe(object o, string n, object v) { typeof(MeusShimejis).GetField(n, Tudo).SetValue(o, v); }
    delegate bool CJ(IntPtr h, IntPtr n);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool EnumWindows(CJ f, IntPtr n);
    static List<BitmapSource> fotos = new List<BitmapSource>();
    static int falhas;
    static void Confere(bool ok, string o) { if (!ok) falhas++; Console.WriteLine((ok ? "ok    " : "FALHA ") + o); }

    static void Foto(double cx, double chao, double e)
    {
        var ordem = new List<IntPtr>(); EnumWindows((h, n) => { ordem.Add(h); return true; }, IntPtr.Zero);
        var v = new DrawingVisual();
        const double L = 480, A = 330;
        using (var dc = v.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xAF, 0xC3, 0xDD)), new Pen(Brushes.White, 2), new Rect(0, 0, L, A));
            foreach (Window w in Application.Current.Windows.Cast<Window>().Where(w => w.IsVisible).OrderByDescending(w => ordem.IndexOf(new System.Windows.Interop.WindowInteropHelper(w).Handle)))
            {
                var c = (FrameworkElement)w.Content; if (c == null || w.Width > 1000 || c.ActualWidth < 1) continue;
                var r = new RenderTargetBitmap((int)w.Width, (int)w.Height, 96, 96, PixelFormats.Pbgra32); r.Render(c);
                dc.DrawImage(r, new Rect(w.Left - cx + L / 2, w.Top - chao + A - 10, r.Width, r.Height));
            }
        }
        var f = new RenderTargetBitmap((int)L, (int)A, 96, 96, PixelFormats.Pbgra32); f.Render(v); fotos.Add(f);
    }

    // filme <nome> <saida> queda: fotografa só o arremesso, do alto até a reação acabar.
    // filme <nome> <saida>: joga, anda, vira e freia, fotografando a janela de verdade.
    public static void Filme(string[] a)
    {
        string nome = Personagem.Todos.First(p => p.Nome.StartsWith(a[1])).Nome;
        File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt"), "700|500|50|" + nome + "|Grande|passeia|5|15|4|emenda|", System.Text.Encoding.UTF8);
        RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        var app = new Application(); var m = new MeusShimejis(); double e = 0.75; DateTime ini = DateTime.MinValue; int fase = 0; double prox = 0; Rect area = new Rect();
        var rel = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(15) };
        bool queda = a.Length > 3 && a[3] == "queda";
        double[] xs = { 0 }; var log = new List<string>();
        rel.Tick += delegate
        {
            if (!m.IsLoaded) return;
            if (ini == DateTime.MinValue) { ini = DateTime.Now.AddSeconds(1.2); Poe(m, "olharJanelas", DateTime.MaxValue); }
            double s = (DateTime.Now - ini).TotalSeconds; if (s < 0) return;
            ((System.Collections.IList)Le(m, "janelas")).Clear();
            if (fase == 0) { fase = 1; area = (Rect)Faz(m, "AreaDeTrabalho", new Point(700, 300)); Faz(m, "set_Pes", new Point(area.Left + 500, area.Bottom - (queda ? 420 : 150))); Faz(m, "Mudar", Estado.Caindo, 0.0); Poe(m, "jogado", true); Poe(m, "veloc", new Vector(420, -700)); }
            double anda = queda ? 5.6 : a.Length > 3 ? double.Parse(a[3], CultureInfo.InvariantCulture) : 2;
            if (fase == 1 && s > anda) { fase = 2; Poe(m, "lado", -1); Faz(m, "Mudar", Estado.Andando, 1.3); }
            if (fase == 2 && s > anda + 0.7) { fase = 3; Poe(m, "lado", 1); }
            if (fase == 3 && s > anda + 1.5) { fase = 4; Poe(m, "lado", 1); Faz(m, "Mudar", Estado.Correndo, 1.2); }
            if (!queda) Poe(m, "falaAte", DateTime.MinValue); Poe(m, "atentoAte", DateTime.MinValue); var pt = (Point)Le(m, "Pes");
            if (s > (queda ? 0 : anda - 0.1) && s > prox && fotos.Count < 48) { prox = s + (queda ? s < 2 ? 0.08 : 0.22 : 0.06); Foto(pt.X, (queda ? Math.Min(area.Bottom, pt.Y + 60) : area.Bottom) + 9, e); log.Add(s.ToString("0.00") + " " + Le(m, "estado") + " x" + pt.X.ToString("0") + " alt" + (area.Bottom - pt.Y).ToString("0")); }
            if (s > (queda ? anda - 0.1 : anda + 3.05)) app.Shutdown();
        };
        rel.Start(); app.Run(m);
        var v = new DrawingVisual(); int c = 8; double L = fotos[0].Width, A = fotos[0].Height;
        using (var dc = v.RenderOpen()) for (int i = 0; i < fotos.Count; i++) { var r = new Rect(i % c * L, i / c * A, L, A); dc.DrawImage(fotos[i], r); dc.DrawText(new FormattedText(log[i], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 18, Brushes.Black, 1), r.TopLeft + new Vector(6, 4)); }
        double z = 1900 / (c * L); var b = new RenderTargetBitmap(1900, (int)(Math.Ceiling(fotos.Count / (double)c) * A * z), 96 * z, 96 * z, PixelFormats.Pbgra32); b.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(b)); using (var f = File.Create(a[2])) enc.Save(f);
    }

    public static void Jogar(int parte, int partes)
    {
        File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt"), "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|", System.Text.Encoding.UTF8);
        var m = new MeusShimejis(); m.Show(); ((System.Windows.Threading.DispatcherTimer)Le(m, "quadros")).Stop(); Poe(m, "olharJanelas", DateTime.MaxValue);
        var lista = (System.Collections.IList)Le(m, "janelas"); var tj = typeof(MeusShimejis).GetNestedType("Janela", Tudo); if (lista == null || lista.IsFixedSize) { lista = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tj)); Poe(m, "janelas", lista); } var area = (Rect)Faz(m, "AreaDeTrabalho", new Point(700, 300)); double e = (double)Le(m, "Escala");
        foreach (Personagem p in Personagem.Todos.Where((x, i) => i % partes == parte))
        foreach (bool passeia in new[] { true, false }) foreach (bool janela in new[] { false, true }) foreach (double dt in new[] { 0.033, 0.1 })
        foreach (var v in new[] { new Vector(0, 0), new Vector(900, -1200), new Vector(-1200, 1200) }) foreach (double alto in new[] { 20.0, 60, 300, area.Height - 50 })
        {
            Poe(m, "personagem", p); Poe(m, "passear", passeia); lista.Clear();
            double chao = area.Bottom;
            if (janela) { chao = area.Top + area.Height * 0.7; var j = Activator.CreateInstance(tj, true); tj.GetField("H", Tudo).SetValue(j, new IntPtr(1)); tj.GetField("R", Tudo).SetValue(j, new Rect(area.Left, chao, area.Width, 200)); tj.GetField("Serve", Tudo).SetValue(j, true); lista.Add(j); }
            if (alto > chao - area.Top) continue;
            Poe(m, "estado", Estado.Caindo); Poe(m, "flutuando", false); Poe(m, "jogado", true); Poe(m, "topo", double.MaxValue); Poe(m, "quiques", 0); Poe(m, "veloc", v); Poe(m, "janelaPiso", IntPtr.Zero); Faz(m, "set_Pes", new Point(area.Left + 600, chao - alto * (alto < 100 ? e : 1)));
            double voou = 0, perto = 1e9, sobra = 0, t = 0; bool pousou = false, longe = false;
            for (; t < 12 && !pousou; t += dt)
            {
                if ((Estado)Le(m, "estado") == Estado.Caindo) sobra = ((Vector)Le(m, "veloc")).Y;
                Faz(m, "Passear", dt, false); m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { })); var es = (Estado)Le(m, "estado"); double d = chao - ((Point)Le(m, "Pes")).Y;
                if (es == Estado.Voando) { voou += dt; perto = Math.Min(perto, d); if (d > chao - area.Top + 50) longe = true; }
                pousou = es == Estado.Cena || es == Estado.Caiu || es == Estado.Heroi || es == Estado.Mesa;
            }
            bool acaba = true, reagiu = (Estado)Le(m, "estado") == Estado.Cena;
            for (double r = 0; (Estado)Le(m, "estado") == Estado.Cena; r += dt) { Faz(m, "Passear", dt, false); if (r > 9) { acaba = false; break; } }
            double pousoY = chao - ((Point)Le(m, "Pes")).Y; bool deve = p.Voo != null && (alto > 30 || v.Y < 0);
            bool ok = acaba && (Roteiro.Quedas[p.Nome].Quiques > 1 && v.Y > 0 || reagiu == (p.Voo == null && passeia && (alto > 100 || v.Y < 0))) && pousou && !longe && Math.Abs(pousoY) < 1 && (deve ? voou > 3.5 && perto > 10 * e && sobra < 600 : p.Voo != null || voou == 0);
            if (!ok || dt == 0.033 && alto == 300 && !janela && passeia) Confere(ok, p.Nome + " v=" + v + " alto=" + alto + " dt=" + dt + (janela ? " janela" : "") + (passeia ? "" : " quieto") + ": pairou " + voou.ToString("0.0") + "s, minimo do chao " + perto.ToString("0") + ", pousou a " + sobra.ToString("0"));
        }
        Console.WriteLine(falhas + " falhas");
    }

    // Fotos balao <saida>: a fala de cada um, linha por linha, em dois fundos; e confere se toda fala cabe na janela.
    public static void Balao(string saida)
    {
        var m = new MeusShimejis(); m.Show(); ((System.Windows.Threading.DispatcherTimer)Le(m, "quadros")).Stop();
        Action<string> cabe = f =>
        {
            var l = MeusShimejis.Linhas(f); if (string.Join(" ", l) != f) Confere(false, "perdeu palavra: " + f);
            foreach (string x in l) { var b = new System.Windows.Controls.TextBlock { FontFamily = new FontFamily("Segoe UI"), FontSize = 11, Text = x }; b.Measure(new Size(999, 99)); if (b.DesiredSize.Width + 18 > 200) Confere(false, "não cabe: " + x); }
        };
        int lidas = 0;
        using (var r = new StreamReader(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("encontros.txt")))
            foreach (string linha in r.ReadToEnd().Split('\n').Where(x => !x.StartsWith("#") && !x.StartsWith("=")))
                foreach (string parte in linha.Split('|').Select(x => x.Trim()).Where(x => x.Length > 3 && char.IsDigit(x[0]) && x.Contains(' '))) { cabe(parte.Substring(parte.IndexOf(' ') + 1)); lidas++; }
        Confere(lidas > 1000, lidas + " falas das conversas cabem no balão");
        var v = new DrawingVisual(); const int L = 240, A = 190, C = 7; int n = 0;
        using (var dc = v.RenderOpen())
            foreach (Personagem p in Personagem.Todos)
            {
                Faz(m, "Vestir", p); Poe(m, "estado", Estado.Parado); Poe(m, "tamanho", "Pequeno");
                for (int i = 0; i < 12; i++) { Poe(m, "quadroAntes", DateTime.Now.AddSeconds(-0.05)); Faz(m, "Quadro"); }
                foreach (string f in p.Falas.Concat(Roteiro.Quedas[p.Nome].Falas).Concat(Roteiro.Dias[p.Nome].Boa).Concat(Roteiro.Pegadas[p.Nome].Pegou).Concat(Roteiro.Pegadas[p.Nome].Sacudiu).Concat(Roteiro.Pegadas[p.Nome].Demorou).Concat(Roteiro.Rotinas[p.Nome].Sono)) cabe(f);
                string fala = Roteiro.Quedas[p.Nome].Falas[0];
                Faz(m, "Falar", fala, 4.0); var desde = (DateTime)Le(m, "falaDesde");
                Faz(m, "MostrarFala", desde.AddSeconds(n % 2 == 0 ? 0.1 : 3.6)); var c = (FrameworkElement)m.Content; c.UpdateLayout();
                var r = new RenderTargetBitmap((int)m.Width * 2, (int)m.Height * 2, 192, 192, PixelFormats.Pbgra32); r.Render(c);
                var o = new Rect(n % C * L, n / C * A, L, A);
                dc.DrawRectangle(new SolidColorBrush(n % 2 == 0 ? Color.FromRgb(0xF4, 0xF6, 0xF8) : Color.FromRgb(0x2A, 0x2E, 0x36)), null, o); dc.DrawImage(r, new Rect(o.X + (L - m.Width) / 2, o.Y + A - m.Height, m.Width, m.Height)); n++;
            }
        var g = new RenderTargetBitmap(C * L, 2 * A, 96, 96, PixelFormats.Pbgra32); g.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(g)); using (var s = File.Create(saida)) enc.Save(s);
        Console.WriteLine(falhas + " falhas");
    }

    // Fotos puxar: pega cada um com o mouse, nos três tamanhos e virado para os dois lados. A peça tem que ficar embaixo da seta.
    public static void Puxar()
    {
        File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt"), "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda", System.Text.Encoding.UTF8);
        var m = new MeusShimejis(); m.Show(); m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { }));
        ((System.Windows.Threading.DispatcherTimer)Le(m, "quadros")).Stop();
        Func<string> disse = () => string.Join(" ", (string[])Le(m, "linhas"));
        foreach (Personagem p in Personagem.Todos) foreach (string tamanho in new[] { "Pequeno", "Médio", "Grande" }) foreach (int lado in new[] { -1, 1 })
        {
            Pegada g = Roteiro.Pegadas[p.Nome]; string quem = p.Nome + " " + tamanho + (lado > 0 ? " virado" : ""); var agora = DateTime.Now;
            Poe(m, "tamanho", tamanho); Faz(m, "Vestir", p); Poe(m, "lado", lado); Poe(m, "estado", Estado.Parado); m.Left = 700; m.Top = 400;
            Poe(m, "arrastando", false); Poe(m, "segurando", true); Poe(m, "cursorInicio", new Point(800, 600)); Poe(m, "janelaInicio", new Point(700, 400)); Poe(m, "cliqueInicio", new Point(60, 150));
            Faz(m, "MoverSegurando", new Point(803, 602)); Confere((Estado)Le(m, "estado") == Estado.Parado, quem + ": um tremor da mão não é puxão");
            Faz(m, "MoverSegurando", new Point(840, 580)); Confere((Estado)Le(m, "estado") == Estado.Arrastado && g.Pegou.Contains(disse()), quem + " ao ser pego: " + disse());
            Poe(m, "pegoEm", agora.AddSeconds(-1)); Faz(m, "MoverSegurando", new Point(840, 580));
            Vector anda = (Vector)typeof(MeusShimejis).GetMethod("DaTela", Tudo, null, new[] { typeof(Vector) }, null).Invoke(m, new object[] { new Vector(40, -20) }); Point gancho = (Point)Le(m, "Gancho"), seta = new Point(760, 550) + anda, onde = new Point(m.Left + gancho.X, m.Top + gancho.Y);
            Confere((onde - seta).Length < 1, quem + ": a peça fica embaixo da seta (" + onde + " e " + seta + ")");
            Confere(gancho.X > 0 && gancho.X < m.Width && gancho.Y > 0 && gancho.Y < m.Height, quem + ": a peça cabe na janela");
            Poe(m, "sacodeAte", DateTime.MinValue); for (int i = 0; i < 5; i++) { Poe(m, "velocCursor", new Vector(i % 2 == 0 ? 900 : -900, 0)); Faz(m, "Segurado", agora.AddSeconds(i * 0.15)); }
            Confere(g.Sacudiu.Contains(disse()) && (int)Faz(m, "Cara", false, false, agora.AddSeconds(1)) == g.CaraSacode, quem + " sacudido: " + disse());
            Poe(m, "velocCursor", new Vector()); Poe(m, "falaAte", DateTime.MinValue); int falou = 0;
            for (double s = 0; s < 60; s += 0.5) { string antes = disse(); Poe(m, "falaAte", DateTime.MinValue); Faz(m, "Segurado", agora.AddSeconds(s + 3)); if (disse() != antes) { falou++; Confere(g.Demorou.Contains(disse()), quem + " cansou: " + disse()); } }
            Confere(falou == 2, quem + " comenta duas vezes a demora e se cala: " + falou);
            Poe(m, "segurando", false); Poe(m, "estado", Estado.Mesa); Poe(m, "arrastando", false); Poe(m, "segurando", true); string calado = disse(); Faz(m, "MoverSegurando", new Point(900, 640));
            Confere((Estado)Le(m, "estado") == Estado.Mesa && disse() == calado, quem + ": na mesinha, só muda de lugar"); Poe(m, "segurando", false);
        }
        Console.WriteLine(falhas + " falhas");
    }

    // baguncar <semente> <segundos>: mexe em tudo ao acaso, com o tempo acelerado, e procura quem quebrou, travou ou sumiu da tela.
    public static void Baguncar(int semente, double dura)
    {
        string pasta = AppDomain.CurrentDomain.BaseDirectory; var acaso = new Random(semente);
        File.WriteAllText(System.IO.Path.Combine(pasta, "sites.txt"), "# teste: nada bloqueado"); // para nunca fechar uma aba de verdade
        File.WriteAllText(System.IO.Path.Combine(pasta, "preferencias.txt"), "700|500|50|" + Personagem.Todos[acaso.Next(14)].Nome + "|Pequeno|passeia|5|15|4|emenda|Leon;Mahito", System.Text.Encoding.UTF8);
        RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; var m = new MeusShimejis(); m.Show();
        Action respira = () => m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { })); respira();
        var horas = typeof(MeusShimejis).GetFields(Tudo).Where(f => !f.IsStatic && f.FieldType == typeof(DateTime)).ToArray(); var feito = new Queue<string>(); var vistos = new Dictionary<object, HashSet<Estado>>(); var ultimo = new Dictionary<object, int>(); var desde = new Dictionary<object, int>();
        MeusShimejis preso = null; Vector puxao = new Vector(); int falta = 0, voltas = 0, itens = 0, pegas = 0, juntos = 0; object cena = null; var fim = DateTime.Now.AddSeconds(dura); var nomes = new HashSet<string>();
        Func<MeusShimejis[]> turma = () => (MeusShimejis[])Le(m, "Turma"); Action<string> anota = x => { feito.Enqueue(x); if (feito.Count > 8) feito.Dequeue(); };
        Action<string> ruim = x => { Confere(false, "volta " + voltas + ": " + x + " | antes: " + string.Join(" > ", feito)); };
        Func<ItemsControl, IEnumerable<MenuItem>> folhas = null; folhas = g => g.Items.OfType<MenuItem>().Where(i => i.IsEnabled).SelectMany(i => i.HasItems ? folhas(i) : new[] { i });
        while (DateTime.Now < fim && falhas < 12)
        {
            voltas++; string agora = "";
            try
            {
                foreach (var q in turma()) { ((System.Windows.Threading.DispatcherTimer)Le(q, "quadros")).Stop(); foreach (var f in horas) { var v = (DateTime)f.GetValue(q); if (v.Year > 2000 && v.Year < 9000) f.SetValue(q, v.AddMilliseconds(-45)); } }
                if (voltas % 6000 < 5000) foreach (var q in turma()) Poe(q, "ultimoMouse", DateTime.Now); // como se alguém usasse o computador; sem isso, todos cochilam
                if (preso != null && !turma().Contains(preso)) preso = null;
                if (preso != null)
                {
                    puxao += new Vector(acaso.Next(-60, 61), acaso.Next(-45, 46)); var de = (Point)Le(preso, "janelaInicio"); // a seta não sai do monitor
                    puxao = new Vector(Math.Max(20 - de.X, Math.Min(SystemParameters.PrimaryScreenWidth - preso.Width - de.X, puxao.X)), Math.Max(-de.Y, Math.Min(SystemParameters.PrimaryScreenHeight - preso.Height - de.Y, puxao.Y))); Poe(preso, "cursorInicio", (Point)Faz(preso, "Cursor_") - puxao);
                    if (--falta <= 0) { agora = "soltar"; anota(agora + " " + ((Personagem)Le(preso, "personagem")).Nome); preso.RaiseEvent(new System.Windows.Input.MouseButtonEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0, System.Windows.Input.MouseButton.Left) { RoutedEvent = UIElement.MouseLeftButtonUpEvent }); Poe(preso, "segurando", false); preso = null; }
                }
                else if (acaso.Next(45) == 0)
                {
                    var q = turma()[acaso.Next(turma().Length)]; string quem = ((Personagem)Le(q, "personagem")).Nome; int o = acaso.Next(10);
                    if (o < 4) { agora = "pegar"; anota(agora + " " + quem + " em " + Le(q, "estado")); preso = q; falta = acaso.Next(1, 160); puxao = new Vector(); pegas++; Poe(q, "arrastando", false); Poe(q, "janelaInicio", new Point(q.Left, q.Top)); Poe(q, "cliqueInicio", new Point(q.Width / 2, q.Height / 2)); Poe(q, "cliqueNoRelogio", false); Poe(q, "inicioClique", DateTime.Now); Poe(q, "segurando", true); }
                    else if (o < 6) { agora = "cutucar"; anota(agora + " " + quem); Faz(q, "Cutucar"); }
                    else
                    {
                        agora = "menu"; Faz(q, "AbrirMenu"); var menu = (ContextMenu)Le(q, "menu"); var lista = folhas(menu).Where(i => !((string)i.Header).StartsWith("Sites") && (string)i.Header != "Fechar").ToArray(); var i1 = acaso.Next(3) == 0 && lista.Any(i => (string)i.Header == "Interagir agora") ? lista.First(i => (string)i.Header == "Interagir agora") : lista[acaso.Next(lista.Length)];
                        var pai = i1.Parent as MenuItem; agora = "menu de " + quem + ": " + (pai == null ? "" : pai.Header + "/") + i1.Header; anota(agora); nomes.Add((pai == null ? "" : pai.Header + "/") + i1.Header); itens++;
                        i1.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); if (acaso.Next(3) > 0) menu.IsOpen = false; // às vezes o menu fica aberto
                    }
                }
                foreach (var q in turma()) if (turma().Contains(q)) { agora = "quadro"; var e = Le(q, "encontro"); if (e == null || (int)Le(q, "vez") == 0) Faz(q, "Quadro"); }
            }
            catch (Exception x) { while (x is System.Reflection.TargetInvocationException) x = x.InnerException; ruim("QUEBROU em " + agora + ": " + x.GetType().Name + " " + x.Message + " " + string.Join(" / ", (x.StackTrace ?? "").Split('\n').Take(4).Select(l => l.Trim()))); }
            if (voltas % 4 == 0) respira();
            var todos = turma(); if (todos.Length > 3) ruim(todos.Length + " na tela");
            foreach (var q in todos)
            {
                Personagem p = (Personagem)Le(q, "personagem"); var est = (Estado)Le(q, "estado"); var pes = (Point)Le(q, "Pes");
                if (double.IsNaN(pes.X + pes.Y) || double.IsInfinity(pes.X + pes.Y)) { ruim(p.Nome + " perdeu a posição"); continue; }
                if (q != preso && (pes.X < SystemParameters.VirtualScreenLeft - 5 || pes.X > SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth + 5 || pes.Y > SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight + 5 || pes.Y < SystemParameters.VirtualScreenTop - 400) && Le(q, "encontro") == null)
                    { int n; ultimo.TryGetValue(q, out n); ultimo[q] = n + 1; if (n == 60) ruim(p.Nome + " fora da tela em " + pes + " " + est); } else ultimo[q] = 0;
                if (q != preso && est == Estado.Arrastado) ruim(p.Nome + " ficou pendurado sem ninguém segurar");
                if (!vistos.ContainsKey(q)) { vistos[q] = new HashSet<Estado>(); desde[q] = voltas; } vistos[q].Add(est);
                if (voltas % 1500 == 0 && desde[q] <= voltas - 1499 && (bool)Le(q, "Solto") && !(bool)Le(m, "telaCheia") && vistos[q].Count < 2 && est != Estado.Dormindo && Le(q, "encontro") == null) ruim(p.Nome + " parado em " + est + " por um minuto"); if (voltas % 1500 == 0) vistos[q].Clear();
            }
            object ja = todos.Select(q => Le(q, "encontro")).FirstOrDefault(x => x != null); if (ja != null && ja != cena) juntos++; cena = ja;
            int janelas = app.Windows.Count; if (janelas > 14) { ruim(janelas + " janelas abertas"); break; }
        }
        Console.WriteLine("semente " + semente + ": " + voltas + " quadros, " + pegas + " pegadas, " + itens + " cliques no menu em " + nomes.Count + " itens diferentes, " + juntos + " cenas entre eles, " + falhas + " falhas"); Console.Out.Flush(); Environment.Exit(0);
    }

    // Um dia de estudo sem esperar o relógio: conta os focos, comemora, reclama da pausa pulada, guarda no arquivo e vira às 5 da manhã.
    // Um GitHub de mentira, neste computador: só troca o programa quando a versão é mais nova e o arquivo chegou inteiro.
    public static void Atualizar()
    {
        string pasta = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atualizar-shimejis-" + System.Diagnostics.Process.GetCurrentProcess().Id), exe = System.IO.Path.Combine(pasta, "MeusShimejis.exe");
        Directory.CreateDirectory(pasta);
        var paginas = new Dictionary<string, byte[]>(); var pedidos = new List<string>(); int porta = 20000 + System.Diagnostics.Process.GetCurrentProcess().Id % 20000;
        var servidor = new System.Net.HttpListener(); servidor.Prefixes.Add("http://localhost:" + porta + "/"); servidor.Start();
        new System.Threading.Thread(() =>
        {
            try { while (true) { var c = servidor.GetContext(); byte[] b; lock (paginas) { pedidos.Add(c.Request.Url.AbsolutePath); if (!paginas.TryGetValue(c.Request.Url.AbsolutePath, out b)) { c.Response.StatusCode = 404; b = new byte[0]; } } c.Response.OutputStream.Write(b, 0, b.Length); c.Response.Close(); } }
            catch (System.Net.HttpListenerException) { } catch (ObjectDisposedException) { }
        }) { IsBackground = true }.Start();
        byte[] velho = { 1, 2, 3 }, novo = { 9, 8, 7, 6 }; string soma; using (var s = System.Security.Cryptography.SHA256.Create()) soma = BitConverter.ToString(s.ComputeHash(novo)).Replace("-", "");
        var minha = new Version(2026, 1231, 1000, 0);
        Action<string, string, bool, byte[]> caso = (nome, aviso, troca, programa) =>
        {
            foreach (string f in Directory.GetFiles(pasta)) File.Delete(f);
            File.WriteAllBytes(exe, velho); lock (paginas) { paginas.Clear(); pedidos.Clear(); if (aviso != null) paginas["/latest/download/versao.txt"] = System.Text.Encoding.ASCII.GetBytes(aviso); if (programa != null) paginas["/download/v2027.101.5.0/MeusShimejis.exe"] = programa; }
            bool trocou = false; string erro = "";
            using (File.Open(exe, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete)) // como o Windows segura um programa aberto
                try { trocou = (bool)typeof(Atualizacao).GetMethod("Buscar", Tudo).Invoke(null, new object[] { "http://localhost:" + porta, exe, minha }); }
                catch (System.Reflection.TargetInvocationException x) { erro = x.InnerException.GetType().Name; }
            bool certo = trocou == troca && File.ReadAllBytes(exe).SequenceEqual(troca ? novo : velho) && (erro == "" || erro == "WebException" || erro == "IOException") && (!troca || File.ReadAllBytes(exe + ".antigo").SequenceEqual(velho)) && !File.Exists(exe + ".novo");
            Confere(certo, nome + (erro != "" ? " (" + erro + ")" : ""));
        };
        caso("versão mais nova: troca e guarda a antiga", "2027.101.5.0 " + soma + "\r\n", true, novo);
        caso("a mesma versão: não mexe", minha + " " + soma, false, novo);
        caso("versão mais velha: não mexe", "2026.1230.2359.59 " + soma, false, novo);
        caso("arquivo que chegou pela metade: não mexe", "2027.101.5.0 " + soma, false, new byte[] { 9, 8 });
        caso("aviso estragado: não mexe", "<html>erro</html>", false, novo);
        caso("caminho no lugar da versão: não mexe", "../../outro " + soma, false, novo);
        caso("aviso sem o programa: não mexe", "2027.101.5.0 " + soma, false, null);
        caso("nada publicado: não mexe", null, false, null);
        servidor.Close(); caso("sem internet: não mexe", null, false, null);

        Func<string, bool> precisa = x => (bool)typeof(Instalar).GetMethod("PrecisaInstalar", Tudo).Invoke(null, new object[] { x });
        Confere(!precisa(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Meus Shimejis\MeusShimejis.exe")), "a cópia instalada não se instala de novo");
        string baixado = System.IO.Path.Combine(pasta, "baixado"); Directory.CreateDirectory(baixado);
        Confere(precisa(System.IO.Path.Combine(baixado, "MeusShimejis.exe")), "exe baixado solto se instala");
        string fonte = System.IO.Path.Combine(pasta, "fonte"); Directory.CreateDirectory(System.IO.Path.Combine(fonte, "codigo")); File.WriteAllText(System.IO.Path.Combine(fonte, @"codigo\MeusShimejis.cs"), "x");
        Confere(!precisa(System.IO.Path.Combine(fonte, "MeusShimejis.exe")), "ao lado do código, roda sem instalar");
        Directory.Delete(pasta, true);
        Confere(!(bool)typeof(Atualizacao).GetMethod("Instalado", Tudo).Invoke(null, new object[] { typeof(Atualizacao).Assembly.Location }), "fora da pasta de instalação, não procura");

        string arquivo = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt");
        File.WriteAllText(arquivo, "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|", System.Text.Encoding.UTF8);
        var m = new MeusShimejis(); m.Show(); ((System.Windows.Threading.DispatcherTimer)Le(m, "quadros")).Stop();
        Confere((bool)Le(m, "atualizar"), "ajuste antigo abre com a atualização ligada");
        Confere((bool)Le(m, "PodeRenascer"), "parado: pode abrir de novo");
        Faz(m, "Alternar"); Confere(!(bool)Le(m, "PodeRenascer"), "no foco: espera");
        Poe(m, "fim", (DateTime?)DateTime.Now.AddMinutes(20)); Faz(m, "Alternar"); Confere(!(bool)Le(m, "PodeRenascer"), "foco parado no meio: espera");
        Faz(m, "Etapa", true, true, DateTime.Now); Confere(!(bool)Le(m, "PodeRenascer"), "na pausa: espera");
        Faz(m, "Recomecar"); Confere((bool)Le(m, "PodeRenascer"), "acabou: pode de novo");
        Poe(m, "atualizar", false); Faz(m, "Salvar"); var outra = new MeusShimejis(); Confere(!(bool)Le(outra, "atualizar"), "desligada no menu, continua desligada depois de fechar");
        Poe(m, "herdado", new[] { "321", "234", "1", "x", "1", "1" }); var nova = new MeusShimejis(); Confere(nova.Left == 321 && nova.Top == 234 && (int)Le(nova, "lado") == 1, "na troca de versão, aparece no mesmo lugar e virado para o mesmo lado");
        Poe(m, "herdado", new[] { "x", "234", "1" }); Confere(new MeusShimejis().Left == 700, "lugar estragado: usa o que estava guardado"); Poe(m, "herdado", null);
        Console.WriteLine(falhas + " falhas"); Environment.ExitCode = Math.Min(1, falhas);
    }

    public static void Dia()
    {
        string arquivo = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt");
        File.WriteAllText(arquivo, "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|Leon", System.Text.Encoding.UTF8); // arquivo de antes, sem a contagem
        var m = new MeusShimejis(); m.Show(); m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { }));
        foreach (var x in (MeusShimejis[])Le(m, "Turma")) { ((System.Windows.Threading.DispatcherTimer)Le(x, "quadros")).Stop(); Poe(x, "olharJanelas", DateTime.MaxValue); }
        Confere((int)Le(m, "focosHoje") == 0 && ((MeusShimejis[])Le(m, "Turma")).Length == 2, "arquivo antigo abre, sem contagem");
        Func<string> disse = () => string.Join(" ", (string[])Le(m, "linhas"));
        var agora = new DateTime(2026, 3, 10, 14, 0, 0);
        foreach (Personagem p in Personagem.Todos)
        {
            Poe(m, "personagem", p); Poe(m, "dia", DateTime.MinValue); var d = Roteiro.Dias[p.Nome]; agora = agora.AddDays(1);
            foreach (bool passeia in new[] { true, false })
            {
                Poe(m, "passear", passeia); Faz(m, "Recomecar"); Poe(m, "comemoraEm", DateTime.MaxValue); Poe(m, "dia", DateTime.MinValue); bool antes = false;
                for (int i = 1; i <= 3; i++)
                {
                    Faz(m, "Etapa", false, true, agora); Faz(m, "AcabarEtapa", agora); // fim do foco: começa a pausa
                    Poe(m, "estado", passeia ? Estado.Parado : Estado.Mesa); Faz(m, "Comemorar", agora.AddSeconds(5)); if (i < 3) Faz(m, "Comemorar", agora.AddSeconds(11));
                    antes |= d.Focos.Any(f => disse() == string.Format(f, i));
                    if (i == 3) break;
                    Faz(m, "PularPausa", agora); bool certa = disse() == d.Pulou[i - 1];
                    Confere(certa && (bool)Le(m, "focando") && (int)Faz(m, "Cara", false, false, agora) == d.CaraPulou, p.Nome + (passeia ? "" : " quieto") + " reclama da pausa pulada " + i + ": " + disse());
                }
                Faz(m, "Comemorar", agora.AddSeconds(11)); bool cena = (Estado)Le(m, "estado") == Estado.Cena; double t = 0;
                for (; (Estado)Le(m, "estado") == Estado.Cena && t < 15; t += 0.05) { Poe(m, "tempoPasso", (double)Le(m, "tempoPasso") + 0.05); if ((double)Le(m, "tempoPasso") > ((Passo[])Le(m, "cena"))[(int)Le(m, "noPasso")].Dura) Faz(m, "ProximoPasso"); }
                Confere(!antes && cena == passeia && t < 15 && d.Focos.Any(f => disse() == string.Format(f, 3)), p.Nome + (passeia ? "" : " quieto") + " comemora no terceiro: " + disse());
            }
            Poe(m, "passear", true); Poe(m, "estado", Estado.Parado); Faz(m, "Interpretar", d.Noite, d.Boa[0]); int voltas = 0;
            while ((Estado)Le(m, "estado") == Estado.Cena && voltas++ < 20) Faz(m, "ProximoPasso");
            Confere(voltas == d.Noite.Length && disse() == d.Boa[0], p.Nome + " boceja: " + disse());
        }
        var outra = new MeusShimejis();
        Confere((int)Le(outra, "focosHoje") == 3, "a contagem continua depois de fechar: " + File.ReadAllText(arquivo).Split('|').Last());
        Faz(outra, "VerDia", agora.Date.AddDays(1).AddHours(4)); Confere((int)Le(outra, "focosHoje") == 3, "de madrugada ainda é o mesmo dia");
        Faz(outra, "VerDia", agora.Date.AddDays(1).AddHours(5)); Confere((int)Le(outra, "focosHoje") == 0, "às 5 da manhã começa outro dia");
        Confere(new[] { 23, 0, 4 }.All(h => (bool)Faz(m, "Tarde", agora.Date.AddHours(h))) && new[] { 5, 12, 22 }.All(h => !(bool)Faz(m, "Tarde", agora.Date.AddHours(h))), "só boceja das 23h às 5h");
        Console.WriteLine(falhas + " falhas");
    }

    // Move todos, sem relógio, até a cena começar.
    static void AteJuntar(MeusShimejis m)
    {
        for (int i = 0; i < 1000 && ((MeusShimejis[])Le(m, "Turma")).All(x => Le(x, "encontro") == null); i++) foreach (var x in (MeusShimejis[])Le(m, "Turma")) if (Le(x, "encontro") == null) Faz(x, "Passear", 0.033, false);
    }

    // Eles correm, se cruzam e só às vezes param. Ninguém é arrastado até a cena.
    public static void Cruzar()
    {
        File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt"), "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|Leon;Sam", System.Text.Encoding.UTF8);
        var m = new MeusShimejis(); m.Show(); m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { }));
        var t = (MeusShimejis[])Le(m, "Turma"); double esc = (double)Le(m, "Escala"); var area = (Rect)Faz(m, "AreaDeTrabalho", new Point(700, 500)); var prox = typeof(MeusShimejis).GetField("proximoEncontro", Tudo);
        foreach (var x in t) { ((System.Windows.Threading.DispatcherTimer)Le(x, "quadros")).Stop(); Poe(x, "olharJanelas", DateTime.MaxValue); Poe(x, "janelas", Activator.CreateInstance(typeof(List<>).MakeGenericType(typeof(MeusShimejis).GetNestedType("Janela", Tudo)))); Poe(x, "telaCheia", false); x.IsHitTestVisible = false; }
        Func<MeusShimejis, double> onde = x => ((Point)Le(x, "Pes")).X; double meio = area.Left + area.Width / 2; int parou = 0, passou = 0, tres = 0;
        Func<bool> em = () => t.Any(x => Le(x, "encontro") != null);
        Action<int, double> poe = (i, x) => { m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { })); if (Le(t[i], "encontro") != null) Faz(t[i], "Separar"); Poe(t[i], "reuniao", null); ((System.Collections.IList)Le(t[i], "perto")).Clear(); Poe(t[i], "estado", Estado.Parado); Poe(t[i], "faltaNoEstado", 99.0); Poe(t[i], "rapidez", 0.0); Poe(t[i], "janelaPiso", IntPtr.Zero); Faz(t[i], "set_Pes", new Point(x, area.Bottom)); };
        for (int vez = 0; vez < 120; vez++) // dois correm um para o outro
        {
            for (int i = 0; i < 3; i++) poe(i, i == 0 ? meio - 260 : i == 1 ? meio + 260 : area.Right - 60);
            for (int i = 0; i < 3; i++) Poe(t[i], "sorte", new Random(vez * 7 + i));
            prox.SetValue(null, vez % 4 == 3 ? DateTime.MaxValue : DateTime.MinValue);
            Poe(t[0], "lado", 1); Faz(t[0], "Mudar", Estado.Correndo, 9.0); Poe(t[1], "lado", -1); Faz(t[1], "Mudar", Estado.Correndo, 9.0);
            double maior = 0, noInicio = 0; bool fez = false;
            for (int k = 0; k < 400 && !fez && onde(t[0]) < onde(t[1]) + 100; k++)
            {
                double[] antes = t.Select(onde).ToArray();
                foreach (var x in t) if (Le(x, "encontro") == null) Faz(x, "Passear", 0.033, false);
                maior = Math.Max(maior, t.Select((x, i) => Math.Abs(onde(x) - antes[i])).Max()); fez = em();
            }
            if (fez) { var roda = (MeusShimejis[])Le(t.First(x => Le(x, "encontro") != null), "roda"); var o = roda.Select(onde).OrderBy(x => x).ToArray(); noInicio = Enumerable.Range(1, o.Length - 1).Max(i => o[i] - o[i - 1]) / esc; parou++; if (roda.Length == 3) tres++; } else passou++;
            if (maior > 420 * esc * 0.034) Confere(false, vez + ": alguém foi arrastado, " + maior.ToString("0.0") + " num quadro");
            if (fez && noInicio > 225) Confere(false, vez + ": a cena começou longe, a " + noInicio.ToString("0"));
            if (fez && vez % 4 == 3) Confere(false, vez + ": fez cena logo depois de outra");
            if (!fez && onde(t[0]) < onde(t[1])) Confere(false, vez + ": nem fizeram cena nem se atravessaram");
        }
        Confere(parou > 25 && passou > 45 && tres > 5, "de 120 cruzamentos, " + parou + " viraram cena (" + tres + " com os três) e em " + passou + " eles só se atravessaram");
        prox.SetValue(null, DateTime.MinValue); int foi = 0; // sozinho, ele resolve ir atrás de alguém
        for (int k = 0; k < 40; k++) { for (int i = 0; i < 3; i++) poe(i, meio + (i - 1) * 300); if ((bool)Faz(t[0], "IrAte", area) && (Estado)Le(t[0], "estado") == Estado.Correndo && (int)Le(t[0], "lado") == 1) foi++; }
        Confere(foi == 40, "corre na direção de quem viu: " + foi + " de 40");
        // Pelo menu: de longe, voando ou dormindo, todos vão com as próprias pernas.
        foreach (Estado e in new[] { Estado.Parado, Estado.Dormindo, Estado.Voando, Estado.Caindo, Estado.Cena, Estado.Acenando, Estado.Escalando })
        {
            for (int i = 0; i < 3; i++) poe(i, area.Left + 60 + i * (area.Width - 120) / 2);
            if (e == Estado.Voando || e == Estado.Caindo || e == Estado.Escalando) Faz(t[0], "set_Pes", new Point(area.Left + 60, area.Top + 300)); if (e == Estado.Cena) Faz(t[0], "Encenar"); else Poe(t[0], "estado", e);
            Confere((bool)Faz(m, "Reunir"), "chamou pelo menu: " + e); double maior = 0; int k = 0;
            for (; k < 900 && !em(); k++) { double[] antes = t.Select(onde).ToArray(); foreach (var x in t) if (Le(x, "encontro") == null) Faz(x, "Passear", 0.033, true); maior = Math.Max(maior, t.Select((x, i) => Math.Abs(onde(x) - antes[i])).Max()); }
            Confere(em() && maior < 420 * esc * 0.034, "encontraram-se em " + (k * 0.033).ToString("0.0") + " s, no máximo " + maior.ToString("0.0") + " por quadro");
        }
        // Em cima de janelas largas, uma sobre a outra: descem até o chão, sem voltar para elas.
        var tipo = typeof(MeusShimejis).GetNestedType("Janela", Tudo); var topos = new[] { area.Bottom - 500, area.Bottom - 250 };
        foreach (var x in t) { var l = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipo)); for (int i = 0; i < 2; i++) { var j = Activator.CreateInstance(tipo); tipo.GetField("R").SetValue(j, new Rect(area.Left + 20, topos[i], area.Width - 40, 200)); tipo.GetField("H").SetValue(j, new IntPtr(77 + i)); tipo.GetField("Serve").SetValue(j, true); tipo.GetField("Parte").SetValue(j, true); l.Add(j); } Poe(x, "janelas", l); }
        Action<int, double> cima = (i, x) => { poe(i, x); Faz(t[i], "set_Pes", new Point(x, topos[0])); Poe(t[i], "janelaPiso", new IntPtr(77)); Poe(t[i], "pisoAntes", new Rect(area.Left + 20, topos[0], area.Width - 40, 200)); };
        for (int quantos = 1; quantos <= 3; quantos++)
        {
            for (int i = 0; i < 3; i++) if (i < quantos) cima(i, area.Left + 200 + i * 300); else poe(i, area.Left + 200 + i * 300);
            Faz(m, "Reunir"); int k = 0; for (; k < 600 && !em(); k++) foreach (var x in t) if (Le(x, "encontro") == null) Faz(x, "Passear", 0.033, true);
            Confere(em() && k < 300, quantos + " em cima de janela: encontraram-se em " + (k * 0.033).ToString("0.0") + " s");
        }
        cima(0, area.Left + 500); for (int i = 1; i < 3; i++) poe(i, area.Left + 900 + i * 60); Faz(t[0], "IrAte", area); for (int k = 0; k < 60 && (Estado)Le(t[0], "estado") == Estado.Caindo; k++) Faz(t[0], "Passear", 0.033, false);
        Confere(Math.Abs(((Point)Le(t[0], "Pes")).Y - area.Bottom) < 1, "para ir atrás de alguém, desce da janela até o chão");
        foreach (var x in t) ((System.Collections.IList)Le(x, "janelas")).Clear();
        for (int i = 0; i < 3; i++) poe(i, area.Left + 60 + i * 400); Faz(m, "Reunir"); var r = t.First(x => Le(x, "reuniao") != null); Poe(r, "segurando", true); foreach (var x in t) Faz(x, "Passear", 0.033, false);
        Confere(t.All(x => Le(x, "reuniao") == null) && !em(), "segurar um deles no caminho desfaz o encontro"); Poe(r, "segurando", false);
        Console.WriteLine(falhas + " falhas");
    }

    // Os trios guardados, a memória das cenas e a batida em cima de uma janela.
    public static void Trios()
    {
        string pasta = AppDomain.CurrentDomain.BaseDirectory, arquivo = System.IO.Path.Combine(pasta, "preferencias.txt"), vistas = System.IO.Path.Combine(pasta, "vistas.txt");
        File.Delete(vistas); File.WriteAllText(arquivo, "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|Leon", System.Text.Encoding.UTF8); // arquivo de antes, sem trios
        var m = new MeusShimejis(); m.Show(); Action pinta = () => m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { })); pinta();
        Action para = () => { foreach (var x in (MeusShimejis[])Le(m, "Turma")) { ((System.Windows.Threading.DispatcherTimer)Le(x, "quadros")).Stop(); Poe(x, "olharJanelas", DateTime.MaxValue); Poe(x, "telaCheia", false); x.IsHitTestVisible = false; } }; para();
        Func<string> tela = () => string.Join(";", Personagem.Pessoas.SelectMany(p => ((MeusShimejis[])Le(m, "Turma")).Where(q => ((Personagem)Le(q, "personagem")).Nome == p.Nome).Select(q => p.Nome)).ToArray());
        Func<System.Windows.Controls.MenuItem> trios = () => { Faz(m, "AbrirMenu"); var me = (System.Windows.Controls.ContextMenu)Le(m, "menu"); return me.Items.OfType<System.Windows.Controls.MenuItem>().First(i => i.Header.ToString().StartsWith("Meus trios")); };
        Func<System.Windows.Controls.MenuItem, string, System.Windows.Controls.MenuItem> acha = (g, n) => g.Items.OfType<System.Windows.Controls.MenuItem>().FirstOrDefault(i => i.Header.ToString().StartsWith(n));
        Action<System.Windows.Controls.MenuItem> clica = i => i.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.MenuItem.ClickEvent));
        string[][] pedidos = { new[] { "Sam", "Billie Eilish", "Johnny Silverhand" }, new[] { "Tony Stark", "Thor", "Capitão América" }, new[] { "Mahito", "Harry Potter", "Satoru Gojo" }, new[] { "Thor", "Leon", "Sam" }, new[] { "Meliodas", "Thor", "Satoru Gojo" } };
        for (int i = 0; i < 5; i++)
        {
            var montar = acha(trios(), "Montar"); foreach (string n in pedidos[i]) clica(acha(montar, n)); pinta(); para();
            string certo = string.Join(";", Personagem.Pessoas.Select(p => p.Nome).Where(n => pedidos[i].Contains(n)).ToArray());
            Confere(tela() == certo && ((List<string>)Le(m, "trios")).Count == i + 1, "montou e chamou: " + tela());
        }
        var g5 = trios(); Confere(!acha(g5, "Montar").IsEnabled && g5.Header.ToString() == "Meus trios: 5 de 5", "com cinco, não monta outro");
        clica(acha(g5, "Capitão América, Thor e Tony")); pinta(); para(); Confere(tela() == "Capitão América;Thor;Tony Stark", "um clique traz o trio guardado: " + tela());
        Confere(acha(trios(), "Capitão América, Thor e Tony").IsChecked, "o trio da tela aparece marcado"); clica(acha(acha(trios(), "Apagar"), "Thor, Leon")); Confere(((List<string>)Le(m, "trios")).Count == 4, "apagou um");
        clica(acha(trios(), "Montar").Items.OfType<System.Windows.Controls.MenuItem>().First()); ((System.Windows.Controls.ContextMenu)Le(m, "menu")).IsOpen = false; Confere(((List<string>)Le(m, "trios")).Count == 4, "marcar um só não guarda nada");
        var outra = new MeusShimejis(); Confere(string.Join(",", ((List<string>)Le(outra, "trios")).ToArray()) == string.Join(",", ((List<string>)Le(m, "trios")).ToArray()), "os trios continuam depois de fechar");
        File.WriteAllText(arquivo, File.ReadAllText(arquivo).Replace("Capitão América;Thor;Tony Stark,", "Homem de Ferro;Leon;Sam,Fulano;Thor;Leon,lixo,;;,"), System.Text.Encoding.UTF8); outra = new MeusShimejis(); Confere(((List<string>)Le(outra, "trios")).Count <= 4 && ((List<string>)Le(outra, "trios")).Contains("Leon;Sam;Tony Stark"), "trio estragado no arquivo é ignorado, e o antigo com o Homem de Ferro vira Tony");

        // O mesmo personagem repetido: monta, volta ao abrir, interage e sai um de cada vez.
        clica(acha(acha(trios(), "Apagar"), "Capitão América, Thor")); var tres = acha(trios(), "Montar"); for (int i = 0; i < 3; i++) clica(acha(tres, "Thor")); pinta(); para();
        Confere(tela() == "Thor;Thor;Thor", "três iguais: " + tela()); Confere(acha(trios(), "Thor, Thor e Thor").IsChecked, "o trio de iguais fica guardado");
        outra = new MeusShimejis(); outra.Show(); pinta(); Confere(((MeusShimejis[])Le(outra, "Turma")).Count(x => ((Personagem)Le(x, "personagem")).Nome == "Thor") == 3, "os três iguais voltam ao abrir"); foreach (var x in (MeusShimejis[])Le(outra, "Turma")) { ((System.Windows.Threading.DispatcherTimer)Le(x, "quadros")).Stop(); x.Hide(); }
        Confere((bool)Faz(m, "Reunir"), "iguais interagem"); AteJuntar(m); var juntos = ((MeusShimejis[])Le(m, "Turma")).Where(x => Le(x, "encontro") != null).ToArray();
        Confere(juntos.Length > 1 && juntos.Select(x => (int)Le(x, "vez")).Distinct().Count() == juntos.Length, "cada igual tem o seu papel na cena"); Faz(juntos[0], "Separar");
        Faz(m, "ChamarTrio", (object)"Leon;Thor;Thor"); pinta(); para(); Confere(tela() == "Thor;Thor;Leon" || tela() == "Leon;Thor;Thor", "troca só um dos iguais: " + tela());
        Faz(m, "AbrirMenu"); var comp = ((System.Windows.Controls.ContextMenu)Le(m, "menu")).Items.OfType<System.Windows.Controls.MenuItem>().First(i => i.Header.ToString().StartsWith("Companhia")); int thors = tela().Split(';').Count(x => x == "Thor");
        clica(acha(comp, "Tirar Thor")); pinta(); Confere(tela().Split(';').Count(x => x == "Thor") == thors - 1, "tira um só dos iguais: " + tela());
        Faz(m, "AbrirMenu"); comp = ((System.Windows.Controls.ContextMenu)Le(m, "menu")).Items.OfType<System.Windows.Controls.MenuItem>().First(i => i.Header.ToString().StartsWith("Companhia")); clica(comp.Items.OfType<System.Windows.Controls.MenuItem>().Select(g => acha(g, "Leon")).First(i => i != null)); pinta(); para(); Confere(tela().Split(';').Count(x => x == "Leon") == 2, "a companhia aceita repetir: " + tela());

        var marvel = comp.Items.OfType<System.Windows.Controls.MenuItem>().Where(i => i.Header.ToString() == "Marvel").ToArray();
        Confere(marvel.Length == 1 && marvel[0].Items.Count == 1 && acha(marvel[0], "Vingadores").Items.Count == 3, "Marvel abre Vingadores, com os três");

        // O menu é o mesmo em todos: personagem e armadura mudam quem foi clicado, e o resto vale para o programa.
        Faz(m, "ChamarTrio", (object)"Leon;Sam;Tony Stark"); pinta(); para();
        Func<MeusShimejis, System.Windows.Controls.MenuItem[]> menuDe = x => { Faz(x, "AbrirMenu"); var me = (System.Windows.Controls.ContextMenu)Le(x, "menu"); me.IsOpen = false; return me.Items.OfType<System.Windows.Controls.MenuItem>().ToArray(); };
        Func<MeusShimejis, string, System.Windows.Controls.MenuItem> item = (x, n) => menuDe(x).First(i => i.Header.ToString().StartsWith(n)); Func<MeusShimejis, string> chama = x => ((Personagem)Le(x, "personagem")).Nome;
        Func<MeusShimejis, string> itens = x => string.Join(" | ", menuDe(x).Select(i => i.Header.ToString()).Where(h => !h.EndsWith("a armadura") && h != "Tirar da tela").ToArray());
        foreach (var x in (MeusShimejis[])Le(m, "Turma"))
        {
            Confere(itens(x) == itens(m) && menuDe(x).Any(i => i.Header.ToString() == "Tirar da tela") == (x != m), chama(x) + (x == m ? " (principal)" : "") + " com o menu completo: " + itens(x));
            string[] eram = ((MeusShimejis[])Le(m, "Turma")).Where(y => y != x).Select(chama).ToArray(); string era = chama(x);
            Action<string> vira = n => clica(item(x, "Personagem").Items.OfType<System.Windows.Controls.MenuItem>().SelectMany(g => new[] { g }.Concat(g.Items.OfType<System.Windows.Controls.MenuItem>())).Select(g => acha(g, n)).First(i => i != null));
            vira("Tony"); clica(item(x, "Vestir")); if ((Estado)Le(x, "estado") == Estado.Cena) Faz(x, "ProximoPasso");
            Confere(chama(x) == "Homem de Ferro" && ((MeusShimejis[])Le(m, "Turma")).Where(y => y != x).Select(chama).SequenceEqual(eram), era + " vira o Tony e veste a armadura, sem mexer nos outros"); vira(era.Split(' ')[0]); Poe(x, "estado", Estado.Parado);
            string tam = (string)Le(m, "tamanho") == "Pequeno" ? "Grande" : "Pequeno"; clica(acha(item(x, "Tamanho"), tam)); Confere(((MeusShimejis[])Le(m, "Turma")).All(y => (string)Le(y, "tamanho") == tam), "o tamanho muda em todos: " + tam);
            bool andava = (bool)Le(m, "passear"); clica(item(x, "Passear")); Confere((bool)Le(m, "passear") != andava, "Passear pela tela vale para o programa"); clica(item(x, "Passear"));
            clica(item(x, "Começar foco")); Confere((bool)Le(m, "focando") && (x == m || !(bool)Le(x, "focando")), "o foco começa no relógio do principal"); clica(item(x, "Voltar ao")); Confere(!(bool)Le(m, "focando"), "e volta ao início");
        }
        var fora = ((MeusShimejis[])Le(m, "Turma")).Last(); clica(item(fora, "Tirar da tela")); pinta(); Confere(((MeusShimejis[])Le(m, "Turma")).Length == 2 && !((MeusShimejis[])Le(m, "Turma")).Contains(fora), "Tirar da tela tira quem foi clicado");

        // Leon e Ashley: um entra na cena do outro só quando não está na tela.
        foreach (string outro in new[] { "Thor", "Ashley" })
        {
            Faz(m, "ChamarTrio", (object)("Leon;Sam;" + outro)); pinta(); para(); var leon = ((MeusShimejis[])Le(m, "Turma")).First(x => ((Personagem)Le(x, "personagem")).Nome == "Leon"); int comPar = 0;
            for (int i = 0; i < 20; i++) { Faz(leon, "Encenar"); if (((Passo[])Le(leon, "cena")).Any(p => p.Par != null)) comPar++; }
            Confere(outro == "Ashley" ? comPar == 0 : comPar > 0, "Leon na tela com " + outro + ": " + comPar + " cenas com a Ashley");
        }

        // Memória: fecha e abre no meio do baralho, e nada se repete até a última.
        Action esquece = () => { typeof(Roteiro).GetField("vistas", Tudo).SetValue(null, null); ((System.Collections.IDictionary)typeof(Roteiro).GetField("baralhos", Tudo).GetValue(null)).Clear(); };
        foreach (string[] nomes in new[] { new[] { "Thor", "Leon" }, new[] { "Homem de Ferro", "Capitão América", "Thor" }, new[] { "Leon", "Mahito", "Sam" }, new[] { "Billie Eilish", "Billie Eilish" }, new[] { "Homem de Ferro", "Tony Stark" }, new[] { "Sam", "Sam", "Sam" }, new[] { "Leon", "Leon", "Satoru Gojo" } })
        {
            var ps = nomes.Select(n => Personagem.Todos.First(p => p.Nome == n)).ToArray(); var saiu = new List<string>(); var sorte = new Random(7); int total = 15 + nomes.Distinct().Count() * 2;
            for (int i = 0; i < total; i++) { if (i % 4 == 3) esquece(); saiu.Add(Roteiro.Sortear(ps, sorte).Marca); }
            Confere(saiu.Distinct().Count() == total, string.Join(" + ", nomes) + ": " + total + " cenas sem repetir, fechando no meio" + string.Join("; ", saiu.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => " REPETIU " + g.Key + string.Join(",", saiu.Select((x, i) => x == g.Key ? i : -1).Where(i => i >= 0)))));
            esquece(); Confere(Roteiro.Sortear(ps, sorte) != null && Roteiro.Sortear(ps, sorte) != null, "depois da última, recomeça");
        }
        var sam = Personagem.Todos.First(p => p.Nome == "Sam"); int quantas = Roteiro.Cenas["Sam"].Length; var ordem = new List<Passo[]>(); for (int i = 0; i < quantas; i++) { esquece(); ordem.Add(Roteiro.Seguinte(sam)); }
        Confere(ordem.Distinct().Count() == quantas && Roteiro.Seguinte(sam) == ordem[0], "as cenas sozinho seguem em ordem depois de fechar");
        int soltas = ((Personagem)Le(m, "personagem")).Falas.Length; Le(m, "frases").GetType().GetMethod("Clear").Invoke(Le(m, "frases"), null);
        Confere(Enumerable.Range(0, soltas).Select(i => (string)typeof(MeusShimejis).GetMethod("Frase", Tudo).Invoke(m, null)).Distinct().Count() == soltas, "as " + soltas + " falas soltas passam todas antes de repetir");
        File.WriteAllText(vistas, "lixo\r\n|\r\nSam|0\r\nSam|\r\nSam|0"); esquece(); Confere(Roteiro.Seguinte(sam) == Roteiro.Cenas["Sam"][1], "arquivo estragado não atrapalha");

        // O Tony e o Homem de Ferro são um só: a troca passa pela cena, demora e não traz mais um para a tela.
        Faz(m, "ChamarTrio", (object)"Leon;Sam;Tony Stark"); pinta(); para(); Func<MeusShimejis> tony = () => ((MeusShimejis[])Le(m, "Turma")).First(x => ((Personagem)Le(x, "personagem")).Outra != null); Func<string> forma = () => ((Personagem)Le(tony(), "personagem")).Nome;
        foreach (string certo in new[] { "Homem de Ferro", "Tony Stark", "Homem de Ferro" })
        {
            var x = tony(); double falta = ((DateTime)Le(x, "trocaForma") - DateTime.Now).TotalMinutes; string era = forma();
            Confere(era == "Tony Stark" ? falta > 17 && falta < 29 : falta > 11 && falta < 21, "fica bastante tempo como " + era + ": " + falta.ToString("0") + " min");
            Poe(x, "trocaForma", DateTime.MinValue); Poe(x, "ultimoMouse", DateTime.Now); Poe(x, "estado", Estado.Parado); Faz(x, "Decidir", new Point(700, 700), new Rect(0, 0, 1500, 800), 60.0, 1400.0);
            Confere(forma() == era && (Estado)Le(x, "estado") == Estado.Cena, "antes de trocar, faz a cena"); Faz(x, "ProximoPasso"); Confere(forma() == certo && (Estado)Le(x, "estado") == Estado.Cena, "virou " + certo);
            Faz(x, "ProximoPasso"); Confere(forma() == certo && (Estado)Le(x, "estado") == Estado.Parado, "a cena acaba e ele continua " + certo);
        }
        Confere(File.ReadAllText(arquivo).Contains("Homem de Ferro"), "a forma fica guardada ao fechar"); int gente = ((MeusShimejis[])Le(m, "Turma")).Length;
        Faz(m, "Trocar", m, Personagem.Todos.First(p => p.Nome == "Tony Stark")); Confere(((MeusShimejis[])Le(m, "Turma")).Length == gente && ((Personagem)Le(m, "personagem")).Nome == "Tony Stark", "trocar não põe mais ninguém na tela: " + tela());

        // O Gojo alterna sozinho entre venda, sem nada e óculos.
        var gojo = ((MeusShimejis[])Le(m, "Turma")).FirstOrDefault(x => ((Personagem)Le(x, "personagem")).FranjaSolta != null);
        if (gojo == null) { Faz(m, "ChamarTrio", (object)"Harry Potter;Satoru Gojo;Mahito"); pinta(); para(); gojo = ((MeusShimejis[])Le(m, "Turma")).First(x => ((Personagem)Le(x, "personagem")).FranjaSolta != null); }
        var versoes = new List<int>(); var bg = (Boneco)Le(gojo, "boneco");
        for (int i = 0; i < 40; i++) { int antes = bg.Visual; Poe(gojo, "trocaVisual", DateTime.MinValue); Poe(gojo, "ultimoMouse", DateTime.Now); Poe(gojo, "estado", Estado.Parado); Faz(gojo, "Decidir", new Point(700, 700), new Rect(0, 0, 1500, 800), 60.0, 1400.0); if (bg.Visual == antes) Confere(false, "a versão do Gojo não mudou"); versoes.Add(bg.Visual); }
        Confere(versoes.Distinct().Count() == 3, "o Gojo passa pelas três versões");

        // A rotina: o sorteio de verdade do programa respeita as porcentagens de cada um.
        foreach (var r in Roteiro.Rotinas)
        {
            var saiu = Enumerable.Range(0, 1000).GroupBy(i => r.Value.Sortear((i + 0.5) / 1000, false)).ToDictionary(g => g.Key, g => g.Count() / 10.0);
            Confere(r.Value.Pesos.Select((q, i) => (saiu.ContainsKey((Gesto)i) ? saiu[(Gesto)i] : 0) == q).All(x => x), "rotina de " + r.Key);
            Confere(Enumerable.Range(0, 1000).Select(i => r.Value.Sortear(i / 1000.0, true)).All(g => g != Gesto.Escala && g != Gesto.Persegue), r.Key + " em cima da janela não escala nem corre atrás do mouse");
        }
        foreach (string nome in new[] { "Billie Eilish", "Leon" })
        {
            Poe(gojo, "personagem", Personagem.Todos.First(p => p.Nome == nome)); int dorme = 0, escala = 0, comSono = 0; const int vezes = 1500;
            for (int i = 0; i < vezes; i++)
            {
                Poe(gojo, "trocaVisual", DateTime.MaxValue); Poe(gojo, "ultimoMouse", DateTime.Now); Poe(gojo, "proximoEncontro", DateTime.MaxValue); Poe(gojo, "proximoBocejo", DateTime.MaxValue); Poe(gojo, "janelaPiso", IntPtr.Zero); Poe(gojo, "estado", Estado.Parado); Poe(gojo, "querEscalar", false);
                Faz(gojo, "Decidir", new Point(700, 700), new Rect(0, 0, 1500, 800), 60.0, 1400.0);
                if ((bool)Le(gojo, "querEscalar")) escala++;
                if ((Estado)Le(gojo, "estado") == Estado.Dormindo) { dorme++; if (Roteiro.Rotinas[nome].Sono.Contains(string.Join(" ", (string[])Le(gojo, "linhas")))) comSono++; }
            }
            Rotina q = Roteiro.Rotinas[nome]; double d = dorme * 100.0 / vezes, e = escala * 100.0 / vezes;
            Confere(Math.Abs(d - q.Dorme) < 5 && Math.Abs(e - q.Escala) < 3 && comSono == dorme, nome + ": dorme " + d.ToString("0.0") + "%, escala " + e.ToString("0.0") + "%, falou de sono em " + comSono + " de " + dorme);
        }

        // Batida em cima de uma janela de mentira: acerta, ela anda junto, e quem fica fora da beirada cai.
        var tipo = typeof(MeusShimejis).GetNestedType("Janela", Tudo); var tm = (MeusShimejis[])Le(m, "Turma"); var alvo = tm[0]; var joga = tm[1]; var area = (Rect)Faz(m, "AreaDeTrabalho", new Point(700, 500));
        foreach (string caso in new[] { "larga", "anda", "some", "estreita", "canto", "vizinho à esquerda", "vizinho à direita" })
        {
            foreach (var x in tm) if (Le(x, "encontro") != null) Faz(x, "Separar");
            var jan = Activator.CreateInstance(tipo); double topo = area.Bottom - 300, larg = caso == "estreita" ? 150 : 700; var r = new Rect(area.Left + 300, topo, larg, 200);
            Action<Rect> poe = q => tipo.GetField("R").SetValue(jan, q); poe(r); tipo.GetField("H").SetValue(jan, new IntPtr(77)); tipo.GetField("Serve").SetValue(jan, true); tipo.GetField("Parte").SetValue(jan, true);
            foreach (var x in tm) { var l = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipo)); l.Add(jan); Poe(x, "janelas", l); }
            double onde = caso == "canto" ? r.Left + 40 : r.Left + larg / 2;
            Poe(alvo, "estado", Estado.Parado); Poe(alvo, "faltaNoEstado", 99.0); Poe(alvo, "janelaPiso", new IntPtr(77)); Poe(alvo, "pisoAntes", r); Faz(alvo, "set_Pes", new Point(onde, topo));
            Faz(joga, "Mudar", Estado.Caindo, 0.0); Poe(joga, "jogado", true); Poe(joga, "veloc", new Vector()); Poe(joga, "tempoPasso", 0.0); Poe(joga, "janelaPiso", IntPtr.Zero); Faz(joga, "set_Pes", new Point(onde, topo - 330));
            int ao = caso.StartsWith("vizinho") ? caso.EndsWith("esquerda") ? -1 : 1 : 0; double esc = (double)Le(m, "Escala");
            Poe(tm[2], "estado", Estado.Parado); Faz(tm[2], "set_Pes", new Point(ao == 0 ? area.Left + 60 : onde + ao * 140 * esc, ao == 0 ? area.Bottom : topo));
            bool bateu = false; double t = 0, maior = 0;
            for (; t < 16; t += 0.033)
            {
                if (Le(alvo, "encontro") != null) { bateu = true; Faz(alvo, "Conduzir", 0.033); maior = Math.Max(maior, Math.Max(((Point)Le(alvo, "Pes")).Y, ((Point)Le(joga, "Pes")).Y)); if (caso == "anda" && t < 4) { r.Offset(3, 1); poe(r); } if (caso == "some" && t > 2) tipo.GetField("Serve").SetValue(jan, false); }
                else if (bateu) break;
                else { Faz(joga, "Passear", 0.033, false); if (Le(alvo, "encontro") == null && (Estado)Le(joga, "estado") != Estado.Caindo) break; }
            }
            if (ao != 0) { Confere(bateu && (((Point)Le(joga, "Pes")).X - ((Point)Le(alvo, "Pes")).X) * ao < 0, caso + ": caiu do lado livre"); continue; }
            if (caso == "some")
            {
                var chegou = new bool[2]; var dois = new[] { alvo, joga }; // depois de chegar, cada um já pode voar ou subir de novo
                for (int i = 0; i < 200; i++) for (int k = 0; k < 2; k++) { Faz(dois[k], "Passear", 0.033, false); chegou[k] |= Math.Abs(((Point)Le(dois[k], "Pes")).Y - area.Bottom) < 2; }
                Confere(bateu && chegou.All(x => x), "a janela sumiu no meio e os dois foram para o chão"); continue;
            }
            if (caso == "estreita") { Confere(!bateu, "janela estreita: não começa a cena"); continue; }
            for (int i = 0; i < 20; i++) foreach (var x in new[] { alvo, joga }) Faz(x, "Passear", 0.033, false);
            Point a1 = (Point)Le(alvo, "Pes"), a2 = (Point)Le(joga, "Pes");
            Confere(bateu && t < 16 && Math.Abs(a1.Y - r.Top) < 2 && Math.Abs(a2.Y - r.Top) < 2 && maior < r.Top + 3, "janela " + caso + ": os dois terminam em cima dela (" + (int)(a1.Y - r.Top) + ", " + (int)(a2.Y - r.Top) + ")");
        }
        Console.WriteLine(falhas + " falhas");
    }

    // Joga cada um em cima de cada outro, de vários jeitos, e confere se a cena começa, acaba e deixa os dois no chão.
    public static void Bater(int parte, int partes)
    {
        File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preferencias.txt"), "700|500|50|Thor|Pequeno|passeia|5|15|4|emenda|Leon", System.Text.Encoding.UTF8);
        var m = new MeusShimejis(); m.Show(); m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { }));
        var turma = (MeusShimejis[])Le(m, "Turma"); var q = turma[0]; var j = turma[1];
        foreach (var x in turma) { ((System.Windows.Threading.DispatcherTimer)Le(x, "quadros")).Stop(); Poe(x, "olharJanelas", DateTime.MaxValue); Poe(x, "janelas", Activator.CreateInstance(typeof(List<>).MakeGenericType(typeof(MeusShimejis).GetNestedType("Janela", Tudo)))); Poe(x, "telaCheia", false); }
        foreach (var x in turma) x.IsHitTestVisible = false; // o mouse de verdade não pode segurar ninguém durante o teste
        var area = (Rect)Faz(m, "AreaDeTrabalho", new Point(700, 500)); int certos = 0;
        foreach (Personagem a in Personagem.Todos) foreach (Personagem b in Personagem.Todos) if (Array.IndexOf(Personagem.Todos, a) % partes == parte) // cada um também com o igual
        foreach (double onde in new[] { area.Left + 40, area.Left + 600, area.Right - 40 }) foreach (var v in new[] { new Vector(0, 0), new Vector(0, 1200), new Vector(400, -300), new Vector(0, -99) })
        {
            bool longe = v.Y == -99; // cai ao lado: não pode acertar
            Poe(q, "personagem", a); Poe(j, "personagem", b); Poe(q, "estado", Estado.Parado); Poe(q, "faltaNoEstado", 99.0); Poe(q, "janelaPiso", IntPtr.Zero); Faz(q, "set_Pes", new Point(onde, area.Bottom));
            double alto = 420, cai = (v.Y + Math.Sqrt(v.Y * v.Y + 2 * 1900 * (alto - 70))) / 1900; if (v.Y < 0) cai = (-v.Y + Math.Sqrt(v.Y * v.Y + 2 * 1900 * (alto - 70))) / 1900;
            double x0 = longe ? (onde > 300 ? onde - 200 : onde + 200) : Math.Max(area.Left + 30, Math.Min(area.Right - 30, onde - v.X * cai));
            if (!longe && v.X != 0 && (b.Nome == "Billie Eilish" || onde < area.Left + 100)) continue; // ela plana, e na beirada não há de onde jogar
            Faz(j, "Mudar", Estado.Caindo, 0.0); Poe(j, "jogado", true); Poe(j, "veloc", v); Poe(j, "tempoPasso", 0.0); Poe(j, "janelaPiso", IntPtr.Zero); Faz(j, "set_Pes", new Point(x0, area.Bottom - alto));
            bool bateu = false; double t = 0, salto = 0; Point antes = (Point)Le(j, "Pes");
            for (; t < 14; t += 0.033)
            {
                bool antesBateu = bateu;
                if (Le(q, "encontro") != null) { bateu = true; Faz(q, "Conduzir", 0.033); } else { Faz(j, "Passear", 0.033, false); bateu = Le(q, "encontro") != null; }
                Point p = (Point)Le(j, "Pes"); if (bateu && !antesBateu || bateu && t < 1) salto = Math.Max(salto, (p - antes).Length); antes = p;
                if (bateu && Le(q, "encontro") == null || !bateu && (Estado)Le(j, "estado") != Estado.Caindo) break;
            }
            Point fq = (Point)Le(q, "Pes"), fj = (Point)Le(j, "Pes");
            bool ok = bateu != longe && t < 14 && (longe || Math.Abs(fq.Y - area.Bottom) < 1 && Math.Abs(fj.Y - area.Bottom) < 1 && Math.Abs(fq.X - fj.X) > 25 && fj.X > area.Left - 5 && fj.X < area.Right + 5 && salto < 110);
            if (Le(q, "encontro") != null) Faz(q, "Separar");
            m.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => { }));
            if (ok) certos++; else Confere(false, b.Nome + " em " + a.Nome + " x=" + (int)onde + " v=" + v + ": bateu=" + bateu + " t=" + t.ToString("0.0") + " fim " + (int)fq.X + "/" + (int)fj.X + " y=" + (int)(area.Bottom - fj.Y) + " salto=" + (int)salto + " segurando=" + Le(q, "segurando") + "/" + Le(j, "segurando") + " telaCheia=" + Le(j, "telaCheia") + " estado=" + Le(q, "estado"));
        }
        Console.WriteLine(certos + " certos, " + falhas + " falhas");
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr depois, int x, int y, int l, int a, uint o);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out System.Windows.Int32Rect r);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern void mouse_event(uint o, int x, int y, uint d, UIntPtr e);

    // Abre a página de teste no Edge, põe o personagem numa caixa que rola (ou na fixa) e mede se ele fica em cima dela o tempo todo. Uso: rolar "Leon" saida.png [fixa] [fotos]
    public static void Rolar(string[] a)
    {
        string pasta = AppDomain.CurrentDomain.BaseDirectory; bool fixa = a.Contains("fixa"), comFotos = a.Contains("fotos");
        File.WriteAllText(System.IO.Path.Combine(pasta, "preferencias.txt"), "300|900|50|" + a[1] + "|Pequeno|passeia|5|15|4|emenda|", System.Text.Encoding.UTF8);
        var edge = System.Diagnostics.Process.Start(@"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe", "\"--app=file:///" + System.IO.Path.Combine(pasta, "rolagem.html").Replace('\\', '/') + "\" \"--user-data-dir=" + System.IO.Path.Combine(pasta, "perfil") + "\" --no-first-run --window-size=900,790 --window-position=300,10");
        var app = new Application(); var m = new MeusShimejis(); IntPtr h = IntPtr.Zero; bool posto = false, caiu = false; int faseAntes = -1, voltas = 0; DateTime trocou = DateTime.MinValue; double rolouAntes = double.NaN, zero = double.NaN, yAntes = double.NaN; string ondeCaiu = "";
        var erros = new Dictionary<int, List<double>>(); var pulos = new Dictionary<int, double>(); var vistos = new HashSet<string>(); DateTime comeco = DateTime.Now, mudou = comeco, ultima = DateTime.MinValue; var linha = new List<string>();
        double xAntes = double.NaN, xJanela = 0; bool arrastou = false;
        var rel = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Send) { Interval = TimeSpan.FromMilliseconds(8) };
        rel.Tick += delegate
        {
            var s = new System.Text.StringBuilder(200);
            if (h == IntPtr.Zero) EnumWindows((x, n) => { s.Length = 0; GetWindowText(x, s, 200); if (s.ToString().StartsWith("Rolagem ")) h = x; return true; }, IntPtr.Zero);
            if ((DateTime.Now - comeco).TotalSeconds > 48) { Confere(false, "acabou o tempo"); rel.Stop(); app.Shutdown(); return; }
            if (h == IntPtr.Zero) return;
            s.Length = 0; GetWindowText(h, s, 200); var q = s.ToString().Split(' '); if (q.Length < 3 || q[0] != "Rolagem") return;
            int fase = int.Parse(q[1]); double rolou = double.Parse(q[2], CultureInfo.InvariantCulture); if (fase == 0 && faseAntes > 0) voltas++; if (fase != faseAntes) mudou = DateTime.Now; faseAntes = fase;
            var estado = (Estado)Le(m, "estado"); var pes = (Point)Le(m, "Pes");
            if (fase % 2 == 1 || fase > 3 && fase < 8) mouse_event(1, 0, 0, 0, UIntPtr.Zero); // como se alguém mexesse na roda, um pouco antes de a página andar; o mouse não sai do lugar
            if (fixa && posto && fase == 8 && !double.IsNaN(zero)) // arrasta a janela: ele vai junto, sem se desequilibrar
            {
                System.Windows.Int32Rect j; GetWindowRect(h, out j);
                if (double.IsNaN(xAntes)) { xAntes = pes.X; xJanela = j.X; }
                if (j.X - xJanela < 150) SetWindowPos(h, IntPtr.Zero, j.X + 5, j.Y, 0, 0, 0x15); else arrastou = (DateTime.Now - mudou).TotalSeconds > 1.3 && Math.Abs((pes.X - xAntes) / 150 - (pes.X - xAntes > 135 ? 1 : 0.8)) < 0.08;
            }
            if (!posto)
            {
                if (fase != 0 || (DateTime.Now - mudou).TotalSeconds < 3) return; // as partes da janela demoram até 2 segundos para serem lidas
                var partes = ((System.Collections.IEnumerable)Le(m, "janelas")).Cast<object>().Where(j => (bool)j.GetType().GetField("Parte").GetValue(j)).Select(j => (Rect)j.GetType().GetField("R").GetValue(j)).Where(r => r.Width > 420 && r.Width < 500 && r.Height < 80).OrderByDescending(r => r.Top).ToArray();
                if (partes.Length < 3) return;
                Rect alvo = partes[fixa ? 0 : 1]; Poe(m, "janelaPiso", IntPtr.Zero); typeof(MeusShimejis).GetProperty("Pes", Tudo).SetValue(m, new Point(alvo.Left + 120, alvo.Top - 12), null); Poe(m, "veloc", new Vector()); Faz(m, "Mudar", Estado.Caindo, 0.0); posto = true; return;
            }
            if (caiu) { if (fase == 0) { Fim(a[2], erros, pulos, vistos, fixa, ondeCaiu); rel.Stop(); app.Shutdown(); } return; }
            if (fixa && voltas > 0 && fase == 0 && erros.Count > 3) { Confere(arrastou, "arrastando a janela, vai junto: " + (pes.X - xAntes).ToString("0") + " de 150"); Fim(a[2], erros, pulos, vistos, fixa, ondeCaiu); rel.Stop(); app.Shutdown(); return; }
            if (estado == Estado.Caindo) { if (!double.IsNaN(zero)) { caiu = true; ondeCaiu = "na fase " + fase + ", depois de rolar " + (rolou - 3000).ToString("0"); } return; }
            if (estado != Estado.Rolando && estado != Estado.Caiu) { Poe(m, "estado", Estado.Parado); Poe(m, "faltaNoEstado", 9.0); }
            if (estado == Estado.Caiu) return;
            vistos.Add(estado.ToString());
            if (double.IsNaN(zero)) { zero = pes.Y + (fixa ? 3000 : rolou); Confere(((IntPtr)Le(m, "janelaPiso")).ToInt64() < 0, "está em cima da caixa"); } // parado em cima dela
            double erro = pes.Y - (zero - (fixa ? 3000 : rolou)); if (!fixa && rolou == rolouAntes && (DateTime.Now - trocou).TotalMilliseconds > 20 && (DateTime.Now - trocou).TotalMilliseconds < 400) { yAntes = pes.Y; return; } if (rolou != rolouAntes) trocou = DateTime.Now; rolouAntes = rolou; // o Edge só troca o título a cada 200 ms: entre uma troca e outra, ele está atrasado
            if (!erros.ContainsKey(fase)) { erros[fase] = new List<double>(); pulos[fase] = 0; }
            linha.Add(string.Format(CultureInfo.InvariantCulture, "{0:0} {1} {2:0.0} {3:0.0} {4}", (DateTime.Now - comeco).TotalMilliseconds, fase, rolou, pes.Y, estado)); erros[fase].Add(erro); if (!double.IsNaN(yAntes)) pulos[fase] = Math.Max(pulos[fase], Math.Abs(pes.Y - yAntes)); yAntes = pes.Y;
            if (comFotos && estado == Estado.Rolando && (DateTime.Now - ultima).TotalMilliseconds > 350 && fotos.Count < 12) { ultima = DateTime.Now; Foto(pes.X, pes.Y + 60, 1); }
        };
        rel.Start(); app.Run(m);
        File.WriteAllLines(System.IO.Path.Combine(pasta, "rolar.txt"), linha.ToArray());
        Console.WriteLine("processador: " + (System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds / (DateTime.Now - comeco).TotalSeconds * 100).ToString("0") + "% de um núcleo, em média");
        try { edge.CloseMainWindow(); if (!edge.WaitForExit(3000)) edge.Kill(); } catch (InvalidOperationException) { }
        Console.WriteLine(falhas + " falhas");
    }

    static void Fim(string arquivo, Dictionary<int, List<double>> erros, Dictionary<int, double> pulos, HashSet<string> vistos, bool fixa, string ondeCaiu)
    {
        foreach (var e in erros.OrderBy(e => e.Key)) { var x = e.Value.Select(Math.Abs).OrderBy(k => k).ToArray(); Console.WriteLine("fase {0}: longe da caixa em média {1:0.0}, no pior {2:0.0}; no fim {3:0.0}; maior salto {4:0.0} ({5} medidas)", e.Key, x.Average(), x.Last(), e.Value.Last(), pulos[e.Key], x.Length); }
        if (fixa) { Confere(erros.Values.SelectMany(x => x).All(x => Math.Abs(x) < 3), "na caixa fixa, não sai do lugar quando a página rola"); Confere(!vistos.Contains("Rolando"), "e nem se desequilibra"); }
        else
        {
            Confere(vistos.Contains("Rolando"), "se desequilibra quando rola"); Confere(new[] { 1, 3, 6, 7 }.All(f => erros.ContainsKey(f) && erros[f].Average(x => Math.Abs(x)) < 45), "acompanha a caixa"); // a roda anda uns 550 por segundo: 45 são menos de um décimo de segundo
            Confere(new[] { 2, 4, 8 }.All(f => erros.ContainsKey(f) && erros[f].Select(x => Math.Abs(x)).OrderBy(x => x).ElementAt(erros[f].Count / 2) < 3), "para exatamente em cima dela"); Confere(ondeCaiu != "", "cai quando a caixa passa do limite: " + ondeCaiu);
        }
        if (fotos.Count == 0) return; // fotografar trava a tela e estraga a medida: use "fotos" só para olhar
        var v = new DrawingVisual(); int lin = (fotos.Count + 3) / 4;
        using (var dc = v.RenderOpen()) for (int i = 0; i < fotos.Count; i++) dc.DrawImage(fotos[i], new Rect(i % 4 * 480, i / 4 * 330, 480, 330));
        var r = new RenderTargetBitmap(4 * 336, lin * 231, 96 * 0.7, 96 * 0.7, PixelFormats.Pbgra32); r.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(r)); using (var s = File.Create(arquivo)) enc.Save(s);
    }

    public static void Rodar(string[] a)
    {
        string pasta = AppDomain.CurrentDomain.BaseDirectory;
        string[] n = a[1].Split('+').Select(x => Personagem.Todos.First(p => p.Nome.StartsWith(x)).Nome).ToArray();
        File.WriteAllText(System.IO.Path.Combine(pasta, "preferencias.txt"), "700|500|50|" + n[0] + "|" + a[2] + "|passeia|5|15|4|emenda|" + string.Join(";", n.Skip(1).ToArray()), System.Text.Encoding.UTF8);
        RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        var app = new Application(); var m = new MeusShimejis(); int fase = 0; DateTime espera = DateTime.Now.AddSeconds(2.5), ultima = DateTime.MinValue;
        double e = 1; var atores = new MeusShimejis[0]; string cena = "";
        var rel = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        Func<MeusShimejis[]> turma = () => (MeusShimejis[])Le(m, "Turma");
        Func<bool> em = () => turma().Any(q => Le(q, "encontro") != null), correm = () => turma().Any(q => Le(q, "reuniao") != null);
        rel.Tick += delegate
        {
            if (em() && fase == 1 && (DateTime.Now - ultima).TotalMilliseconds > 700 && fotos.Count < 24)
            {
                ultima = DateTime.Now; var q = turma().First(x => Le(x, "encontro") != null); var pt = (Point)Le(q, "meio"); Foto(pt.X, pt.Y, e);
            }
            if (DateTime.Now < espera || correm()) return; // espera eles se encontrarem
            switch (fase)
            {
                case 0:
                    Confere(turma().Length == n.Length, "abriu os " + n.Length + " das preferencias");
                    Faz(m, "Acompanhar", Personagem.Pessoas.First(p => !n.Contains(p.Nome) && (p.Armadura == null || !n.Contains(p.Armadura))));
                    Confere(turma().Length == Math.Min(3, n.Length + 1), "limite: tela com " + turma().Length + " depois de pedir mais um");
                    if (a.Length > 4) // so a cena pedida, com todos
                    {
                        var ps = turma().Select(q => (Personagem)Le(q, "personagem")).ToArray(); var d = (System.Collections.IDictionary)typeof(Roteiro).GetField("baralhos", Tudo).GetValue(null);
                        Roteiro.Sortear(ps, new Random()); string ch = d.Keys.Cast<string>().First(k => k.Split('+').Length == ps.Length); var fila = (Queue<Cena>)d[ch];
                        if (!new int[50].Any(z => { Roteiro.Sortear(ps, new Random()); return ((Queue<Cena>)(d.Contains(ch) ? d[ch] : fila)).Any(c => c.Nome == a[4]); })) { Console.WriteLine("FALHA essa turma não tem a cena " + a[4]); app.Shutdown(); return; }
                        if (d.Contains(ch)) fila = (Queue<Cena>)d[ch];
                        while (fila.Count > 0 && fila.Peek().Nome != a[4]) { fila.Dequeue(); if (fila.Count == 0) { d.Remove(ch); Roteiro.Sortear(ps, new Random()); fila = (Queue<Cena>)d[ch]; } }
                        for (int i = 0; i < 40 && !em() && !correm(); i++) { Poe(m, "sorte", new Random(i)); if (new Random(i).Next(2) == 1) Faz(m, "Reunir"); }
                    }
                    else Confere((bool)Faz(m, "Reunir"), "encontro comecou");
                    fase = 1; break;
                case 1:
                    if (em()) { atores = turma().Where(q => Le(q, "encontro") != null).ToArray(); cena = ((Encontro)Le(turma().First(q => Le(q, "encontro") != null), "encontro")).Cena.Nome; return; }
                    Confere(cena != "", "correram e a cena começou"); Confere(atores.All(q => (Estado)Le(q, "estado") != Estado.Cena), "terminou sozinho: " /* quem ficou de fora pode estar em uma cena só dele */ + cena + " (" + turma().Select(q => Le(q, "estado").ToString()).Aggregate((x, y) => x + ", " + y) + ")");
                    if (a.Length > 4) { fase = 10; break; }
                    Faz(m, "Reunir"); fase = 2; espera = DateTime.Now.AddSeconds(2); break;
                case 2:
                    { var q = turma().First(x => Le(x, "encontro") != null); Poe(q, "segurando", true); Poe(q, "cursorInicio", new Point(-500, -500)); Faz(q, "MoverSegurando", new Point(-460, -540));
                    Confere(!em() && (Estado)Le(q, "estado") == Estado.Arrastado, "arrastar interrompe"); Poe(q, "segurando", false); Poe(q, "arrastando", false); Poe(q, "estado", Estado.Caindo); }
                    fase = 3; espera = DateTime.Now.AddSeconds(2); break;
                case 3:
                    Faz(m, "Reunir"); fase = 4; espera = DateTime.Now.AddSeconds(2); break;
                case 4:
                    Faz(m, "Trocar", m, turma()[1].GetType() == null ? null : (Personagem)Le(turma()[1], "personagem"));
                    Confere(turma().Select(q => ((Personagem)Le(q, "personagem")).Nome).Take(2).Distinct().Count() == 1, "pode virar igual a quem ja esta na tela: " + string.Join(", ", turma().Select(q => ((Personagem)Le(q, "personagem")).Nome).ToArray()));
                    fase = 5; espera = DateTime.Now.AddSeconds(2); break;
                case 5:
                    Faz(m, "Reunir"); fase = 6; espera = DateTime.Now.AddSeconds(1.5); break;
                case 6:
                    Faz(m, "Dispensar", turma()[1]); Confere(turma().Length == 2, "tirar um no meio da cena");
                    fase = 7; espera = DateTime.Now.AddSeconds(2); break;
                case 7:
                    Confere((bool)Faz(m, "Reunir"), "dupla que sobrou interage"); fase = 8; espera = DateTime.Now.AddSeconds(1.5); break;
                case 8:
                    Faz(m, "Alternar"); fase = 9; espera = DateTime.Now.AddSeconds(1); break;
                case 9:
                    Confere(!em() && (Estado)Le(m, "estado") == Estado.Mesa, "comecar o foco interrompe e leva para a mesa: " + Le(m, "estado"));
                    Faz(m, "Alternar"); Poe(m, "passear", true); fase = 10; espera = DateTime.Now.AddSeconds(1.5); break;
                case 10:
                    Confere(Application.Current.Windows.Cast<Window>().Count(w => w.Content is Cenario) == 0, "nenhuma camada de efeito esquecida aberta");
                    if (a.Length <= 4) foreach (var q in turma())
                    {
                        Faz(q, "AbrirMenu"); var me = (System.Windows.Controls.ContextMenu)Le(q, "menu"); me.IsOpen = false;
                        foreach (var it in me.Items.OfType<System.Windows.Controls.MenuItem>()) { string h = it.Header.ToString(); if (h.StartsWith("Comp") || h.StartsWith("Inter") || h.StartsWith("Pers") || h.StartsWith("Tirar")) Console.WriteLine("menu  " + h + (it.IsEnabled ? "" : " (travado)") + ": " + string.Join(", ", it.Items.OfType<System.Windows.Controls.MenuItem>().SelectMany(g => g.Items.Count == 0 ? new[] { g } : g.Items.OfType<System.Windows.Controls.MenuItem>()).Select(x => (x.IsChecked ? "[x]" : "") + x.Header + (x.IsEnabled ? "" : "(-)")).ToArray())); }
                    }
                    Console.WriteLine(File.ReadAllText(System.IO.Path.Combine(pasta, "preferencias.txt")));
                    int col = 4, lin = (fotos.Count + 3) / 4; var v = new DrawingVisual();
                    using (var dc = v.RenderOpen()) for (int i = 0; i < fotos.Count; i++) dc.DrawImage(fotos[i], new Rect(i % col * 480, i / col * 330, 480, 330));
                    if (lin > 0) { var r = new RenderTargetBitmap(col * 336, lin * 231, 96 * 0.7, 96 * 0.7, PixelFormats.Pbgra32); r.Render(v); var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(r)); using (var s = File.Create(a[3])) enc.Save(s); }
                    Console.WriteLine(falhas + " falhas"); rel.Stop(); app.Shutdown(); break;
            }
        };
        rel.Start(); app.Run(m);
    }
}

// Os testes que abrem personagens de verdade rodam em outra área de trabalho do Windows: nada aparece na tela, e o mouse de quem usa o computador fica livre.
static class Escondido
{
    static readonly string[] Abrem = { "filme", "baguncar", "dia", "atualizar", "balao", "puxar", "bater", "jogar", "vivo", "trios", "cruzar" };
    const string Marca = "FOTOS_ESCONDIDO"; // no teste escondido, traz o número do processo que o abriu

    public static bool Precisa(string teste)
    {
        string pai = Environment.GetEnvironmentVariable(Marca);
        if (string.IsNullOrEmpty(pai)) return Abrem.Contains(teste) && Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == null; // no GitHub não há tela para proteger
        var espera = new System.Threading.Thread(() => { try { System.Diagnostics.Process.GetProcessById(int.Parse(pai)).WaitForExit(); } catch (ArgumentException) { } Environment.Exit(1); }); // se quem abriu for encerrado, o teste não fica rodando sem ninguém ver
        espera.IsBackground = true; espera.Start();
        return false;
    }

    public static int Rodar()
    {
        IntPtr mesa = CreateDesktop("MeusShimejisTestes", IntPtr.Zero, IntPtr.Zero, 0, 0x10000000, IntPtr.Zero);
        if (mesa == IntPtr.Zero) throw new System.ComponentModel.Win32Exception();
        Environment.SetEnvironmentVariable(Marca, System.Diagnostics.Process.GetCurrentProcess().Id.ToString());
        var i = new Inicio { Mesa = "MeusShimejisTestes", Opcoes = 0x100, Entrada = GetStdHandle(-10), Saida = GetStdHandle(-11), Erro = GetStdHandle(-12) }; i.Tamanho = System.Runtime.InteropServices.Marshal.SizeOf(i);
        Processo p;
        if (!CreateProcess(null, new System.Text.StringBuilder(Environment.CommandLine), IntPtr.Zero, IntPtr.Zero, true, 0x4000, IntPtr.Zero, null, ref i, out p)) throw new System.ComponentModel.Win32Exception(); // 0x4000: prioridade baixa, para não deixar o computador lento
        WaitForSingleObject(p.Alca, 0xFFFFFFFF);
        int codigo; GetExitCodeProcess(p.Alca, out codigo);
        return codigo;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    struct Inicio { public int Tamanho; public string Reservado, Mesa, Titulo; public int X, Y, L, A, ColunasX, LinhasY, Cor, Opcoes; public short Mostra, Sobra; public IntPtr Resto, Entrada, Saida, Erro; }
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    struct Processo { public IntPtr Alca, Linha; public int Id, IdLinha; }
    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "CreateDesktopW", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)] static extern IntPtr CreateDesktop(string nome, IntPtr aparelho, IntPtr modo, int opcoes, uint acesso, IntPtr seguranca);
    [System.Runtime.InteropServices.DllImport("kernel32.dll", EntryPoint = "CreateProcessW", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)] static extern bool CreateProcess(string programa, System.Text.StringBuilder linha, IntPtr a, IntPtr b, bool herda, uint opcoes, IntPtr ambiente, string pasta, ref Inicio inicio, out Processo processo);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr alca, uint ms);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetExitCodeProcess(IntPtr alca, out int codigo);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int qual);
}
