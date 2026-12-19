namespace Cosmos.Executable.ELF.StandardLib
{
    /// <summary>
    /// Opaque handle representing a stream object.
    /// </summary>
    public struct FILE;

    public abstract unsafe class InteropBridge
    {
        private static InteropBridge? s_bridge;

        internal static InteropBridge InitializedBridge
        {
            get
            {
                if (s_bridge == null)
                {
                    throw new InvalidOperationException("No bridge was initialized.");
                }

                return s_bridge;
            }
        }

        public InteropBridge()
        {
            s_bridge = this;
        }

        protected internal abstract void GetEnvironmentArgs(int* argc, byte*** argv);

        protected internal abstract void ExitApp(int code);

        protected internal abstract void CloseStream(FILE* stream);

        protected internal abstract void FlushStream(FILE* stream);

        protected internal abstract void OpenStream(string? path, string? mode);

        protected internal abstract int ReadStream(FILE* stream, Span<byte> buffer);

        protected internal abstract void Halt();

        protected internal abstract void PutChar(char c);

        protected internal abstract void Write(string? value);

        protected internal abstract void WriteLine(string? value);
    }
}
