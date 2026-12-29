using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile;

[RequiresUnreferencedCode(
    "Default implementation of ViewLocator involves reflection which may be trimmed away.",
    Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
        {
            return null;
        }

        var viewModelName = param.GetType().FullName;
        if (viewModelName is null)
        {
            return new TextBlock { Text = "View not found" };
        }

        var viewName = viewModelName.Replace(".ViewModels.", ".Views.", StringComparison.Ordinal);
        if (viewName.EndsWith("ViewModel", StringComparison.Ordinal))
        {
            viewName = viewName[..^"ViewModel".Length] + "View";
        }

        var type = Type.GetType(viewName);
        return type is not null
            ? (Control)Activator.CreateInstance(type)!
            : new TextBlock { Text = "Not Found: " + viewName };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
