using System.Runtime.InteropServices;

namespace Shimakaze.WebView.Linux.PInvoke;

internal static partial class Gtk
{
    internal enum WindowType : int
    {
        GtkWindowToplevel = 0
    }

    internal enum GtkAlign : int
    {
        GtkAlignFill,
        GtkAlignStart,
        GtkAlignEnd,
        GtkAlignCenter,
        GtkAlignBaseline
    }

    public static class Events
    {
        public const string Destroy = "destroy";
        public const string Clicked = "clicked";
        public const string Changed = "changed";
    }

    internal static partial class Widget
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_set_halign")]
        internal static partial void SetHAlign(nint widget, GtkAlign align);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_set_valign")]
        internal static partial void SetVAlign(nint widget, GtkAlign align);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_hide")]
        internal static partial void Hide(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_show")]
        internal static partial void Show(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_show_all")]
        internal static partial void ShowAll(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_destroy")]
        internal static partial void Destroy(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_set_sensitive")]
        internal static partial void SetSensitive(nint widget, [MarshalAs(UnmanagedType.Bool)] bool sensitive);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_realize")]
        internal static partial void Realize(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_get_window")]
        internal static partial nint GetWindow(nint widget);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_widget_set_window")]
        internal static partial void SetWindow(nint gtk_window, nint gdk_window);
    }

    internal static partial class Entry
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_entry_new")]
        internal static partial nint New();

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_entry_set_max_length")]
        internal static partial void SetMaxLength(nint entry, int max);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_entry_get_text")]
        internal static partial nint GetText(nint entry);
    }

    internal static partial class Overlay
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_overlay_new")]
        internal static partial nint New();

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_overlay_add_overlay")]
        internal static partial void AddOverlay(nint overlay, nint widget);
    }

    internal static partial class Window
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_new")]
        internal static partial nint New(WindowType type);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_set_title", StringMarshalling = StringMarshalling.Utf8)]
        internal static partial void SetTitle(nint window, string title);


        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_fullscreen")]
        internal static partial void Fullscreen(nint window);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_unfullscreen")]
        internal static partial void UnFullscreen(nint window);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_maximize")]
        internal static partial void Maximize(nint window);
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_unmaximize")]
        internal static partial void UnMaximize(nint window);
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_iconify")]
        internal static partial void Iconify(nint window);
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_deiconify")]
        internal static partial void DeIconify(nint window);


        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_set_position")]
        internal static partial void SetPosition(nint window, WindowPosition position);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_set_default_size")]
        internal static partial void SetDefaultSize(nint window, int width, int height);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_window_set_icon")]
        internal static partial void SetIcon(nint window, nint icon);

        [LibraryImport(Libraries.Gtk, EntryPoint = "gdk_window_set_user_data")]
        internal static partial void SetUserData(nint gdk_window, nint gtk_window);
    }

    internal static partial class Image
    {

        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_image_new_from_animation")]
        internal static partial nint NewFromAnimation(nint animation);
    }

    internal static partial class Button
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_button_new_with_label",
            StringMarshalling = StringMarshalling.Utf8)]
        internal static partial nint NewWithLabel(string label);
    }

    internal static partial class Container
    {
        [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_container_add")]
        internal static partial void Add(nint container, nint widget);
    }

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_init", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial void Init(ref int argc, ref nint argv);

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_init_check")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool InitCheck(ref int argc, ref nint argv);

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_main")]
    internal static partial void Main();

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_main_iteration_do")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool MainIterationDo([MarshalAs(UnmanagedType.I1)] bool block);

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_events_pending")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool EventsPending();

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_main_quit")]
    internal static partial void MainQuit();



    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_vbox_new")]
    internal static partial nint VboxNew([MarshalAs(UnmanagedType.Bool)] bool homogeneous, int spacing);

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_box_pack_start")]
    internal static partial void BoxPackStart(nint box, nint child, [MarshalAs(UnmanagedType.Bool)] bool expand, [MarshalAs(UnmanagedType.Bool)] bool fill, uint padding);

    [LibraryImport(Libraries.Gtk, EntryPoint = "gtk_hbox_new")]
    internal static partial nint HBoxNew([MarshalAs(UnmanagedType.Bool)] bool homogeneous, uint spacing);
}