using Cosmos.Kernel.System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal static unsafe partial class CosmosExports
    {
        [UnmanagedCallersOnly(EntryPoint = "calloc")]
        internal static void* _Mng_calloc(nuint objLen, nuint objSize) => NativeMemory.Alloc(objLen, objSize);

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
        internal static void _Mng_exit(int code) => throw new ImageExitException(code);

        [UnmanagedCallersOnly(EntryPoint = "execelf")]
        internal static NFuncCallResult _Mng_execelf(byte* path, int argc, byte** argv)
        {
            string? p = Marshal.PtrToStringAnsi((nint)path);
            if (p is null)
            {
                return NFuncCallResult.VarNull;
            }

            ElfReader reader = ElfReader.Open(File.OpenRead(p));
            reader.LoadImage();
            reader.ExecuteBlocking(argc, argv);
            return NFuncCallResult.Success;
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
        internal static void _Mng_free(void* ptr) => NativeMemory.Free(ptr);

        [UnmanagedCallersOnly(EntryPoint = "halt")]
        internal static void _Mng_halt() => Power.Halt();

        [UnmanagedCallersOnly(EntryPoint = "int_tostring")]
        internal static byte* _Mng_int_tostring(int value, byte* fmt)
        {
            string? f = Marshal.PtrToStringAnsi((nint)fmt);
            string s = value.ToString(f);
            return (byte*)Marshal.StringToHGlobalUni(s);
        }

        [UnmanagedCallersOnly(EntryPoint = "malloc")]
        internal static void* _Mng_malloc(nuint size) => NativeMemory.Alloc(size);

        [UnmanagedCallersOnly(EntryPoint = "memcmp")]
        internal static int _Mng_memcmp(void* left, void* right, nuint length)
        {
            Span<byte> sLhs = new(left, (int)length);
            Span<byte> sRhs = new(right, (int)length);
            return sLhs.SequenceCompareTo(sRhs);
        }

        [UnmanagedCallersOnly(EntryPoint = "memcpy")]
        internal static void* _Mng_memcpy(void* dst, void* src, nuint length)
        {
            Unsafe.CopyBlockUnaligned(ref *(byte*)dst, ref *(byte*)src, (uint)length);
            return dst;
        }

        [UnmanagedCallersOnly(EntryPoint = "memccpy")]
        internal static void* _Mng_memccpy(void* dst, void* src, byte c, nuint length)
        {
            byte* pBDst = (byte*)dst;
            byte* pBSrc = (byte*)src;

            for (nuint i = 0; i < length; i++)
            {
                *pBDst++ = *pBSrc++;
                if (*pBSrc == c)
                {
                    return pBDst + i + 1;
                }
            }

            return dst;
        }

        [UnmanagedCallersOnly(EntryPoint = "memmove")]
        internal static void* _Mng_memmove(void* dst, void* src, nuint length)
        {
            NativeMemory.Copy(src, dst, length);
            return dst;
        }

        [UnmanagedCallersOnly(EntryPoint = "memset")]
        internal static void* _Mng_memset(void* dst, byte value, nuint length)
        {
            NativeMemory.Fill(dst, length, value);
            return dst;
        }

        [UnmanagedCallersOnly(EntryPoint = "putc")]
        internal static void _Mng_putc(byte c) => Console.Write((char)c);

        [UnmanagedCallersOnly(EntryPoint = "realloc")]
        internal static void* _Mng_realloc(void* ptr, nuint size) => NativeMemory.Realloc(ptr, size);

        [UnmanagedCallersOnly(EntryPoint = "rdchar")]
        internal static char _Mng_rdchar() => (char)Console.Read();

        [UnmanagedCallersOnly(EntryPoint = "rdline")]
        internal static int _Mng_rdline(void* buffer, nuint length)
        {
            string? line = Console.ReadLine();

            nuint actualLength = (nuint)(line?.Length ?? 0);
            if (actualLength > length)
            {
                actualLength = length;
            }

            int result = Encoding.ASCII.GetBytes(line ?? string.Empty, new Span<byte>(buffer, (int)Math.Min(length, actualLength)));
            *((byte*)buffer + actualLength) = 0;
            return result;
        }

        [UnmanagedCallersOnly(EntryPoint = "strcmp")]
        internal static int _Mng_strcmp(void* left, void* right)
        {
            byte* bLhs = (byte*)left;
            byte* bRhs = (byte*)right;

            byte vLhs = *bLhs;
            byte vRhs = *bRhs;
            while (vLhs != '\0' && vRhs != '\0')
            {
                if (vLhs != vRhs)
                {
                    return vLhs - vRhs;
                }

                vLhs = *(++bLhs);
                vRhs = *(++bRhs);
            }

            return 0;
        }

        [UnmanagedCallersOnly(EntryPoint = "strlen")]
        internal static nuint _Mng_strlen(byte* s)
        {
            return (nuint)ReusableExports._cosmosrt_strlen(s);
        }

        [UnmanagedCallersOnly(EntryPoint = "strncmp")]
        internal static int _Mng_strncmp(void* left, void* right, nuint length)
        {
            byte* pBLhs = (byte*)left;
            byte* pBRhs = (byte*)right;

            while (length > 0)
            {
                byte vLhs = *pBLhs;
                byte vRhs = *pBRhs;

                if (vLhs != vRhs || vLhs == '\0' || vRhs == '\0')
                {
                    return vLhs - vRhs;
                }

                length--;
            }

            return 0;
        }

        [UnmanagedCallersOnly(EntryPoint = "substr")]
        internal static byte* _Mng_substr(byte* str, byte* sub)
        {
            int foundLen = 0;
            int subLen = ReusableExports._cosmosrt_strlen(sub);
            byte* subStart = sub;

            if (subLen == 0)
            {
                return str;
            }

            while (*str != '\0')
            {
                if (*str != *sub)
                {
                    foundLen = 0;
                    sub = subStart;
                    continue;
                }

                if (foundLen == subLen)
                {
                    return str;
                }

                foundLen++;
                sub++;
                str++;
            }

            return null;
        }

        [UnmanagedCallersOnly(EntryPoint = "write")]
        internal static void _Mng_write(byte* value) => Console.Write(Marshal.PtrToStringAnsi((nint)value));

        [UnmanagedCallersOnly(EntryPoint = "wrline")]
        internal static void _Mng_wrline(byte* value) => Console.WriteLine(Marshal.PtrToStringAnsi((nint)value));
    }
}
