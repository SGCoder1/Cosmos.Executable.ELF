using Cosmos.Kernel.System.Diagnostics;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    unsafe partial class ElfReader
    {
        internal int ArgCount => m_lastArgc;

        internal byte** ArgValues
        {
            get
            {
                if (m_lastArgv == null)
                {
                    throw new InvalidOperationException("No loaded arg value.");
                }

                return m_lastArgv;
            }
        }

        internal void ExecuteBlocking(int argc, byte** argv)
        {
            m_lastArgc = argc;
            m_lastArgv = argv;

            try
            {
                ElfReader? before = sm_exec;
                sm_exec = this;
                InvokeEntryPointInternal();
            }
            finally
            {
                NativeMemory.Free(argv);
                m_lastArgv = null;
            }
        }

        private void InvokeEntryPoint()
        {
            sm_exec = this;
            m_thread = new(InvokeEntryPointInternal) { IsBackground = true };
            m_thread.Start();
        }

        private void InvokeEntryPointInternal()
        {
            try
            {
                nuint calculatedOffset = m_image.CalculateImageOffset(m_fnInfo.entryFn);
                
                Log.WriteString("[Cosmos.Executable.Elf] Executing image...\n");
                delegate* unmanaged[Cdecl]<void> fn = (delegate* unmanaged[Cdecl]<void>)(m_imageBase + calculatedOffset);
                fn();
            }
            catch (ImageExitException ex)
            {
                m_exitCode = ex.Code;
                sm_exec = null;
                Log.WriteString($"[Cosmos.Executable.ELF] Program exited with code {ex.Code}.\n");
            }
            catch (Exception ex)
            {
                Log.WriteString("[Cosmos.Executable.ELF] An exception was thrown while executing the image.\n");
                Log.WriteString($"[Cosmos.Executable.ELF] Message: {ex.Message}\n");
                Log.WriteString($"[Cosmos.Executable.ELF] Stack Trace: {ex.StackTrace}\n");

                int depth = 0;
                Exception curEx = ex;
                while (curEx.InnerException != null)
                {
                    depth++;
                    curEx = curEx.InnerException;

                    Log.WriteString($"[Cosmos.Executable.ELF] Exception Depth: {depth}\n");
                    Log.WriteString($"[Cosmos.Executable.ELF] Message: {curEx.Message}\n");
                    Log.WriteString($"[Cosmos.Executable.ELF] Stack Trace: {curEx.StackTrace}\n");
                }

                m_exitCode = ex.HResult;
                sm_exec = null;
            }
        }
    }
}
