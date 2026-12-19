using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Cosmos.Executable.ELF
{
    internal unsafe struct ImageReader
    {
        private byte* m_imageBase;
        private nuint m_start;
        private nuint m_end;

        internal readonly nuint ImageBaseRVA => m_start;

        internal readonly nuint ImageEndRVA => m_end;

        internal ImageReader(byte* imageBase, nuint start, nuint end)
        {
            m_imageBase = imageBase;
            m_start = start;
            m_end = end;
        }

        internal readonly ref byte GetImageOffset(nuint virtualAddr)
        {
            return ref *(m_imageBase + (virtualAddr - m_start));
        }

        internal readonly ReadOnlySpan<T> GetImageChunk<T>(nuint virtualAddr, int rawSize) where T : unmanaged
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<byte, T>(ref GetImageOffset(virtualAddr)), rawSize / Unsafe.SizeOf<T>());
        }
    }
}
