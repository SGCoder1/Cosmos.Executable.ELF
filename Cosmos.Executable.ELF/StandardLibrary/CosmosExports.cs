using Cosmos.Kernel.System;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal static unsafe partial class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "calloc")]
        internal static void* _Mng_calloc(nuint objLen, nuint objSize)
        {
            return NativeMemory.Alloc(objLen, objSize);
        }
        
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
            throw new ImageExitException(code);
        }

        [UnmanagedCallersOnly(EntryPoint = "fclose")]
        internal static void _Mng_fclose(FILE* stream)
        {
            GCHandle<Stream> hStream = GCHandle<Stream>.FromIntPtr((nint)stream);
            hStream.Target.Close();
            hStream.Dispose();
        }

        [UnmanagedCallersOnly(EntryPoint = "fflush")]
        internal static void _Mng_fflush(FILE* stream)
        {
            GCHandle<Stream> hStream = GCHandle<Stream>.FromIntPtr((nint)stream);
            hStream.Target.Close();
        }

        [UnmanagedCallersOnly(EntryPoint = "fopen")]
        internal static FILE* _Mng_fopen(char* pPath, char* pModeStr)
        {
            string? path = Marshal.PtrToStringAnsi((nint)pPath);
            string? modeStr = Marshal.PtrToStringAnsi((nint)pModeStr) ?? "r";
            var mode = modeStr switch
            {
                "r" => FileMode.Open,
                "w" => FileMode.Create,
                "a" => FileMode.Append,
                _ => throw new ArgumentException("Invalid file mode."),
            };

            if (path is null)
            {
                throw new ArgumentNullException(nameof(pPath), "Path cannot be null.");
            }

            FileStream stream = new(path, mode);
            GCHandle<Stream> hStream = new(stream);
            return (FILE*)GCHandle<Stream>.ToIntPtr(hStream);
        }

        [UnmanagedCallersOnly(EntryPoint = "fread")]
        internal static nuint _Mng_fread(FILE* stream, void* buffer, nuint length)
        {
            GCHandle<Stream> hStream = GCHandle<Stream>.FromIntPtr((nint)stream);
            int len = hStream.Target.Read(new Span<byte>(buffer, (int)length));
            return (nuint)len;
        }
        
        [UnmanagedCallersOnly(EntryPoint = "free")]
        internal static void _Mng_free(void* ptr)
        {
            NativeMemory.Free(ptr);
        }

        [UnmanagedCallersOnly(EntryPoint = "halt")]
        internal static void _Mng_halt()
        {
            Power.Halt();
        }
        
        [UnmanagedCallersOnly(EntryPoint = "int_tostring")]
        internal static byte* _Mng_int_tostring(int value, byte* fmt)
        {
            string? f = Marshal.PtrToStringAnsi((nint)fmt);
            string s = value.ToString(f);
            return (byte*)Marshal.StringToHGlobalUni(s);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "malloc")]
        internal static void* _Mng_malloc(nuint size)
        {
            return NativeMemory.Alloc(size);
        }

        [UnmanagedCallersOnly(EntryPoint = "putc")]
        internal static void _Mng_putc(byte c)
        {
            Console.Write((char)c);
        }

        [UnmanagedCallersOnly(EntryPoint = "realloc")]
        internal static void* _Mng_realloc(void* ptr, nuint size)
        {
            return NativeMemory.Realloc(ptr, size);
        }

        [UnmanagedCallersOnly(EntryPoint = "write")]
        internal static void _Mng_write(byte* value)
        {
            Console.Write(Marshal.PtrToStringAnsi((nint)value));
        }

        [UnmanagedCallersOnly(EntryPoint = "wrline")]
        internal static void _Mng_wrline(byte* value)
        {
            Console.WriteLine(Marshal.PtrToStringAnsi((nint)value));
        }
    }
}
