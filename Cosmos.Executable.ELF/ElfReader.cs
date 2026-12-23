using Cosmos.Kernel.System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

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
        private Thread m_thread;

        // Store argc and argv and laste
        private byte** m_lastArgv;
        private int m_lastArgc;
        private int m_exitCode;

        private byte* m_imageBase;
        private ImageReader m_image;
        private LoadedFunctionInfo m_fnInfo;
        private LoadedAuxInfo m_auxInfo;

        protected ulong StreamLength => (ulong)m_reader.BaseStream.Length;

        internal string? FSPath => m_path;

        public static ElfReader? ExecutingReader => sm_exec;

        public int Execute() => Execute([]);

        public int Execute(string[] args)
        {
            if (!m_image.IsValid)
            {
                throw new InvalidOperationException($"Image is not loaded! Call {nameof(LoadImage)}() first.");
            }

            if (!m_executable)
            {
                ExceptionHelpers.ThrowNonExecutableImage();
                throw null!;
            }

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
                m_lastArgv[args.Length] = null;

                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    byte* argPtr = (byte*)NativeMemory.Alloc((nuint)arg.Length + 1);
                    argPtr[arg.Length] = 0;

                    Encoding.ASCII.GetBytes(arg, new Span<byte>(argPtr, arg.Length)); // prefer ASCII for now. switch to UTF-8 later.
                    m_lastArgv[i] = argPtr;
                }

                sm_exec = this;
                Log.WriteString("[Cosmos.Executable.Elf] Executing image...\n");
                InvokeEntryPoint();
                Log.WriteString($"[Cosmos.Executable.Elf] Executable returned {m_exitCode}\n");
            }
            finally
            {
                NativeMemory.Free(m_lastArgv);
                m_lastArgv = null;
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

// Field types can be squeezed out to uint instead of ulong because they are vaddrs.
// Sizes are small enough to be squeezed to ushort.
internal struct LoadedFunctionInfo
{
    internal uint initFn;
    internal uint finiFn;
    internal uint initArrayFn;
    internal uint finiArrayFn;
    internal uint entryFn;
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