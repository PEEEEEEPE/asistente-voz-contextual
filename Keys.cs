using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace AsistentePC;

// La clave de la IA se guarda cifrada: solo tu usuario de Windows puede leerla
static class Keys
{
    public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AsistentePC");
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

    public static void Connect()
    {
        var key = Clipboard.ContainsText() ? Clipboard.GetText().Trim() : "";
        if (!key.StartsWith("gsk_") || key.Any(char.IsWhiteSpace))
            throw new InvalidOperationException("Crea una clave gratis en console.groq.com, cópiala y di: conectar ia");
        Directory.CreateDirectory(Folder);
        File.WriteAllBytes(Saved, ProtectedData.Protect(Encoding.UTF8.GetBytes(key), null, DataProtectionScope.CurrentUser));
        Clipboard.Clear();
        Use(key);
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
