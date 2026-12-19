using Cosmos.Kernel.Core.X64.Cpu;

namespace Cosmos.Executable.ELF
{
    internal partial class ContextManager
    {
        private static bool s_initialSetup;

        internal static void SetupInterruptHandlers()
        {
            if (!s_initialSetup)
            {
                Idt.RegisterAllInterrupts();
                s_initialSetup = true;
            }
        }

        internal static unsafe void SetStartupHandlers()
        {
            delegate* unmanaged<void> v = Idt.GetStub(0);
        }
    }
}
