using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLib
{
    internal static unsafe class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "envargs")]
        internal static void _Mng_envargs(int* argc, byte*** argv)
        {
            InteropBridge.InitializedBridge.GetEnvironmentArgs(argc, argv);
        }

        [UnmanagedCallersOnly(EntryPoint = "exit")]
        internal static void _Mng_exit(int code)
        {
            InteropBridge.InitializedBridge.ExitApp(code);
        }

        [UnmanagedCallersOnly(EntryPoint = "fclose")]
        internal static void _Mng_fclose(FILE* stream)
        {
            InteropBridge.InitializedBridge.CloseStream(stream);
        }

        [UnmanagedCallersOnly(EntryPoint = "fflush")]
        internal static void _Mng_fflush(FILE* stream)
        {
            InteropBridge.InitializedBridge.FlushStream(stream);
        }

        [UnmanagedCallersOnly(EntryPoint = "fopen")]
        internal static void _Mng_fopen(char* path, char* mode)
        {
            InteropBridge.InitializedBridge.OpenStream(Marshal.PtrToStringAnsi((nint)path), Marshal.PtrToStringAnsi((nint)mode));
        }

        [UnmanagedCallersOnly(EntryPoint = "fread")]
        internal static void _Mng_fread(FILE* stream, void* buffer, ulong length)
        {
            InteropBridge.InitializedBridge.ReadStream(stream, new Span<byte>(buffer, (int)length));
        }

        [UnmanagedCallersOnly(EntryPoint = "halt")]
        internal static void _Mng_halt()
        {
            InteropBridge.InitializedBridge.Halt();
        }

        [UnmanagedCallersOnly(EntryPoint = "putc")]
        internal static void _Mng_putc(char c)
        {
            InteropBridge.InitializedBridge.PutChar(c);
        }

        [UnmanagedCallersOnly(EntryPoint = "write")]
        internal static void _Mng_write(char* value)
        {
            InteropBridge.InitializedBridge.Write(Marshal.PtrToStringAnsi((nint)value));
        }

        [UnmanagedCallersOnly(EntryPoint = "wrline")]
        internal static void _Mng_wrline(char* value)
        {
            InteropBridge.InitializedBridge.WriteLine(Marshal.PtrToStringAnsi((nint)value));
        }
    }
}
