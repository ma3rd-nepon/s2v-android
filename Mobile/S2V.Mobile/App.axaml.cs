using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using S2V.Mobile.Navigation;
using S2V.Mobile.Services;
using S2V.Mobile.ViewModels;
using S2V.Mobile.Views;

namespace S2V.Mobile;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var navigation = new NavigationService();
        var shell = new ShellViewModel(navigation);
        navigation.NavigateTo(new PackageViewModel(MobilePlatformServices.FilePicker, navigation));

        if (ApplicationLifetime is IActivityApplicationLifetime activityLifetime)
        {
            activityLifetime.MainViewFactory = () => new ShellView { DataContext = shell };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewLifetime)
        {
            singleViewLifetime.MainView = new ShellView { DataContext = shell };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
