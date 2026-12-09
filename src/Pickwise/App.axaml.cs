using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.WinUI.Notifications;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Pickwise.Models;
using Pickwise.Services;
using Pickwise.ViewModels;
using Pickwise.Views;
using System.Runtime.InteropServices;

namespace Pickwise;

public partial class App : Application
{
    private const string NormalTitle = "Pickwise";
    private const string MatchFoundTitle = "Pickwise - Match Found";
    private TrayIcon? _trayIcon;
    private MainWindow? _mainWindow;
    private GlobalHotkey? _hotkey;
    private LcuEventStream? _eventStream;
    private AppPhase _lastPhase = AppPhase.WaitingForLeagueClient;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var log = new LocalDiagnosticLog();
            var viewModel = new MainViewModel(new KuncLcuClient(log), log);
            Localization.Apply(this, viewModel.SelectedLanguageCode);
            _mainWindow = new MainWindow
            {
                DataContext = viewModel,
            };
            desktop.MainWindow = _mainWindow;
            SetupTray(desktop, viewModel, log);
            SetupReadyCheckAlert(viewModel, log);
            _mainWindow.Opened += (_, _) => SetupHotkey(viewModel, log);
            _eventStream = new LcuEventStream(log, viewModel.RequestRefresh);
            _eventStream.Start();
            desktop.Exit += (_, _) =>
            {
                _eventStream?.Dispose();
                _hotkey?.Dispose();
                _trayIcon?.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void SetupTray(IClassicDesktopStyleApplicationLifetime desktop, MainViewModel viewModel, LocalDiagnosticLog log)
    {
        if (_mainWindow is null)
        {
            return;
        }

        try
        {
            var show = new NativeMenuItem(Localization.Translate("ShowPickwise", viewModel.SelectedLanguageCode));
            show.Click += (_, _) => ShowMainWindow();

            var accept = new NativeMenuItem(Localization.Translate("AcceptReadyCheck", viewModel.SelectedLanguageCode))
            {
                Command = viewModel.AcceptCommand
            };
            var decline = new NativeMenuItem(Localization.Translate("DeclineReadyCheck", viewModel.SelectedLanguageCode))
            {
                Command = viewModel.DeclineCommand
            };

            var exit = new NativeMenuItem(Localization.Translate("Exit", viewModel.SelectedLanguageCode));
            exit.Click += (_, _) =>
            {
                _hotkey?.Dispose();
                _trayIcon?.Dispose();
                desktop.Shutdown();
            };

            _trayIcon = new TrayIcon
            {
                Icon = new WindowIcon(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "avalonia-logo.ico")),
                ToolTipText = NormalTitle,
                IsVisible = true,
                Menu = new NativeMenu
                {
                    Items =
                    {
                        show,
                        accept,
                        decline,
                        exit,
                    }
                }
            };
            _trayIcon.Clicked += (_, _) => ShowMainWindow();
        }
        catch (Exception exception)
        {
            log.Error("Tray setup failed", exception);
        }
    }

    private void SetupHotkey(MainViewModel viewModel, LocalDiagnosticLog log)
    {
        try
        {
            _hotkey = new GlobalHotkey(
                _mainWindow!,
                GlobalHotkey.ModControl | GlobalHotkey.ModShift,
                GlobalHotkey.KeyA,
                () =>
                {
                    if (viewModel.CanRespondReadyCheck)
                    {
                        viewModel.AcceptCommand.Execute(null);
                    }
                    else
                    {
                        ShowMainWindow();
                    }
                });

            if (!_hotkey.TryRegister())
            {
                log.Info("Global hotkey could not be registered");
            }
        }
        catch (Exception exception)
        {
            log.Error("Global hotkey setup failed", exception);
        }
    }

    private void SetupReadyCheckAlert(MainViewModel viewModel, LocalDiagnosticLog log)
    {
        if (OperatingSystem.IsWindows())
        {
            try
            {
                // The compatibility manager registers the unpackaged app AUMID and COM activator.
                ToastNotificationManagerCompat.CreateToastNotifier();
            }
            catch (Exception exception)
            {
                log.Error("Ready Check toast registration failed", exception);
            }
        }

        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(MainViewModel.Phase))
            {
                return;
            }

            if (ShouldShowReadyCheckAlert(_lastPhase, viewModel.Phase))
            {
                SetAlertState(true);
                PlayReadyCheckSound(log);
                ShowReadyCheckToast(log);
                ShowMainWindow();
                FlashMainWindow();
            }
            else if (ShouldClearReadyCheckAlert(_lastPhase, viewModel.Phase))
            {
                SetAlertState(false);
            }

            _lastPhase = viewModel.Phase;
        };
    }

    public static bool ShouldShowReadyCheckAlert(AppPhase lastPhase, AppPhase currentPhase) =>
        currentPhase == AppPhase.ReadyCheck && lastPhase != AppPhase.ReadyCheck;

    public static bool ShouldClearReadyCheckAlert(AppPhase lastPhase, AppPhase currentPhase) =>
        currentPhase != AppPhase.ReadyCheck && lastPhase == AppPhase.ReadyCheck;

    private static void PlayReadyCheckSound(LocalDiagnosticLog log)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            Console.Beep(1200, 700);
        }
        catch (Exception exception)
        {
            log.Error("Ready Check beep failed", exception);
            _ = MessageBeep(0xFFFFFFFF);
        }
    }

    private static void ShowReadyCheckToast(LocalDiagnosticLog log)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            new ToastContentBuilder()
                .AddText("Pickwise - Match Found")
                .AddText("Ready Check needs your response.")
                .Show();
        }
        catch (Exception exception)
        {
            log.Error("Ready Check toast failed", exception);
        }
    }

    private void SetAlertState(bool matchFound)
    {
        var title = matchFound ? MatchFoundTitle : NormalTitle;
        if (_mainWindow is not null)
        {
            _mainWindow.Title = title;
        }

        if (_trayIcon is not null)
        {
            _trayIcon.ToolTipText = title;
        }
    }

    private void ShowMainWindow()
    {
        if (_mainWindow is null)
        {
            return;
        }

        _mainWindow.Show();
        _mainWindow.WindowState = WindowState.Normal;
        _mainWindow.Activate();
    }

    private void FlashMainWindow()
    {
        if (!OperatingSystem.IsWindows() || _mainWindow?.TryGetPlatformHandle() is not IPlatformHandle handle)
        {
            return;
        }

        var info = new FlashWindowInfo
        {
            Size = (uint)Marshal.SizeOf<FlashWindowInfo>(),
            Window = handle.Handle,
            Flags = FlashAll | FlashTimerNoForeground,
            Count = 5,
            Timeout = 0,
        };
        _ = FlashWindowEx(ref info);
    }

    [DllImport("user32.dll")]
    private static extern bool MessageBeep(uint type);

    [DllImport("user32.dll")]
    private static extern bool FlashWindowEx(ref FlashWindowInfo info);

    private const uint FlashAll = 0x00000003;
    private const uint FlashTimerNoForeground = 0x0000000C;

    private struct FlashWindowInfo
    {
        public uint Size;
        public IntPtr Window;
        public uint Flags;
        public uint Count;
        public uint Timeout;
    }
}
