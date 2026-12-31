using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Automation;

namespace AsistentePC;

// Lee los títulos de las pestañas abiertas sin activarlas, sin clics y sin abrir nada
static class Pages
{
    static List<string> Titles()
    {
        var titles = new List<string>();
        var isTab = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem);
        foreach (var process in Process.GetProcesses())
        {
            if (!(process.ProcessName is "opera" or "chrome" or "msedge") || process.MainWindowHandle == IntPtr.Zero) continue;
            var window = AutomationElement.FromHandle(process.MainWindowHandle);
            foreach (AutomationElement tab in window.FindAll(TreeScope.Descendants, isTab))
                titles.Add(tab.Current.Name);
        }
        return titles;
    }

    public static async Task Check(string site)
    {
        var titles = await Background.Run(Titles);
        if (titles.Count == 0) { await Task.Delay(1000); titles = await Background.Run(Titles); } // el navegador puede tardar

        var tab = titles.FirstOrDefault(t => t.Contains(site, StringComparison.OrdinalIgnoreCase));
        string answer;
        if (tab == null) answer = $"No veo una pestaña de {site} abierta. Déjala abierta y vuelve a preguntar.";
        else
        {
            var count = Regex.Match(tab, @"\((\d+)\+?\)");
            answer = count.Success
                ? $"El título de {site} marca {count.Groups[1].Value} sin leer."
                : $"El título de {site} no marca nada sin leer.";
        }
        Voice.Speak(answer);
    }
}
