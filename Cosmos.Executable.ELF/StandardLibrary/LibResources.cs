namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal unsafe static class LibResources
    {
        internal static Dictionary<string, nint> ExportedSymbols = new()
        {
            { "envargs", (nint)(delegate* unmanaged<int*, byte***, void>)&CosmosExports._Mng_envargs },
            { "exit", (nint)(delegate* unmanaged<int, void>)&CosmosExports._Mng_exit },
            { "fclose", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fclose },
            { "fflush", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fflush },
            { "fopen", (nint)(delegate* unmanaged<char*, char*, void>)&CosmosExports._Mng_fopen },
            { "fread", (nint)(delegate* unmanaged<FILE*, void*, ulong, void>)&CosmosExports._Mng_fread },
            { "halt", (nint)(delegate* unmanaged<void>)&CosmosExports._Mng_halt },
            { "putc", (nint)(delegate* unmanaged<byte, void>)&CosmosExports._Mng_putc },
            { "write", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_write },
            { "wrline", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_wrline }
        };
    }
}
