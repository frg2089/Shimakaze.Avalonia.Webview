using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

using Shimakaze.WebView.Common;
using Shimakaze.WebView.Linux;
using Shimakaze.WebView.Windows;

if (OperatingSystem.IsWindows())
{
    Thread.CurrentThread.SetApartmentState(ApartmentState.Unknown);
    Thread.CurrentThread.SetApartmentState(ApartmentState.STA);
}

AppBuilder.Configure<App>()
    .UsePlatformDetect()
    .StartWithClassicDesktopLifetime(args);


sealed class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow();
        base.OnFrameworkInitializationCompleted();
    }
}

sealed class MainWindow : Window
{
    private readonly PlatformWebView web;
    public MainWindow()
    {
        if (OperatingSystem.IsWindows())
            web = new WebView2();
        else if (OperatingSystem.IsLinux())
            web = new WebKit2Gtk();
        else
            throw new PlatformNotSupportedException();
        Content = web;
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        web.NavigateTo("http://example.com/");
    }
}