namespace Cosmos.Executable.ELF
{
    internal enum DynamicInfoType : uint
    {
        EndMark,            // DT_NULL
        RefNeeded,          // DT_NEEDED
        PltRelocSize,       // DT_PLTRELSZ
        PltOrGot,           // DT_PLTGOT
        HashTable,          // DT_HASH
        StringTable,        // DT_STRTAB
        SymbolTable,        // DT_SYMTAB
        RelocAddend,        // DT_RELA
        RelocAddendSize,    // DT_RELASZ
        RelocAddEntSize,    // DT_RELAENT
        StringTableSize,    // DT_STRSZ
        SymbolEntrySize,    // DT_SYMENT
        InitFunc,           // DT_INIT
        FiniFunc,           // DT_FINI
        SharedObjName,      // DT_SONAME
        _DPR_DT_RPATH,
        Symbolic,           // DT_SYMBOLIC
        Reloc,              // DT_REL
        RelocSize,          // DT_RELSZ
        RelocEntrySize,     // DT_RELENT
        PltRelocType,       // DT_PLTREL
        Debug,              // DT_DEBUG
        CodeRel,            // DT_TEXTREL
        PltRelocsJmp,       // DT_JMPREL
        ProcessRelocNow,    // DT_BIND_NOW
        InitArrayFunc,      // DT_INIT_ARRAY
        FiniArrayFunc,      // DT_FINI_ARRAY
        InitArrayFuncSize,  // DT_INIT_ARRAYSZ
        FiniArrayFuncSize,  // DT_FINI_ARRAYSZ
        LibSearchPath,      // DT_RUNPATH
        LoadObjFlags,       // DT_FLAGS

        //
        // Translation Note:
        //   DT_ENCODING uses this same value, but will never exist
        //   in a linked ELF image.
        //
        PreInitArrayFunc = 32,      // DT_PREINIT_ARRAY
        PreInitArrayFuncSize,       // DT_PREINIT_ARRAYSZ
        SymbolTableShdrIdx,         // DT_SYMTAB_SHNDX
        ExtendedFlags = 0x6ffffffb, // DT_FLAGS_1
    }

    [Flags]
    internal enum ExtendedDynamicInfoType : uint
    {
        None,
        NoLazyBinding,          //  DF_1_NOW: Set RTLD_NOW for this object.
        RtldGlobal,             // DF_1_GLOBAL: Set RTLD_GLOBAL for this object.
        RtldGroup = 4,          // DF_1_GROUP: Set RTLD_GROUP for this object.
        NoUnload = 8,           // DF_1_NODELETE: Set RTLD_NODELETE for this object.
        FilteeLoad = 16,        // DF_1_LOADFLTR: Trigger filtee loading at runtime.
        InitFirst = 32,         // DF_1_INITFIRST: Set RTLD_INITFIRST for this object.
        NoOpen = 64,            // DF_1_NOOPEN: Set RTLD_NOOPEN for this object.
        HandleOrigin = 128,     // DF_1_ORIGIN: $ORIGIN must be handled.
        EnableDirectBinding = 256, // DF_1_DIRECT: Direct binding enabled.
        DF_1_TRANS = 512,
        Interpose = 1024,       // DF_1_INTERPOSE: Object is used to interpose.
        IgnoreDefaultLib = 2048, // DF_1_NODEFLIB: Ignore default lib search path.
        DisallowDump = 4096,    // DF_1_NODUMP: Object can't be dldump'ed.
        ConfigurationAlt = 8192, // DF_1_CONFALT: Configuration alternative created.
        EndFiltee = 16384, // DF_1_ENDFILTEE: Filtee terminates filters search.
        PositionIndependent = 0x08000000 // DF_1_PIE
    }

    [Flags]
    internal enum DynamicInfoTypeFlags : uint
    {
        Origin = 1,                 // Object may use DF_ORIGIN
        SymbolicResolution = 2,     // DF_SYMBOLIC Symbol resolutions starts here
        CodeRelocations = 4,        // DF_TEXTREL Object contains text relocations
        NoLazyBinding = 8,          // DF_BIND_NOW: No lazy binding for this object
        StaticTLS = 16, 	        // DF_STATIC_TLS: Module uses the static TLS model
    }

    internal enum ELF386_RelocationTypes
    { 
        NONE,
        PC32,
        _32,
        GOT32,
        PLT32,
        COPY,
        GLOB_DAT,
        JMP_SLOT,
        RELATIVE,
        GOTOFF,
        GOTPC,
        _32PLT,
        _16 = 20,
        PC16,
        _8,
        PC8,
        SIZE32 = 38
    }

    internal enum ELF_X86_64_RelocationTypes
    { 
        NONE,
        _64,
        PC32,
        GOT32,
        PLT32,
        COPY,
        GLOB_DAT,
        JMP_SLOT,
        RELATIVE,
        GOTPCREL,
        _32,
        _32S,
        _16,
        PC16,
        _8,
        PC8,
        PC64 = 24,
        GOTOFF64,
        GOTPC32,
        SIZE32 = 32,
        SIZE64
    }

    internal enum ELFSimplifiedRelocationType
    {
        None,
        Direct,
        Copy,
        Arithmetic,
    }
}
