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
        }
    }
}
