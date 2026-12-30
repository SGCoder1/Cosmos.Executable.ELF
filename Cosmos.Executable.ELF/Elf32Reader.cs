namespace Cosmos.Executable.ELF
{
    internal sealed partial class Elf32Reader : ElfReader
    {
        private IRelocationPatcher<Elf32Symbol>? m_patcher;

        internal Elf32Reader(Stream stream) : base(stream)
        {
        }

        public override void LoadDependency(string fileName, ElfReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader, nameof(reader));
            if (reader is not Elf64Reader)
            {
                throw new InvalidOperationException("Cannot load as a dependency because of architecure mismatch.");
            }

            if (this == reader)
            {
                return;
            }

            string path = string.IsNullOrEmpty(reader.FSPath) ? fileName : reader.FSPath;
            deps.TryAdd(path, reader);
        }

        public override void UnloadDependency(string fileName)
        {
            deps.Remove(fileName);
        }

        public unsafe override void LoadImage()
        {
            // TODO: Implement the 32-bit side for the entire header.

            m_reader.BaseStream.Position = 0;
            Elf32Header header = m_reader.Read<Elf32Header>();
            if (m_switchEndianess)
            {
                header.ReverseEndianess();
            }

            if (!IsCompatible(GetCurrentArchitecture(), (ElfArchitecture)header.machine))
            {
                ExceptionHelpers.ThrowUnloadbleArchitecture((ElfArchitecture)header.machine);
                throw null!;
            }

            int programHeaderLength = header.programHeaderCount;
            if (programHeaderLength == 0 && header.entryPointRVA != 0)
            {
                ExceptionHelpers.ThrowBadImage(FSPath);
                throw null!;
            }

            ValidateImageType(header.elfType);
            SetEntryPoint(header.entryPointRVA);

            uint imageStartRva = uint.MaxValue;
            uint imageEndRva = 0;

            Elf32ProgramHeader[] progs = new Elf32ProgramHeader[programHeaderLength];
            for (int i = 0; i < programHeaderLength; i++)
            {
                Elf32ProgramHeader progHeader = progs[i];
                ProgramHeaderFlags flags = (ProgramHeaderFlags)progHeader.flags;
                ProgramHeaderType type = (ProgramHeaderType)progHeader.type;

                if (flags == ProgramHeaderFlags.Invalid)
                {
                    ExceptionHelpers.ThrowBadImage(FSPath);
                    throw null!;
                }

                if (type == ProgramHeaderType.Loadable)
                {
                    if (progHeader.virtualAddr < imageStartRva)
                    {
                        imageStartRva = progHeader.virtualAddr;
                    }

                    if (progHeader.virtualAddr + progHeader.memorySize > imageEndRva)
                    {
                        imageEndRva = progHeader.virtualAddr + progHeader.memorySize;
                    }
                }
            }

            if (!AllocateImageBase(imageStartRva, imageEndRva))
            {
                throw new InvalidOperationException("Image could not be loaded.");
            }

            m_patcher = Create32BitPatcher(header.machine);
            m_reader.BaseStream.Position = header.programHeaderOffset;

            for (int i = 0; i < programHeaderLength; i++)
            {
                // Buffer first before parsing. We're going to be seeking again.
                progs[i] = m_reader.Read<Elf32ProgramHeader>();
            }

            Elf32ProgramHeader dynamicHeader = default;
            for (int i = 0; i < programHeaderLength; i++)
            {
                Elf32ProgramHeader progHeader = progs[i];
                m_reader.BaseStream.Position = progHeader.fileOffset;

                ProgramHeaderFlags flags = (ProgramHeaderFlags)progHeader.flags;
                ProgramHeaderType type = (ProgramHeaderType)progHeader.type;

                if (flags == ProgramHeaderFlags.Invalid)
                {
                    ExceptionHelpers.ThrowBadImage(FSPath);
                    throw null!;
                }

                if (type == ProgramHeaderType.Interpreter)
                {
                    string s = m_reader.ReadNullTerminatedString();
                    string name = Path.GetFileName(s);

                    if (deps.TryGetValue(name, out ElfReader? reader))
                    {
                        throw new FileNotFoundException("Unable to find critical dependency: the dyanmic linker.", name);
                    }

                    continue;
                }

                if (type == ProgramHeaderType.Dyanmic)
                {
                    dynamicHeader = progHeader;
                    continue;
                }

                if (type == ProgramHeaderType.Loadable)
                {
                    if (!TryLoadSection((ElfCompatProgramHeader)progHeader))
                    {
                        throw new InvalidOperationException("Expected header should load properly.");
                    }
                }
            }

            if (!TryLoadDynamic(m_patcher!, dynamicHeader))
            {
                throw new InvalidOperationException("Expected header should load proprly.");
            }
        }
    }
}
