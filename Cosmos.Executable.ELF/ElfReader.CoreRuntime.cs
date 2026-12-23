using Cosmos.Kernel.System.Diagnostics;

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
                delegate* unmanaged[Cdecl]<void> fn = (delegate* unmanaged[Cdecl]<void>)(m_imageBase + calculatedOffset);
                fn();
            }
            catch (ImageExitException ex)
            {
                m_exitCode = ex.Code;
                sm_exec = null;
            }
            catch (Exception ex)
            {
                Log.WriteString($"[Cosmos.Executable.ELF] An exception was thrown while executing the image.\n");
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
