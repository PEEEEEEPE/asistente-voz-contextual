using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace AsistentePC;

// La clave de la IA se guarda cifrada: solo tu usuario de Windows puede leerla
static class Keys
{
    public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsistentePC");
    public static readonly string[] Steps =
    {
        "Qué es: una llave personal de Groq para que Lumi use la IA a tu nombre. Es gratis, con límites.",
        "1.  Pulsa \"Conectar la IA\": se abre la página de Groq. Entra con Google o tu correo.",
        "2.  Pulsa \"Create API Key\" y ponle de nombre Lumi.",
        "3.  Copia la llave (empieza con gsk_). Lumi la detecta y la guarda cifrada: no tienes que pegarla.",
        "No la compartas: es solo tuya."
    };

    static string Saved => Path.Combine(Folder, "clave.dat");
    const string Groq = "https://api.groq.com/openai/v1/chat/completions";

    public static bool IsGroq =>
        Environment.GetEnvironmentVariable("AI_URL") is not string url || url.StartsWith("https://api.groq.com/");

    public static void Load()
    {
        try
        {
            if (File.Exists(Saved))
                Use(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Saved), null, DataProtectionScope.CurrentUser)));
        }
        catch (CryptographicException) { } // archivo copiado de otra PC: se ignora
    }

    static bool waiting;

    // La clave copiada, si la hay
    static string? Copied()
    {
        try
        {
            var text = Clipboard.ContainsText() ? Clipboard.GetText().Trim() : "";
            return text.Length >= 24 && text.StartsWith("gsk_") && text.Skip(4).All(char.IsAsciiLetterOrDigit) ? text : null;
        }
        catch (System.Runtime.InteropServices.COMException) { return null; } // otra app está usando el portapapeles
    }

    // Un solo paso: abre la página de Groq y se conecta sola en cuanto copias la clave
    public static async Task<bool> Connect()
    {
        if (waiting) return false;
        waiting = true;
        try
        {
            var key = Copied();
            if (key == null)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://console.groq.com/keys") { UseShellExecute = true });
                for (int i = 0; i < 300 && key == null; i++) { await Task.Delay(1000); key = Copied(); }
                if (key == null) return false;
            }
            await Check(key);
            Directory.CreateDirectory(Folder);
            File.WriteAllBytes(Saved, ProtectedData.Protect(Encoding.UTF8.GetBytes(key), null, DataProtectionScope.CurrentUser));
            if (Copied() == key) Clipboard.Clear();
            Use(key);
            return true;
        }
        finally { waiting = false; }
    }

    // Prueba la clave antes de guardarla (no gasta cupo)
    static async Task Check(string key)
    {
        using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        http.DefaultRequestHeaders.Authorization = new("Bearer", key);
        using var response = await http.GetAsync("https://api.groq.com/openai/v1/models");
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("Groq no aceptó esa clave. Crea una nueva y cópiala completa.");
        response.EnsureSuccessStatusCode();
    }

    public static void Disconnect()
    {
        File.Delete(Saved);
        foreach (var name in new[] { "AI_KEY", "AI_URL", "AI_MODEL" }) Environment.SetEnvironmentVariable(name, null);
    }

    static void Use(string key)
    {
        // Solo para este programa; la clave de Groq nunca se manda a otro servicio
        Environment.SetEnvironmentVariable("AI_KEY", key);
        Environment.SetEnvironmentVariable("AI_URL", Groq);
        Environment.SetEnvironmentVariable("AI_MODEL", "openai/gpt-oss-120b");
    }
}
