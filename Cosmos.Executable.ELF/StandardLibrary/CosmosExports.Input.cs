using Cosmos.Kernel.System.Input;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    unsafe partial class CosmosExports
    {
        //
        // KeyboardManager impl
        //

        [UnmanagedCallersOnly(EntryPoint = "kb_poll_flags")]
        internal static KeyFlags _Mng_kb_poll_flags()
        {
            KeyFlags result = 0;
            if (KeyboardManager.IsEnabled)
            {
                result |= KeyFlags.ENABLED;
            }

            if (KeyboardManager.AltPressed)
            {
                result |= KeyFlags.ALT;
            }

            if (KeyboardManager.ShiftPressed)
            {
                result |= KeyFlags.SHIFT;
            }

            if (KeyboardManager.ControlPressed)
            {
                result |= KeyFlags.CTRL;
            }

            if (KeyboardManager.CapsLock)
            {
                result |= KeyFlags.CAPS;
            }

            if (KeyboardManager.NumLock)
            {
                result |= KeyFlags.NUM;
            }

            if (KeyboardManager.ScrollLock)
            {
                result |= KeyFlags.SCROLL;
            }

            return result;
        }

        [UnmanagedCallersOnly(EntryPoint = "kb_rdkey")]
        internal static bool _Mng_kb_rdkey(NativeKeyEvent* key)
        {
            bool status = KeyboardManager.TryReadKey(out KeyEvent? mngKey);
            if (mngKey is not null)
            {
                *key = new NativeKeyEvent
                {
                    key = mngKey.Key,
                    kchr = mngKey.KeyChar,
                    state = mngKey.Type
                };
            }

            return status;
        }

        [UnmanagedCallersOnly(EntryPoint = "kb_rdkeyb")]
        internal static NativeKeyEvent _Mng_kb_rdkeyb()
        {
            KeyEvent mngKey = KeyboardManager.ReadKey();
            NativeKeyEvent key = new()
            {
                key = mngKey.Key,
                kchr = mngKey.KeyChar,
                state = mngKey.Type
            };

            return key;
        }


        //
        // MouseManager impl
        //

        [UnmanagedCallersOnly(EntryPoint = "ms_poll_info")]
        internal static void _Mng_ms_poll_info(NativeMouseInfo* info)
        {
            MouseFlags flags = 0;
            if (MouseManager.IsEnabled)
            {
                flags |= MouseFlags.ENABLED;
            }

            if (MouseManager.LeftButton)
            {
                flags |= MouseFlags.LMB;
            }

            if (MouseManager.MiddleButton)
            {
                flags |= MouseFlags.MMB;
            }

            if (MouseManager.RightButton)
            {
                flags |= MouseFlags.RMB;
            }

            info->flags = flags;
            info->delta = MouseManager.ScrollDelta;
        }

        [UnmanagedCallersOnly(EntryPoint = "ms_get_pos")]
        internal static void _Mng_ms_get_pos(int* x, int* y)
        {
            *x = MouseManager.X;
            *y = MouseManager.Y;
        }
        
        [UnmanagedCallersOnly(EntryPoint = "ms_get_screensize")]
        internal static void _Mng_ms_get_screensize(int* w, int* h)
        {
            *w = MouseManager.ScreenWidth;
            *h = MouseManager.ScreenHeight;
        }

        [UnmanagedCallersOnly(EntryPoint = "ms_get_sensitivity")]
        internal static float _Mng_ms_get_sensitivity() => MouseManager.Sensitivity;

        [UnmanagedCallersOnly(EntryPoint = "ms_reset_scroll")]
        internal static void _Mng_ms_reset_scroll() => MouseManager.ResetScrollDelta();

        [UnmanagedCallersOnly(EntryPoint = "ms_set_pos")]
        internal static void _Mng_ms_set_pos(int x, int y) => MouseManager.SetPosition(x, y);

        [UnmanagedCallersOnly(EntryPoint = "ms_set_screensize")]
        internal static void _Mng_ms_set_screensize(int w, int h) => MouseManager.SetScreenSize(w, h);
    }
}
