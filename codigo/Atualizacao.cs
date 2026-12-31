using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;

// O programa instalado procura versão nova no GitHub e troca o próprio arquivo. É a única vez em que ele usa a internet, e não manda nada.
// Cada versão publicada tem o MeusShimejis.exe e o versao.txt, com o número dela e a soma SHA-256 do programa (.github/workflows/publicar.yml).
public static class Atualizacao
{
    const string Origem = "https://github.com/jeanlucasp-lab/meus-shimejis/releases";
    public static volatile bool Pronta; // o arquivo já foi trocado: falta só abrir de novo

    // Quem monta o programa em outra pasta, ou roda os testes, nunca é atualizado.
    static bool Instalado(string exe) { return string.Equals(exe, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Meus Shimejis\MeusShimejis.exe"), StringComparison.OrdinalIgnoreCase); }

    public static void Vigiar(Func<bool> ligada)
    {
        Assembly eu = Assembly.GetExecutingAssembly();
        if (!Instalado(eu.Location)) return;
        ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2, que o GitHub exige
        Thread.Sleep(20000); // deixa o Windows acabar de ligar
        while (!Pronta)
        {
            int minutos = 60;
            try { Pronta = ligada() && Buscar(Origem, eu.Location, eu.GetName().Version); }
            catch (Exception e) // sem internet, disco cheio, arquivo pela metade: nada disso pode fechar o programa
            {
                minutos = 5;
                try { File.WriteAllText(Path.Combine(Path.GetDirectoryName(eu.Location), "atualizacao.txt"), DateTime.Now + " não atualizou: " + e.Message); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
            Thread.Sleep(TimeSpan.FromMinutes(minutos));
        }
    }

    // Só troca se a versão for mais nova e o arquivo tiver chegado inteiro. O programa aberto pode ser renomeado, mas não apagado: ele vira o ".antigo".
    static bool Buscar(string origem, string exe, Version minha)
    {
        byte[] programa;
        using (var web = new WebClient())
        {
            string[] p = web.DownloadString(origem + "/latest/download/versao.txt").Trim().Split(' ');
            Version nova;
            if (p.Length != 2 || !Version.TryParse(p[0], out nova) || nova <= minha) return false;
            programa = web.DownloadData(origem + "/download/v" + nova + "/MeusShimejis.exe");
            using (var soma = SHA256.Create())
                if (!string.Equals(BitConverter.ToString(soma.ComputeHash(programa)).Replace("-", ""), p[1], StringComparison.OrdinalIgnoreCase)) throw new IOException("o arquivo da versão " + nova + " não chegou inteiro");
        }
        File.WriteAllBytes(exe + ".novo", programa);
        File.Delete(exe + ".antigo");
        File.Move(exe, exe + ".antigo");
        try { File.Move(exe + ".novo", exe); }
        catch { File.Move(exe + ".antigo", exe); throw; }
        return true;
    }
}
