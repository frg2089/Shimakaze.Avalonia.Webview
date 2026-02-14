using Avalonia.Controls;
using Avalonia.Platform;

namespace Shimakaze.WebView.Common;

public abstract class PlatformWebView : Control
{
    protected TopLevel? TopLevel => TopLevel.GetTopLevel(this);
    protected IPlatformHandle? PlatformHandle => TopLevel?.TryGetPlatformHandle();

    public abstract void NavigateTo(string uri);
}
