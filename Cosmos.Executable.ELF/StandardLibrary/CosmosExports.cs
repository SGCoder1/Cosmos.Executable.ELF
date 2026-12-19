using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal static unsafe class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "envargs")]
        internal static void _Mng_envargs(int* argc, byte*** argv)
        {
            if (ElfReader.ExecutingReader is null)
            {
                throw new InvalidOperationException("No executing image is running.");
            }

            *argc = ElfReader.ExecutingReader.ArgCount;
            *argv = ElfReader.ExecutingReader.ArgValues;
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
        internal static void _Mng_write(byte* value)
        {
            InteropBridge.InitializedBridge.Write(Marshal.PtrToStringAnsi((nint)value));
        }

        [UnmanagedCallersOnly(EntryPoint = "wrline")]
        internal static void _Mng_wrline(byte* value)
        {
            InteropBridge.InitializedBridge.WriteLine(Marshal.PtrToStringAnsi((nint)value));
        }
    }
}
