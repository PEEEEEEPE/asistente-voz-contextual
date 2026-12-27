using System.Globalization;
using System.Windows.Automation;

namespace AsistentePC;

// Lee lo visible en tus páginas, con tu sesión ya iniciada. No hace clic ni envía nada
static class Pages
{
    public static async Task<List<string>> Find(string site, params string[] wanted)
    {
        await Actions.GoTo(site); // va a la ventana o abre la página
        var compare = CultureInfo.InvariantCulture.CompareInfo;
        var found = new List<string>();
        // El navegador puede tardar en entregar el contenido: se intenta varias veces
        for (int attempt = 0; attempt < 4 && found.Count == 0; attempt++)
        {
            await Task.Delay(1500);
            var window = AutomationElement.FromHandle(Actions.GetForegroundWindow());
            found = window.FindAll(TreeScope.Descendants, Condition.TrueCondition)
                .Cast<AutomationElement>()
                .Select(e => e.Current.Name)
                .Where(n => n.Length < 300 && wanted.Any(w =>
                    compare.IndexOf(n, w, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0))
                .Distinct().Take(5).ToList();
        }
        return found;
    }

    public static async Task Check(string site)
    {
        var found = await Find(site, "no leido", "sin leer", "unread");
        Voice.Speak(found.Count == 0
            ? $"No veo nada sin leer en {site}, pero revísalo tú."
            : $"En {site} veo: " + string.Join(". ", found));
    }
}
