using Cosmos.Kernel.System.Graphics;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    unsafe partial class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "win_create")]
        internal static NativeWindow* _Mng_win_create(int width, int height)
        {
            return InteropBridge.InitializedBridge.CreateWindow(width, height);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_destroy")]
        internal static void _Mng_win_destroy(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.DestroyWindow(window);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_get_content")]
        internal static _NativeCanvas* _Mng_win_get_content(NativeWindow* window)
        {
            GCHandle<Canvas> cvs = InteropBridge.InitializedBridge.GetCanvasFromWindow(window);
            return (_NativeCanvas*)GCHandle<Canvas>.ToIntPtr(cvs);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_get_name")]
        internal static byte* _Mng_win_get_name(NativeWindow* window)
        {
            return InteropBridge.InitializedBridge.GetUtf8StringFromWindow(window);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_get_size")]
        internal static void _Mng_win_get_size(NativeWindow* window, int* width, int* height)
        {
            InteropBridge.InitializedBridge.GetWindowSize(window, ref *width, ref *height);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "win_get_pos")]
        internal static void _Mng_win_get_pos(NativeWindow* window, int* x, int* y)
        {
            InteropBridge.InitializedBridge.GetWindowPosition(window, ref *x, ref *y);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_hide")]
        internal static void _Mng_win_hide(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.SetWindowVisibility(window, false);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_set_name")]
        internal static void _Mng_win_set_name(NativeWindow* window, byte* name)
        {
            InteropBridge.InitializedBridge.SetUtf8StringForWindow(window, name);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_set_size")]
        internal static void _Mng_win_set_size(NativeWindow* window, int width, int height)
        {
            InteropBridge.InitializedBridge.SetWindowSize(window, width, height);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_show")]
        internal static void _Mng_win_show(NativeWindow* window)
        {
            InteropBridge.InitializedBridge.SetWindowVisibility(window, true);
        }

        [UnmanagedCallersOnly(EntryPoint = "win_visible")]
        internal static bool _Mng_win_visible(NativeWindow* window, int* x, int* y)
        {
            return InteropBridge.InitializedBridge.GetWindowVisibility(window);
        }
    }
}
