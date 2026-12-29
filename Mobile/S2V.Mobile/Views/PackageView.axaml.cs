using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using S2V.Mobile.Models;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Views;

public partial class PackageView : UserControl
{
    private TopLevel? _topLevel;
    private Point _sidebarSwipeStart;
    private bool _sidebarSwipeTracking;

    public PackageView()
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
        if (DataContext is PackageViewModel viewModel && viewModel.HandleBack())
        {
            e.Handled = true;
        }
    }

    private void OnMenuButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is PackageViewModel viewModel)
        {
            viewModel.IsSidebarOpen = true;
        }
    }

    private void OnScrimPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is PackageViewModel viewModel)
        {
            viewModel.IsSidebarOpen = false;
        }
    }

    private void OnSidebarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not PackageViewModel { IsSidebarOpen: true })
        {
            return;
        }

        _sidebarSwipeStart = e.GetPosition(this);
        _sidebarSwipeTracking = true;
    }

    private void OnSidebarPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_sidebarSwipeTracking || DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        var position = e.GetPosition(this);
        var deltaX = position.X - _sidebarSwipeStart.X;
        var deltaY = position.Y - _sidebarSwipeStart.Y;

        if (deltaX < -64 && Math.Abs(deltaX) > Math.Abs(deltaY) * 1.2)
        {
            viewModel.IsSidebarOpen = false;
            _sidebarSwipeTracking = false;
        }
    }

    private void OnSidebarPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _sidebarSwipeTracking = false;
    }

    private void OnSidebarPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        _sidebarSwipeTracking = false;
    }

    private void OnOpenVpkMenuClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is PackageViewModel viewModel)
        {
            viewModel.IsSidebarOpen = false;
        }
    }

    private void OnSearchButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        Dispatcher.UIThread.Post(() =>
        {
            if (viewModel.IsSearchMode)
            {
                SearchBox.Focus();
            }
        });
    }

    private void OnTreeExpandClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control { DataContext: PackageTreeNode node } || DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        var verticalOffset = SidebarScroll.Offset;
        viewModel.ToggleTreeNode(node);
        Dispatcher.UIThread.Post(() => SidebarScroll.Offset = verticalOffset);
        e.Handled = true;
    }

    private void OnTreeNodeTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Control { DataContext: PackageTreeNode node } && DataContext is PackageViewModel viewModel)
        {
            viewModel.OpenTreeNode(node);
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
