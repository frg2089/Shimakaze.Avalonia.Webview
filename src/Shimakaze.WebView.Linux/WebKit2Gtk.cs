using System.Diagnostics;

using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.X11.Interop;

using Shimakaze.WebView.Linux.PInvoke;

using static Shimakaze.WebView.Linux.PInvoke.WebKitGtk;

namespace Shimakaze.WebView.Linux;

public sealed class WebKit2Gtk : Common.PlatformWebView
{
    private nint _webView;
    private readonly Queue<Action> _afterInitialized = [];

    public WebKit2Gtk()
    {
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        Debug.Assert(PlatformHandle is { Handle: not 0 });
        _ = CreateWebKit2Gtk(PlatformHandle.Handle)
            .ContinueWith(async task =>
            {
                while (_afterInitialized.TryDequeue(out var action))
                    Dispatcher.UIThread.Invoke(action);
            });
    }

    private async Task CreateWebKit2Gtk(nint xid)
    {
        _webView = await GtkInteropHelper.RunOnGlibThread(() =>
        {
            var gtk_window = Gtk.Window.New(Gtk.WindowType.GtkWindowToplevel);

            Gtk.Widget.Realize(gtk_window);

            var gdk_window = Gtk.Widget.GetWindow(gtk_window);

            var webView = WebKitGtk.WebView.New();

            Gdk.Window.Destroy(gdk_window);

            var foreign_gdk_window = Gdk.X11Window.ForeignNewForDisplay(
                Gdk.Display.GetDefault(),
                xid);

            Gtk.Widget.SetWindow(gtk_window, foreign_gdk_window);

            Gtk.Window.SetUserData(foreign_gdk_window, gtk_window);

            Gtk.Container.Add(gtk_window, webView);
            //Gtk.Widget.Show(webView);
            Gtk.Widget.ShowAll(gtk_window);

            return webView;
        });
    }

    public override void NavigateTo(string uri)
    {
        if (_webView is 0)
        {
            _afterInitialized.Enqueue(() => NavigateTo(uri));
            return;
        }

        _ = GtkInteropHelper.RunOnGlibThread(() =>
        {
            WebKitGtk.WebView.LoadUri(_webView, uri);
            return 0;
        }).Result;
    }
}

