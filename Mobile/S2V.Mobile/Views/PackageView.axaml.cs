using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using S2V.Mobile.Models;
using S2V.Mobile.ViewModels;

namespace S2V.Mobile.Views;

public partial class PackageView : UserControl
{
    private static readonly TimeSpan LongPressDuration = TimeSpan.FromMilliseconds(500);
    private const double LongPressMoveTolerance = 24;

    private TopLevel? _topLevel;
    private Point _sidebarSwipeStart;
    private bool _sidebarSwipeTracking;
    private DispatcherTimer? _longPressTimer;
    private object? _longPressTargetContext;
    private Point _longPressPosition;
    private bool _longPressTriggered;
    private bool _suppressNextTap;

    public PackageView()
    {
        InitializeComponent();
        Root.AddHandler(PointerPressedEvent, OnItemPointerPressed, RoutingStrategies.Tunnel);
        Root.AddHandler(PointerMovedEvent, OnItemPointerMoved, RoutingStrategies.Tunnel);
        Root.AddHandler(PointerReleasedEvent, OnItemPointerReleased, RoutingStrategies.Tunnel);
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
        CancelLongPress();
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

    private void OnSearchInFolderMenuClick(object? sender, RoutedEventArgs e)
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
        if (_suppressNextTap)
        {
            _suppressNextTap = false;
            return;
        }

        if (sender is Control { DataContext: PackageTreeNode node } && DataContext is PackageViewModel viewModel)
        {
            viewModel.OpenTreeNode(node);
        }
    }

    private void OnRowTapped(object? sender, TappedEventArgs e)
    {
        if (_suppressNextTap)
        {
            _suppressNextTap = false;
            return;
        }

        if (sender is Control { DataContext: PackageRow row } && DataContext is PackageViewModel viewModel)
        {
            viewModel.OpenRow(row);
        }
    }

    private void OnRowSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PackageViewModel && FileList.SelectedItem is not null)
        {
            FileList.SelectedItem = null;
        }
    }

    private void OnItemPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not PackageViewModel || e.Source is not Control source)
        {
            return;
        }

        var targetContext = source.DataContext;
        if (targetContext is not PackageRow && targetContext is not PackageTreeNode)
        {
            return;
        }

        if (e.GetCurrentPoint(Root).Properties.IsRightButtonPressed)
        {
            return;
        }

        CancelLongPress();
        _suppressNextTap = false;
        _longPressTargetContext = targetContext;
        _longPressPosition = e.GetPosition(Root);
        _longPressTriggered = false;

        var timer = new DispatcherTimer
        {
            Interval = LongPressDuration,
        };
        timer.Tick += OnLongPressTimerTick;
        _longPressTimer = timer;
        timer.Start();
    }

    private void OnItemPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_longPressTimer is null)
        {
            return;
        }

        var position = e.GetPosition(Root);
        if (Math.Abs(position.X - _longPressPosition.X) > LongPressMoveTolerance
            || Math.Abs(position.Y - _longPressPosition.Y) > LongPressMoveTolerance)
        {
            CancelLongPress();
        }
    }

    private void OnItemPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        var triggered = _longPressTriggered;
        CancelLongPress();

        if (triggered)
        {
            e.Handled = true;
        }
    }

    private void OnLongPressTimerTick(object? sender, EventArgs e)
    {
        if (DataContext is not PackageViewModel viewModel || _longPressTargetContext is null)
        {
            CancelLongPress();
            return;
        }

        if (_longPressTargetContext is PackageRow row)
        {
            viewModel.OpenContextMenuForRow(row);
        }
        else if (_longPressTargetContext is PackageTreeNode node)
        {
            viewModel.OpenContextMenuForNode(node);
        }
        else
        {
            CancelLongPress();
            return;
        }

        if (!viewModel.IsContextMenuOpen)
        {
            CancelLongPress();
            return;
        }

        _longPressTriggered = true;
        _suppressNextTap = true;
        StopLongPressTimer();
        ShowContextMenuAt(_longPressPosition);
    }

    private void StopLongPressTimer()
    {
        if (_longPressTimer is not null)
        {
            _longPressTimer.Stop();
            _longPressTimer.Tick -= OnLongPressTimerTick;
            _longPressTimer = null;
        }
    }

    private void CancelLongPress()
    {
        StopLongPressTimer();
        _longPressTargetContext = null;
        _longPressTriggered = false;
    }

    private void ShowContextMenuAt(Point position)
    {
        ContextMenuPanel.RenderTransform = null;
        var fallbackWidth = ContextMenuPanel.Width > 0 ? ContextMenuPanel.Width : 230;
        var itemCount = DataContext is PackageViewModel { IsContextMenuFolder: true } ? 5 : 4;
        var fallbackHeight = 16 + 30 + (itemCount * 42);

        Dispatcher.UIThread.Post(() =>
        {
            var bounds = Root.Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            ContextMenuPanel.Measure(Size.Infinity);
            var desired = ContextMenuPanel.DesiredSize;
            var width = desired.Width > 1 ? desired.Width : fallbackWidth;
            var height = desired.Height > 1 ? desired.Height : fallbackHeight;

            var x = Math.Max(8, Math.Min(position.X, Math.Max(8, bounds.Width - width - 8)));
            var y = Math.Max(8, Math.Min(position.Y, Math.Max(8, bounds.Height - height - 8)));
            ContextMenuPanel.RenderTransform = new TranslateTransform(x, y);
        });
    }

    private void OnContextMenuScrimPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is PackageViewModel viewModel)
        {
            viewModel.CloseContextMenuCommand.Execute(null);
        }

        e.Handled = true;
    }

    private async void OnCopyNameMenuClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        var text = viewModel.GetContextMenuCopyName();
        viewModel.CloseContextMenuCommand.Execute(null);

        if (!string.IsNullOrEmpty(text))
        {
            await CopyToClipboardAsync(text);
        }
    }

    private async void OnCopyUrlMenuClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not PackageViewModel viewModel)
        {
            return;
        }

        var text = viewModel.GetContextMenuCopyUrl();
        viewModel.CloseContextMenuCommand.Execute(null);

        if (!string.IsNullOrEmpty(text))
        {
            await CopyToClipboardAsync(text);
        }
    }

    private async Task CopyToClipboardAsync(string text)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard is not null)
        {
            await clipboard.SetTextAsync(text);
        }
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
