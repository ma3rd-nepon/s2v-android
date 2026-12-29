using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using S2V.Mobile.Navigation;

namespace S2V.Mobile.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;

    public ShellViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        _navigation.PropertyChanged += OnNavigationPropertyChanged;
    }

    public ViewModelBase? CurrentPage => _navigation.CurrentPage;

    public bool CanGoBack => _navigation.CanGoBack;

    [RelayCommand]
    private void GoBack()
    {
        _navigation.GoBack();
    }

    private void OnNavigationPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(INavigationService.CurrentPage))
        {
            OnPropertyChanged(nameof(CurrentPage));
        }
        else if (e.PropertyName == nameof(INavigationService.CanGoBack))
        {
            OnPropertyChanged(nameof(CanGoBack));
        }
    }
}
