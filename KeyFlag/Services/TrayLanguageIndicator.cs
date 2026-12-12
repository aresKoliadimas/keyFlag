using KeyFlag.Core;
using KeyFlag.Graphics;
using System.Drawing;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace KeyFlag.Services;

public sealed class TrayLanguageIndicator : IDisposable
{
    private readonly Dispatcher _dispatcher;
    private readonly KeyboardLayoutDetector _detector = new();
    private readonly Forms.NotifyIcon _icon = new();
    private readonly Forms.ContextMenuStrip _menu = new();
    private readonly DispatcherTimer _timer;
    private KeyboardLayoutInfo? _current;
    private bool _disposed;

    public TrayLanguageIndicator(Dispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        _timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _timer.Tick += OnTick;
        _icon.ContextMenuStrip = _menu;
        _icon.Visible = true;
        BuildMenu("Detecting keyboard layout…");
        _icon.Icon = FlagIconFactory.Create(KeyboardLayoutInfo.Unknown(0));
        _icon.Text = "KeyFlag — Detecting layout";
    }

    public void Start()
    {
        UpdateLayout();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e) => UpdateLayout();

    private void UpdateLayout()
    {
        if (_disposed) return;
        KeyboardLayoutInfo layout;
        try { layout = _detector.Detect(); }
        catch (DllNotFoundException) { layout = KeyboardLayoutInfo.Unknown(0); }
        catch (EntryPointNotFoundException) { layout = KeyboardLayoutInfo.Unknown(0); }

        if (_current == layout) return;
        _current = layout;
        var newIcon = FlagIconFactory.Create(layout);
        var oldIcon = _icon.Icon;
        _icon.Icon = newIcon;
        oldIcon?.Dispose();
        _icon.Text = ClipTooltip($"KeyFlag — {layout.DisplayName}");
        BuildMenu(layout.DisplayName);
    }

    private void BuildMenu(string language)
    {
        foreach (Forms.ToolStripItem item in _menu.Items)
            item.Dispose();
        _menu.Items.Clear();
        _menu.Items.Add(new Forms.ToolStripMenuItem($"Current language: {language}") { Enabled = false });
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add(new Forms.ToolStripMenuItem("Settings") { Enabled = false });
        _menu.Items.Add(new Forms.ToolStripMenuItem("About KeyFlag", null, (_, _) => ShowAbout()));
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add(new Forms.ToolStripMenuItem("Exit", null, (_, _) => _dispatcher.BeginInvoke(() => System.Windows.Application.Current.Shutdown())));
    }

    private static void ShowAbout() => Forms.MessageBox.Show(
        "KeyFlag 0.1.0\nA lightweight keyboard language indicator.",
        "About KeyFlag", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Information);

    private static string ClipTooltip(string text) => text.Length <= 63 ? text : text[..63];

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _timer.Stop();
        _timer.Tick -= OnTick;
        _icon.Visible = false;
        _icon.ContextMenuStrip = null;
        _icon.Dispose();
        _menu.Dispose();
    }
}
