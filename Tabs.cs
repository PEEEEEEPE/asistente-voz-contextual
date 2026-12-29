using System.Diagnostics;
using System.Windows.Automation;

namespace AsistentePC;

// Busca una pestaña por su nombre y pasa a ella
static class Tabs
{
    public static bool Select(string name)
    {
        var isTab = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem);
        foreach (var process in Process.GetProcesses())
        {
            if (!(process.ProcessName is "opera" or "chrome" or "msedge") || process.MainWindowHandle == IntPtr.Zero) continue;
            var window = AutomationElement.FromHandle(process.MainWindowHandle);
            foreach (AutomationElement tab in window.FindAll(TreeScope.Descendants, isTab))
            {
                if (!tab.Current.Name.Contains(name, StringComparison.CurrentCultureIgnoreCase)) continue;
                if (tab.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var select)) ((SelectionItemPattern)select).Select();
                else if (tab.TryGetCurrentPattern(InvokePattern.Pattern, out var invoke)) ((InvokePattern)invoke).Invoke();
                else continue;
                Actions.SetForegroundWindow(process.MainWindowHandle);
                return true;
            }
        }
        return false;
    }
}
