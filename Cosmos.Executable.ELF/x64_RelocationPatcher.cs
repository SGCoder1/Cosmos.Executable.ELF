using Cosmos.Executable.ELF.StandardLibrary;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Cosmos.Executable.ELF
{
    internal unsafe class x64_RelocationPatcher : IRelocationPatcher<Elf64Symbol>
    {
        private ImageReader m_reader;

        internal x64_RelocationPatcher(ImageReader reader)
        {
            m_reader = reader;
        }

        public void ApplyRelocation(ReadOnlySpan<Elf64Symbol> symbols, ReadOnlySpan<byte> stringTable, uint symbolIndex, uint relType, uint relOffset)
        {
            ELF_X86_64_RelocationTypes rlcType = (ELF_X86_64_RelocationTypes)relType;
            if (rlcType == ELF_X86_64_RelocationTypes.JMP_SLOT)
            {
                Elf64Symbol symbol = symbols[(int)symbolIndex];
                ulong target = symbol.value;
                string name;

                fixed (byte* pStringTable = stringTable)
                {
                    name = Encoding.ASCII.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pStringTable + symbol.name));
                }

                if (LibResources.ExportedSymbols.TryGetValue(name, out nint func))
                {
                    target = (ulong)func;
                }

                BinaryPrimitives.WriteUInt64LittleEndian(MemoryMarshal.CreateSpan(ref m_reader.GetImageOffset(relOffset), 8), target);
                return;
            }

            throw new NotImplementedException();
        }
    }
}
