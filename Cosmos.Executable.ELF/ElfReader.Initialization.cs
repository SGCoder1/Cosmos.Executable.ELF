using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF
{
    partial class ElfReader
    {
        public static ElfReader Open(Stream stream)
        {
            ReadOnlySpan<byte> expectedMagic = "\u007fELF"u8;
            ElfIdentification identification = stream.Read<ElfIdentification>();
            ElfReader reader = identification.arch == ElfArchitectureClass.Mode64Bit ? new Elf64Reader(stream) : new Elf32Reader(stream);

            if (identification.magic != MemoryMarshal.AsRef<uint>(expectedMagic) ||
                identification.arch == 0 ||
                identification.align == 0 ||
                identification.version is 0 or ElfVersion.Unknown ||
                identification.padding != 0)
            {
                ExceptionHelpers.ThrowBadImage(reader.m_path);
                throw null!;  // somehow, this hints the JIT that we are not returning
            }

            if (identification.arch == ElfArchitectureClass.ModeCustomBit ||
                identification.abi == ElfAbi.GnuLinux)
            {
                ExceptionHelpers.ThrowUnsupportedValues();
                throw null!;
            }

            switch (identification.align)
            {
                case ElfDataAlignment.MostSignificant: reader.m_switchEndianess = BitConverter.IsLittleEndian; break;
                case ElfDataAlignment.LeastSignificant: reader.m_switchEndianess = !BitConverter.IsLittleEndian; break;
            }

            return reader;
        }

        protected ElfReader(Stream stream)
        {
            deps = [];

            m_reader = new(stream);
            if (stream is FileStream fs)
            {
                m_path = fs.Name;
            }
        }
    }
}
