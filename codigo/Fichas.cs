using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Uma ficha por personagem: cores, cabelo, roupa e jeito. A cabeça fica entre x = 71 e 174, com o queixo em y = 199;
// a roupa tem origem no quadril. Todos olham para a esquerda. As coisas que eles seguram ficam em Objetos.cs.
public partial class Personagem
{
    // A ponta amarrada do cabelo do Mahito.
    static void Amarrada(Tela t, Matrix onde)
    {
        t.Em(onde, () =>
        {
            const string ponta = "M-9,0 L10,3 C11,10 14,18 11,30 L8,21 L5,34 L2,22 L-3,35 L-4,22 L-10,31 C-11,20 -11,10 -9,0 Z";
            t.Lisa(ponta, "#93AAB3"); t.Lisa("M-10.6,22 L-9,17 L-6,23 L-4,16 L-1,24 L2,15 L5,23 L7,15 L10,21 L12,18 L11,30 L8,21 L5,34 L2,22 L-3,35 L-4,22 L-10,31 Z", "#17161B"); t.Pincel("M-6,4 C-7,10 -8,16 -9,24 M-1,5 L-3,26 M4,5 L4,24 M8,5 C9,11 10,16 10,22", "#3E545E", 1.6); t.Contorno(Tela.Ler(ponta), 1.8);
            t.Forma("M-12,-5 C-4,-1 6,0 13,-1 C15,1 15,4 13,5 C15,7 14,10 11,10.6 C2,12.4 -7,10 -13,6.4 C-15,4.6 -15,2 -13,1 C-14.4,-1.6 -14,-4 -12,-5 Z", "#1F1E24", 1.8); t.Linha("M-12,1 C-4,5 6,6 12,5 M-8,-2 C-6,0 -4,1 -2,1.4", "#4C4A55", 1.2);
        });
    }

    const string TroncoForte = "M-10,-49 C-17,-48 -21,-44 -21.6,-36 C-20.8,-26 -18,-18 -17.4,-10 C-17.6,-4 -18.6,0 -19,5 C-8,8 9,8 19,5 C18.6,0 17.6,-4 17.4,-10 C18,-18 20.8,-26 21.4,-36 C21,-44 17,-48 9,-49 C5,-45 -6,-45 -10,-49 Z",
        TroncoLargo = "M-10,-48 C-16,-46.6 -19,-42 -20,-35 C-22,-22 -23.6,-8 -24.6,5 L-20,6.4 L-15,5.6 L-9,7.4 L-2,6.4 L5,7.6 L12,6.2 L18,7 L24,5 C23,-8 21.6,-22 19.6,-35 C18.4,-42 16,-46.6 9,-48 C6,-43.4 -6,-43.4 -10,-48 Z",
        TroncoMoca = "M-9,-48 C-14,-46.6 -16.4,-42 -16.6,-36 C-16.6,-30 -14,-25 -13.6,-20 C-14,-12 -17.4,-4 -19,4 C-8,8 9,8 19,4 C17.4,-4 14,-12 13.6,-20 C14,-25 16.6,-30 16.4,-36 C16,-42 13.6,-46.6 8,-48 C5,-43.6 -5,-43.6 -9,-48 Z";

    const string TroncoVestido = "M-9,-48 C-14,-46.6 -16.4,-42 -16.6,-36 C-16.6,-30 -14.6,-25 -14.4,-19 C-16,-8 -23,3 -28,13 C-22,17 -16,14.6 -9,17.4 C-3,15 4,17.6 10,15.6 C16,17.2 22,16.4 28,13 C23,3 16,-8 14.4,-19 C14.6,-25 16.6,-30 16.4,-36 C16,-42 13.6,-46.6 8,-48 C5,-43.6 -5,-43.6 -9,-48 Z";

    // Asa do elmo do Thor: três penas que varrem para trás.
    static void Asa(Tela t, double x, double y, double giro, double tamanho)
    {
        t.Em(new Matrix(tamanho, 0, 0, Math.Abs(tamanho), 0, 0) * Boneco.Encaixe(x, y, giro), () =>
        {
            const string asa = "M-7,7 C-11,-8 -5,-22 6,-35 C15,-46 22,-57 25,-74 C34,-62 36,-49 32,-38 C37,-42 40,-47 41,-52 C46,-39 42,-27 34,-19 C38,-21 41,-24 43,-28 C44,-13 35,-2 22,4 C12,9 1,12 -7,7 Z";
            t.Lisa(asa, "#F4F6FA"); t.Dentro(asa, d => { d.Lisa("M34,-38 C26,-27 15,-16 4,-9 L8,-2 C18,-6 28,-12 36,-19 Z", "#D5DDE9"); d.Lisa("M36,-19 C27,-11 17,-5 6,-2 L0,14 L46,14 L46,-26 Z", "#B4C0D3"); });
            t.Linha("M32,-38 C25,-27 15,-17 4,-9 M34,-19 C26,-11 17,-5 7,-2", "#66728A", 2); t.Contorno(Tela.Ler(asa), 2.8);
        });
    }

    public static readonly Personagem[] Todos =
    {
        new Personagem { Nome = "Homem de Ferro",
            Andar = new Andar { Ritmo = 112, Passo = 18, Tronco = 3, Cabeca = 4, Sobe = 3, Ginga = 2.5, Aceno = 1, Bracos = 19 }, // confiante, peito aberto e queixo erguido
            Olhada = new Rect(-1, -0.6, 2, 0.9), Demora = 2.2, // analisa tudo em volta, como quem já está medindo
            Metal = true, Pose = "quadril", Largo = 1.06, Alto = 0.969, Perna = 0.933, Grupo = "Marvel/Vingadores", Pele = "#C8202B", Traco = "#1D0A0E", SemOrelha = true, Camisa = "#C8202B", Manga = "#F0B93A", Mao = "#C8202B", Luva = "#C8202B", InicioLuva = 1.08, Calca = "#F0B93A", Bota = "#C8202B", InicioBota = 1.0, Sapato = "#C8202B", Sola = "#8E1420", Destaque = "#F0B93A", Grosso = 1.06, BocaManga = 12, BocaCalca = 14,
            FormaCabeca = "M120,88 C158,86 179,110 180,144 C180,160 176,172 168,181 C161,190 152,195.6 143,198 C130,200.6 112,200.6 98,198.6 C88,194 80,186 75,176 C70,164 68.6,152 69.6,140 C72,109 91,89.6 120,88 Z",
            FormaTronco = TroncoForte,
            NaCabeca = t =>
            {
                t.Lisa("M154,84 C170,110 172,150 154,202 L190,202 L190,84 Z", "#9E1622");
                const string placa = "M86,116 C91,109 97,107 101,111 L106,120 L125,120 L131,108 C140,104 148,108 154,117 C162,129 165,144 163,158 C161,172 154,184 144,192 L137,199 L98,199.6 C90,193 82,183 78.6,170 C74.6,154 75,129 86,116 Z";
                t.Lisa(placa, "#F2BC3E");
                t.Dentro(placa, d =>
                {
                    d.Lisa("M150,104 C158,126 158,160 138,202 L172,202 L172,104 Z", "#D2962A");
                    d.Lisa("M84,124 C88,116 95,113 99,116 L103,126 C96,128 88,132 82,140 Z", "#FFE08A");
                    d.Linha("M78,166 L95,176 L101,200 M163,160 L147,175 L139,199", "#A66E16", 1.6); d.Linha("M106,120 L108,132 M125,120 L122,132", "#A66E16", 1.4);
                    d.Lisa("M96,186 C104,183 128,183 139,185.4 L137,189 C126,187.4 106,187.6 98,189.6 Z", "#7A4A0C"); d.Linha("M105,193.6 L131,193.4", "#A66E16", 1.2);
                });
                t.Contorno(Tela.Ler(placa), 1.8);
                t.Linha("M106,120 L104,96 C109,92 119,91 125,93 L125,120", "#8E1420", 1.6); t.Linha("M84,112 C89,102 95,97 101,94", "#F0727A", 3); t.Linha("M166,112 C172,124 174,138 173,152 M160,186 L170,170", "#6E0D18", 1.5);
            },
            SobreFranja = t => { t.Bola(171, 156, 9, "#9E1622", 2); t.Bola(171, 156, 5.2, "#F2BC3E", 1.3); t.Bola(171, 156, 1.8, "#8E1420", 0.8); },
            Roupa = t =>
            {
                t.Lisa("M-30,-14 L-13,-18 L-9,8 L-30,12 Z M30,-14 L12,-18 L8,8 L30,12 Z", "#F0B93A"); t.Lisa("M-8,-14 L7,-14 L8,-4 L3,8 L-4,8 L-9,-4 Z", "#9E1622");
                t.Linha("M-13,-18 L-9,8 M12,-18 L8,8 M-8,-14 L7,-14 M-8.6,-6 L7.6,-6 M-7,1 L6,1 M-20,-22 C-12,-17 10,-17 19,-22", "#3A0A12", 1.3);
                t.Linha("M-13,-46 C-15,-40 -15,-34 -13,-28 M12,-46 C14,-40 14,-34 12,-28 M-21,-30 L-14,-29 M21,-30 L13,-29", "#6E0D18", 1.3); t.Linha("M-18,-40 C-17,-43 -14,-45 -12,-45", "#F0727A", 1.8);
                t.Brilho(-1, -31, 15, "#6FE4FF"); t.Bola(-1, -31, 6.6, "#5A6472", 1.4); t.Bola(-1, -31, 4.9, "#E9FDFF", 1); t.Linha("M-3.6,-32.6 L1.6,-32.6 L-1,-28.2 Z", "#7FD6F0", 1);
            },
            NoBraco = (t, perto) => { t.Forma("M-6,-8.6 C2,-10.6 8,-9 9.4,-5 L9.4,5 C8,9 2,10.6 -6,8.6 Z", "#C8202B", 1.8); t.Linha("M-3,6 C2,7.4 5,6.6 6.6,4", "#F0727A", 1.6); t.Linha("M13,-6 L13,6 M16,-6 L16,6", "#8A5A10", 1.2); },
            NoAntebraco = (t, perto) => { t.Linha("M4,-6 L6,0 L4,6 M9,-6 L10,6", "#6E0D18", 1.2); t.Lisa("M11.4,-3 L16,-2.4 L16,2.4 L11.4,3 Z", "#F0B93A"); t.Linha("M11.4,-3 L16,-2.4 L16,2.4 L11.4,3 Z", "#3A0A12", 1); },
            NaCoxa = (t, perto) => { t.Linha("M9,-8 C10,-3 10,3 9,8 M13,-8 L13,8", "#8A5A10", 1.2); },
            NaCanela = (t, perto) => { t.Forma("M-5,-7 C0,-9 5,-7 5.4,0 C5,7 0,9 -5,7 C-3,3 -3,-3 -5,-7 Z", "#E23440", 1.5); t.Linha("M8,-7 L10,0 L8,7 M14,-7 L14,7", "#6E0D18", 1.2); },
            Olhar = (t, e) =>
            {
                if (t.Camada != 0) return; // só o branco: não tem íris nem cílios
                foreach (bool longe in new[] { true, false })
                {
                    t.Dc.PushTransform(new TranslateTransform(longe ? 91 : 137, 154));
                    double abre = e == Bravo ? 0.72 : e == Sapeca && longe || e == Tonto && longe ? 0.55 : e == Susto || e == Surpreso ? 1.35 : 1;
                    t.Dc.PushTransform(new ScaleTransform(longe ? -0.96 : 1.2, abre * 1.3));
                    t.Forma(e == Fechado || e == Boceja ? "M-14,4 C-6,0 6,-3 15.6,-5 C9,2 -2,5 -14,4 Z"
                        : e == Feliz || e == Mastiga ? "M-14,6 C-10,-11 10,-13 15,3 C8,0 -4,1 -14,6 Z"
                        : e == Encantado ? "M1,10 C-13,2 -10,-9 -4,-8 C-1,-8 1,-5 1,-3 C1,-5 3,-9 7,-9 C14,-9 14,2 1,10 Z"
                        : "M-14,3 C-8,-6 6,-9.6 15.6,-8.4 C17,-2 15,5 9,8 C1,9.6 -10,8.6 -14,3 Z", "#FFFFFF", 1.8);
                    t.Dc.Pop(); t.Dc.Pop();
                }
            },
            Mania = "aponta", Voo = "jato", Raio = "#6FE4FF", Efeito = (t, s) => { double f = s * 0.9 % 1; t.Brilho(76, 212, 12 + f * 20, "#6FE4FF"); t.Brilho(76, 212, 7, "#FFFFFF"); t.Dc.DrawEllipse(null, new Pen(Tela.Tinta(Color.FromArgb((byte)(220 * (1 - f)), 111, 228, 255)), 2), new Point(70 - f * 26, 212), 4 + f * 8, 8 + f * 16); },
            CaraNaMania = Sapeca, Humores = new[] { Normal, Sapeca, Feliz, Bravo }, Falas = new[] { "Eu sou o Homem de Ferro.", "Gênio, bilionário, playboy, filantropo.", "Jarvis, segura as ligações. Todas. Até a da Pepper.", "Tá, quem eu pago pra me trazer um cheeseburger?", "Às vezes é preciso correr antes de andar.", "Eu tenho um plano: atacar.", "Nós temos um Hulk.", "A primeira eu fiz numa caverna. E você aí, sem ideia.", "Shawarma primeiro. Salvar o mundo, depois.", "Tá me olhando? Normal. Eu também olharia.", "De nada, aliás. Ninguém agradece nessa casa.", "Eu não tô perdido. Tô explorando com estilo.", "Escuta, campeão: água. Bebe. Eu espero.", "Isso aí tava torto. Agora tá caro." }, Bronca = "Opa, opa. {0}? Sexta-feira, fecha isso." },

        new Personagem { Nome = "Capitão América",
            Andar = new Andar { Ritmo = 106, Passo = 18, Levanta = 14, Tronco = 0, Cabeca = 1, Sobe = 1.4, Aceno = 0.3, Bracos = 21 }, // quase uma marcha: joelho alto, corpo reto e cabeça firme
            Olhada = new Rect(-1, -0.2, 2, 0.3), Demora = 4, // firme, no horizonte
            Pose = "cintura", Olhao = 0.84, OlhoAlto = 0.94, Sobrancelha = 1.7, Largo = 1.32, Alto = 1.12, Perna = 1.12, Palpebra = 0.6, Testa = 4, Labio = "firme", Corado = 0.22, Grupo = "Marvel/Vingadores", Iris = "#4F93D8", Cabelo = "#2F4270", Pelo = "#1E2B52", Camisa = "#34487A", Manga = "#34487A", Mao = "#8A4636", Luva = "#8A4636", InicioLuva = 1.3, Calca = "#34487A", Bota = "#8A4636", InicioBota = 1.2, Sapato = "#8A4636", Sola = "#4E251C", Destaque = "#D8343F", Grosso = 1.22, FormaTronco = TroncoForte,
            FormaCabeca = "M69,144 C68,109 90,87 124,86 C159,86 181,108 182,144 C182,156 179,165 173,172 C170,182 163,190 154,195 C147,199.4 138,201 128,201.6 C118,202.2 106,202 98,200 C89,197.4 81,190 77,180 C71.6,170 69.4,158 69,144 Z",
            NaCabeca = t =>
            {
                // O capacete abraça a cabeça até embaixo dos olhos; cada olho aparece por uma abertura.
                const string casco = "M60,80 L190,80 L190,178 L171,176 C166,172 163,169 159,169 C150,172 138,173.4 126,172.4 C120,171.6 116,168 112,163.6 C109,162.6 107,163 105,165 C102,169.6 98,171.6 92,172 C84,172 77,170 70,165 L60,160 Z";
                t.Lisa(casco, "#34487A");
                t.Dentro(casco, d =>
                {
                    d.Lisa("M150,82 C164,104 166,146 158,180 L192,180 L192,82 Z", "#28396A");
                    d.Linha("M76,120 C82,106 92,97 104,93", "#7F97CC", 3.4);
                    d.Linha("M136,87 C146,101 152,118 153,136 C153,150 156,160 160,169 M92,96 C82,108 77,122 76,140", "#182445", 1.5);
                });
                t.Contorno(Tela.Ler(casco), 2);
                t.Forma("M116.6,163 C116.4,157 120,153 126,150.6 C133,147.6 142,145.6 150,146.6 C152.6,151 152.4,157 150,162 C146,168 138,169.8 130,169.2 C123,168.6 118,167 116.6,163 Z M103,162.4 C103.4,156.6 100.6,152.8 96,150.4 C90,147.6 83,146.4 77,147.4 C75,152 75.4,158 78,162.6 C81.6,167.6 88,169 94,168.4 C99,167.8 102.4,166 103,162.4 Z", "#F8D8BE", 1.8);
                t.Linha("M159,169 C157,180 148,190.6 135,197.6", "#17386E", 5.4); t.Linha("M159,169 C157,180 148,190.6 135,197.6", "#5A3326", 2.8);
                t.Pincel("M108,194.6 C110,196.4 113,196.6 115.4,195", Tela.Tom("#F8D8BE", 0.66), 1.8); // covinha do queixo
                t.Linha("M95,133 L103.6,106 L108.4,106 L117,132 M99.6,124.6 L112.6,124.2", "#182445", 8); t.Linha("M95,133 L103.6,106 L108.4,106 L117,132 M99.6,124.6 L112.6,124.2", "#FFFFFF", 5);
                // asinha: três penas que nascem na têmpora e varrem para trás
                t.Forma("M147,138 C146,122 153,108 168,102 C168.6,107 167.4,111 165,114 C168.4,114 171.4,113.2 174,112 C174,117.6 171.6,122 168,124.6 C171,125 174,124.6 176.6,123.6 C175,133 162,142 147,138 Z", "#FFFFFF", 1.8);
                t.Linha("M165,114 C159,116 155,120 153,126 M168,124.6 C162,125.4 158,128 155.4,132", "#8FA3C4", 1.5);
            },
            Costas = t => t.Em(24, -20, 0, 1, () => Escudo(t, 35)),
            Roupa = t =>
            {
                t.Lisa("M-34,-19 L34,-19 L34,14 L-34,14 Z", "#F4F1EE"); t.Lisa("M-18.6,-19 L-13,-19 L-13,2 L-19,2 Z M-8,-19 L-2.6,-19 L-2.6,2 L-8,2 Z M2.4,-19 L8,-19 L8,2 L2.4,2 Z M13,-19 L18.6,-19 L19,2 L13,2 Z", "#C8303B");
                t.Linha("M-22,-19 C-10,-17 10,-17 22,-19", "#182445", 1.6); t.Em(-2, -31.6, -4, 1, () => Estrela5(t, 0, 0, 9));
                t.Linha("M-13,-48 C-15,-38 -16,-28 -19,-20 M12,-48 C14,-38 15,-28 18,-20", "#182445", 4.4); t.Linha("M-13,-48 C-15,-38 -16,-28 -19,-20 M12,-48 C14,-38 15,-28 18,-20", "#7A4A34", 2.6);
                t.Linha("M-10,-47 C-6,-42 5,-42 9,-47", "#182445", 1.4);
                t.Lisa("M-30,0 L30,0 L30,5.6 L-30,5.6 Z", "#7A4A34"); t.Linha("M-30,0 L30,0 M-30,5.6 L30,5.6", "#2A1712", 1.4);
                foreach (double x in new[] { -17.0, -10, 6, 13 }) t.Forma(G("M{0},-1.4 L{1},-1.4 L{1},6 L{0},6 Z", x, x + 5), "#93604A", 1.1);
                t.Forma("M-4,-1 L4,-1 L4,6.4 L-4,6.4 Z", "#D8C08A", 1.2);
            },
            NoBraco = (t, perto) => { t.Linha("M9,-6.4 L9,6.4", "#FFFFFF", 2.4); t.Linha("M12.6,-6.4 L12.6,6.4", "#C8303B", 2.4); t.Linha("M1,3 C3,4.6 6,4.6 7,3", "#7F97CC", 1.4); },
            NoAntebraco = (t, perto) => { t.Linha("M9,-6 L9,6 M13,-5.6 L13,5.6", "#4E251C", 1.4); },
            NaCoxa = (t, perto) => { t.Linha("M6,8 C10,6 14,6 18,7", "#182445", 1.3); },
            NaCanela = (t, perto) => { t.Linha("M9,-7 L9,7 M13.6,-7 L13.6,7", "#4E251C", 1.6); t.Linha("M4,-7.4 C5,-3 5,3 4,7.4", "#B0685430", 1.2); },
            Mania = "ergue", Volta = true, Arremesso = (t, s) => Escudo(t, 26), Objeto = (t, s) => t.Em(new Matrix(0.35 + 0.65 * Math.Abs(Math.Cos(s * 5)), 0, 0, 1, 0, -24), () => Escudo(t, 22)),
            CaraNaMania = Sapeca, Humores = new[] { Normal, Feliz, Bravo, Sapeca }, Falas = new[] { "Posso fazer isso o dia todo.", "Olha a linguagem!", "Vingadores... estudem!", "Entendi a referência!", "À sua esquerda.", "Vingadores... avante!", "Então... você foi parar na detenção.", "Eu tinha um encontro. Atrasei só setenta anos, ora bolas.", "Ih. Quebrei outro saco de pancada. Desconta do meu soldo.", "Supimpa! Ainda se fala supimpa?", "No meu tempo isso custava cinco centavos.", "Ombro pra trás, filho. Isso. Batuta!", "Me disseram que eu \"lacrei\". Eu devo desculpas?", "Anotei aqui: ver esse tal de \"meme\"." }, Bronca = "Ora bolas, {0} de novo? Volta pro posto, filho." },

        new Personagem { Nome = "Thor",
            Andar = new Andar { Ritmo = 82, Passo = 19, Levanta = 12, Tronco = 3, Cabeca = 1, Sobe = 4.5, Ginga = 5.5, Bracos = 12, MaoAlta = 3, Pisa = 1.3 }, // pesado, balança os ombros e o chão sente
            Olhada = new Rect(-0.8, -1, 1.6, 0.9), Demora = 3.5, // para o alto, procurando o céu
            Pose = "peito", Olhao = 0.86, SemOrelha = true, TomSombra = "#D49A3A", Sobrancelha = 2.3, Largo = 1.36, Alto = 1.14, Perna = 1.12, Palpebra = 0.62, OlhoAlto = 0.95, Testa = 4.5, Labio = "firme", Corado = 0.3, Grupo = "Marvel/Vingadores", Capa = true, Pele = "#FBDDC0", Iris = "#4E97D8", Cabelo = "#F3C661", Pelo = "#8E5F22", Camisa = "#45537A", Manga = "#AEB6C6", AteOndeManga = 0, Luva = "#5E4632", InicioLuva = 1.24, Calca = "#38435F", Bota = "#5E4632", InicioBota = 1.15, Sapato = "#5E4632", Sola = "#2E2018", Destaque = "#C8303B", Grosso = 1.26, FormaTronco = TroncoForte,
            // Franja e mechas compridas emolduram o rosto; o elmo é pequeno e as asinhas saem das duas têmporas.
            FormaCabeca = "M71,140 C70,154 70,166 73,175 C78,186 89,193.6 102,198 C111,200.6 122,201 131,199.6 C147,196.6 159,189.6 166,179 C172,169 174.6,155 174,140 C172,114 150,100 124,100 C96,100 74,116 71,140 Z",
            Tras = "M124,78 C168,78 189,108 188,146 C188,166 184,180 175,190 L73,190 C64,180 60,166 60,146 C60,106 84,78 124,78 Z",
            Elmo = true, TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "124,126 120,150 125,174 119,204", Largura = 24, Atras = true },
                new Mecha { Meio = "108,126 102,150 105,174 96,207", Largura = 24, Atras = true },
                new Mecha { Meio = "140,126 145,150 142,176 150,206", Largura = 24, Atras = true },
                new Mecha { Meio = "94,124 83,150 84,178 73,212", Largura = 24, Atras = true },
                new Mecha { Meio = "154,124 166,150 164,178 177,213", Largura = 24, Atras = true },
                new Mecha { Meio = "82,118 66,146 68,174 53,200", Largura = 20, Atras = true },
                new Mecha { Meio = "166,118 182,146 180,174 197,200", Largura = 20, Atras = true },
                new Mecha { Meio = "172,108 185,130 186,156 182,176 192,196", Largura = 12 },
                new Mecha { Meio = "162,106 175,130 176,154 171,174 181,197", Largura = 14 },
                new Mecha { Meio = "150,106 164,130 169,152 166,170 173,188", Largura = 12 },
                new Mecha { Meio = "78,108 64,130 62,154 65,174 54,194", Largura = 12 },
                new Mecha { Meio = "88,106 72,130 69,152 71,170 61,189", Largura = 13 },
            },
            Franja = "M65,122 C61,138 61,152 63,166 C64,176 61,184 56,190 C67,189 75,182 76,170 C77,158 75,148 78,138 C85,131 95,123 104,112 L121,112 C131,122 145,129 156,138 C163,148 165,160 165,172 C165,183 169,191 177,195 C179,186 178,177 178,167 C181,153 185,140 185,122 C182,96 158,82 124,82 C90,82 68,98 65,122 Z",
            Riscos = "M71,136 C68,150 71,162 68,176 M92,122 C86,126 81,130 78,136 M140,122 C152,127 163,136 169,148 M172,142 C173,156 170,170 173,184", Luzes = "M148,120 C154,123 159,127 163,132",
            SobreFranja = t =>
            {
                t.Duro = true;
                Asa(t, 82, 92, -6, -0.68);
                const string elmo = "M61,125 C58,88 86,61 125,61 C164,61 191,88 189,127 C171,112 147,104.6 123,104 L112.6,119 L102,104.6 C87,107 73,114 61,125 Z";
                t.Lisa(elmo, "#C3CCDB");
                t.Dentro(elmo, d =>
                {
                    Borda(d, elmo, "#93A0B8", -5, -5);
                    d.Pincel("M77,97 C82,87 90,79 100,74", "#FFFFFF", 8);
                    d.Lisa("M106,58 L128,58 C124,72 122,88 122,104 L112.6,119 L103,104 C103,88 103,72 106,58 Z", "#E3E8F1");
                    d.Linha("M106,60 C103,74 103,90 103,104 M127,60 C123,74 122,90 122,104 M58,116 C71,105 86,99 102.6,97 M122,96.6 C148,97 173,105 192,119", "#66728A", 1.7);
                });
                t.Contorno(Tela.Ler(elmo), 3);
                t.Bola(112.6, 100, 4.6, "#F0B93A", 1.8); t.Oval(111.2, 98.6, 1.5, 1.3, Tela.Cor("#FFF3C4"));
                Asa(t, 170, 106, 10, 0.86); t.Bola(168, 110, 9, "#C3CCDB", 2.6); t.Bola(168, 110, 4.4, "#F0B93A", 1.6);
            },
            NaCabeca = t =>
            {
                const string barba = "M83,186 C90,184 95,177 101,174 C105,172.4 108.4,173 110.8,175.4 C113.6,173 118,172.4 122,174 C129,177 135,184 145,185 C144,196 132,206 115,206 C99,206 87,198 83,186 Z";
                t.Forma(barba, "#C68A34", 0);
                t.Dentro(barba, d => { Borda(d, barba, "#A06C22", 0, -5); d.Oval(111, 183.4, 11.6, 5.6, Tela.Cor("#FBDDC0")); });
                t.Pincel("M83,186 C90,184 95,177 101,174 C105,172.4 108.4,173 110.8,175.4 M110.8,175.4 C113.6,173 118,172.4 122,174 C129,177 135,184 145,185 M100,192 C102,194 104,195 106.6,195.6 M126,192.6 C124,194.4 121,195.4 118,196", "#8E5C18", 1.8);
            },
            Costas = t =>
            {
                const string capa = "M-8,-48 C-20,-38 -28,-6 -34,30 C-28,35 -22,31 -16,35 C-8,31 -2,36 8,32 C16,36 24,31 32,35 C38,33 44,32 50,29 C44,-4 34,-40 15,-49 Z";
                t.Forma(capa, "#D63B2C");
                t.Lisa("M4,-46 C6,-20 4,8 0,33 L10,33 C14,6 14,-20 12,-46 Z M22,-42 C30,-20 34,6 36,34 L46,31 C40,0 32,-28 22,-42 Z M-18,-20 C-22,0 -25,16 -28,32 L-18,34 C-16,14 -16,-4 -18,-20 Z", "#A3261C"); t.Pincel("M-10,-40 C-16,-14 -18,10 -20,30 M16,-44 C22,-18 24,8 24,32 M28,-34 C36,-10 40,10 42,28", "#6E140E", 1.8);
                t.Banho(Tela.Ler(capa), Luz("#D63B2C")); t.Contorno(Tela.Ler(capa), 2.2);
            },
            Roupa = t =>
            {
                t.Lisa("M-20,-36 L-8,-35 L8,-38 L0,-31 L-12,-30 Z M-22,4 L-10,-6 L-12,8 Z", "#2B3450");
                foreach (Point p in new[] { new Point(-10, -31), new Point(8, -31), new Point(-9, -18.6), new Point(7.4, -18.6) }) { t.Bola(p.X, p.Y, 4.8, "#DDE3EE", 1.7); t.Oval(p.X - 1.3, p.Y - 1.5, 1.8, 1.4, Colors.White); }
                t.Lisa("M-24,-9 L24,-9 L24,-1.6 L-24,-1.6 Z", "#8A5A36"); t.Linha("M-22,-9 L22,-9 M-22,-1.6 L22,-1.6", "#2C1410", 1.6); t.Bola(-1, -5.4, 5.6, "#F0B93A", 1.8); t.Oval(-2.6, -7, 1.8, 1.4, Tela.Cor("#FFF3C4"));
                t.Forma("M-19,-52 C-13,-45 -7,-42.6 -1,-42 C6,-42.6 13,-45 18,-52 L23,-44 C16,-37.6 8,-35 -1,-34.8 C-9,-35 -17,-37.6 -24,-44 Z", "#D63B2C", 1.8);
            },
            NoAntebraco = (t, perto) => { t.Linha("M5.4,-7.4 L5.4,7.4", "#F0B93A", 2.4); },
            NaCanela = (t, perto) => { t.Linha("M5.4,-8 L5.4,8", "#F0B93A", 2.4); },
            Mania = "ergue", Voo = "martelo", Volta = true, NoVoo = (t, s) => Martelo(t, -84), Arremesso = (t, s) => { t.Brilho(0, -20, 46, "#9FD0FF", 0.8); Martelo(t, 0); }, Objeto = (t, s) => { Raios(t, 0, -40, s); Martelo(t, 0); },
            CaraNaMania = Bravo, Humores = new[] { Normal, Feliz, Sapeca, Encantado }, Falas = new[] { "Mais um! *quebra a caneca*", "Eu sou digno.", "Eu sou o Deus do Trovão!", "Ele é um amigo do trabalho!", "Não fales mal do Loki! ...Ele é adotado.", "Noobmaster, eu sei onde tu moras!", "Ó, mortal! Esta seta te obedece? QUE BICHO FIEL!", "É isso que os heróis fazem!", "Esta bebida é boa. OUTRA!", "QUEM OUSOU ACABAR COM A TORRADA?!", "Tô com fome. Fome de trovão. E de torta.", "Pelas barbas do meu pai, que cadeira BOA!", "Tu aí! Já comeste? Não se luta de barriga vazia!", "Eu não tava chorando. Era chuva. EU faço a chuva." }, Bronca = "PELAS BARBAS DO MEU PAI! {0}, NÃO!" },

        new Personagem { Nome = "Leon",
            Andar = new Andar { Ritmo = 90, Passo = 15, Levanta = 6, Tronco = -9, Cabeca = 5, Baixo = 3, Sobe = 1, Aceno = 0.4, Bracos = 7, MaoAlta = 13, Vigia = 4 }, // em ronda: abaixado, passo curto e olho nos cantos
            Olhada = new Rect(-1, -0.1, 2, 0.4), Demora = 1.3, // rápido, de um canto para o outro
            Pose = "alerta", Largo = 1.02, Alto = 0.988, Perna = 0.95, Palpebra = 0.42, OlhoCai = -2, Testa = 4.5, Labio = "reta", Corado = 0.8, Grupo = "Resident Evil", Iris = "#5C7488", Cabelo = "#B5AC8C", Pelo = "#6E6248", Camisa = "#3D4866", Manga = "#3D4866", BocaManga = 12.4, Mao = "#FADCC6", Luva = "#25262D", InicioLuva = 1.62, Calca = "#3A445E", Bota = "#25262D", InicioBota = 1.4, Sapato = "#25262D", Sola = "#161416", Destaque = "#5C7488",
            // Traçado sobre a referência: cabelo de lado, uniforme da polícia de Raccoon City.
            Tras = "M130,66 C170,68 188,98 187,134 C187,152 183,166 177,176 C173,172 170,168 168,162 L146,150 L140,110 Z",
            Franja = "M60.9,151.6 C57.6,145 57.4,138 58.3,131.8 C58.6,121 60,112 62.6,104.8 C64.6,98 67,92 70.2,86.8 C74.6,80 80,76.6 87,73.3 C98,65 110,61 123.3,60.7 C131,60.6 138,62.4 144,66.6 C151,66.4 157.6,69 163,73.3 C169.6,78.6 174.6,84.6 178.2,91.3 C182.6,98.6 185.4,106 186.6,113.8 C188,120 188.6,126 188.3,131.8 C188.6,138 188,143.6 186.6,148 C185,145.6 184,142.6 183.3,139 C182.6,142 180.6,145 178.2,147 C175.6,146.6 173.4,147 171.4,148 C170.6,152 169.4,155.6 167.2,158.8 C165,162.4 162.4,165.4 159.6,167 C159.6,160 159.4,154 158.8,148 C158.6,142 157.6,136.6 156.2,131.8 C155.6,135 154.6,138 152.9,140.8 C151,136 149.4,131.8 147.8,127.3 C144,120 141.4,112.6 139.4,104.8 C137.6,99 136.6,93 136,86.8 C134.6,93 132.4,99 129.2,104.8 C126.4,111 123,117 119.1,122.8 C114,131 107.4,137.6 99.7,142.6 C103.4,136 106,129.6 108.1,122.8 C106.4,125.6 104,128 101.4,130 C98,133.4 95,136 91.3,138.1 C86,139 80.6,139 76,138 C76,148 74.6,157.6 71.8,166 C69.4,159 67.6,153 66.4,146 C65.4,149 63.6,151 60.9,151.6 Z",
            Sombras = "M144,66.6 C139,70 136,76 136,86 M66,140 C64,128 65,116 69,106 M178,146 C182,136 182,124 178,112", Luzes = "M75,96 C78,92 82,88 87,85 M92,106 C98,99 106,95 114,95 M153,100 C156,104 158,108 159,113 M172,96 C175,101 177,106 178,111",
            Riscos = "M138,76 C114,76 90,92 81,114 C77.6,122 76.4,130 76,138 M138,75 C156,80 168,96 170.6,118 C172,130 172,140 171.4,148 M121.6,98 C117.6,108 113,116 108.1,122.8 M144,66.6 C140,69 138,72 137,77",
            Roupa = t =>
            {
                t.Lisa("M-15,-50 L-12,-20 L-19,-18 L-24,-42 Z M14,-50 L11,-20 L19,-18 L24,-42 Z", "#4B5878"); // ombro da camisa
                const string colete = "M-12,-49 C-14,-40 -14.6,-34 -18.6,-30 L-20,2 C-8,6 8,6 20,2 L18.6,-30 C14,-34 13,-40 11,-49 C6,-44 -7,-44 -12,-49 Z";
                t.Forma(colete, "#34363F", 1.8); t.Lisa("M12,-36 C14,-32 16,-31 18.6,-30 L20,2 C16,3.6 12,4.4 9,4.8 C13,-8 14,-22 12,-36 Z", "#22232B");
                t.Linha("M-0.6,-45 L-0.6,-32 M-0.6,-21 L-0.6,4.6", "#17171D", 1.6);
                t.Forma("M-14,-32 L13,-32 L13,-21 L-14,-21 Z", "#202129", 1.3);
                t.Em(new Matrix(Virado ? -1.06 : 1.06, 0, 0, 1.06, Virado ? 10.4 : -11.4, -30.4), () => t.Linha("M0,7 L0,0 L3,0 C5.6,0.4 5.6,3.6 3,4 L0,4 M2.6,4 L5,7 M8,7 L8,0 L11,0 C13.6,0.4 13.6,3.8 11,4.2 L8,4.2 M16,0 L16,7 L18,7 C21.8,6.4 21.8,0.6 18,0 Z", "#E9E6DC", 1.5));
                t.Forma("M-16,-15 L-5,-15 L-5,-4 L-16,-4 Z M4,-15 L15,-15 L15,-4 L4,-4 Z", "#3E414B", 1.4); t.Linha("M-16,-11 L-5,-11 M4,-11 L15,-11", "#17171D", 1.2);
                t.Lisa("M-24,1 L24,1 L24,7 L-24,7 Z", "#5A4030"); t.Linha("M-22,1 L22,1", "#17171D", 1.4); t.Forma("M-3.6,0.4 L2.6,0.4 L2.6,6.4 L-3.6,6.4 Z", "#C9CDD6", 1.1);
            },
            NoBraco = (t, perto) => { t.Lisa("M9,-6 L18,-6 L13,0 Z", "#2C3650"); if (perto) { t.Forma("M5,-3.6 L10.6,-3.6 L10.6,1.6 C9,3.4 6.6,3.4 5,1.6 Z", "#D9B34C", 1); } }, NoAntebraco = (t, perto) => { t.Linha("M12,-6.4 L12,6.4", "#17171D", 1.5); },
            NaCoxa = (t, perto) => { if (perto) { t.Lisa("M6,-8.8 L15,-8.6 L15,2 L6,2 Z", "#2B2A30"); t.Linha("M6,-8.8 L6,8.8 M15,-8.4 L15,8.4", "#17161A", 1.8); } }, NaCanela = (t, perto) => { t.Lisa("M1,-8 L11,-7.6 L6,-1 Z", "#2C3650"); },
            Mania = "mira", Objeto = PistolaAtirando, Arremesso = Faca, Companhia = "Ashley",
            CaraNaMania = Bravo, Humores = new[] { Normal, Sapeca, Fechado, Surpreso }, Falas = new[] { "Onde todo mundo foi? Bingo?", "Erva verde. Não, não é o que você tá pensando.", "Zumbi agora não, cara. Tô no café.", "*ajeita o cabelo*", "Não, valeu, parceiro.", "É isso que ensinam na escola hoje?", "Gosta de montanha-russa? Vai adorar isto.", "Vai comprar o quê, forasteiro?", "Chuva, rua vazia, barulho estranho. Maravilha.", "Primeiro dia de trabalho. Nem me pergunta.", "Tranquilo. Tranquilo demais. Não gostei.", "Esse cabelo dá mais trabalho que zumbi.", "Beleza. Quem deixou essa porta aberta?", "Tô de folga. Mentira. Nunca tô." }, Bronca = "{0}? Sério, cara? Atrás de mim. Vamos sair daí." },

        new Personagem { Nome = "Johnny Silverhand",
            Andar = new Andar { Ritmo = 95, Passo = 19, Levanta = 7, Tronco = 5, Cabeca = 1, Sobe = 3, Ginga = 4, Aceno = 4.5, Bracos = 15 }, // gingado de palco, batendo a cabeça no ritmo
            Olhada = new Rect(-0.9, 0, 1.8, 0.8), Demora = 3.2, // por cima dos óculos, com pouco caso
            Pose = "cruza", Alto = 0.997, Perna = 1, Palpebra = 0.5, Testa = 3.5, Labio = "torta", Corado = 0.35, Grupo = "Cyberpunk 2077", Pele = "#F0C6A4", Iris = "#8A5A34", Cabelo = "#2C2429", SemOrelha = true, Camisa = "#17151A", AteOndeManga = 0, MangaD = "#D3DAE4", AteOndeMangaD = 1, MaoD = "#D3DAE4", Calca = "#4A2D2A", Bota = "#26202A", InicioBota = 1.45, Sapato = "#26202A", Sola = "#121014", Destaque = "#F2D43B", Grosso = 1.06, FormaTronco = TroncoForte,
            Tras = "M124,82 C164,80 188,108 188,142 C188,162 184,178 176,190 L72,190 C64,178 60,164 60,146 C60,110 84,84 124,82 Z",
            TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "124,120 120,150 125,178 119,206", Largura = 24, Atras = true },
                new Mecha { Meio = "108,120 101,150 105,178 96,211", Largura = 24, Atras = true },
                new Mecha { Meio = "140,120 146,150 142,178 151,210", Largura = 24, Atras = true },
                new Mecha { Meio = "94,118 82,150 85,178 75,215", Largura = 23, Atras = true },
                new Mecha { Meio = "154,118 166,150 164,178 177,212", Largura = 23, Atras = true },
                new Mecha { Meio = "82,110 65,146 66,174 52,207", Largura = 20, Atras = true },
                new Mecha { Meio = "166,110 184,146 183,172 199,196", Largura = 20, Atras = true },
                new Mecha { Meio = "152,88 180,118 183,146 183,168 196,188", Largura = 17 },
                new Mecha { Meio = "150,88 173,122 178,146 175,170 183,196", Largura = 14 },
                new Mecha { Meio = "140,88 163,122 169,146 167,172 173,200", Largura = 15 },
                new Mecha { Meio = "129,88 150,122 160,146 159,172 154,203", Largura = 14 },
                new Mecha { Meio = "122,88 141,122 151,144 153,168 145,199", Largura = 11 },
                new Mecha { Meio = "97,88 69,116 63,146 65,174 49,201", Largura = 15 },
                new Mecha { Meio = "100,88 74,122 66,148 68,176 57,206", Largura = 14 },
                new Mecha { Meio = "108,88 84,122 74,146 73,170 69,199", Largura = 12 },
            },
            Franja = "M111,86 C87,83 66,101 62,130 C58,151 62,166 58,181 C56,190 52,197 47,202 C56,201 62,196 66,189 C67,195 65,201 62,206 C70,201 75,193 76,182 C77,170 75,157 79,144 C83,130 93,116 105,106 C109,102 112,98 113,94 C118,104 128,112 138,121 C147,130 151,143 151,156 C151,168 150,179 147,189 C146,194 144,198 141,201 C149,199 155,193 158,186 C159,191 158,197 156,202 C164,195 168,184 169,173 C172,180 173,187 172,194 C180,184 184,171 184,156 C187,148 188,140 187,132 C181,102 158,84 126,83 C121,83 116,84 111,86 Z",
            Sombras = "M66,184 C68,156 74,130 100,108 M154,192 C160,166 158,136 126,102 M174,180 C180,160 176,126 150,100", Luzes = "M76,120 C82,108 92,99 102,95 M130,93 C148,98 162,110 170,126",
            Riscos = "M109,90 C88,94 74,110 68,134 C64,152 67,168 64,182 M110,94 C96,102 82,118 74,140 C71,152 72,164 71,178 M107,88 C86,90 70,106 64,130 M117,90 C134,98 152,112 160,134 C165,152 163,168 158,182 M115,93 C128,104 144,116 152,132 C158,146 157,160 154,176 M121,87 C146,92 165,108 172,132 C176,148 175,162 171,176 M127,85 C155,90 176,108 182,136 M112,88 L118,85",
            NaCabeca = t =>
            {
                const string barba = "M186,140 L156,142 C156,156 153,166 146,172 C139,175 132,174 126,172 C120,169.6 114,169.6 110,172 C105,169.6 99,170.6 95,174 C88,176 81,173 77,166 L58,166 L58,206 L190,206 Z";
                t.Lisa(barba, "#4A3A3C"); t.Dentro(barba, d => { d.Lisa("M97,180 C101,176.6 107,176.4 110.6,178.4 C115,176.6 121,177 125,180 C122,187 100,187.4 97,180 Z", "#DDA184"); d.Lisa("M88,176 C92,180 94,186 95,192 L86,186 Z M133,176 C131,182 129,187 127,192 L140,184 Z", "#80604E"); });
                t.Pincel("M82,178 L86,187 M90,188 L94,194 M100,193 L103,198 M109,192 L110,198 M118,192 L117,198 M126,192 L124,197 M134,186 L131,193 M141,180 L138,188 M148,172 L145,181 M103,172.6 L98,177 M118,172.6 L123,177", "#1F181B", 1.7);
            },
            Roupa = t => { t.Lisa("M-34,-34 C-24,-36 -18,-40 -16,-50 L-9,-50 C-8,-38 7,-38 8,-50 L15,-50 C17,-40 23,-36 34,-34 L34,-70 L-34,-70 Z", "#F0C6A4"); t.Linha("M-22,-34.6 C-18,-38 -16.4,-42 -16,-50 M-9,-50 C-8,-38 7,-38 8,-50 M15,-50 C16,-42 18,-38 22,-34.6", "#0C0A0E", 1.7); t.Lisa("M-9,-50 C-8,-38 7,-38 8,-50 Z", "#F0C6A4");
                Estampa(t); t.Linha("M-6,-49 C-6,-36 4,-36 5,-49", "#C9D2E0", 1.3); t.Forma("M-2.4,-39 L1.6,-39 L1.6,-33.4 L-2.4,-33.4 Z", "#C9D2E0", 1);
                t.Lisa("M-30,1.6 L30,1.6 L30,7 L-30,7 Z", "#3A2A26"); t.Forma("M-4,1 L4,1 L4,7 L-4,7 Z", "#C9D2E0", 1.1); foreach (double x in new[] { -16.0, -11, 9, 14 }) t.Oval(x, 4, 1.1, 1.1, Tela.Cor("#C9D2E0")); },
            NoBraco = (t, perto) =>
            {
                if (!perto) { t.Linha("M4,4.4 C8,6 12,5.6 15,4", Tela.Tom("#F0C6A4", 0.68), 1.2); return; }
                // ombro de metal, placas do bíceps e o lenço vermelho amarrado
                t.Forma("M-5,-6.6 C-1,-8.6 4,-7.4 5,-4 L5,4 C4,7.4 -1,8.6 -5,6.6 Z", "#8C96A6", 1.6); t.Bola(0, 0, 2.6, "#2A2E38", 1); t.Oval(-0.6, -0.6, 0.9, 0.9, Tela.Cor("#C9D2E0"));
                t.Lisa("M5.6,2.4 L9,2.4 L9,5.8 L5.6,5.8 Z", "#F6F9FC"); t.Linha("M7,-6 L7,6", "#4A5160", 1.1);
                t.Forma("M9,-8.6 L16.6,-8 L17,7.6 L9.4,8.2 Z", "#B51F2B", 1.6); t.Linha("M10.6,-7 C12,-2 12,3 11,7.4 M14.6,-7 C13.6,-2 14.6,3 15.6,7", "#6E0D18", 1.2); t.Forma("M12,-7.4 C8,-12 6,-17 8,-21 C10,-18 12,-17 14.6,-17.4 C13.6,-14 14,-10 14.4,-7.4 Z", "#C8303B", 1.5); t.Linha("M10.6,2.6 L13,-3 L15.4,2.6 M11.4,0.8 L14.8,0.8", "#F6F0EC", 1);
            },
            NoAntebraco = (t, perto) =>
            {
                if (!perto) { t.Linha("M12.6,-4.8 L12.6,4.8 M15,-4.6 L15,4.6", "#17151A", 2.2); return; }
                t.Bola(0, 0, 6, "#59616F", 1.6); t.Bola(0, 0, 3.2, "#D3DAE4", 1.1); t.Linha("M-1.6,-1.6 L1.6,1.6", "#2A2E38", 1.1); // cotovelo com parafuso
                t.Lisa("M5.6,-5.4 L15.4,-4.4 L15.4,4.2 L5.6,5.2 Z", "#2A2E38"); // miolo escuro
                t.Linha("M5.6,1.8 L15.4,1.4 M5.6,3.8 L15.4,3.2", "#D8323E", 1.4); // cabos vermelhos
                t.Forma("M4.8,-6.2 L14,-5.2 L15.6,-0.6 L6.6,0.4 Z", "#F6F9FC", 1.5); t.Linha("M8.4,-5.6 L9.6,0 M7,-3.4 L13.4,-3", "#8C96A6", 1); t.Oval(12.4, -1.8, 0.9, 0.9, Tela.Cor("#D8323E"));
                t.Forma("M15.4,-5.2 L18.4,-5 L18.4,5 L15.4,5.2 Z", "#6C7586", 1.4); t.Linha("M20.4,-3 L23,-2.6 M20.4,0 L24,0 M24.6,-4.4 L24.6,3.6 M27.4,-3.6 L27.4,2.4", "#4A5160", 1.1); // punho e juntas dos dedos
            },
            NaCoxa = (t, perto) => { t.Linha("M6,7 C9,5 13,5 17,6.6 M10,-7 L15,-5", "#251412", 1.3); t.Linha("M2,3 L17,2.4", "#7A5049", 1.4); },
            NaCanela = (t, perto) => { t.Linha("M12,-6.6 L12,6.6", "#C9D2E0", 1.4); },
            Oculos = t => { t.Lisa("M77,150 C84,146.6 98,147 104,151 C105,163 99,172 90,172 C81,171 77,162 77,150 Z M118,151 C125,146.6 144,146.6 152,150 C153,164 147,173 135,173 C124,172.6 118,162 118,151 Z", "#B8A83A1E"); t.Lisa("M78,162 C80,168 84,171 90,171.6 C97,171.6 102,166 103.6,160 C95,164 86,165 78,162 Z M119,162 C122,168 127,172 135,172.6 C144,172.6 150,167 152,160 C142,165 130,166 119,162 Z", "#66F2C24A"); t.Linha("M77,150 C84,146.6 98,147 104,151 C105,163 99,172 90,172 C81,171 77,162 77,150 Z M118,151 C125,146.6 144,146.6 152,150 C153,164 147,173 135,173 C124,172.6 118,162 118,151 Z M104,152 C108,149 114,149 118,152 M104,148.4 L118,148.4 M152,150 L162,148", "#17131A", 2.6); t.Linha("M77,150 C84,146.6 98,147 104,151 M118,151 C125,146.6 144,146.6 152,150 M104,148.4 L118,148.4", "#E3B65A", 1.2); t.Linha("M82,155 L88,150.6 M125,157 L132,150.6 M128,161 L137,152", "#B8FFFFFF", 1.8); },
            Mania = "toca", Arremesso = Guitarra, Objeto = Guitarra,
            Efeito = Subindo(3, 168, 128, 62, (t, x, y) => Nota(t, x, y, "#F2D43B")),
            CaraNaMania = Sapeca, Humores = new[] { Sapeca, Normal, Bravo, Sapeca }, Falas = new[] { "Acorda, samurai.", "Temos uma cidade pra queimar.", "Nunca pare de lutar.", "Aumenta isso aí, pô. Tá com medo do vizinho?", "Queimei meia cidade pra provar um ponto. Provei.", "De todas as cabeças, ainda bem que caí na sua.", "Aqui jaz Johnny Silverhand. Só que não.", "Some, perde tudo... a música te acha.", "Arasaka, eu ainda não terminei.", "Qual é, vai ficar me encarando ou vai fazer algo?", "Que saco. Até a área de trabalho tem dono.", "Se liga: ninguém ficou livre lendo os termos.", "Tá mandando bem. Não acostuma.", "Ô, mané. Levanta e estica essa coluna." }, Bronca = "Qual é, samurai. {0}? Tão te fazendo de otário." },

        new Personagem { Nome = "Harry Potter",
            Andar = new Andar { Ritmo = 118, Passo = 15, Levanta = 10, Tronco = -9, Cabeca = 5, Sobe = 3.2 }, // apressado, o corpo chega antes dos pés
            Olhada = new Rect(-1, -0.9, 2, 1.6), Demora = 1.6, // inquieto, para todo lado
            Pose = "junta", Largo = 0.9, Alto = 0.912, Perna = 0.827, OlhoAlto = 1.12, Testa = -3, Labio = "timida", Corado = 1.1, Grupo = "Harry Potter", Iris = "#4FA35C", Cabelo = "#2E272B", Camisa = "#8A8F9C", Manga = "#26232B", BocaManga = 18, Calca = "#4A4C58", Sapato = "#26232B", Sola = "#121014", Destaque = "#A3263A",
            FormaTronco = "M-10,-48 C-16,-46.6 -19,-42 -20,-35 C-22,-20 -25,-2 -27,17 C-14,21 14,21 27,17 C25,-2 22,-20 19.6,-35 C18.4,-42 16,-46.6 9,-48 C6,-43.4 -6,-43.4 -10,-48 Z",
            Tras = "M128,84 C166,82 188,108 189,140 C190,151 192,159 196,165 C191,166 187,165 183,163 C183,171 181,178 177,184 C173,181 171,178 169,174 C166,180 161,184 155,187 L148,170 L140,110 Z", RiscosTras = "M182,130 C186,148 186,160 190,168 M174,148 C178,164 178,174 177,182",
            Franja = "M116,87 C113,84 111,81 110,77 C104,79 99,83 96,88 C88,88 78,94 71,103 C68,103 65,103 62,102 C63,106 64,109 66,112 C61,121 59,131 60,142 C61,149 62,155 65,161 C66,152 69,143 74,135 C73,142 74,149 77,155 C80,145 85,136 92,129 C91,136 92,143 96,149 C99,139 104,131 110,124 C110,131 113,139 118,145 C119,136 123,128 129,121 C132,131 138,140 146,147 C146,139 146,132 143,124 C150,132 154,142 155,153 C156,162 155,170 151,178 C159,172 164,164 166,155 C168,148 173,143 179,142 C183,142 187,144 189,148 C191,144 193,140 195,137 C194,133 193,129 191,125 C194,125 197,126 201,128 C199,119 194,111 187,105 C188,102 191,99 194,97 C187,94 179,93 172,93 C168,89 163,86 158,84 C158,80 157,77 155,74 C150,76 146,78 143,81 C135,79 125,81 116,87 Z",
            Sombras = "M80,146 C82,128 96,112 114,104 M150,160 C158,138 152,116 138,102 M184,138 C182,120 172,106 158,98", Luzes = "M84,106 C92,97 102,93 112,93 M146,92 C160,96 172,106 178,118",
            Riscos = "M117,91 C98,96 80,112 72,132 M118,94 C104,102 90,116 84,132 M120,95 C112,106 104,118 100,132 M123,95 C120,106 117,118 118,130 M127,94 C132,106 138,118 144,130 M130,92 C144,102 154,118 159,140 M134,90 C154,96 168,112 174,134 M140,88 C162,92 180,108 187,132 M96,88 C102,90 108,92 113,92 M82,96 C92,94 102,93 112,92 M168,88 C160,88 150,88 142,89 M183,95 C172,92 160,90 148,90",
            NaCabeca = t => { t.Linha("M127,128 L123.6,133.6 L128,134.6 L124.6,140.6", "#B0402F", 1.9); },
            Oculos = t => { t.Linha("M76,158 C76,148 83,143 90,143 C97,143 104,148 104,158 C104,168 97,173.6 90,173.6 C83,173.6 76,168 76,158 Z M118,158 C118,147 126,142 135,142 C144,142 152,147 152,158 C152,168.6 144,174.6 135,174.6 C126,174.6 118,168.6 118,158 Z M104,156 C108,152.6 114,152.6 118,156 M152,155 L164,152", "#17131A", 2.4); t.Linha("M81,152 L87,146.6 M124,152 L131,146", "#C8FFFFFF", 1.8); },
            Roupa = t =>
            {
                t.Lisa("M-9,-50 L7,-50 L-1,-32 Z", "#FFFFFF"); t.Forma("M-3.4,-42 L1.6,-42 L2.6,-30 L-1,-26 L-4.4,-30 Z", "#A3263A", 1.2); t.Linha("M-4,-38 L2,-34 M-4.4,-33 L2.4,-29", "#E8B23C", 1.6); t.Linha("M-9,-47 L-1,-27 L7,-47", "#5C616E", 1.8); t.Linha("M-9,-14 L7,-14 M-9,-8 L7,-8 M-9,-2 L7,-2", "#6E7380", 1.2); t.Linha("M-11,1 L9,1", "#A3263A", 2.4); t.Linha("M-11,3.6 L9,3.6", "#E8B23C", 1.4);
                // capa aberta, com forro vermelho
                t.Lisa("M-34,-52 L-10,-49 C-12,-30 -13,-6 -14,22 L-34,22 Z M34,-52 L8,-49 C10,-30 11,-6 12,22 L34,22 Z", "#26232B"); t.Lisa("M-10,-49 C-12,-30 -13,-6 -14,22 L-18,22 C-17,-6 -15.6,-28 -14,-48 Z M8,-49 C10,-30 11,-6 12,22 L16,22 C15,-6 13.6,-28 12,-48 Z", "#A3263A"); t.Linha("M-10,-49 C-12,-30 -13,-6 -14,22 M8,-49 C10,-30 11,-6 12,22 M-14,-48 C-15.6,-28 -17,-6 -18,22 M12,-48 C13.6,-28 15,-6 16,22", "#0E0C11", 1.4);
                t.Forma("M12,-34 L19,-34 L19,-28 C18,-25 15.6,-24 15.6,-24 C15.6,-24 13,-25 12,-28 Z", "#A3263A", 1.1); t.Lisa("M15.6,-33.4 L18.4,-33.4 L18.4,-28 L15.6,-25 Z", "#E8B23C");
                // cachecol da Grifinória
                t.Forma("M-13,-51 C-4,-46 4,-46 12,-51 C17,-48 17,-42 13,-39.6 C4,-35.6 -5,-35.6 -14,-39.6 C-18,-42 -18,-48 -13,-51 Z", "#B02A3E", 1.7); t.Linha("M-10,-48 L-11,-39.4 M-4,-46.6 L-4,-37.4 M3,-46.6 L3,-37.4 M9,-48.4 L10,-39", "#E8B23C", 2.6);
                const string ponta = "M-13,-41 L-4,-38 L-6,-10 L-16,-12 Z"; t.Lisa(ponta, "#B02A3E"); t.Dentro(ponta, d => d.Linha("M-18,-32 L-2,-29 M-18,-24 L-2,-21 M-18,-16 L-2,-13", "#E8B23C", 3.2)); t.Contorno(Tela.Ler(ponta), 1.7); t.Linha("M-15,-12 L-16,-7 M-12,-11.4 L-13,-6 M-9,-11 L-9.6,-5.6 M-6.6,-10.4 L-7,-5", "#E8B23C", 1.5);
            },
            NaCoxa = (t, perto) => { t.Linha("M4,1 L19,0.6", "#34353F", 1.2); }, NaCanela = (t, perto) => { t.Linha("M2,0.6 L15,0", "#34353F", 1.2); },
            Mania = "aponta", Voo = "vassoura", NoVoo = Vassoura, Raio = "#FF8A5C", Objeto = Varinha,
            Efeito = (t, s) => { for (int i = 0; i < 7; i++) { double f = (s * 0.8 + i / 7.0) % 1, a = i * 2.4; Estrela(t, 50 - f * 22 + Math.Cos(a) * f * 26, 200 + Math.Sin(a) * f * 34, 6.5 * (1 - f) + 1.5, i % 2 == 0 ? "#FFD45E" : "#FF9A6A"); } },
            CaraNaMania = Encantado, Humores = new[] { Normal, Surpreso, Feliz, Sapeca }, Falas = new[] { "Wingardium leviosa!", "Juro solenemente não fazer nada de bom.", "Malfoy...", "Lumos!", "Eu NÃO pus o meu nome no cálice!", "Putz. Era pra hoje? O Rony disse que era pra sexta.", "Eu não procuro confusão. Ela me acha.", "Eu sou o Escolhido. ...Brincadeira.", "Malfeito feito.", "Caramba, isso aqui não tem nem vassoura?", "Não fui eu. Tá, fui. Mas não foi de propósito.", "Ai, a cicatriz... Ah, não. É só sono.", "Tenho prova de Poções. Finge que não me viu.", "Alguém viu meus óculos? ...Tão na minha cara, né?" }, Bronca = "{0}? Putz, a Hermione vai matar a gente. Expelliarmus!" },

        new Personagem { Nome = "Meliodas",
            Andar = new Andar { Passo = 14, Levanta = 13, Tronco = 4, Cabeca = 4, Sobe = 5.5, Ginga = 2, Aceno = 2.5 }, // saltitante, com as mãos na nuca
            Olhada = new Rect(-0.7, -0.9, 1.4, 0.6), Demora = 4, // distraído, nas nuvens
            Pose = "nuca", Largo = 0.94, Alto = 0.798, Perna = 0.581, OlhoAlto = 1.2, Testa = -1, Labio = "gato", Corado = 1.1, Grupo = "Os Sete Pecados Capitais", Iris = "#2F9270", Cabelo = "#F2D34F", Pelo = "#B8902A", Camisa = "#F7F5F0", Manga = "#F7F5F0", AteOndeManga = 0.6, BocaManga = 13, Calca = "#F2EFE8", AteOndeCalca = 0.8, BocaCalca = 15.4, Bota = null, Sapato = "#3A3238", Sola = "#1C171B", Destaque = "#F07A35",
            // Traçado sobre a referência, com as duas antenas no alto.
            Tras = "M150,90 C180,98 194,126 190,152 C188,166 184,176 178,182 C172,178 168,172 166,166 L148,160 L142,120 Z",
            Franja = "M57,69 C52,75 52,84 58,88 C62,90 66,89.6 70,88 C59,94 50,106 49,122 C52,113 57,106 63,101 C57,109 55,118 55,127 C52,130 48,132 44,133 C49,136 55,136.6 60,136 C57,142 57,148 58,151 C56,153.6 54,155 51,156 C54,158 57,158.4 59,158 C60,160 61,162 62,164 C63,161 64,159 65,157 C67,160 69,161 71,160 C67,168 65,176 65,185 C70,178 75,171 77,162 C75,148 79,136 85,127 C90,121 94,116 98,112 C96,128 101,142 108,151 C110,155 112,158 115,160 C111,150 112,134 117,118 C117,128 119,136 123,143 C125,136 126,128 126,120 C128,131 133,139 141,146 C146,149 151,152 155,155 C153,166 152,178 153,189 C158,182 161,174 163,165 C164,157 168,151 174,150 C179,152 181,158 178,166 C175,172 172,177 169,181 C171,186 173,189 177,191 C177,185 178,179 181,174 C182,178 184,181 187,182 C185,178 185,174 185,170 C189,173 194,174.6 200,174 C195,170 192,165 190,160 C194,161 198,161 202,160 C196,157 192,151 190,146 C197,147 204,146 211,143 C205,143 199,140 196,135 C197,118 194,100 183,87 C176,80 168,75 160,72 C156,67 150,63 143,62 C146,55 151,48 157,46 C164,45 171,50 177,57 C168,52 159,52 153,55 C147,58 144,62 142,68 C140,72 140,74 140,76 C140,60 136,50 128,43 C116,34 92,36 81,57 C90,50 103,47 114,48 C125,50 133,55 138,62 C126,59 110,60 98,66 C88,71 78,80 67,79 C60,79 57,75 57,69 Z",
            Sombras = "M146,92 C158,99 165,112 167,130 M121,92 C112,100 108,114 107,130 M72,150 C72,138 77,126 84,117", Luzes = "M96,86 C101,82 106,80 112,79 M126,98 C131,95 136,94 141,94 M170,92 C175,97 179,103 181,109",
            Riscos = "M122,81 C108,84 100,92 99,106 C99,118 103,129 109,136 M145,90 C158,97 166,112 167,131 C171,137 175,139 181,139 M127,118 C130,128 134,136 141,141 M156,136 C158,144 162,150 168,154 M184,140 C188,150 192,156 197,160 M88,98 C79,105 74,112 71,120",
            Costas = t => t.Em(42, -32, -36, 1.04, () => EspadaDragao(t, true)),
            Roupa = t =>
            {
                t.Lisa("M-34,-36 L-15,-47 C-10,-38 -8,-28 -8,-14 L-10,1 L-34,3 Z M34,-36 L14,-47 C9,-38 7,-28 7,-14 L9,1 L34,3 Z", "#28343E"); t.Linha("M-15,-47 C-10,-38 -8,-28 -8,-14 L-10,1 M14,-47 C9,-38 7,-28 7,-14 L9,1 M-22,2.4 L-10,1 M22,2.4 L9,1", "#0E0C11", 1.6); t.Linha("M-18,-40 C-17,-28 -17,-14 -18,-2 M17,-40 C16,-28 16,-14 17,-2", "#465A68", 1.2);
                t.Forma("M-4,-41 L3,-41 L1.4,-35 L4,-16 L-0.6,-9.6 L-5,-16 L-2.4,-35 Z", "#B23A46", 1.5); t.Linha("M-2.4,-35 L1.4,-35 M-3.6,-26 L2,-22", "#6A1A26", 1.2);
                t.Forma("M-10,-49 C-12,-46 -13,-42 -12.6,-37 L-2,-40.4 C-5,-43 -8,-46 -10,-49 Z M8,-49 C10,-46 12,-42 11.6,-37 L1,-40.4 C4,-43 6,-46 8,-49 Z", "#FFFFFF", 1.5);
                foreach (double y in new[] { -11.0, -4 }) { t.Bola(-13, y, 1.5, "#E8B23C", 0.8); t.Bola(12, y, 1.5, "#E8B23C", 0.8); }
                t.Lisa("M-30,2 L30,2 L30,6.4 L-30,6.4 Z", "#7A4A2E"); t.Linha("M-30,2 L30,2", "#2A1712", 1.4); t.Forma("M-5,1.4 L3,1.4 L3,7 L-5,7 Z", "#E8B23C", 1.1);
                t.Linha("M-19,-46 L16,-4", "#2A1712", 4.6); t.Linha("M-19,-46 L16,-4", "#8C5634", 2.8); t.Forma("M-8.6,-31.4 L-4.6,-34.6 L-1.4,-31 L-5.4,-27.6 Z", "#E8B23C", 1.1); // correia da espada
            },
            NoAntebraco = (t, perto) => { t.Linha("M12.6,-4.6 L12.6,4.6", "#28343E", 2.6); },
            NaCanela = (t, perto) => { t.Linha("M10,-7.6 L10,7.6", "#BDB6A6", 1.3); }, NaCoxa = (t, perto) => { t.Linha("M12,7 C14,5 17,5 19,6.6 M13,-7 L17,-5", "#BDB6A6", 1.3); },
            Mania = "bebe", Volta = true, Arremesso = (t, s) => t.Em(-14, 0, 0, 0.9, () => EspadaDragao(t, false)), Objeto = Caneca,
            CaraNaMania = Encantado, Humores = new[] { Normal, Sapeca, Feliz, Sapeca }, Falas = new[] { "Opa! Chega mais, a mesa boa tá vaga!", "Hawk, os restos!", "Minha comida é péssima, né?", "A Elizabeth elogiou a sopa. Ela mente tão mal, hehe.", "Eu sou o Pecado da Ira. E você?", "FULL COUNTER! ...Força do hábito.", "Ninguém engana o próprio coração.", "Bebida boa, comida ruim. É a casa!", "Três mil anos, e é sempre ela. A Elizabeth. Hehe.", "Fiz sopa! Volta aqui. Ei! Volta aqui!", "Ô, freguês, essa cara é fome ou é boleto?", "Prometi pra Elizabeth que eu volto. Eu sempre volto.", "Hawk, prova isso. ...Hawk? Cadê o Hawk?", "Fica por conta da casa. A casa é minha, hehe." }, Bronca = "Opa, opa! {0} só depois da saideira, freguês!" },

        new Personagem { Nome = "Satoru Gojo",
            Andar = new Andar { Ritmo = 88, Passo = 21, Levanta = 6, Tronco = 6, Cabeca = 4, Sobe = 2, Ginga = 3, Aceno = 1 }, // folgado, passo longo e mão no bolso
            Olhada = new Rect(-1, -0.6, 2, 0.6), Demora = 4.5, // sem pressa; já viu tudo
            Pose = "bolso", Largo = 1.12, Alto = 0.969, Perna = 1.13, Grosso = 1.11, OlhoAlto = 1.08, Labio = "torta", Corado = 0.7, Grupo = "Jujutsu Kaisen", Iris = "#3F9FE8", TomSombra = "#C9C6E0", Cabelo = "#F2F4FC", Camisa = "#232A4C", Manga = "#232A4C", BocaManga = 15, Calca = "#232A4C", BocaCalca = 15, Sapato = "#2A2A33", Sola = "#6E7080", Destaque = "#6A7BFF",
            Tras = "M138,90 C168,92 187,114 187,138 C187,150 182,160 176,164 L160,160 L146,120 Z", RiscosTras = "M178,126 C182,138 182,148 178,156",
            Franja = "M52,137.4 C55,133 58,130 61,128 C56,120 51,110 47,100 C52,101 57,103 61,105 C61,99 61,94 62.4,89.6 C64,92 66,94 67,97 C70,84 76,73 84.4,64.6 C85,70 85,75 84.4,80 C98,64 118,54 140,49 C138,55 136,61 135.4,66 C139,63 143,61 148.4,60 C146,62 144.6,64 143.6,66.4 C158,62.6 176,62.4 193.6,65 C190,73 186,80 181,86 C193,89 204,94 213,100.4 C206,103.4 199,107.6 193.6,113 C201,118 207,124.6 211,132 C204,132.4 198,134 192,137 C194,141 196,146 197,151 C194.6,150 193,149 191,148 C192,151 193,155 193,158.4 C187,157 182,154 178,149 C177,146 175,143 172,141 C171,143 170.6,145 170,147 C166,142 161,138.6 156,136.6 C154,138 152,139.6 151,141.6 C130,139.6 106,139.4 86,140.4 C79,141 73,142.4 67,144 C66,140 64,137.6 61,136.4 C58,136 55,136.4 52,137.4 Z",
            Sombras = "M88,121 C90,130 94,136 100,140 M121,124 C121,113 129,104 140,98 M196,116 C186,111 178,112 170,117 M196,144 C184,134 172,134 160,139 M58,126 C62,120 68,116 74,120 M184,88 C176,92 170,96 166,101", Luzes = "M80,101 L83,92 M89,103 L91,97 M166,112 L171,109",
            Riscos = "M84.4,80 C76,88 71,98 71,112 M135.4,66 C122,72 106,82 98,92 M130,52 C118,60 108,70 103,82 M181,86 C174,90 169,94 165,98 M193.6,113 C186,110 180,111 174,114 M61,105 C65,108 69,111 71,114 M88,117 C90,126 94,133 100,139 M118,122 C119,111 127,102 140,96 M106,111 C101,118 99,128 101,138 M176,95 C172,104 160,108 146,113 M150,137 C152,130 156,126 160,127 C166,131 169,138 170,146 M143.6,66.4 C137,70 131,76 128,82",
            FranjaSolta = "M54,157 C52,153 52,150 53,146.6 C52,148 51,149 50,150 C49.6,144 51.6,138 56,133 C51,135 45.6,135.4 40,134.4 C48,131 56,126 61,119 C54,117.6 47,115.4 41,112.4 C52,112 63,107 70,100 C62,94 56,87 53,79 C60,84 66,86.6 73,86 C78,79 80.6,71 81,63 C85,70 92,75 100,77 C106,77.6 113,77 119,75 C115,69 113.4,61 114,54 C119,62 128,69 140,71 C144,69 146.6,66 148,63 C148.4,70 152,76 158,79.6 C166,81.4 174,83 182,86 C177,88.4 172.6,89.4 168,89 C174,99 188,108 203,113.6 C197.6,116 192,117.6 187,118 C191,124 197,129 203,132 C199,134 194.6,135 190,135 C191.6,139.6 194.6,143.4 198,146 C194.6,148 191.6,148.6 188,148 C189.6,151 190,155 189.6,158 C187.6,160.6 185,162.6 182,163.6 C180,155 177,146 173,138 C171,147 167,155 160,162 C156,155 153.6,147 153,138 C152,144 150,150 147,154 C144,148 141.6,142 140,135 C139,138.6 137.6,141 135.6,143 C133,135 130.6,126 129,117 C126.6,128 122,141 115,151 C111.6,146 109.6,140 108.6,134 C107.6,139 106,143 103.6,146.4 C99,139 96,130 94.6,121 C93,129 90,136.6 86.4,142 C85,138.6 84,135 83.6,131 C81.6,140 78,149 72.6,156 C71,152 70,148 69.6,144 C67,150 61,155 54,157 Z",
            RiscosSoltos = "M94.6,121 C95,113 97,106 101,100 M129,117 C128,108 126,101 122,95 M153,138 C154,124 150,110 143,100 M173,138 C173,124 168,112 160,102 M83.6,131 C83,120 86,110 91,102 M69.6,144 C68,132 70,120 75,111 M108.6,134 C107,124 108,115 111,108 M140,135 C141,124 139,114 135,106 M119,75 C122,79 124,83 125,87 M73,86 C75,89 77,92 80,94 M158,79.6 C156,82 155,85 155,88 M187,118 C183,117 179,117 176,118 M168,89 C165,89 162,90 160,92 M61,119 C64,118 67,116 69,114",
            FormaTronco = "M-10,-49 C-16,-48 -19.6,-44 -20.4,-37 L-21,-18 L-22.6,2 C-12,5.4 11,5.4 22.6,2 L21,-18 L20,-37 C19,-44 15.6,-48 9,-49 C4,-46 -5,-46 -10,-49 Z",
            Roupa = t =>
            {
                t.Lisa("M-20,-35 L-6,-34 L10,-38 L1,-29 L-8,-31 Z M-21,-20 L-14.6,-27 L-16,-17 L-22,-8 Z M-23,3 L-9,-10 L-12,-2 L2,-6 L-3,6 Z M12,-24 L7,-15 L13,-18 Z", "#161A33"); // dobras: recortes secos, sem degradê
                t.Lisa("M-19,-42 L-10,-39 L-18.6,-31 Z M-4,-11 L8,-16.6 C6,-11.6 1,-9.4 -4,-11 Z M-19.6,-26 L-18,-14 L-20.6,-9 Z", "#43528C");
                t.Linha("M9,-40 C9.6,-28 7,-10 4,6", "#0B0D1C", 1.7);
                t.Forma("M-12,-57 L11,-57 L14.4,-41 C5,-36 -8,-36 -15.6,-40.4 Z", "#2B335B", 1.8);
                t.Lisa("M-12,-46 L-4,-42 L12,-45 L14,-41 C5,-36.6 -8,-36.6 -15,-40.4 Z", "#1A1F3C"); t.Linha("M-7,-54 L-6.6,-37.6", "#0B0D1C", 1.3);
                t.Bola(3.6, -33, 2.8, "#E0B04A", 1.2); t.Linha("M2.4,-34.4 L4,-34.8", "#FFF0B8", 1.2);
            },
            NoBraco = (t, perto) => { t.Lisa("M2,3 L12,4.8 L5,-1 Z", "#43528C"); t.Lisa("M9,-5.6 L19,-6 L14,-0.6 Z", "#161A33"); }, NoAntebraco = (t, perto) => { t.Lisa("M2,-5.6 L9,-5.4 L5,0.6 Z", "#161A33"); t.Lisa("M5,5.6 L12,3.4 L13,6 Z", "#43528C"); },
            NaCoxa = (t, perto) => { t.Lisa("M4,-7.4 L17,-7 L9,-1 Z", "#161A33"); }, NaCanela = (t, perto) => { t.Lisa("M1,6.6 L12,6.4 L4,2.6 Z", "#43528C"); t.Lisa("M8,-6.8 L17,-6.6 L12,0 Z", "#161A33"); },
            Olhar = (t, e) =>
            {
                Personagem eu = Array.Find(Todos, p => p.Nome == "Satoru Gojo");
                eu.Bochechas(t, e);
                if (t.Camada == 0 && (e == Bravo || e == Encantado)) { t.Brilho(91, 157, 20, "#5FD0FF", 0.6); t.Brilho(134, 157, 22, "#5FD0FF", 0.6); }
                int olho = e == Bravo || e == Sapeca ? Normal : e; // a venda é desenhada pelo Boneco, por cima
                eu.Olho(t, 91, 157, 0.8, true, olho); eu.Olho(t, 134, 157, 1, false, olho);
                eu.Boca(t, 110, 182, e == Bravo ? Sapeca : e);
            },
            Mania = "ergue", Voo = "flutua", Arremesso = (t, s) => { t.Brilho(0, 0, 40, "#A46BFF"); t.Brilho(0, 0, 20, "#FFFFFF"); foreach (int i in new[] { 0, 1 }) { double a = i * Math.PI; t.Brilho(Math.Cos(a) * 22, Math.Sin(a) * 9, 13, i == 0 ? "#5F8BFF" : "#FF5C6E"); } },
            Objeto = (t, s) => { double r = 12 + Math.Sin(s * 5) * 2; t.Brilho(0, -20, r * 2.2, "#A46BFF"); t.Brilho(0, -20, r, "#FFFFFF"); foreach (int i in new[] { 0, 1 }) { double a = s * 6 + i * Math.PI; t.Brilho(Math.Cos(a) * 18, -20 + Math.Sin(a) * 8, 8, i == 0 ? "#5F8BFF" : "#FF5C6E"); } },
            CaraNaMania = Encantado, Humores = new[] { Normal, Sapeca, Feliz, Sapeca }, Falas = new[] { "Relaxa. Eu sou o mais forte.", "Tem um docinho aí? Pro seu professor favorito?", "Expansão de domínio: estudo infinito.", "Yowai mo~", "Se eu perderia? Nah. Eu venceria.", "Calma, gente. Eu cheguei. Pode aplaudir.", "Entre o céu e a terra, só eu.", "Atrasado, não. Fui comprar doce.", "Ninguém tira a juventude de um jovem.", "Relaxaaa. Se der ruim, eu tô aqui.", "Ai, ai... ser lindo assim cansa, viu?", "Hoje a aula é: me traz um doce. Valendo nota.", "Suave. Nem precisei tirar a mão do bolso.", "Tadinho do problema. Escolheu o dia errado." }, Bronca = "{0}? Ai, tadinho. Eu espero mais de aluno meu." },

        new Personagem { Nome = "Mahito",
            Andar = new Andar { Ritmo = 86, Levanta = 8, Tronco = -2, Cabeca = 6, Sobe = 3, Ginga = 7, Mole = 0.9, Bracos = 15 }, // mole: a cabeça e os braços chegam depois
            Olhada = new Rect(-0.25, -0.2, 0.5, 0.4), Demora = 6, // encara você, parado por tempo demais
            Pose = "tomba", Alto = 0.988, Perna = 0.986, Palpebra = 0.5, OlhoCai = -5, SobrancelhaPerto = 5, Labio = "deboche", Corado = 0.5, Grupo = "Jujutsu Kaisen", Pele = "#FBE3C8", Iris = "#2F5AA6", IrisLonge = "#6F8F9C", Cabelo = "#93AAB3", Pelo = "#7F98A2", Camisa = "#1F1E24", Manga = "#1F1E24", AteOndeManga = 0.76, BocaManga = 23, AteOndeMangaD = 0, Calca = "#1F1E24", BocaCalca = 15, Sapato = "#F4F6F8", Sola = "#93AAB3", Destaque = "#7FA8C9", FormaTronco = TroncoLargo,
            Tras = "M124,82 C164,80 188,108 189,144 C189,160 184,170 176,178 L72,178 C64,170 60,160 61,146 C62,108 86,84 124,82 Z",
           
            TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "166,112 188,146 190,180 173,217", Largura = 19, Atras = true, Peso = 1.2, Puxa = true, Ponta = t => Amarrada(t, new Matrix(1, 0, 0, 1, 173, 217)) },
                new Mecha { Meio = "174,118 194,152 197,186 179,217", Largura = 15, Atras = true, Junto = true },
                new Mecha { Meio = "156,116 172,148 178,184 168,215", Largura = 16, Atras = true, Junto = true },
                new Mecha { Meio = "86,112 66,148 66,186 83,226", Largura = 19, Atras = true, Peso = 1.2, Ponta = t => Amarrada(t, new Matrix(-1, 0.06, 0, 1, 83, 226)) },
                new Mecha { Meio = "76,118 57,154 57,190 78,224", Largura = 14, Atras = true, Junto = true },
                new Mecha { Meio = "96,116 77,150 79,190 87,224", Largura = 16, Atras = true, Junto = true },
                new Mecha { Meio = "144,88 175,112 185,130 189,150", Largura = 16, Testa = true, Firme = 3 },
                new Mecha { Meio = "143,88 164,122 168,148 163,174 150,202", Largura = 15 },
                new Mecha { Meio = "134,88 151,122 157,146 155,170 147,196", Largura = 12 },
                new Mecha { Meio = "102,88 74,112 64,136 66,167", Largura = 12, Testa = true, Firme = 3 },
                new Mecha { Meio = "100,88 82,114 76,134 74,155", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "104,88 90,114 87,134 88,153", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "109,88 100,114 100,134 107,151", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "97,88 76,114 70,136 69,160", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "107,88 95,112 93,128 97,143", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "115,88 108,114 108,138 112,161", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "119,88 116,116 117,140 120,166", Largura = 7, Testa = true, Firme = 3 },
                new Mecha { Meio = "125,88 126,110 126,126 127,142", Largura = 7, Testa = true, Firme = 3 },
            },
            Franja = "M117,82 C124,79.6 134,79 142,80.6 C164,84 182,100 188,124 C190,133 190.6,142 190,150 C189,145 186,142.6 182,142.6 C176,142.6 172,146 171.6,152 C171,162 170,170 167,178 C163,188 158,195 149,203 C151,197 152,193 152,189 L146,198 C150,184 151,167 149,150 C148,138 147,129 145,121 C142,113 138,107.6 133,103.6 C133,117 131,129 127,141 L127.6,126 C126,141 124,153 120,166 C118,154 116.6,143 116,133 C115,143 114,152 112,161 C109,150 107,139 106.6,129 C106,137 106,144 107,151 C103,141 100.6,132 100,123 C97,133 93,143 87.6,153 C88.6,143 89,134 88.6,126 C83,135 78,144 74.6,155 C74,146 74,139 75,132 C70,143 67.6,155 67,168 C61.6,155 59.6,143 61,132 C64,108 82,87 104,82.6 C109,81.4 113,81.4 117,82 Z",
            Sombras = "M64,150 C66,128 80,108 100,96 M156,188 C164,160 160,126 142,98 M184,134 C180,116 168,100 152,90", Luzes = null,
            Riscos = "M103,90 C108,87 113,85.6 118,85.6 M107,96 C111,91.6 116,89 120,88 M124,88 C127,90 129,93 130,97 M128,86 C134,87.4 139,90 143,94 M80,118 C74,128 70,138 68.6,150 M92,112 C84,120 79,128 76,138 M103,110 C97,117 92,125 89,134 M110,112 C107,119 106,126 106.6,134 M121,110 C118,118 116.6,126 117,136 M128,112 C128,121 127,130 124,140 M148,112 C155,126 158,142 157.6,160 C157,170 155,180 152,189 M154,108 C162,122 166,138 165,156 C164,168 161,178 157,187 M166,106 C173,116 177,126 178,137 M178,112 C183,122 185,130 185.6,138",
            NaCabeca = t => { t.Linha("M68,169 C84,173 96,171 108,166.6 C114,165.4 120,167 128,170 C140,172 156,171 172,168 M83,170.6 C83,180 85,189 90,196.6 M79.6,178 L87,177 M81,185 L88.4,183.4 M96,168 L97,174.6 M100.6,166.6 L101.6,173 M138,168.6 L137.6,175 M142.6,168.6 L142.6,175", "#B08D70", 1.6); },
            Roupa = t =>
            {
                t.Lisa("M-10,-50 C-7,-41 6,-41 9,-50 Z", "#FBE3C8"); t.Linha("M-10,-48 C-6,-41.4 5,-41.4 9,-48", "#0B0A0E", 1.6);
                foreach (double y in new[] { -34.0, -21.6, -9.4 }) t.Linha(G("M-14.6,{0} L-9,{1} M-5,{1} L1,{1} M5,{1} L10.6,{0} M-7.4,{2} L-7.6,{3} M3,{2} L3.2,{3}", y, y + 0.6, y + 3.4, y + 8.6), "#5C5A66", 1.5);
                t.Linha("M-17,-2 C-16,1 -16,3 -16.6,5 M-4,0 C-3,3 -3,5 -3.6,6 M13,-2 C14,1 14,4 13,6", "#45434E", 1.3);
            },
            NoBraco = (t, perto) =>
            {
                if (!perto) { t.Linha("M12,6 C15,3.4 17,3.4 19,5 M13,-5 L18,-2.4", "#45434E", 1.4); return; }
                // a manga tem dois cortes, e a pele costurada aparece entre as faixas
                t.Forma("M-5,-7 C-2,-8.4 1,-8 2.6,-7 L3.4,7 C0,8.4 -3,8 -5,6.6 Z", "#1F1E24", 1.8); t.Forma("M7.4,-7.4 L12.4,-7.6 L12.8,8 L7.8,8 Z", "#1F1E24", 1.7); t.Forma("M16.4,-7 L21,-6.8 L21.4,8 L16.8,8.2 Z", "#1F1E24", 1.7);
                t.Linha("M5.2,-3.6 L5.2,3.4 M4,-1 L6.4,-1 M4,1.8 L6.4,1.8 M14.6,-4.6 L14.6,4.4 M13.2,-2 L16,-2 M13.2,1.6 L16,1.6", "#B08D70", 1.2);
            },
            NoAntebraco = (t, perto) => { t.Linha("M10.6,-4.6 C11.6,-1.6 11.6,1.6 10.6,4.6 M9,-2 L13,-2.2 M9,1.6 L13,1.4", "#B08D70", 1.2); },
            NaCoxa = (t, perto) => { t.Linha("M5,3 C9,2 13,2 17,3 M14,7.4 C16,5 18,5 19.6,6.4", "#45434E", 1.3); }, NaCanela = (t, perto) => { t.Linha("M3,-1 L14,-1 M12,6.6 L15,4", "#45434E", 1.3); },
            Mania = "ergue", Objeto = MaoGrande, Arremesso = Alma,
            CaraNaMania = Sapeca, Humores = new[] { Normal, Sapeca, Feliz, Fechado }, Falas = new[] { "Quer ver sua alma?", "Que tééédio. Vamos brincar? Vai, vai, vai!", "Hehehe.", "Ué, você respira o tempo TODO? Não cansa?", "A alma vem antes do corpo, sabia?", "Sou uma maldição. Prazer!", "Você é eu, e eu sou você!", "Nasci da raiva das pessoas. E você?", "Toda alma tem uma forma. Mostra a sua?", "Hmmm? Esse seu joelho dobra só pra um lado?", "Que fofo! Você faz careta quando pensa.", "Hoje acordei com três cotovelos. Curti.", "Aaah, deixa eu ver por dentro. Só um tiquinho!", "Tô entediado. Isso costuma dar problema, hihi." }, Bronca = "Aaah, {0}? Ué, e eu? Brinca comigo, vai!" },

        new Personagem { Nome = "Sam",
            Andar = new Andar { Ritmo = 80, Passo = 12, Levanta = 7, Tronco = 0, Cabeca = -1, Sobe = 2, Ginga = 1.5, Aceno = 1, Bracos = 8 }, // leve, passo curto, sem pressa
            Olhada = new Rect(-0.8, -0.3, 1.6, 1), Demora = 3, // calma, repara nos detalhes
            Pose = "abraca", Largo = 0.95, Alto = 0.921, Palpebra = 0.08, OlhoCai = 5, Testa = -2.5, Labio = "doce", Corado = 1.2, Grupo = "Antes Que Eu Vá", Mulher = true, Iris = "#9A6236", Cabelo = "#A8764E", Pelo = "#6E4428", SemOrelha = false, Camisa = "#7DB2DA", Manga = "#2E2A35", BocaManga = 13, Calca = "#3A3542", Sapato = "#2E2A35", Sola = "#17141C", Destaque = "#E8506A", FormaTronco = TroncoVestido,
            // Pela foto: cabelo preso baixo com fios soltos, vestido azul estampado, gola clara e casaco preto. A rosa fica no casaco.
            Tras = "M124,80 C166,80 188,108 188,144 C188,158 184,168 176,180 L74,180 C66,170 61,158 61,146 C61,108 84,80 124,80 Z",
            TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "172,140 180,166 182,190 191,214", Largura = 13, Atras = true },
                new Mecha { Meio = "174,136 184,164 191,186 205,200", Largura = 14, Atras = true },
                new Mecha { Meio = "177,132 188,160 197,178 214,190", Largura = 14, Atras = true },
                new Mecha { Meio = "180,132 191,156 199,170 214,179", Largura = 11, Atras = true },
                new Mecha { Meio = "148,78 174,106 184,130 190,148", Largura = 16, Testa = true, Firme = 3 },
                new Mecha { Meio = "138,88 160,114 172,130 182,144", Largura = 14, Testa = true, Firme = 3 },
                new Mecha { Meio = "115,84 144,114 161,142 165,170 167,202", Largura = 14 },
                new Mecha { Meio = "137,88 158,122 167,144 168,166 168,190", Largura = 9 },
                new Mecha { Meio = "97,80 69,112 64,146 65,170 66,196", Largura = 15 },
                new Mecha { Meio = "102,88 76,122 68,148 66,176 69,202", Largura = 14 },
                new Mecha { Meio = "112,84 88,116 76,144 73,168 73,190", Largura = 11 },
            },
            Franja = "M122,68 C94,64 66,84 61,118 C58,138 62,154 60,172 C59,184 62,194 69,202 C70,192 73,184 76,176 C77,162 76,150 82,138 C90,124 104,112 113,96 C122,112 140,122 151,138 C158,150 160,164 159,180 C159,190 161,198 167,205 C169,194 169,184 169,174 C168,160 172,148 180,143 C184,142 188,144 190,148 C194,120 186,94 166,79 C153,70 138,68 122,68 Z",
            Sombras = "M66,186 C70,166 68,146 76,128 M164,190 C166,168 162,146 150,128 M113,94 C116,86 121,80 128,77", Luzes = "M78,106 C84,97 92,91 101,87 M140,92 C151,97 160,105 166,115",
            Riscos = "M112,92 C94,100 78,116 72,138 C69,152 72,166 68,184 M118,88 C142,96 161,112 167,136 M124,80 C152,82 174,100 181,126 M108,86 C92,90 78,100 71,114 M156,150 C162,160 164,172 164,188",
            Roupa = t =>
            {
                foreach (Point p in new[] { new Point(-8, -34), new Point(2, -29), new Point(-5, -23), new Point(4, -17), new Point(-7, -12), new Point(-15, -3), new Point(1, -5), new Point(13, -4), new Point(-20, 7), new Point(-7, 6), new Point(7, 7), new Point(20, 6) }) { t.Oval(p.X, p.Y, 2.6, 2.1, Tela.Cor("#D6EAF7")); t.Oval(p.X + 3, p.Y + 2.6, 1.7, 1.4, Tela.Cor("#3F6F9E")); }
                t.Linha("M-14,-17 C-5,-14 5,-14 14,-17", "#3F6F9E", 1.6); t.Linha("M-12,-10 L-18,12 M-3,-9 L-5,15 M6,-9 L9,14 M13,-10 L20,11", "#5B8DBB", 1.3);
                t.Forma("M-24,-52 L-9,-49 C-10,-38 -11,-26 -13,-8 C-17,-6 -21,-6 -25,-8 Z M24,-52 L8,-49 C10,-38 11,-26 13,-8 C17,-6 21,-6 25,-8 Z", "#2E2A35", 1.8); t.Linha("M-17,-40 L-17,-12 M17,-40 L17,-12", "#4A4454", 1.3);
                t.Forma("M-11,-51 C-15,-47 -16,-43 -14.6,-38 L-2,-42 C-5,-45 -8,-48 -11,-51 Z M10,-51 C14,-47 15,-43 13.6,-38 L1,-42 C4,-45 7,-48 10,-51 Z", "#F4FAFF", 1.7);
                t.Bola(-13.6, -30, 4.2, "#E0455F", 1.5); t.Linha("M-15.6,-30 C-15,-32.6 -12,-32.6 -11.8,-30 C-12,-28 -14,-28 -14,-29.6", "#8A1F36", 1.1); t.Forma("M-11,-26.6 C-9,-28 -7,-27 -6.6,-25 C-8.6,-24 -10.4,-24.6 -11,-26.6 Z", "#5E9E54", 1);
            },
            Saia = "#7DB2DA", NaSaia = (t, em) =>
            {
                for (int i = 0; i < 12; i++) { Point p = em(0.1 + i % 4 * 0.27, 0.15 + i / 4 * 0.33 + i % 2 * 0.12); t.Oval(p.X, p.Y, 2.6, 2.1, Tela.Cor("#D6EAF7")); t.Oval(p.X + 3, p.Y + 2.6, 1.7, 1.4, Tela.Cor("#3F6F9E")); }
                foreach (double k in new[] { 0.3, 0.6 }) t.Linha(Fio(em, true, k), "#5B8DBB", 1.3);
            },
            NoBraco = (t, perto) => { t.Lisa("M9,-6 L18,-6 L13,0 Z", "#1C1922"); }, NoAntebraco = (t, perto) => { t.Linha("M12.6,-6.4 L12.6,6.4", "#4A4454", 1.5); },
            Mania = "canta", Objeto = Rosa, Arremesso = (t, s) => { Rosa(t, s); for (int i = 0; i < 4; i++) t.Em(-16 + i * 9, 14 + i % 2 * 8, i * 80, 0.8, () => t.Forma("M0,-6 C6,-4 6,4 0,6 C-5,3 -5,-3 0,-6 Z", "#F48CA2", 1.2)); },
            Efeito = (t, s) => { for (int i = 0; i < 5; i++) { double f = (s * 0.3 + i / 5.0) % 1; t.Dc.PushOpacity(Math.Min(1, 4 * f * (1 - f) * 1.4)); t.Em(60 + i * 31 % 130 + Math.Sin(f * 7 + i) * 14, 110 + f * 170, f * 300 + i * 60, 1, () => t.Forma("M0,-6 C6,-4 6,4 0,6 C-5,3 -5,-3 0,-6 Z", "#FF9FB3", 1.2)); t.Dc.Pop(); } },
            CaraNaMania = Fechado, Humores = new[] { Normal, Feliz, Surpreso, Fechado }, Falas = new[] { "Eu já vivi este dia...", "E se hoje fosse o último?", "Faz valer a pena.", "Dia do Cupido, de novo?", "Talvez para você exista um amanhã.", "Sei lá, liga pra alguém hoje. Tipo, agora.", "Acha uma coisa boa e vai atrás dela.", "Tá, hoje tá chato. Mas tipo, é hoje, sabe?", "Eu queria que este dia valesse por alguém.", "Ai, eu lembro dessa parte. Você vai bocejar.", "Tá, essa roupa eu já usei umas sete vezes.", "Para tudo. Olha esse céu. Tá, pode voltar.", "Vou me atrasar de novo. De novo MESMO.", "Você tá indo bem, viu? Sei lá, queria dizer." }, Bronca = "Ai, para. {0} vai tá aí amanhã. Hoje, não." },

        new Personagem { Nome = "Billie Eilish",
            Andar = new Andar { Ritmo = 66, Passo = 12, Levanta = 2, Tronco = 6, Cabeca = -8, Baixo = 1, Sobe = 1.2, Ginga = 3, Aceno = 1, Mole = 0.5, Bracos = 5 }, // arrasta o pé, ombro caído, sem vontade
            Olhada = new Rect(-0.8, 0.2, 1.6, 0.7), Demora = 5, // para baixo, no mundo dela
            Pose = "larga", TomSombra = "#5FA828", AteOndeManga = 0.6, Pelo = "#5A4A44", MangaComprida = false, Alto = 0.921, Perna = 0.81, Palpebra = 0.5, OlhoCai = 8, Labio = "tedio", Corado = 0.7, Grupo = "Música", Mulher = true, Iris = "#6FA9CC", Cabelo = "#8AD83E", SemOrelha = true, Camisa = "#29262F", Manga = "#29262F", BocaManga = 19, Calca = "#29262F", AteOndeCalca = 0.62, BocaCalca = 21, Sapato = "#7ED63C", Sola = "#F7F7F7", Destaque = "#8BEA3F",
            // Pela foto: raiz verde, dois coques pretos com fios soltos, camiseta preta enorme com chamas e correntes.
            FormaTronco = "M-11,-48 C-19,-46 -23,-38 -25,-28 C-27,-16 -28.6,-4 -28,8 C-18,12 18,12 28,8 C28.6,-4 27,-16 24.6,-28 C22.6,-38 18.6,-46 10,-48 C6,-43 -6,-43 -11,-48 Z",
            Nuca = t =>
            {
                t.Forma("M126,84 C168,82 189,108 188,146 C188,164 184,178 176,188 L72,188 C64,178 60,164 60,146 C60,108 86,84 126,84 Z", "#2B2530", 3);
                foreach (bool frente in new[] { true, false })
                    t.Em(new Matrix(frente ? 0.86 : -0.86, 0, 0, 0.86, frente ? 78 : 172, frente ? 80 : 78), () =>
                    {
                        t.Forma("M-16,-16 L-24,-26 L-12,-21 L-10,-31 L-4,-22 C8,-24 20,-16 22,-3 C24,12 13,23 0,22 C-7,22 -13,19 -17,14 L-27,17 L-21,7 L-30,3 L-21,-2 C-21,-8 -19,-12 -16,-16 Z", "#2B2530", 3);
                        t.Linha("M-12,-8 C-4,-15 9,-13 13,-3 C15,7 6,15 -3,12 C-11,9 -11,0 -4,-2 C1,-4 6,0 3,5", "#5A5264", 2);
                    });
            },
            TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "124,122 120,150 125,174 119,200", Largura = 22, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "108,120 102,150 105,176 97,206", Largura = 22, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "140,120 146,150 142,176 151,206", Largura = 22, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "94,116 83,148 85,176 77,210", Largura = 20, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "154,116 166,148 163,178 166,213", Largura = 20, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "82,112 67,146 69,174 61,202", Largura = 17, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "166,112 181,146 180,176 187,204", Largura = 17, Atras = true, Cor = "#2B2530" },
                new Mecha { Meio = "152,82 178,114 183,144 181,164 176,182", Largura = 15, Cor = "#2B2530" },
                new Mecha { Meio = "147,88 170,118 177,142 175,166 166,194", Largura = 12 },
                new Mecha { Meio = "140,88 162,118 170,142 169,166 164,190", Largura = 10, Cor = "#2B2530" },
                new Mecha { Meio = "132,88 151,116 161,140 162,162 156,185", Largura = 12 },
                new Mecha { Meio = "127,88 143,114 154,136 157,158 153,182", Largura = 9, Cor = "#2B2530" },
                new Mecha { Meio = "97,82 69,114 65,144 62,166 62,190", Largura = 14, Cor = "#2B2530" },
                new Mecha { Meio = "98,88 74,120 66,144 66,168 66,197", Largura = 12 },
                new Mecha { Meio = "104,88 82,118 73,140 71,160 71,184", Largura = 9, Cor = "#2B2530" },
                new Mecha { Meio = "107,88 97,108 90,122 84,134", Largura = 10, Testa = true, Firme = 3 },
                new Mecha { Meio = "111,88 106,110 101,126 94,142", Largura = 9, Testa = true, Firme = 3, Cor = "#2B2530" },
                new Mecha { Meio = "120,88 118,108 120,122 124,136", Largura = 9, Testa = true, Firme = 3 },
            },
            Franja = "M120,70 C92,68 68,86 62,118 C59,136 61,152 59,168 C58,180 60,190 66,198 C70,188 73,176 75,164 C77,150 80,138 86,128 C92,118 99,110 104,101 C103,116 100,130 94,142 C104,134 112,120 115,104 C117,116 119,126 124,136 C126,124 126,112 125,102 C136,110 146,122 151,136 C156,152 156,168 153,186 C158,181 162,174 164,166 C167,176 167,186 164,196 C174,188 181,174 183,158 C187,146 189,132 186,118 C180,90 154,71 120,70 Z",
            Sombras = "M64,184 C68,164 68,144 78,126 M170,180 C176,160 172,136 160,118", Luzes = "M80,104 C86,95 94,89 103,86 M136,88 C148,92 158,100 164,110",
            Riscos = "M116,76 C96,82 78,98 72,122 M128,76 C152,82 170,98 177,122",
            SobreFranja = t => t.Pincel("M112,74 C96,88 82,108 78,132 C76,146 76,158 71,176 M117,73 C108,86 104,96 103,112 C102,122 99,132 95,140 M121,73 C117,88 114,96 116,112 C117,122 120,130 123.6,134 M126,73 C142,86 154,108 158,132 C160,150 158,164 155,180 M132,74 C154,86 170,106 175,130 C177,148 174,170 166,190 M106,75 C86,86 70,104 66,130 C64,148 65,166 65,188 M136,78 C160,92 176,112 180,140 M104,84 C90,96 84,112 83,128", "#2B2530", 8.6),
            Roupa = t =>
            {
                t.Lisa("M-30,12 L-30,-4 C-26,-8 -24,-14 -25,-20 C-20,-15 -19,-9 -21,-4 C-17,-6 -14,-11 -14,-17 C-9,-11 -8,-4 -11,2 C-7,1 -4,-4 -4,-10 C1,-5 2,1 0,5 C4,3 7,-3 6,-12 C12,-6 13,1 11,5 C15,3 18,-3 17,-10 C22,-5 24,0 23,4 C26,2 28,-1 28,-5 L30,12 Z", "#7EDB3A");
                t.Lisa("M-24,12 C-24,5 -21,1 -20,-2 C-16,3 -15,8 -16,12 Z M-9,12 C-8,7 -6,4 -4,2 C-1,6 0,9 -1,12 Z M7,12 C8,7 9,3 10,1 C14,5 15,9 14,12 Z", "#25212B");
                t.Linha("M-22,-34 C-20,-30 -20,-27 -21,-24 M20,-34 C18,-30 18,-27 19,-24", "#4C4754", 1.5); t.Linha("M-13,-46 C-6,-40 5,-40 12,-46", "#4C4754", 2);
                foreach (double k in new[] { 0.0, 4 }) for (int i = -3; i <= 3; i++) t.Forma(new EllipseGeometry(new Point(i * 3.2 - 0.5, -42.6 + k * 1.1 - i * i * (0.42 + k * 0.03)), 2, 1.7), "#DCE2EC", 1);
                t.Linha("M-0.6,-36 L-0.6,-31", "#DCE2EC", 1.6); t.Forma("M-2.6,-31 L1.4,-31 L1.4,-26 L-2.6,-26 Z", "#DCE2EC", 1);
            },
            NoBraco = (t, perto) => { t.Linha("M13,6 C15,3 17,3 18.6,5", "#4C4754", 1.5); }, NoAntebraco = (t, perto) => { if (perto) { t.Linha("M12,-4.6 L12,4.6", "#7EDB3A", 3); t.Linha("M9,-4.8 L9,4.8", "#DCE2EC", 1.6); } else t.Linha("M12,-4.6 L12,4.6", "#DCE2EC", 2); },
            NaCanela = (t, perto) => { t.Linha("M11,-5.6 L11,5.6 M13,-5.4 L13,5.4", "#F7F7F7", 3); t.Linha("M12,-5.4 L12,5.4", "#7EDB3A", 1.4); },
            Mania = "canta", Objeto = Microfone, Arremesso = (t, s) => t.Em(0, 0, 0, 1.4, () => Microfone(t, s)), Efeito = Subindo(3, 168, 128, 62, (t, x, y) => Nota(t, x, y, "#96EE4C")),
            CaraNaMania = Fechado, Humores = new[] { Normal, Fechado, Sapeca, Normal }, Falas = new[] { "Duh.", "I'm the bad guy.", "Mó sono. Tipo, de alma.", "Hmm hmm hmm~", "Não posta tudo o que você pensa.", "Mesma entrevista, ano que vem.", "Cabelo novo. De novo.", "Moletom enorme. Zero arrependimento.", "Happier Than Ever. Só que deitada.", "Tá. Levantei. Já valeu o dia.", "Que bizarro. Amei.", "Sei lá, eu ficaria aqui no chão mesmo.", "Tem uma aranha ali. Deixa ela. Ela é legal.", "Fala baixo. Tá bom esse silêncio." }, Bronca = "{0}? Hmm. Que preguiça. Fecha." },

        new Personagem { Nome = "Tony Stark", Armadura = "Homem de Ferro",
            Andar = new Andar { Ritmo = 108, Passo = 16, Levanta = 8, Tronco = -2, Cabeca = 2, Sobe = 2.8, Ginga = 1.5, Aceno = 2.4, Bracos = 20, MaoAlta = 8 }, // solto e ligeiro, mexendo as mãos, de uma bancada para a outra
            Olhada = new Rect(-1, -0.5, 1.8, 1.2), Demora = 1.8, // pula de uma coisa para outra, vendo o que daria para melhorar
            Pose = "explica", Olhao = 0.92, OlhoAlto = 0.96, Palpebra = 0.45, Testa = 2, SobrancelhaPerto = 3, Sobrancelha = 1.6, Labio = "torta", Corado = 0.35, Largo = 1.1, Alto = 1.0, Perna = 0.97, Grosso = 1.1, FormaTronco = TroncoForte, Grupo = "Marvel/Vingadores", Pele = "#F6D0B0", Iris = "#7A4A2A", Cabelo = "#543C34", Pelo = "#3A2824", TomSombra = "#3A2A25", Camisa = "#26262E", Manga = "#26262E", Calca = "#3B3E4A", Bota = "#26252C", InicioBota = 1.5, Sapato = "#26252C", Sola = "#121116", Destaque = "#6FE4FF",
            // Pela foto: cabelo curto penteado para trás, cavanhaque desenhado, malha preta de manga comprida com costura cinza e o reator aceso por baixo do tecido.
            Tras = "M130,66 C168,68 187,96 187,130 C187,150 184,164 178,177 C174,174 170,170 168,164 L146,150 L140,110 Z",
            Franja = "M71,144 C65,132 63,119 67,106 C63,104 60,100 59,95 C64,96 68,94 71,90 C70,80 74,71 82,64 C83,68 85,70 88,69.6 C94,57 106,50 120,48 C117,52 117,55 119,58 C131,51 146,51 159,59 C155,60.6 154,62.6 154,65.6 C166,68 177,78 183,91 C180,90.6 178,91.6 177,93.6 C184,103 188,114 188,127 C188,137 186,147 182,154 C180,150 178,147 175,145 C173,147 171,149 169,152 C168,157 166,161 163,165 C160,161 158,156 157,150 C158,142 157,135 153,128 C149,120 143,113 135,108 C128,111 119,111 111,107 C104,112 96,114 88,113 C81,119 76.6,129 76,139 Z",
            Sombras = "M88,113 C91,99 101,86 115,79 M135,108 C141,96 151,88 163,87 M157,150 C160,140 168,134 176,134 M71,106 C71,98 74,90 80,84", Luzes = "M85,95 C89,86 96,78 105,73 M127,72 C135,68 144,68 152,72 M166,102 C172,108 176,115 178,123",
            Riscos = "M88,113 C89,97 99,80 118,69 M111,107 C115,89 130,75 152,70 M135,108 C142,94 157,85 175,90 M149,120 C157,108 169,103 183,109 M157,146 C161,135 170,128 184,130 M76,130 C73,117 75,103 83,92",
            NaCabeca = t =>
            {
                const string cor = "#4A3530";
                t.Lisa("M91,178.4 C94,172 101,168 109.4,170.4 C117.6,167.8 128,170.4 134,177.6 C129,176.4 124,175 118.8,174.8 C115,174.2 112.6,174.4 110,175.6 C107,174.2 104,174.2 100.8,175 C97.6,175.6 94.4,177 91,178.4 Z", cor);
                t.Lisa("M96,188.6 C100,191.6 104,191.8 107.6,190.4 L108.4,188.2 L113.8,188.2 L114.8,190.4 C120,192 127,191 133,186 C133.6,193 128,199 119,200.8 C110,201.4 100,199 96,188.6 Z", cor);
                t.Linha("M101,194 L103,197 M108,193.6 L108.6,198 M115,193.8 L115,198.4 M122,193 L121,197.4 M98,173.4 L101,172 M121,172 L125,173.6", "#2A1C19", 1.2);
            },
            Roupa = t =>
            {
                t.Lisa("M-12,-50 C-9,-42 7,-42 11,-50 Z", "#F6D0B0"); t.Linha("M-12,-49.6 C-9,-41.6 7,-41.6 11,-49.6", "#5B5D69", 2.6);
                t.Lisa("M-24,4 L-20,-28 C-15,-20 -15,-8 -17,4 Z M24,4 L20,-28 C14,-20 13,-8 15,4 Z", "#363742"); // painel lateral
                t.Linha("M-13,-48 C-13,-39 -15,-32 -19.6,-27 M12,-48 C12,-39 14,-32 18.6,-27", "#777A88", 3.4); t.Linha("M-13,-48 C-13,-39 -15,-32 -19.6,-27 M12,-48 C12,-39 14,-32 18.6,-27", "#3C3E4A", 1);
                t.Linha("M-19.6,-27 C-15,-20 -15,-8 -17,3 M18.6,-27 C14,-20 13,-8 15,3", "#6A6C79", 1.4); t.Linha("M-9,-10 C-5,-8 -1,-8 3,-10 M-8,-3 C-4,-1.4 1,-1.4 6,-3", "#17161C", 1.5);
                t.Brilho(-2.4, -27, 17, "#3C9BFF"); t.Bola(-2.4, -27, 6.6, "#1D62D6", 1.3); t.Linha("M-6.4,-29.4 L1.6,-29.4 L-2.4,-22.4 Z", "#8FD4FF", 1.8); t.Oval(-2.4, -27.2, 1.7, 1.7, Colors.White);
            },
            NoBraco = (t, perto) => { t.Linha("M3,-8 C6.4,-3 6.4,3 3,8", "#777A88", 3); t.Linha("M3,-8 C6.4,-3 6.4,3 3,8", "#3C3E4A", 0.9); }, NoAntebraco = (t, perto) => { t.Linha("M3,3.4 L15,3", "#6A6C79", 1.6); t.Linha("M15.4,-5.4 L15.4,5.4", "#5B5D69", 1.8); },
            NaCoxa = (t, perto) => { t.Linha("M4,6 C8,4 12,4 16,6 M9,-7 L14,-5", "#23252E", 1.4); if (perto) t.Forma("M2,-3 L9,-3.4 L9,3 L2,3.4 Z", "#4A4E5C", 1.2); },
            NaCanela = (t, perto) => { t.Linha("M10,-5.4 L10,5.4 M13,-5.4 L13,5.4", "#5A5966", 1.5); },
            Mania = "ergue", Objeto = Holograma, Arremesso = Chave, Efeito = (t, s) => t.Brilho(209, 150, 34 + Math.Sin(s * 5) * 3, "#6FE4FF"),
            CaraNaMania = Sapeca, Humores = new[] { Normal, Sapeca, Fechado, Surpreso }, Falas = new[] { "Deixa na mesa. Não gosto que me entreguem coisas.", "Que dia é hoje? Não, sério. Que dia é hoje?", "Quem mexeu na minha chave? Eu tinha uma bagunça CERTA.", "Pronto, acabei. ...Pera. Não. Tive uma ideia.", "Quem jogou borra de café na pia?!", "Isto aqui virou pensão de motoqueiro?", "Cai fora, Lula Molusco!", "De Volta para o Futuro? Aquilo é chute.", "Está provado: Tony Stark tem coração.", "Isso não é café velho. É café com histórico.", "Dum-E, não. Não. Larga. Eu te amo, mas larga.", "Tá, quem fez essa gambiarra? ...Fui eu. Genial.", "Você comeu hoje? Não é carinho, é manutenção.", "Só mais cinco minutinhos. Falei isso às duas." }, Bronca = "{0}? Ah, não. Me dá aqui, vou tirar as peças." },

        new Personagem { Nome = "Ashley", Companhia = "Leon",
            Andar = new Andar { Ritmo = 104, Passo = 13, Levanta = 7, Tronco = -6, Cabeca = 2, Sobe = 3.4, Aceno = 2.6, Bracos = 8, MaoAlta = 14, Vigia = 3 }, // passo curto e apressado, com as mãos perto do lenço, olhando em volta
            Olhada = new Rect(-1, -0.4, 2, 0.7), Demora = 1.1, // confere todos os cantos, depressa
            Pose = "aconchega", Largo = 0.92, Alto = 0.9, Perna = 0.86, OlhoAlto = 1.08, Testa = -2, Labio = "aberta", Corado = 1.2, Grupo = "Resident Evil", Mulher = true, Iris = "#4F9A7C", Cabelo = "#EDCB85", Pelo = "#A87B40", SemOrelha = true, Camisa = "#DDA05A", Manga = "#D26C2A", BocaManga = 12, Calca = "#4A3F4C", Bota = "#7A4E36", InicioBota = 1.05, Sapato = "#6A412C", Sola = "#3A2218", Destaque = "#4E8FC0",
            // Pelo jogo e pelas chibis: cabelo no queixo com a franja caindo de lado, blazer laranja, lenço vermelho, saia xadrez verde e botas.
            FormaTronco = "M-9,-48 C-14,-46.6 -16.4,-42 -16.6,-36 C-16.6,-30 -15,-26 -15,-21 C-16,-10 -21,2 -24,12 C-10,17 11,17 24,12 C21,2 16,-10 15,-21 C15,-26 16.6,-30 16.4,-36 C16,-42 13.6,-46.6 8,-48 C5,-43.6 -5,-43.6 -9,-48 Z",
            Tras = "M124,78 C168,78 194,108 195,148 C195,168 190,184 180,196 L70,196 C60,184 55,168 56,150 C58,108 84,80 124,78 Z",
            TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "124,124 120,150 125,176 119,205", Largura = 24, Atras = true },
                new Mecha { Meio = "108,124 101,150 105,176 96,208", Largura = 24, Atras = true },
                new Mecha { Meio = "140,124 147,150 143,176 151,210", Largura = 24, Atras = true },
                new Mecha { Meio = "93,120 80,150 83,178 78,211", Largura = 22, Atras = true },
                new Mecha { Meio = "156,120 170,150 168,180 172,211", Largura = 22, Atras = true },
                new Mecha { Meio = "81,116 64,148 66,178 64,208", Largura = 19, Atras = true },
                new Mecha { Meio = "168,116 187,148 187,178 183,207", Largura = 19, Atras = true },
                new Mecha { Meio = "152,84 183,118 197,152 196,176 188,196", Largura = 17 },
                new Mecha { Meio = "152,88 182,128 189,154 188,180 187,206", Largura = 15 },
                new Mecha { Meio = "145,88 173,130 180,156 177,180 171,201", Largura = 15 },
                new Mecha { Meio = "137,88 160,132 169,156 167,178 156,200", Largura = 13 },
                new Mecha { Meio = "97,82 69,114 61,148 57,174 63,194", Largura = 17 },
                new Mecha { Meio = "100,88 74,124 65,150 63,176 58,203", Largura = 15 },
                new Mecha { Meio = "106,88 83,124 74,148 71,172 76,195", Largura = 12 },
                new Mecha { Meio = "102,88 105,108 117,124 136,142", Largura = 12, Testa = true, Firme = 4 },
                new Mecha { Meio = "109,88 118,108 134,126 158,141", Largura = 14, Testa = true, Firme = 4 },
                new Mecha { Meio = "120,86 136,106 152,122 170,134", Largura = 13, Testa = true, Firme = 4 },
            },
            Franja = "M112,69 C93,65 74,82 66,106 C60,124 55,140 54,159 C53,173 56,185 63,193 C62,197 60,200 57,203 C66,204 74,201 78,194 C75,184 74,172 75,159 C76,148 78,139 84,131 C89,124 92,117 92,107 C97,123 110,136 128,142 C138,145 148,145 157,142 C162,154 164,167 162,178 C161,186 158,193 154,199 C161,203 168,203 174,199 C177,204 181,207 188,208 C187,203 188,199 189,196 C197,189 201,179 199,165 C197,144 192,118 178,94 C163,72 134,60 112,69 Z",
            Sombras = "M69,182 C67,164 72,144 86,122 M168,190 C172,170 168,150 160,136 M104,122 C116,132 132,138 148,138", Luzes = "M75,108 C79,98 84,92 90,88 M132,82 C148,86 162,97 170,110",
            Riscos = "M113,71 C101,77 94,86 92,99 M95,94 C110,85 132,85 150,97 M94,104 C102,118 116,129 134,136 M108,103 C118,115 132,125 149,131 M78,122 C70,138 66,156 68,174 M181,128 C188,148 190,166 185,184 M171,136 C176,152 176,170 170,188",
            Roupa = t =>
            {
                t.Linha("M-6,-40 L-7,-6 M-2,-40 L-2.4,-6 M2,-40 L2.4,-6 M6,-40 L7,-6", "#B0763A", 1.2);
                t.Lisa("M-34,-13 L34,-13 L34,20 L-34,20 Z", "#37694A"); t.Linha("M-8,-8 L-14,16 M0,-8 L0,17 M8,-8 L14,16", "#1C3D2A", 2.6); t.Linha("M-24,3 C-8,7.6 9,7.6 24,3", "#1C3D2A", 2.6); t.Linha("M-12,-8 L-19,15 M-4,-8 L-7,17 M4,-8 L7,17 M12,-8 L19,15 M-26,8.6 C-8,13 9,13 26,8.6 M-22,-1.4 C-8,3 9,3 22,-1.4", "#A9BF6A", 0.9);
                t.Forma("M-34,-54 L-9,-50 C-8,-40 -6,-30 -5,-20 C-5,-14 -7,-8 -10,-3.4 C-18,-3.4 -26,-5 -34,-8 Z M34,-54 L8,-50 C8,-40 6,-30 5,-20 C5,-14 7,-8 10,-3.4 C18,-3.4 26,-5 34,-8 Z", "#D26C2A", 1.8);
                t.Linha("M-16,-13 L-9,-11.6 M16,-13 L9,-11.6", "#8E3F12", 1.4); t.Oval(7.6, -18, 1.3, 1.3, Tela.Cor("#6A2E0E")); t.Oval(8, -23.4, 1.3, 1.3, Tela.Cor("#6A2E0E"));
                t.Forma("M-9,-44 L-13.4,-35 L-9.6,-32.6 L-5.6,-24 C-5.4,-31 -6.4,-38 -9,-44 Z M8,-44 L12.6,-35 L9,-32.6 L5.4,-24 C5.4,-31 6,-38 8,-44 Z", "#E5853C", 1.4);
                t.Forma("M10.6,-30.6 L14.6,-30.6 L14.4,-27.4 L12.6,-25.4 L10.8,-27.4 Z", "#E9EDF2", 1);
                t.Forma("M-12,-52 C-5,-47 5,-47 11,-52 C16.4,-48 16,-41.6 10.6,-39.4 C6.4,-37.8 3,-35 0,-29.6 C-3,-34 -7,-37.4 -11.6,-39.4 C-17,-41.6 -17.4,-48 -12,-52 Z", "#D63C46", 1.7);
                t.Linha("M-12,-46 C-4,-41 4,-41 11,-46 M-7,-39.6 C-3,-37.4 2,-37.4 6,-39.6", "#7E1722", 1.3); foreach (Point p in new[] { new Point(-9, -43), new Point(-3, -40.6), new Point(4, -41), new Point(10, -43.4), new Point(-1, -34.6), new Point(3, -37), new Point(-6, -47), new Point(6, -47) }) t.Oval(p.X, p.Y, 1.1, 0.8, Tela.Cor("#F6B9B4"));
            },
            NoAntebraco = (t, perto) => { t.Linha("M12.6,-6 L12.6,6", "#8E3F12", 1.4); },
            Saia = "#37694A", NaSaia = (t, em) =>
            {
                foreach (double k in new[] { 0.14, 0.4, 0.66, 0.92 }) t.Linha(Fio(em, true, k), "#1F4530", 1.7);
                foreach (double k in new[] { 0.4, 0.8 }) t.Linha(Fio(em, false, k), "#1F4530", 1.7);
                foreach (double k in new[] { 0.27, 0.53, 0.79 }) t.Linha(Fio(em, true, k), "#A9BF6A", 0.8);
                foreach (double k in new[] { 0.2, 0.6, 0.93 }) t.Linha(Fio(em, false, k), "#A9BF6A", 0.8);
            },
            NaCanela = (t, perto) => { t.Linha("M3.6,-7.6 L3.6,7.6", "#A9795A", 2); t.Linha("M9,-7 C10,-3 10,3 9,7", "#4A2A1A", 1.2); },
            Mania = "ergue", Objeto = Lampiao, Efeito = (t, s) => t.Brilho(180, 232, 36 + Math.Sin(s * 4) * 3, "#7FC4FF", 0.5),
            Arremesso = Lampiao, CaraNaMania = Feliz, Humores = new[] { Normal, Feliz, Surpreso }, Falas = new[] { "Leon? ...Leon?! Ah, era só o vento.", "Não me deixa aqui sozinha, tá?", "Eu consegui! Vocês viram? Eu consegui!", "Eu não me escondi! Eu... inspecionei o armário.", "Se alguém gritar, fui eu. Já vou avisando, tá?", "Espera por mim!", "Tem armário aqui? Só para saber.", "A luz fica acesa. Não é medo, é estratégia.", "Obrigada, Leon. Onde quer que você esteja.", "Ai, meu Deus, o que foi isso?! Ah. Fui eu.", "Gente! GENTE! ...Nada, só queria ver se tavam aí.", "Tá tudo bem, tá tudo bem, tá tudo... LEON!", "Dei com o lampião nele. Foi sem querer. Mentira!", "Pera, pera, meu cadarço! Ninguém corre sem mim!" }, Bronca = "Ai, meu Deus, {0}! Sai daí, sai daí, sai daí!" },
        new Personagem { Nome = "Olivia Rodrigo",
            Andar = new Andar { Ritmo = 98, Passo = 16, Levanta = 9, Tronco = 1, Cabeca = 2, Sobe = 2.4, Ginga = 1.6, Aceno = 4, Bracos = 13 }, // passo firme de bota, marcando o ritmo com a cabeça
            Olhada = new Rect(-0.7, -0.9, 1.4, 0.8), Demora = 2.4, // para cima, procurando a próxima rima
            Pose = "atras", Largo = 0.93, Alto = 0.92, Perna = 0.88, Palpebra = 0.16, OlhoCai = -2, Testa = 1.4, SobrancelhaPerto = 2, Sobrancelha = 1.25, Labio = "batom", Batom = "#C62A3E", Corado = 0.8, Grupo = "Música", Mulher = true, Pele = "#F6D3B6", Iris = "#6E4526", Cabelo = "#523830", Pelo = "#33211F", TomSombra = "#352220", SemOrelha = true, Camisa = "#CDB2EE", Manga = "#CDB2EE", AteOndeManga = 0.42, BocaManga = 15, Calca = "#3B3342", Bota = "#2B2731", InicioBota = 0.95, Sapato = "#2B2731", Sola = "#17141B", Destaque = "#8E63D0",
            // Pela capa do Sour e pelas fotos de show: cabelo comprido e ondulado repartido no meio, adesivos no rosto, blusa lilás felpuda, colares e saia xadrez.
            FormaTronco = "M-9,-48 C-14,-46.6 -16.4,-42 -16.6,-36 C-16.6,-30 -14.6,-26 -14.4,-21 C-15.6,-10 -21,2 -24.6,11 C-10,16 11,16 24.6,11 C21,2 15.6,-10 14.4,-21 C14.6,-26 16.6,-30 16.4,-36 C16,-42 13.6,-46.6 8,-48 C5,-43.6 -5,-43.6 -9,-48 Z",
            // Atrás da cabeça fica só a base, parada; o comprimento são as mechas.
            Tras = "M124,74 C172,72 200,104 201,142 C203,166 198,186 186,200 C170,212 84,212 66,200 C52,188 50,164 52,138 C56,100 88,75 124,74 Z",
            Mechas = new[]
            {
                new Mecha { Meio = "120,118 116,150 122,176 113,202 120,226 116,244", Largura = 26, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "109,118 101,150 105,176 95,202 102,226 98,248", Largura = 24, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "132,118 138,150 132,176 143,202 135,226 140,247", Largura = 24, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "98,118 87,150 90,176 78,202 85,226 81,245", Largura = 24, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "143,118 152,150 148,176 160,202 152,226 157,251", Largura = 24, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "89,104 74,150 76,176 63,202 70,226 66,250", Largura = 22, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "154,118 167,150 165,176 178,202 170,226 175,247", Largura = 24, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "79,104 62,150 62,176 48,202 55,226 51,244", Largura = 21, Atras = true, Peso = 1.1 },
                new Mecha { Meio = "166,104 183,150 182,176 197,202 189,226 194,253", Largura = 23, Atras = true, Peso = 1.1 },
                // na frente, de fora para dentro
                new Mecha { Meio = "168,104 187,128 195,152 191,178 203,206 197,226 200,240", Largura = 15 },
                new Mecha { Meio = "160,100 180,126 187,150 184,176 196,204 190,228 194,246", Largura = 16 },
                new Mecha { Meio = "150,98 170,124 178,148 175,174 187,204 181,230 186,251", Largura = 17 },
                new Mecha { Meio = "138,98 158,124 168,148 166,174 178,204 171,228 175,245", Largura = 17 },
                new Mecha { Meio = "124,100 147,124 158,146 158,172 170,202 163,226 168,249", Largura = 15 },
                new Mecha { Meio = "88,100 66,122 56,144 55,160 60,186 52,210 55,232", Largura = 13 },
                new Mecha { Meio = "96,98 74,120 63,142 61,160 63,186 58,212 62,243", Largura = 14 },
                new Mecha { Meio = "106,98 84,122 73,142 69,160 66,186 69,212 64,234", Largura = 13 },
                new Mecha { Meio = "172,112 183,136 184,156 176,180 188,208 180,234 185,254", Largura = 5, Peso = 0.8 },
            },
            Franja = "M114,67 C90,64 66,84 60,116 C57,132 47,142 49,156 C51,169 62,175 58,189 C54,201 45,207 49,221 C51,230 57,235 65,237 C63,228 69,222 74,215 C80,206 78,196 72,187 C67,178 71,167 77,157 C81,149 79,144 83,136 C90,122 105,112 113,94 C121,112 141,120 151,137 C158,150 149,160 152,172 C155,185 167,191 164,205 C162,216 152,221 156,233 C158,241 165,246 173,247 C171,239 175,233 180,229 C182,237 188,242 197,242 C193,234 197,227 202,219 C208,207 200,198 195,189 C189,178 200,167 200,152 C200,144 195,140 192,130 C186,104 168,71 130,66 C124,65 118,66 114,67 Z",
            Sombras = "M56,226 C58,212 68,206 66,192 C64,180 56,172 62,158 C67,146 70,136 82,124 M166,238 C164,224 176,214 174,200 C172,187 160,180 163,166 C166,154 164,142 154,130 M113,93 C117,84 124,77 132,74", Luzes = "M74,112 C80,100 90,91 101,86 M136,88 C152,94 165,106 172,122 M185,148 C187,162 177,172 184,186 M54,152 C55,162 63,170 65,180",
            Riscos = "M112,92 C94,100 77,116 71,136 C66,152 57,162 63,177 C69,190 68,202 60,212 C56,218 56,226 59,231 M118,86 C144,96 163,112 169,136 C173,152 163,164 168,178 C173,190 181,200 175,213 C170,222 164,228 167,240 M126,78 C154,82 176,102 184,128 C190,146 179,160 181,174 C184,188 194,196 191,210 C188,220 183,224 186,234 M106,84 C90,88 76,99 69,114",
            NaCabeca = t => { Adesivo(t, 145, 179, 5.6, 2); Adesivo(t, 133, 187, 4.2, 1); Adesivo(t, 145, 190, 3.2, 0); Adesivo(t, 89, 180, 4.4, 3); Adesivo(t, 98, 190, 3.2, 1); Adesivo(t, 113, 126, 4, 0); Adesivo(t, 124, 132, 3, 2); Adesivo(t, 102, 133, 2.8, 1); },
            Roupa = t =>
            {
                t.Lisa("M-10,-54 L-9.6,-39 C-4,-36.4 4,-36.4 9,-39 L9.4,-54 Z", "#F6D3B6"); t.Linha("M-10.4,-50 L-9.8,-39 C-4,-36.4 4,-36.4 9.2,-39 L9.8,-50", "#A98AD0", 1.8); // decote reto e baixo no pescoço
                foreach (Point p in new[] { new Point(-11, -32), new Point(-5, -29), new Point(1, -32), new Point(8, -29), new Point(-9, -24), new Point(-2, -22), new Point(5, -23), new Point(11, -20), new Point(-6, -17), new Point(3, -17) }) t.Linha(G("M{0:0.#},{1:0.#} l2,-1.6 l1.6,1.8", p.X, p.Y), "#E6D6F8", 1.3); // felpa
                t.Linha("M-8,-46 C-4,-42 4,-42 8,-46", "#6F7788", 1.6); t.Linha("M-9,-44 C-6,-35 -2,-30 0,-29 C2,-30 6,-35 9,-44", "#6F7788", 1.6); t.Bola(0, -27, 3, "#DCE2EC", 1.1);
                t.Lisa("M-34,-13 L34,-13 L34,20 L-34,20 Z", "#6A4DAE"); t.Linha("M-15,-13 C-5,-10.6 5,-10.6 15,-13", "#3D2A70", 2);
                t.Linha("M-7,-8 L-13,16 M1,-8 L1,17 M9,-8 L15,16 M-24,3 C-8,7.6 9,7.6 24,3", "#46318A", 2.8); t.Linha("M-11,-9 L-18,15 M-3,-9 L-6,17 M5,-9 L8,17 M13,-9 L20,15 M-26,8.6 C-8,13 9,13 26,8.6 M-22,-2 C-8,2.4 9,2.4 22,-2", "#8FE0E6", 1);
            },
            Saia = "#6A4DAE", NaSaia = (t, em) =>
            {
                foreach (double k in new[] { 0.14, 0.4, 0.66, 0.92 }) t.Linha(Fio(em, true, k), "#46318A", 2);
                foreach (double k in new[] { 0.4, 0.8 }) t.Linha(Fio(em, false, k), "#46318A", 2);
                foreach (double k in new[] { 0.27, 0.53, 0.79 }) t.Linha(Fio(em, true, k), "#8FE0E6", 0.9);
                foreach (double k in new[] { 0.2, 0.6, 0.93 }) t.Linha(Fio(em, false, k), "#8FE0E6", 0.9);
            },
            NoAntebraco = (t, perto) => { if (perto) t.Linha("M12.6,-4.6 L12.6,4.6", "#C9CED8", 2); },
            NaCanela = (t, perto) => { t.Linha("M4,-7.4 L4,7.4", "#57505F", 1.6); t.Linha("M8,-4 L10,2 M10,-4 L8,2 M12,-4 L14,2 M14,-4 L12,2", "#E9C94A", 1); },
            Mania = "canta", Objeto = Megafone, CaraNaMania = Encantado, Efeito = Subindo(4, 168, 128, 62, (t, x, y) => Adesivo(t, x, y, 7, (int)(x + 900) / 7 % 4)),
            Arremesso = (t, s) => { for (int i = 0; i < 4; i++) Adesivo(t, -14 + i * 10, i % 2 * 10 - 4, 8, i); }, Humores = new[] { Normal, Sapeca, Encantado, Fechado },
            Falas = new[] { "Bad idea, right? ...Vou fazer mesmo assim.", "Good 4 u! Sério. Mais ou menos.", "Déjà vu. Já fiquei parada aqui antes?", "Gente do céu, que vergonha. Pronto, rendeu música.", "Às vezes tem um buraco no palco. Acontece.", "FIZ BALIZA DE PRIMEIRA! Por favor, alguém filmou?!", "Esquece, esquece! Risca isso!", "Tem em roxo?", "Estou bem. Estou ótima. Cadê o meu caderno?", "Tô calma. Tô calmíssima. QUEM PEGOU MINHA CANETA?", "Tropecei. Tipo assim, com muita elegância.", "Eu tô passada. Não sei com o quê. Mas tô.", "Não é drama. Tá, é. Mas é um drama BOM.", "Escrevi três páginas sobre um pão de queijo." }, Bronca = "{0}?! Gente do céu. Bad idea, right? FECHA!" },

        new Personagem { Nome = "1155 do ET",
            Andar = new Andar { Ritmo = 110, Passo = 17, Levanta = 9, Tronco = -4, Cabeca = -2, Sobe = 3.4, Ginga = 3, Aceno = 2.6, Bracos = 18, MaoAlta = 4 }, // solto e apressado: lembrou de uma peça na outra mesa
            Olhada = new Rect(-0.9, 0.1, 1.8, 0.8), Demora = 2, // para baixo e para os lados, procurando o parafuso que caiu
            Pose = "examina", SemOrelha = true, Largo = 1.08, Alto = 0.99, Perna = 0.95, Grosso = 1.06, FormaTronco = TroncoLargo, Olhao = 0.86, OlhoAlto = 0.94, Palpebra = 0.5, Testa = 2, Sobrancelha = 1.9, Labio = "firme", Corado = 0, Grupo = "YouTube", Pele = "#F4CFAF", Iris = "#6E4528", Cabelo = "#46332F", Pelo = "#33241F", Camisa = "#C9A56B", Manga = "#C9A56B", AteOndeManga = 0.5, BocaManga = 13, Calca = "#465A80", Sapato = "#ECE8E0", Sola = "#A9A39A", Destaque = "#5FD08A",
            // Pelo canal: boné, cabelo ondulado até o queixo, barba cheia e óculos de metal fino. O chip e o número são desenho nosso, sem marca.
            Tras = "M124,82 C164,80 188,108 188,142 C188,162 184,176 176,186 L72,186 C64,176 60,164 60,146 C60,110 84,84 124,82 Z",
            Elmo = true, TopoDe = 92, TopoAte = 114, Mechas = new[]
            {
                new Mecha { Meio = "124,122 120,148 125,170 119,190", Largura = 24, Atras = true },
                new Mecha { Meio = "106,122 100,148 104,172 95,194", Largura = 24, Atras = true },
                new Mecha { Meio = "142,122 148,148 144,172 153,194", Largura = 24, Atras = true },
                new Mecha { Meio = "88,118 74,146 77,172 65,196", Largura = 24, Atras = true },
                new Mecha { Meio = "160,118 176,146 174,172 187,196", Largura = 24, Atras = true },
                new Mecha { Meio = "172,106 188,130 184,152 191,172 183,190", Largura = 18 },
                new Mecha { Meio = "164,106 179,130 175,152 182,174 173,196", Largura = 16 },
                new Mecha { Meio = "154,106 168,128 166,148 172,168 164,186", Largura = 13 },
                new Mecha { Meio = "76,106 62,130 65,152 58,172 65,190", Largura = 15 },
                new Mecha { Meio = "84,106 70,128 71,148 65,166 71,182", Largura = 11 },
            },
            Franja = "M62,120 C60,138 60,156 64,172 C70,168 74,160 74,148 C74,138 76,130 82,124 C96,114 134,110 150,118 C160,128 164,142 164,158 C168,170 176,176 184,172 C188,154 189,136 187,118 C181,92 158,78 124,78 C90,78 67,94 62,120 Z",
            Riscos = "M70,122 C66,136 66,150 68,162 M172,120 C178,134 180,150 178,164",
            SobreFranja = t =>
            {
                t.Duro = true;
                const string copa = "M62,121 C57,84 86,55 126,55 C167,55 193,84 190,124 C184,121 176,118 168,116 C134,107 92,108 62,121 Z", aba = "M66,113 C88,103 128,103 152,112 C153,117 150,120 145,120.6 C118,117 84,119 58,132 C48,137 37,138 34,133 C33,127 47,119 66,113 Z";
                t.Lisa(copa, "#4A4C57");
                t.Dentro(copa, d =>
                {
                    Borda(d, copa, "#33343E", -5, -5);
                    d.Pincel("M74,92 C80,80 90,71 102,66", "#70737F", 6);
                    d.Linha("M124,55 C133,72 137,90 137,108 M116,55 C94,68 82,86 78,114 M150,59 C166,72 175,92 177,118", "#2A2B34", 1.5);
                });
                t.Banho(Tela.Ler(copa), Luz("#4A4C57")); t.Contorno(Tela.Ler(copa), 3);
                t.Forma("M119,55 C120,50 131,50 132,55 C130,58 121,58 119,55 Z", "#4A4C57", 2);
                // o chip bordado: igual dos dois lados, para não sair ao contrário quando ele vira
                t.Linha("M98,75 L98,70 M106,74 L106,69 M114,75 L114,70 M98,99 L98,103 M106,99 L106,103 M114,99 L114,103 M93,80 L89,80 M93,87 L89,87 M93,94 L89,94 M119,80 L123,80 M119,87 L123,87 M119,94 L123,94", "#E6C25A", 2);
                t.Forma("M93,75 L119,75 L119,99 L93,99 Z", "#3E9A66", 1.8); t.Forma("M98.6,80.4 L113.4,80.4 L113.4,93.6 L98.6,93.6 Z", "#D5DBE4", 1.3); t.Linha("M101.6,84 L107,84", "#FFFFFF", 1.8);
                t.Lisa(aba, "#565965"); t.Dentro(aba, d => { d.Lisa("M150,117 C118,113 84,115 56,128 C46,133 38,134 32,131 L32,144 L154,126 Z", "#33343E"); d.Linha("M70,115.4 C92,107.6 126,107.4 146,113.6", "#7B7E8B", 1.2); }); t.Contorno(Tela.Ler(aba), 2.8);
            },
            NaCabeca = t =>
            {
                const string barba = "M188,136 L160,142 C160,155 156,163 149,168 C141,172 133,171.6 126,170 C120,167.6 114,167.8 110,170.6 C105,167.8 99,168.6 94.6,171.6 C88,173.6 80,170 76,161 L56,160 L56,208 L190,208 Z";
                t.Lisa(barba, "#3F2D29");
                t.Dentro(barba, d => { Borda(d, barba, "#2E201D", -4, -4); d.Lisa("M95,179.6 C100,175.6 106,175.6 110.6,177.6 C115,175.6 122,176 127,179.4 C124,188.4 98,188.6 95,179.6 Z", "#E3AC8A"); });
                t.Pincel("M81,176 L85,185 M89,186 L93,193 M99,192 L102,198 M109,192 L110,199 M119,192 L118,199 M128,190 L125,197 M137,184 L133,193 M145,177 L141,187 M153,168 L149,179 M103,170.8 L98,175 M118,170.8 L123,175", "#5D443D", 1.5);
            },
            Oculos = t =>
            {
                const string lentes = "M75,149 C81,145.6 98,145.8 104,149 C106,161 101,171 90,171.4 C79,171 74,161 75,149 Z M117,149 C124,145.4 146,145.4 153,149 C155,162 149,172 135,172.4 C121,172 115,161 117,149 Z";
                t.Lisa(lentes, "#10DDF1FF"); t.Linha(lentes + " M104,153 C108,150 113,150 117,153 M153,152 L170,149", "#4A4650", 2.5); t.Linha(lentes, "#C6CBD6", 1);
                t.Linha("M79,160 L83,151 M121,160 L126,150", "#90FFFFFF", 1.8);
            },
            Roupa = t =>
            {
                t.Lisa("M-10,-50 C-7,-41 6,-41 9,-50 Z", "#F4CFAF"); t.Linha("M-11,-49.6 C-8,-39.6 7,-39.6 10,-49.6", "#A38149", 3);
                t.Em(new Matrix(Virado ? -0.84 : 0.84, 0, 0, 0.9, Virado ? 8 : -16, -31), () => t.Linha("M0,2.6 L3,0 L3,11 M7,2.6 L10,0 L10,11 M19.4,0 L14.4,0 L14,4.6 C17,3.4 20,4.6 20,7.4 C20,10.4 16.6,11.8 13.8,10 M28,0 L23,0 L22.6,4.6 C25.6,3.4 28.6,4.6 28.6,7.4 C28.6,10.4 25.2,11.8 22.4,10", "#3A2F2A", 2.3));
                t.Linha("M-19,-12 C-14,-9 -8,-9 -4,-11 M19,-8 C14,-5 9,-5 5,-7", "#A38149", 1.5);
            },
            NoBraco = (t, perto) => { t.Linha("M4,5 C7,6.6 9,6.4 11,5", "#A38149", 1.3); },
            NaCoxa = (t, perto) => { t.Linha("M4,6 C8,4 13,4 17,6 M9,-7 L14,-5", "#2F3F5E", 1.4); if (perto) t.Linha("M1,-3 C4,-1 5,3 3,7", "#7C90B6", 1.2); },
            NaCanela = (t, perto) => { t.Linha("M11,-6 C13,-2 13,2 11,6", "#2F3F5E", 1.4); },
            Mania = "ergue", Objeto = PlacaDeVideo, Arremesso = Memoria, Efeito = Subindo(3, 176, 118, 58, (t, x, y) => { t.Oval(x, y, 7, 6, Tela.Cor("#90D9DCE4")); t.Oval(x + 5, y - 4, 5, 4.6, Tela.Cor("#90EEF0F4")); }),
            CaraNaMania = Feliz, Humores = new[] { Normal, Feliz, Surpreso, Sapeca }, Falas = new[] { "Rodou games?", "Liso, liso, liso. ...Travou.", "Seco, seco, seco.", "Isso aqui roda jogos E games.", "Respeita. Esse aí é o temido Pentium.", "Tem trinta anos e tá funcionando melhor que eu.", "Cheiro de queimado? Isso é cheiro de desempenho.", "Sobrou parafuso. Sobrou, então não precisava.", "Comprei um lote de sucata. Veio até um garfo.", "Ficou insalubre. Do jeito que eu gosto.", "Montei um servidor. Faz tudo, menos servir.", "Quem precisa de peça nova? Olha a poeira dessa aqui!" }, Bronca = "{0}? Processador em 100% e nem é jogo nem game!" },

        new Personagem { Nome = "Ana Jords",
            Andar = new Andar { Ritmo = 102, Passo = 16, Levanta = 7, Tronco = 0, Cabeca = 1, Sobe = 1.4, Ginga = 0.6, Aceno = 0.6, Bracos = 11 }, // reta e constante, com a cabeça parada
            Olhada = new Rect(-0.5, -0.2, 0.7, 0.4), Demora = 4.5, // firme, para a frente
            Pose = "pondera", Largo = 0.95, Alto = 0.95, Perna = 0.95, FormaTronco = TroncoMoca, Olhao = 0.95, Palpebra = 0.3, OlhoCai = -1, Testa = 1.4, SobrancelhaPerto = 1.4, Sobrancelha = 2.3, Labio = "batom", Batom = "#C8757A", Corado = 0.2, Grupo = "YouTube", Mulher = true, SemOrelha = true, Pele = "#F5D0B4", Iris = "#6B4229", Cabelo = "#43302B", Pelo = "#33231F", TomSombra = "#2C1E1C", Camisa = "#30313A", Manga = "#30313A", AteOndeManga = 1, Calca = "#CBBBA2", Sapato = "#ECE8E0", Sola = "#A9A39A", Destaque = "#F0913F",
            // Pelo canal: cabelo escuro, liso e repartido no meio, sobrancelha marcada, suéter preto com a gola branca e fone grande. A calça é escolha nossa.
            Tras = "M124,74 C170,72 194,104 195,142 C196,164 193,184 184,198 C168,208 84,208 68,198 C57,186 55,164 56,140 C59,102 88,75 124,74 Z",
            Elmo = true, TopoDe = 92, TopoAte = 118, Mechas = new[]
            {
                new Mecha { Meio = "122,118 121,150 121,182 120,214 120,238", Largura = 26, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "104,118 101,150 100,182 99,214 99,236", Largura = 25, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "141,118 143,150 144,182 145,214 145,238", Largura = 25, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "88,108 80,146 79,180 79,212 80,234", Largura = 23, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "158,110 165,146 167,180 168,212 167,236", Largura = 24, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "78,106 66,146 64,180 64,210 66,230", Largura = 20, Atras = true, Peso = 1.15 },
                new Mecha { Meio = "170,106 183,146 186,180 187,210 185,234", Largura = 22, Atras = true, Peso = 1.15 },
                // na frente, de fora para dentro
                new Mecha { Meio = "166,100 182,128 188,156 190,188 190,214 187,232", Largura = 16 },
                new Mecha { Meio = "154,98 173,124 180,152 182,186 182,214 179,236", Largura = 17 },
                new Mecha { Meio = "140,98 162,124 171,150 173,184 173,214 171,233", Largura = 16 },
                new Mecha { Meio = "88,100 69,124 61,152 59,184 60,212 63,228", Largura = 14 },
                new Mecha { Meio = "98,98 76,122 67,150 65,184 66,212 69,232", Largura = 13 },
            },
            Franja = "M114,68 C90,65 67,85 61,117 C56,142 53,166 52,190 C52,206 54,220 60,230 C66,234 72,233 76,229 C73,212 72,194 73,176 C74,160 78,146 85,134 C94,120 107,110 113,95 C121,111 141,120 152,136 C160,150 164,166 165,184 C166,202 165,220 163,234 C171,239 183,238 190,231 C196,216 198,196 196,176 C194,156 194,140 190,126 C184,102 166,72 130,67 C124,66 118,67 114,68 Z",
            Sombras = "M62,226 C58,200 62,168 80,130 M178,232 C182,200 176,162 156,132 M113,94 C116,86 122,79 130,76", Luzes = "M72,114 C78,102 88,93 100,88 M138,90 C154,96 168,108 175,124",
            Riscos = "M112,92 C94,100 78,116 70,138 C63,160 62,190 64,222 M117,88 C142,97 162,113 170,138 C176,162 178,194 176,228 M125,79 C153,83 175,102 183,128 C188,150 190,180 188,212 M106,84 C90,88 76,99 68,116",
            SobreFranja = t =>
            {
                t.Duro = true;
                // o arco passa por cima da cabeça; a concha de perto cobre a orelha e a de longe quase some atrás do rosto
                const string arco = "M56,148 C53,88 82,58 125,58 C169,58 194,88 188,146 L178,146 C182,98 162,71 125,71 C88,71 64,98 66,148 Z";
                t.Lisa(arco, "#34353F"); t.Dentro(arco, d => { d.Pincel("M61,116 C67,86 90,65 124,63", "#5E606E", 3.4); d.Pincel("M184,120 C180,94 162,75 138,69", "#1F2027", 4); }); t.Contorno(Tela.Ler(arco), 2.6);
                t.Forma("M57,137 C51,139 49.6,147 50,156 C50.4,166 53,173 59,174 C64,173 66,165 66,155 C66,146 63,137 57,137 Z", "#34353F", 2.6); t.Linha("M55,145 C53.6,150 53.8,158 55,164", "#6A6C7B", 2);
                const string concha = "M181,133 C171,133 166.6,143 167,156 C167.4,169 172,178 181,178 C191,178 196.6,168 196.4,155 C196,142 191,133 181,133 Z";
                t.Lisa(concha, "#34353F"); t.Dentro(concha, d => { Borda(d, concha, "#1F2027", -4, -5); d.Linha("M173,146 C174.6,140.6 178,138 182,138", "#7C7F90", 2.2); }); t.Contorno(Tela.Ler(concha), 2.8);
                t.Forma("M182,144 C176.6,144 174.6,150 174.8,156 C175,163 178,168 182.6,168 C187.8,168 190,162 189.8,155.6 C189.6,149 187,144 182,144 Z", "#484A57", 1.6); t.Bola(182.4, 156, 2.4, "#F0913F", 0.9);
            },
            Roupa = t =>
            {
                t.Forma("M-13,-51 C-15,-44 -13.4,-38 -8.6,-33.6 L-1,-40.6 L6.8,-33.6 C11.6,-38 13.4,-44 12,-51 Z", "#F6F3EC", 1.6); t.Linha("M-1,-40.6 L-1,-48", "#B9B2A6", 1.3);
                t.Linha("M-15,-44 C-14.6,-36 -7,-30.6 -1,-30.6 C6,-30.6 13.4,-36 14,-44", "#4B4D59", 2);
                t.Linha("M-9,-27 L-9,-6 M-3,-28 L-3,-5 M3,-28 L3,-5 M9,-27 L9,-6", "#3B3D48", 1.5); t.Linha("M-21,-0.6 C-8,3 9,3 21,-0.6", "#4B4D59", 1.6);
            },
            NoBraco = (t, perto) => { t.Linha("M4,5 C7,6.6 9,6.4 11,5", "#4B4D59", 1.4); }, NoAntebraco = (t, perto) => { t.Linha("M12.4,-6 L12.4,6", "#4B4D59", 1.7); },
            NaCoxa = (t, perto) => { t.Linha("M4,6 C8,4 13,4 17,6 M9,-7 L14,-5", "#A39377", 1.4); }, NaCanela = (t, perto) => { t.Linha("M11,-6 C13,-2 13,2 11,6", "#A39377", 1.4); },
            Mania = "ergue", Objeto = Planner, Arremesso = CelularLonge, Efeito = Subindo(3, 196, 112, 58, (t, x, y) => { t.Bola(x, y, 8, "#F0913F", 1.4); t.Linha(G("M{0:0.#},{1:0.#} l3,3.4 l5.4,-6.6", x - 4.2, y + 0.2), "#FFFFFF", 2.2); }),
            CaraNaMania = Feliz, Humores = new[] { Normal, Feliz, Sapeca }, Falas = new[] { "Entrei no modo caverna. Volto em seis meses, tá?", "Então. São três passos. O primeiro é levantar daí.", "Isso não é cansaço. É dopamina barata, né?", "Quer sair na frente de 99%? Começa fechando essa aba.", "Eu hackeei o meu cérebro. A senha era dormir cedo.", "Triplique a sua produtividade. Só que três vezes zero...", "Não é sobre força bruta. É sobre voltar amanhã.", "Meu segundo cérebro lembra. O primeiro tá no café.", "Bom, escondi o meu celular de mim. Enfim, cadê?", "Um pouco todo dia. É chato? É. Funciona? Funciona.", "A motivação foi embora às nove. O hábito ficou, né?", "Cinco minutinhos? Eu anotei os últimos. Foram quarenta." }, Bronca = "{0}? Isso aí é dopamina barata, tá?" }
    };

    // Desenhados, à espera da aprovação. Só a ferramenta de fotos enxerga; quando tiver cenas e interações, a ficha passa para Todos.
    public static readonly Personagem[] Novos = { };

    static string G(string molde, params object[] n) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, molde, n); }
}
