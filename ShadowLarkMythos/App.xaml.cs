using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace ShadowLarkMythos;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static Mutex? _mutex;
    private const string MutexName = "ShadowlarksOracle_SingleInstance_7F3A";

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;

        // ── SINGLE-INSTANCE GUARD ──────────────────────────────────
        _mutex = new Mutex(true, MutexName, out bool isNewInstance);
        if (!isNewInstance)
        {
            // Another instance is already running — bring it to the front and exit
            IntPtr hWnd = FindWindow(null, "Shadowlark's Oracle");
            if (hWnd != IntPtr.Zero)
            {
                ShowWindow(hWnd, 9); // SW_RESTORE
                SetForegroundWindow(hWnd);
            }
            Shutdown();
            return;
        }

        // ── SPLASH → MAIN WINDOW ORCHESTRATION ─────────────────────
        // 1. Show the splash FIRST — it's ultra-lightweight XAML
        var splash = new SplashWindow();
        splash.Show();

        // 2. CRITICAL: Wait for the splash to be fully rendered AND painted to screen.
        //    DispatcherPriority.Render forces all pending render operations to flush.
        //    Then we use ApplicationIdle so that the message pump has fully settled
        //    (processed mouse moves, screen redraws etc.) before we do ANY heavy work.
        splash.Dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));

        // 3. Defer MainWindow creation until the message pump is completely idle.
        //    ApplicationIdle is LOWER priority than Render, meaning the splash
        //    will be fully painted, composited, and visible before this runs.
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
        {
            var main = new MainWindow();
            main.SplashRef = splash;
            main.Show();
        }));
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"The Oracle has encountered a void rift:\n\n{e.Exception.Message}\n\nTrace: {e.Exception.StackTrace}", 
                        "Occult Error", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true; // Attempt to stay alive
    }
}
