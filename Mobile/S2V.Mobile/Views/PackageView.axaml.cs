using Avalonia.Controls;
using Avalonia.Input;
using S2V.Mobile.Models;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Views;

public partial class PackageView : UserControl
{
    public PackageView()
    {
        InitializeComponent();
    }

    private void OnFolderSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PackageViewModel viewModel && FolderTree.SelectedItem is PackageFolderNode folder)
        {
            viewModel.OpenFolder(folder.Node);
        }
    }

    private void OnRowSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not PackageViewModel viewModel || FileList.SelectedItem is not PackageRow row)
        {
            return;
        }

        FileList.SelectedItem = null;
        viewModel.OpenRow(row);
    }

    private void OnPathKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        viewModel.NavigateToPathCommand.Execute(viewModel.CurrentPath);
        e.Handled = true;
    }
}
