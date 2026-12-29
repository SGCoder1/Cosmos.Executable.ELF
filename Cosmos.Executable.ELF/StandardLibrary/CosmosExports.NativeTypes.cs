using Cosmos.Kernel.System.Input;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    /// <summary>
    /// Opaque handle representing a stream object.
    /// </summary>
    public struct FILE;
    public struct NativeWindow;


    internal struct _NativeImage;
    internal struct _NativeCanvas;
    internal struct _NativeFont;

    [StructLayout(LayoutKind.Sequential)]
    internal struct _NativeColor
    {
        internal byte a;
        internal byte r;
        internal byte g;
        internal byte b;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeKeyEvent
    {
        internal Key key;
        internal char kchr;
        internal KeyEvent.KeyEventType state;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeMouseInfo
    {
        internal MouseFlags flags;
        internal int delta; // scroll delta
    }

    [StructLayout(LayoutKind.Sequential)]
    internal unsafe struct NativeThread
    {
        internal nuint id;
        internal NativeThreadState* state;
    }

    internal struct NativeThreadState
    {
        internal int result;
        internal bool detached;
        internal bool returned;
        internal nint threadHnd;
    }

    internal enum KeyFlags
    {
        ENABLED = 1,
        ALT = 2,
        SHIFT = 4,
        CTRL = 8,
        CAPS = 16,    // caps lock
        NUM = 32,     // num lock
        SCROLL = 64,  // scroll lock
    }

    internal enum MouseFlags
    {
        ENABLED = 1,  // mouse enabled
        LMB = 2,  // left mouse button
        MMB = 4,  // middle mouse button
        RMB = 8,  // right mouse button
    }

    internal enum ThreadResult
    {
        Success = 0,
        Error = 1,
        Busy = 0x0f,
        TimedOut = 0x1f,
        NoMem = 0xff,
    }

    internal enum NFuncCallResult
    {
        Success,
        VarNull,
    }
}
