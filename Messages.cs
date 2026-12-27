using System.Globalization;
using System.Windows.Automation;

namespace AsistentePC;

// Busca a una persona en las notificaciones de Windows (no entra en tus cuentas)
static class Messages
{
    public static async Task Check(string person)
    {
        Actions.Press(0x5B, 0x4E); // Windows + N: abre las notificaciones
        await Task.Delay(1500);
        var panel = AutomationElement.FromHandle(Actions.GetForegroundWindow());
        var compare = CultureInfo.InvariantCulture.CompareInfo;
        var found = panel.FindAll(TreeScope.Descendants, Condition.TrueCondition)
            .Cast<AutomationElement>()
            .Select(e => e.Current.Name)
            .Where(n => compare.IndexOf(n, person, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
            .Distinct().Take(3).ToList();
        Actions.Press(0x1B); // Esc: las cierra

        if (found.Count == 0) found = await Pages.Find("whatsapp", person);

        var answer = found.Count == 0
            ? $"No veo mensajes de {person}."
            : $"Sí, veo esto de {person}: " + string.Join(". ", found);
        Voice.Speak(answer);
    }
}
