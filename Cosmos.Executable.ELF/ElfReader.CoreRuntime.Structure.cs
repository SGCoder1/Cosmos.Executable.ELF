using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    partial class ElfReader
    {
        protected unsafe bool TryLoadSection(Elf32ProgramHeader header)
        {
            ProgramHeaderType type = (ProgramHeaderType)header.type;
            ProgramHeaderFlags flags = (ProgramHeaderFlags)header.flags;
            ProgramHeaderFlags pflRX = ProgramHeaderFlags.Readable | ProgramHeaderFlags.Executable;

            if (m_imageBase == null)
            {
                return false;
            }

            if ((flags & pflRX) == pflRX)
            {
                CopyProgramSegment(header.virtualAddr, header.fileOffset, header.fileSize);
                return true;
            }

            if (type == ProgramHeaderType.Loadable)
            {
                if ((flags & ProgramHeaderFlags.Executable) != 0)
                {
                    if (header.memorySize != header.fileSize) // I believe that they should be the same...
                    {
                        throw new InvalidOperationException("The code execution segment (.text) is malformed.");
                    }

                    Span<byte> codeBytes = MemoryMarshal.CreateSpan(ref *(m_imageBase + header.virtualAddr), (int)header.memorySize);
                    m_reader.BaseStream.Seek(header.fileOffset, SeekOrigin.Begin);
                    m_reader.Read(codeBytes);

                    int index = codeBytes.IndexOfAnyExcept((byte)0);
                    if (index < 0)
                    {
                        throw new InvalidOperationException("Bytes for the .text section should not be all zeros.");
                    }

                    m_code.rva = header.virtualAddr;
                    m_code.length = header.memorySize;
                    m_executable = true;
                }
                else
                {
                    if (header.fileSize > header.memorySize)
                    {
                        throw new InvalidOperationException("Content size is bigger than the memory allocation.");
                    }

                    CopyProgramSegment(header.virtualAddr, header.fileOffset, header.fileSize);

                    m_data.rva = header.virtualAddr;
                    m_data.length = header.fileSize;
                    m_bss.rva = header.virtualAddr + header.fileSize;
                    m_bss.length = header.memorySize - header.fileSize;
                }

                return true;
            }

            return false;
        }

        protected unsafe bool TryLoadSection(Elf64ProgramHeader header)
        {
            ProgramHeaderType type = (ProgramHeaderType)header.type;
            ProgramHeaderFlags flags = (ProgramHeaderFlags)header.flags;
            ProgramHeaderFlags pflRX = ProgramHeaderFlags.Readable | ProgramHeaderFlags.Executable;

            if (type != ProgramHeaderType.Loadable)
            {
                return false;
            }

            if (m_imageBase == null)
            {
                return false;
            }

            if ((flags & pflRX) == pflRX)
            {
                CopyProgramSegment((nuint)header.virtualAddr, header.fileOffset, (nuint)header.fileSize);
                return true;
            }

            if ((flags & ProgramHeaderFlags.Executable) != 0)
            {
                // Found the .text section :)

                if (header.memorySize != header.fileSize) // I believe that they should be the same...
                {
                    throw new InvalidOperationException("The code execution segment (.text) is malformed.");
                }

                Span<byte> codeBytes = MemoryMarshal.CreateSpan(ref *(m_imageBase + header.virtualAddr), (int)header.memorySize);
                m_reader.BaseStream.Seek((long)header.fileOffset, SeekOrigin.Begin);
                m_reader.Read(codeBytes);

                int index = codeBytes.IndexOfAnyExcept((byte)0);
                if (index < 0)
                {
                    throw new InvalidOperationException("Bytes for the .text section should not be all zeros.");
                }

                m_code.rva = header.virtualAddr;
                m_code.length = header.memorySize;
                m_executable = true;
            }
            else
            {
                if (header.fileSize > header.memorySize)
                {
                    throw new InvalidOperationException("Content size is bigger than the memory allocation.");
                }

                CopyProgramSegment((nuint)header.virtualAddr, header.fileOffset, (nuint)header.fileSize);

                long remaining = (long)(header.memorySize - header.fileSize);
                if (remaining > 0)
                {
                    nuint imageOffset = (nuint)header.virtualAddr - m_imageStart;
                    NativeMemory.Fill(m_imageBase + imageOffset + header.fileSize, (nuint)remaining, 0);
                    
                    m_bss.rva = header.virtualAddr + header.fileSize;
                    m_bss.length = (ulong)remaining;
                }

                m_data.rva = header.virtualAddr;
                m_data.length = header.fileSize;

            }

            return true;

        }

        protected unsafe bool TryLoadDynamic(IRelocationPatcher<Elf64Symbol> patcher, Elf64ProgramHeader header)
        {
            if ((ProgramHeaderType)header.type != ProgramHeaderType.Dyanmic)
            {
                return false;
            }

            List<ulong> dynamicDepNames = [];

            m_reader.BaseStream.Position = (long)header.fileOffset;

            Elf64DynamicInfo[] dynInfos = new Elf64DynamicInfo[header.fileSize / (ulong)Unsafe.SizeOf<Elf64DynamicInfo>()];
            for (int i = 0; i < dynInfos.Length; i++)
            {
                dynInfos[i] = m_reader.Read<Elf64DynamicInfo>();
            }

            uint symentSize = 0;
            uint ptrelJump = 0;
            uint ptrelSize = 0;
            DynamicInfoType ptrelType = 0;
            DynamicInfoTypeFlags dynFlags = 0;
            ExtendedDynamicInfoType extDynInfo = 0;

            for (int i = 0; i < dynInfos.Length; i++)
            {
                Elf64DynamicInfo dyn = dynInfos[i];
                DynamicInfoType dynType = (DynamicInfoType)dyn.entryType;

                switch (dynType)
                {
                    case DynamicInfoType.EndMark: goto DT_END_MARK;
                    case DynamicInfoType.RefNeeded:
                        dynamicDepNames.Add(dyn.valueOrPtr);
                        continue;
                    case DynamicInfoType.PltRelocSize:
                        ptrelSize = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.PltOrGot:
                        m_auxInfo.pltOrGotRVA = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.StringTable:
                        m_auxInfo.stringTableRVA = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.SymbolTable:
                        m_auxInfo.symbolTableRVA = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.StringTableSize:
                        m_auxInfo.stringTableSize = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.SymbolEntrySize:
                        symentSize = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.InitFunc:
                        m_fnInfo.initFn = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.FiniFunc:
                        m_fnInfo.finiFn = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.PltRelocType:
                        ptrelType = (DynamicInfoType)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.PltRelocsJmp:
                        ptrelJump = (uint)dyn.valueOrPtr;
                        continue;
                }

                switch (dynType)
                {
                    case DynamicInfoType.InitArrayFunc:
                        m_fnInfo.initArrayFn = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.FiniArrayFunc:
                        m_fnInfo.finiArrayFn = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.InitArrayFuncSize:
                        m_fnInfo.initArrayFnSize = (ushort)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.FiniArrayFuncSize:
                        m_fnInfo.finiArrayFnSize = (ushort)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.LoadObjFlags:
                        dynFlags = (DynamicInfoTypeFlags)dyn.valueOrPtr;
                        continue;
                }

                if (dynType == DynamicInfoType.ExtendedFlags)
                {
                    extDynInfo = (ExtendedDynamicInfoType)dyn.valueOrPtr;
                    continue;
                }

                ;
            }

        DT_END_MARK:
            if (!m_executable)
            {
                m_executable = (extDynInfo & ExtendedDynamicInfoType.PositionIndependent) != 0;
            }

            for (int i = 0; i < dynamicDepNames.Count; i++)
            {
                // TODO: Get loading libraries
            }

            ReadOnlySpan<Elf64Symbol> symbols = GetDynamicSymbolSection<Elf64Symbol>();
            ReadOnlySpan<byte> stringTable = GetImageChunk<byte>(m_auxInfo.stringTableRVA, (int)m_auxInfo.stringTableSize);

            // Also process relocations in the same step
            if (ptrelJump == 0 || ptrelSize == 0)
            {
                return true;
            }

            switch (ptrelType)
            {
                case DynamicInfoType.Reloc:
                    {
                        ReadOnlySpan<Elf64Relocation> relocs = new(m_imageBase + ptrelJump, (int)ptrelSize / Unsafe.SizeOf<Elf64Relocation>());
                        for (int i = 0; i < relocs.Length; i++)
                        {
                            Elf64Relocation reloc = relocs[i];
                            uint idx = (uint)(reloc.r_info >> 32);
                            uint type = (uint)(reloc.r_info & 0xFFFF_FFFF);

                            patcher.ApplyRelocation(symbols, stringTable, idx, type, (uint)reloc.r_offset);
                        }
                        break;
                    }
                case DynamicInfoType.RelocAddend:
                    {
                        ReadOnlySpan<Elf64RelocationAddend> relocs = GetImageChunk<Elf64RelocationAddend>(ptrelJump, (int)ptrelSize); 
                        for (int i = 0; i < relocs.Length; i++)
                        {
                            Elf64RelocationAddend reloc = relocs[i];
                            uint idx = (uint)(reloc.r_info >> 32);
                            uint type = (uint)(reloc.r_info & 0xFFFF_FFFF);

                            patcher.ApplyRelocation(symbols, stringTable, idx, type, (uint)reloc.r_offset);
                        }
                        break;
                    }
            }

            return true;
        }

        protected void SetEntryPoint(ulong value) => m_fnInfo.entryFn = value;

        protected unsafe bool AllocateImageBase(nuint start, nuint end)
        {
            try
            {
                m_imageBase = (byte*)NativeMemory.Alloc(end - start);
                m_imageStart = start;
                m_imageEnd = end;
                m_image = new(m_imageBase, start, end);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private unsafe bool CopyProgramSegment(nuint virtualAddr, ulong fileOffset, nuint length)
        {
            nuint imageOffset = virtualAddr - m_imageStart;

            m_reader.BaseStream.Seek((long)fileOffset, SeekOrigin.Begin);
            m_reader.Read(MemoryMarshal.CreateSpan(ref *(m_imageBase + imageOffset), (int)length));
            return true;
        }

        protected unsafe ref byte GetImageOffset(nuint virtualAddr)
        {
            return ref *(m_imageBase + (virtualAddr - m_imageStart));
        }

        private ReadOnlySpan<T> GetImageChunk<T>(nuint virtualAddr, int rawSize) where T : unmanaged
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<byte, T>(ref GetImageOffset(virtualAddr)), rawSize / Unsafe.SizeOf<T>());
        }

        private unsafe ReadOnlySpan<TSymbols> GetDynamicSymbolSection<TSymbols>() where TSymbols : unmanaged
        {
            if (typeof(TSymbols) != typeof(Elf32Symbol) &&
                typeof(TSymbols) != typeof(Elf64Symbol))
            {
                throw new InvalidOperationException("Symbol type must be [Elf32/Elf64]Symbol.");
            }

            ReadOnlySpan<byte> wholeImage = new(m_imageBase, (int)(m_imageEnd - m_imageStart));
            return MemoryMarshal.Cast<byte, TSymbols>(wholeImage.Slice((int)(m_auxInfo.symbolTableRVA - m_imageStart)));
        }

        protected unsafe IRelocationPatcher<Elf64Symbol> Create64BitPatcher(uint arch)
        {
            return (ElfArchitecture)arch switch
            {
                ElfArchitecture.x64 or ElfArchitecture.x86_64 => new x64_RelocationPatcher(new(m_imageBase, m_imageStart, m_imageEnd)),
                _ => throw new InvalidOperationException("Unsupported architecture for 64-bit patcher."),
            };
        }
    }
}
