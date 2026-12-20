namespace Cosmos.Executable.ELF
{
    internal class ImageExitException : Exception
    {
        internal int Code { get; }

        internal ImageExitException(int code) => Code = code;
    }
}
