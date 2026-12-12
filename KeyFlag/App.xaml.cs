using KeyFlag.Services;
using System.Windows;

namespace KeyFlag;

public partial class App : Application
{
    private TrayLanguageIndicator? _indicator;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _indicator = new TrayLanguageIndicator(Dispatcher);
        _indicator.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _indicator?.Dispose();
        base.OnExit(e);
    }
}
