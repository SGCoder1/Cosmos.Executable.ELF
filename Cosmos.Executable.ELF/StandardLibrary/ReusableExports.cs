namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal static unsafe class ReusableExports
    {
        internal static int _cosmosrt_strlen(byte* s)
        {
            nuint len = 0;

            while (*s != '\0')
            {
                len++;
                s++;
            }

            return (int)len;
        }
    }
}
