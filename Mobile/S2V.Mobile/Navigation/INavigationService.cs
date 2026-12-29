using System.ComponentModel;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Navigation;

public interface INavigationService : INotifyPropertyChanged
{
    ViewModelBase? CurrentPage { get; }

    bool CanGoBack { get; }

    void NavigateTo(ViewModelBase page);

    void GoBack();
}
