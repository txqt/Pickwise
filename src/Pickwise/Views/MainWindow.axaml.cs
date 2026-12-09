using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Input;
using Pickwise.ViewModels;

namespace Pickwise.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (TryGetPlatformHandle()?.Handle is { } handle && handle != IntPtr.Zero)
        {
            int enabled = 1;
            // DWMWA_USE_IMMERSIVE_DARK_MODE: the native title bar follows the app's dark theme.
            DwmSetWindowAttribute(handle, 20, ref enabled, sizeof(int));
        }
    }

    private void ChampionsList_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel
            && ChampionsList.SelectedItem is ChampionTileViewModel tile
            && viewModel.PickChampionTileCommand.CanExecute(tile))
        {
            viewModel.PickChampionTileCommand.Execute(tile);
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
