using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

// Quem baixa o MeusShimejis.exe solto e dá dois cliques: na primeira vez ele se instala sem janela nenhuma,
// reaproveitando o instalar.ps1 rodado escondido, e abre a cópia instalada. É a única parte que reproduz o instalador.
public static class Instalar
{
    static string ExeInstalado { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Meus Shimejis\MeusShimejis.exe"); } }

    // true só para a cópia baixada solta. A cópia já instalada e a que foi montada ao lado do código rodam em paz.
    static bool PrecisaInstalar(string eu)
    {
        if (string.Equals(eu, ExeInstalado, StringComparison.OrdinalIgnoreCase)) return false;
        return !File.Exists(Path.Combine(Path.GetDirectoryName(eu), @"codigo\MeusShimejis.cs"));
    }

    // Devolve true quando abriu a cópia instalada: o exe baixado então fecha, sem nunca mostrar janela.
    public static bool Garantir()
    {
        string eu = Assembly.GetExecutingAssembly().Location;
        if (!PrecisaInstalar(eu)) return false;
        try
        {
            if (!File.Exists(ExeInstalado)) Instalacao(eu);
            if (File.Exists(ExeInstalado)) { Process.Start(ExeInstalado); return true; }
        }
        catch (Exception) { } // deu errado: deixa o exe baixado abrir na marra, para a pessoa ao menos ver o personagem
        return false;
    }

    static void Instalacao(string origem)
    {
        string pasta = Path.Combine(Path.GetTempPath(), "instalar-shimejis");
        Directory.CreateDirectory(pasta);
        string script = Path.Combine(pasta, "instalar.ps1");
        using (Stream r = Assembly.GetExecutingAssembly().GetManifestResourceStream("instalar.ps1"))
        using (Stream f = File.Create(script)) r.CopyTo(f);
        var p = Process.Start(new ProcessStartInfo("powershell.exe",
            "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + script + "\" -Origem \"" + origem + "\" -SemAbrir")
            { UseShellExecute = false, CreateNoWindow = true });
        p.WaitForExit();
    }
}
