using System.Windows.Automation;

namespace AsistentePC;

// Pulsa un botón o menú por su nombre en la ventana activa
static class Ui
{
    public static async Task Press(string name)
    {
        var window = AutomationElement.FromHandle(Actions.GetForegroundWindow());
        for (int attempt = 0; attempt < 6; attempt++)
        {
            var current = window;
            bool pressed = await Background.Run(() =>
            {
                var item = Find(current, name);
                if (item != null) Activate(item);
                return item != null;
            });
            if (pressed) { await Task.Delay(700); return; }
            await Task.Delay(400);
            window = AutomationElement.FromHandle(Actions.GetForegroundWindow());
        }
        throw new ArgumentException($"No veo \"{name}\" en esta ventana.");
    }

    static AutomationElement? Find(AutomationElement window, string name)
    {
        foreach (var option in new[] { name, name + "...", name + "…" })
        {
            var found = window.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, option, PropertyConditionFlags.IgnoreCase));
            if (found != null) return found;
        }
        // Algunos botones tienen texto extra después del nombre
        return window.FindAll(TreeScope.Descendants, Condition.TrueCondition)
            .Cast<AutomationElement>()
            .FirstOrDefault(e => e.Current.Name.StartsWith(name, StringComparison.CurrentCultureIgnoreCase)
                && (e.TryGetCurrentPattern(InvokePattern.Pattern, out _) || e.TryGetCurrentPattern(SelectionItemPattern.Pattern, out _)));
    }

    static void Activate(AutomationElement item)
    {
        if (item.TryGetCurrentPattern(InvokePattern.Pattern, out var invoke)) ((InvokePattern)invoke).Invoke();
        else if (item.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out var expand)) ((ExpandCollapsePattern)expand).Expand();
        else if (item.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var select)) ((SelectionItemPattern)select).Select();
        else
        {
            var p = item.GetClickablePoint();
            Actions.Click((int)p.X, (int)p.Y);
        }
    }
}
