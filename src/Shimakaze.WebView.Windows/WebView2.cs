using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;

using Avalonia.Controls;
using Avalonia.Threading;

using Microsoft.Web.WebView2.Core;

namespace Shimakaze.WebView.Windows;

[SupportedOSPlatform("windows")]
public sealed class WebView2 : Common.PlatformWebView
{
    private CoreWebView2Environment? _environment;
    private CoreWebView2Controller? _controller;
    private readonly Queue<Action> _afterInitialized = [];

    public WebView2()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Microsoft WebView 2 are only supported on Windows!");
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();

        Debug.Assert(PlatformHandle is { Handle: not 0 });
        _ = CreateWebView2(PlatformHandle.Handle)
            .ContinueWith(async task =>
            {
                while (_afterInitialized.TryDequeue(out var action))
                    Dispatcher.UIThread.Invoke(action);
            });
    }

    private async Task CreateWebView2(nint hWnd)
    {
        _environment = await CoreWebView2Environment.CreateAsync();
        _controller = await _environment.CreateCoreWebView2ControllerAsync(hWnd);
    }

    private void InitSize()
    {
        if (_controller is null)
        {
            _afterInitialized.Enqueue(InitSize);
            return;
        }

        _controller.SetBoundsAndZoomFactor(
            new((int)Bounds.X, (int)Bounds.Y, (int)Bounds.Width, (int)Bounds.Height),
            TopLevel?.RenderScaling ?? 1.0);
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);

        InitSize();
    }

    public override void NavigateTo(string uri)
    {
        if (_controller is null)
        {
            _afterInitialized.Enqueue(() => NavigateTo(uri));
            return;
        }

        _controller.CoreWebView2.Navigate(uri);
    }
}
