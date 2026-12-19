using Cosmos.Executable.ELF;
using Cosmos.Kernel.Core.X64.Cpu;
using Cosmos.Kernel.System.Diagnostics;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    public abstract unsafe partial class ElfReader : IDisposable
    {
        protected Dictionary<string, ElfReader> deps;
        protected bool m_executable;
        protected bool m_switchEndianess;
        protected readonly BinaryReader m_reader;
        private readonly string? m_path;
        private static ElfReader? sm_exec;

        // Stored argc and argv
        private byte** m_lastArgv;
        private int m_lastArgc;

        // Use pointers because T[] might pressure the GC.
        // TODO: Use NativeMemory.Alloc()
        private byte* m_imageBase;
        private nuint m_imageStart;
        private nuint m_imageEnd;
        private ImageReader m_image;
        private LoadedSection m_code;
        private LoadedSection m_data;
        private LoadedSection m_bss;
        private LoadedSection m_pltgot;
        private LoadedFunctionInfo m_fnInfo;
        private LoadedAuxInfo m_auxInfo;

        protected ulong StreamLength => (ulong)m_reader.BaseStream.Length;

        internal string? FSPath => m_path;

        public static ElfReader? ExecutingReader => sm_exec;

        public int Execute() => Execute([]);

        public int Execute(string[] args)
        {
            if (m_imageBase == null)
            {
                throw new InvalidOperationException($"Image is not loaded! Call {nameof(LoadImage)}() first.");
            }

            if (!m_executable)
            {
                ExceptionHelpers.ThrowNonExecutableImage();
                throw null!;
            }

            sm_exec = this;
            if (m_lastArgv != null)
            {
                NativeMemory.Free(m_lastArgv);
            }
    
            Log.WriteString($"[Cosmos.Executable.Elf] Setting up interrupt handlers (via IDT, you are in x86_64)\n");

            try
            {
                ContextManager.SetupInterruptHandlers();
            }
            catch
            {
                return 0xFFFFEEE;
            }

            try
            {
                m_lastArgc = args.Length;
                m_lastArgv = (byte**)NativeMemory.Alloc((nuint)(args.Length + 1), (nuint)sizeof(nint));

                Log.WriteString($"[Cosmos.Executable.Elf] Executing image...\n");
                InvokeEntryPoint();
                Log.WriteString($"[Cosmos.Executable.Elf] Executable returned {0}\n");
            }
            finally
            {
                NativeMemory.Free(m_lastArgv);
            }

            return 0;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            if (m_imageBase != null)
            {
                NativeMemory.Free(m_imageBase);
                m_imageBase = null;
            }

            m_reader.Dispose();
        }
    }
}

internal struct LoadedSection
{
    internal ulong length;
    internal ulong rva;
}

internal struct LoadedFunctionInfo
{
    internal ulong initFn;
    internal ulong finiFn;
    internal ulong initArrayFn;
    internal ulong finiArrayFn;
    internal ulong entryFn;
    internal ushort initArrayFnSize;
    internal ushort finiArrayFnSize;

}

internal struct LoadedAuxInfo
{
    internal uint stringTableRVA;
    internal uint stringTableSize;

    internal uint symbolTableRVA;
    internal uint pltOrGotRVA;
}