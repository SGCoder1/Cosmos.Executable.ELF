using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    /// <summary>
    /// Opaque handle representing a stream object.
    /// </summary>
    public struct FILE;
    public struct NativeWindow;


    internal struct _Native_Image;
    internal struct _Native_Canvas;
    internal struct _Native_Font;

    [StructLayout(LayoutKind.Sequential)]
    internal struct _Native_Color
    {
        internal byte a;
        internal byte r;
        internal byte g;
        internal byte b;
    }
}
