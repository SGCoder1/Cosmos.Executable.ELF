using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    internal readonly unsafe struct ImageReader
    {
        private readonly byte* m_imageBase;
        private readonly nuint m_start;
        private readonly nuint m_end;

        internal readonly nuint ImageBaseRVA => m_start;

        internal readonly nuint ImageEndRVA => m_end;

        internal readonly bool IsValid => m_imageBase != null;

        internal ReadOnlySpan<byte> WholeImage => new(m_imageBase, (int)(m_end - m_start));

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal readonly nuint CalculateImageOffset(nuint virtualAddr) => (nuint)(virtualAddr - m_start);

        internal readonly Span<T> GetImageChunk<T>(nuint virtualAddr, int rawSize) where T : unmanaged
        {
            return MemoryMarshal.CreateSpan(ref Unsafe.As<byte, T>(ref GetImageOffset(virtualAddr)), rawSize / Unsafe.SizeOf<T>());
        }
    }
}
