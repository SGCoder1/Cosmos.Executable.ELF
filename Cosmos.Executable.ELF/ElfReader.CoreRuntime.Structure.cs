using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    partial class ElfReader
    {
        private protected bool TryLoadSection(ElfCompatProgramHeader header)
        {
            ProgramHeaderType type = (ProgramHeaderType)header.type;
            ProgramHeaderFlags flags = (ProgramHeaderFlags)header.flags;
            ProgramHeaderFlags pflRX = ProgramHeaderFlags.Readable | ProgramHeaderFlags.Executable;

            if (type != ProgramHeaderType.Loadable)
            {
                return false;
            }

            if (!m_image.IsValid)
            {
                return false;
            }

            if ((flags & pflRX) == pflRX)
            {
                CopyProgramSegment(header.virtualAddr, header.fileOffset, header.fileSize);
                return true;
            }

            if ((flags & ProgramHeaderFlags.Executable) != 0)
            {
                // Found the .text section :)

                if (header.memorySize != header.fileSize) // I believe that they should be the same...
                {
                    throw new InvalidOperationException("The code execution segment (.text) is malformed.");
                }

                Span<byte> codeBytes = m_image.GetImageChunk<byte>(header.virtualAddr, (int)header.memorySize);
                m_reader.BaseStream.Seek((long)header.fileOffset, SeekOrigin.Begin);
                m_reader.Read(codeBytes);

                int index = codeBytes.IndexOfAnyExcept((byte)0);
                if (index < 0)
                {
                    throw new InvalidOperationException("Bytes for the .text section should not be all zeros.");
                }

                m_executable = true;
            }
            else
            {
                if (header.fileSize > header.memorySize)
                {
                    throw new InvalidOperationException("Content size is bigger than the memory allocation.");
                }

                CopyProgramSegment(header.virtualAddr, header.fileOffset, header.fileSize);

                long remaining = (long)(header.memorySize - header.fileSize);
                if (remaining > 0)
                {
                    Span<byte> remainBytes = m_image.GetImageChunk<byte>(header.virtualAddr + header.fileSize, (int)remaining);
                    remainBytes.Clear();
                }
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
                        m_fnInfo.initFn = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.FiniFunc:
                        m_fnInfo.finiFn = (uint)dyn.valueOrPtr;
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
                        m_fnInfo.initArrayFn = (uint)dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.FiniArrayFunc:
                        m_fnInfo.finiArrayFn = (uint)dyn.valueOrPtr;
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
            ReadOnlySpan<byte> stringTable = m_image.GetImageChunk<byte>(m_auxInfo.stringTableRVA, (int)m_auxInfo.stringTableSize);

            // Also process relocations in the same step
            if (ptrelJump == 0 || ptrelSize == 0)
            {
                return true;
            }

            switch (ptrelType)
            {
                case DynamicInfoType.Reloc:
                    {
                        ReadOnlySpan<Elf64Relocation> relocs = m_image.GetImageChunk<Elf64Relocation>(ptrelJump, (int)ptrelSize);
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
                        ReadOnlySpan<Elf64RelocationAddend> relocs = m_image.GetImageChunk<Elf64RelocationAddend>(ptrelJump, (int)ptrelSize);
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

        protected unsafe bool TryLoadDynamic(IRelocationPatcher<Elf32Symbol> patcher, Elf32ProgramHeader header)
        {
            if ((ProgramHeaderType)header.type != ProgramHeaderType.Dyanmic)
            {
                return false;
            }

            List<ulong> dynamicDepNames = [];

            m_reader.BaseStream.Position = header.fileOffset;

            Elf32DynamicInfo[] dynInfos = new Elf32DynamicInfo[header.fileSize / (uint)Unsafe.SizeOf<Elf32DynamicInfo>()];
            for (int i = 0; i < dynInfos.Length; i++)
            {
                dynInfos[i] = m_reader.Read<Elf32DynamicInfo>();
            }

            uint symentSize = 0;
            uint ptrelJump = 0;
            uint ptrelSize = 0;
            DynamicInfoType ptrelType = 0;
            DynamicInfoTypeFlags dynFlags = 0;
            ExtendedDynamicInfoType extDynInfo = 0;

            for (int i = 0; i < dynInfos.Length; i++)
            {
                Elf32DynamicInfo dyn = dynInfos[i];
                DynamicInfoType dynType = (DynamicInfoType)dyn.entryType;

                switch (dynType)
                {
                    case DynamicInfoType.EndMark: goto DT_END_MARK;
                    case DynamicInfoType.RefNeeded:
                        dynamicDepNames.Add(dyn.valueOrPtr);
                        continue;
                    case DynamicInfoType.PltRelocSize:
                        ptrelSize = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.PltOrGot:
                        m_auxInfo.pltOrGotRVA = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.StringTable:
                        m_auxInfo.stringTableRVA = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.SymbolTable:
                        m_auxInfo.symbolTableRVA = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.StringTableSize:
                        m_auxInfo.stringTableSize = dyn.valueOrPtr;
                        continue;
                    case DynamicInfoType.SymbolEntrySize:
                        symentSize = dyn.valueOrPtr;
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
                        ptrelJump = dyn.valueOrPtr;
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

            ReadOnlySpan<Elf32Symbol> symbols = GetDynamicSymbolSection<Elf32Symbol>();
            ReadOnlySpan<byte> stringTable = m_image.GetImageChunk<byte>(m_auxInfo.stringTableRVA, (int)m_auxInfo.stringTableSize);

            // Also process relocations in the same step
            if (ptrelJump == 0 || ptrelSize == 0)
            {
                return true;
            }

            switch (ptrelType)
            {
                case DynamicInfoType.Reloc:
                    {
                        ReadOnlySpan<Elf32Relocation> relocs = m_image.GetImageChunk<Elf32Relocation>(ptrelJump, (int)ptrelSize);
                        for (int i = 0; i < relocs.Length; i++)
                        {
                            Elf32Relocation reloc = relocs[i];
                            uint idx = reloc.r_info >> 16;
                            uint type = reloc.r_info & 0xFFFF;

                            patcher.ApplyRelocation(symbols, stringTable, idx, type, reloc.r_offset);
                        }
                        break;
                    }
                case DynamicInfoType.RelocAddend:
                    {
                        ReadOnlySpan<Elf32RelocationAddend> relocs = m_image.GetImageChunk<Elf32RelocationAddend>(ptrelJump, (int)ptrelSize);
                        for (int i = 0; i < relocs.Length; i++)
                        {
                            Elf32RelocationAddend reloc = relocs[i];
                            uint idx = reloc.r_info >> 16;
                            uint type = reloc.r_info & 0xFFFF;

                            patcher.ApplyRelocation(symbols, stringTable, idx, type, reloc.r_offset);
                        }
                        break;
                    }
            }

            return true;
        }

        protected void ValidateImageType(ushort value)
        {
            switch ((ImageType)value)
            {
                case ImageType.RelocatableObject: throw new NotSupportedException("Relocatable object files are not supported.");
                case ImageType.DynamicLibrary: break;
                case ImageType.Executable: m_executable = true; break;
            }
        }

        protected void SetEntryPoint(ulong value) => m_fnInfo.entryFn = (uint)value;

        protected unsafe bool AllocateImageBase(nuint start, nuint end)
        {
            try
            {
                m_imageBase = (byte*)NativeMemory.Alloc(end - start);
                m_image = new(m_imageBase, start, end);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool CopyProgramSegment(nuint virtualAddr, ulong fileOffset, nuint length)
        {
            m_reader.BaseStream.Seek((long)fileOffset, SeekOrigin.Begin);
            m_reader.Read(m_image.GetImageChunk<byte>(virtualAddr, (int)length));
            return true;
        }

        private ReadOnlySpan<TSymbols> GetDynamicSymbolSection<TSymbols>() where TSymbols : unmanaged
        {
            if (typeof(TSymbols) != typeof(Elf32Symbol) &&
                typeof(TSymbols) != typeof(Elf64Symbol))
            {
                throw new InvalidOperationException("Symbol type must be [Elf32/Elf64]Symbol.");
            }

            nuint symbolTableOffset = m_image.CalculateImageOffset(m_auxInfo.symbolTableRVA);
            return MemoryMarshal.Cast<byte, TSymbols>(m_image.WholeImage.Slice((int)symbolTableOffset));
        }

        protected unsafe IRelocationPatcher<Elf64Symbol> Create64BitPatcher(uint arch)
        {
            return (ElfArchitecture)arch switch
            {
                ElfArchitecture.x64 or ElfArchitecture.x86_64 => new x64_RelocationPatcher(m_image),
                _ => throw new InvalidOperationException("Unsupported architecture for 64-bit patcher."),
            };
        }

        protected IRelocationPatcher<Elf32Symbol> Create32BitPatcher(uint arch)
        {
            return (ElfArchitecture)arch switch
            {
                ElfArchitecture.x86 => new x86_RelocationPatcher(m_image),
                _ => throw new InvalidOperationException("Unsupported architecture for 32-bit patcher."),
            };
        }
    }
}
