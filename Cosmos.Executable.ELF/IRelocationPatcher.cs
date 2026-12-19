namespace Cosmos.Executable.ELF
{
    public interface IRelocationPatcher<TSymbol> 
        where TSymbol : unmanaged 
    {
        void ApplyRelocation(ReadOnlySpan<TSymbol> symbols, ReadOnlySpan<byte> stringTable, uint symbolIndex, uint relType, uint relOffset);
    }
}
