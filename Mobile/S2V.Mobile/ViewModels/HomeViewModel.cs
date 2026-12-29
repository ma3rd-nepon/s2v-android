using CommunityToolkit.Mvvm.Input;
using S2V.Mobile.Navigation;
using S2V.Mobile.Services;

namespace S2V.Mobile.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly IFilePickerService _filePicker;

    public HomeViewModel(INavigationService navigation, IFilePickerService filePicker)
    {
        _navigation = navigation;
        _filePicker = filePicker;
        Title = "S2Droid";
    }

    [RelayCommand]
    private void OpenPackage()
    {
        _navigation.NavigateTo(new PackageViewModel(_filePicker));
    }

    [RelayCommand]
    private void OpenImages()
    {
        _navigation.NavigateTo(new ImageViewModel());
    }

    [RelayCommand]
    private void OpenAudio()
    {
        _navigation.NavigateTo(new AudioViewModel());
    }

    [RelayCommand]
    private void OpenExport()
    {
        _navigation.NavigateTo(new ExportViewModel());
    }
}
