using CommunityToolkit.Mvvm.ComponentModel;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Navigation;

public sealed class NavigationService : ObservableObject, INavigationService
{
    private readonly Stack<ViewModelBase> _backStack = new();
    private ViewModelBase? _currentPage;

    public ViewModelBase? CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public bool CanGoBack => _backStack.Count > 0;

    public void NavigateTo(ViewModelBase page)
    {
        ArgumentNullException.ThrowIfNull(page);

        if (CurrentPage is not null)
        {
            _backStack.Push(CurrentPage);
        }

        CurrentPage = page;
        OnPropertyChanged(nameof(CanGoBack));
    }

    public void GoBack()
    {
        if (_backStack.Count == 0)
        {
            return;
        }

        CurrentPage = _backStack.Pop();
        OnPropertyChanged(nameof(CanGoBack));
    }
}
