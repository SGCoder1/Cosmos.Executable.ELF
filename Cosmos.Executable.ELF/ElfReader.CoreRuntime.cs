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
            ulong calculatedOffset = m_fnInfo.entryFn - m_imageStart;
            delegate* unmanaged[Cdecl]<void> fn = (delegate* unmanaged[Cdecl]<void>)(m_imageBase + calculatedOffset);
            fn();
        }
    }
}
