using Cosmos.Kernel.System.Graphics;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    unsafe partial class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "wnd_create")]
        internal static NativeWindow* _Mng_wnd_create(int width, int height)
        {
            return InteropBridge.InitializedBridge.CreateWindow(width, height);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_destroy")]
        internal static void _Mng_wnd_destroy(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.DestroyWindow(window);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_get_content")]
        internal static _Native_Canvas* _Mng_wnd_get_content(NativeWindow* window)
        {
            GCHandle<Canvas> cvs = InteropBridge.InitializedBridge.GetCanvasFromWindow(window);
            return (_Native_Canvas*)GCHandle<Canvas>.ToIntPtr(cvs);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_get_name")]
        internal static byte* _Mng_wnd_get_name(NativeWindow* window)
        {
            return InteropBridge.InitializedBridge.GetUtf8StringFromWindow(window);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_get_size")]
        internal static int _Mng_wnd_get_size(NativeWindow* window, int* width, int* height)
        {
            return InteropBridge.InitializedBridge.GetWindowSize(window, ref *width, ref *height);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_hide")]
        internal static void _Mng_wnd_hide(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.SetWindowVisibility(window, false);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_set_name")]
        internal static void _Mng_wnd_set_name(NativeWindow* window, byte* name)
        {
            InteropBridge.InitializedBridge.SetUtf8StringForWindow(window, name);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_set_size")]
        internal static void _Mng_wnd_set_size(NativeWindow* window, int width, int height)
        {
            InteropBridge.InitializedBridge.SetWindowSize(window, width, height);
        }

        [UnmanagedCallersOnly(EntryPoint = "wnd_show")]
        internal static void _Mng_wnd_show(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.SetWindowVisibility(window, true);
        }
    }
}
