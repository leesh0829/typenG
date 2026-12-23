namespace typenG;

public partial class App : System.Windows.Application
{
    internal InstalledUpdates.DesktopUpdateService Updates { get; private set; } = null!;
    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        Updates = new InstalledUpdates.DesktopUpdateService("typenG", "leesh0829/typenG",
            message => System.Windows.MessageBox.Show(message, "typenG", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes,
            message => System.Windows.MessageBox.Show(message, "typenG"),
            message => { if (MainWindow is MainWindow window) window.UpdateMenu.Header = message; },
            () => { Shutdown(); return System.Threading.Tasks.Task.CompletedTask; });
    }
}
