using Cosmos.Executable.ELF.StandardLibrary;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;

namespace Cosmos.Executable.ELF
{
    internal unsafe class x86_RelocationPatcher : IRelocationPatcher<Elf32Symbol>
    {
        private readonly ImageReader m_reader;

        internal x86_RelocationPatcher(ImageReader reader)
        {
            m_reader = reader;
        }

        public void ApplyRelocation(ReadOnlySpan<Elf32Symbol> symbols, ReadOnlySpan<byte> stringTable, uint symbolIndex, uint relType, uint relOffset)
        {
            ELF386_RelocationTypes rlcType = (ELF386_RelocationTypes)relType;
            if (rlcType == ELF386_RelocationTypes.JMP_SLOT)
            {
                Elf32Symbol symbol = symbols[(int)symbolIndex];
                uint target = symbol.value;
                string name;

                fixed (byte* pStringTable = stringTable)
                {
                    name = Encoding.ASCII.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pStringTable + symbol.name));
                }

                if (LibResources.ExportedSymbols.TryGetValue(name, out nint func))
                {
                    target = (uint)func;
                }

                BinaryPrimitives.WriteUInt64LittleEndian(MemoryMarshal.CreateSpan(ref m_reader.GetImageOffset(relOffset), 8), target);
                return;
            }

            throw new NotImplementedException();
        }
    }
}
