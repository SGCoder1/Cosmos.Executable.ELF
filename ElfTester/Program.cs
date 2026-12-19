using Cosmos.Executable.ELF;

namespace ElfTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            ElfReader reader = ElfReader.Open(File.OpenRead("test.elf"));
            reader.LoadImage();
            reader.Execute();
            reader.Dispose();
        }
    }
}
