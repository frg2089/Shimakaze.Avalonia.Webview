using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Shimakaze.WebView.Linux.PInvoke;

internal static partial class Gdk
{
    internal static partial class Window
    {
        [LibraryImport(Libraries.Gdk, EntryPoint = "gdk_window_destroy")]
        internal static partial void Destroy(nint gdk_window);
    }
    internal static partial class X11Window
    {
        [LibraryImport(Libraries.Gdk, EntryPoint = "gdk_x11_window_lookup_for_display")]
        internal static partial nint LookupForDisplay(nint display, nint window);
        [LibraryImport(Libraries.Gdk, EntryPoint = "gdk_x11_window_foreign_new_for_display")]
        internal static partial nint ForeignNewForDisplay(nint display, nint x_window);
    }

    internal static partial class Display
    {
        [LibraryImport(Libraries.Gdk, EntryPoint = "gdk_display_get_default")]
        internal static partial nint GetDefault();
    }
}
