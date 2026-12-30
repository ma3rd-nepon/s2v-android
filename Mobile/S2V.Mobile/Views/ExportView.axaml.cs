using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using S2V.Mobile.Models;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Views;

public partial class ExportView : UserControl
{
    private TopLevel? _topLevel;

    public ExportView()
    {
        InitializeComponent();
        AttachedToVisualTree += OnAttachedToVisualTree;
        DetachedFromVisualTree += OnDetachedFromVisualTree;
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel is not null)
        {
            _topLevel.BackRequested += OnTopLevelBackRequested;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            if (DataContext is ExportViewModel viewModel)
            {
                await viewModel.EnsureStorageAccessAsync();
            }
        });
    }

    private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_topLevel is not null)
        {
            _topLevel.BackRequested -= OnTopLevelBackRequested;
            _topLevel = null;
        }
    }

    private void OnTopLevelBackRequested(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ExportViewModel viewModel)
        {
            viewModel.CancelExportCommand.Execute(null);
            e.Handled = true;
        }
    }

    private void OnStorageSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not ExportViewModel viewModel || StorageList.SelectedItem is not StorageRow row)
        {
            return;
        }

        StorageList.SelectedItem = null;
        viewModel.OpenStorageRow(row);
    }
}
