using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Cosmos.Executable.ELF
{
    using ElfCmp_Addr = nuint;
    using ElfCmp_Half = ushort;
    using ElfCmp_Off = nuint;
    using ElfCmp_Section = ushort;
    using ElfCmp_SXWord = nint;
    using ElfCmp_Word = uint;
    using ElfCmp_XWord = nuint;

    [StructLayout(LayoutKind.Sequential)]
    internal struct ElfCompatProgramHeader
    {
        public ElfCmp_Word type;            // p_type
        public ElfCmp_Word flags;           // p_flags
        public ElfCmp_Off fileOffset;       // p_offset 
        public ElfCmp_Addr virtualAddr;     // p_vaddr 
        public ElfCmp_Addr physicalAddr;    // p_paddr 
        public ElfCmp_XWord fileSize;       // p_filesz 
        public ElfCmp_XWord memorySize;     // p_memsz 
        public ElfCmp_XWord alignment;      // p_align, file & memory 
    }

    internal struct ElfCompatDynamicInfo
    {
        public ElfCmp_SXWord entryType;      // d_tag
        public ElfCmp_Addr valueOrPtr;       // d_val and d_ptr union
    }

    internal struct ElfCompatRelocation
    {
        public ElfCmp_Addr r_offset;        // ET_REL: section header offset, ET_EXEC/ET_DYN: virtual address
        public ElfCmp_XWord r_info;         // Relocation type and symbol index
    }

    internal struct ElfCompatRelocationAddend
    {
        public ElfCmp_Addr r_offset;        // ET_REL: section header offset, ET_EXEC/ET_DYN: virtual address
        public ElfCmp_XWord r_info;         // Relocation type and symbol index
        public ElfCmp_SXWord r_addend;      // Addend
    }

    internal struct ElfCompatSymbol
    {
        public ElfCmp_Word name;             // st_name: Symbol name (string tbl index)
        public byte info;                   // st_info: Symbol type and binding
        public byte visibility;             // st_other: Symbol visibility
        public ElfCmp_Section sectionIndex;  // st_shndx: Section index
        public ElfCmp_Addr value;            // st_value Symbol value
        public ElfCmp_XWord size;            // st_size: Symbol size
    }
}
