namespace Cosmos.Executable.ELF
{
    public sealed partial class Elf64Reader : ElfReader
    {
        private IRelocationPatcher<Elf64Symbol>? m_patcher;

        internal Elf64Reader(Stream stream) : base(stream)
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
            // TODO: Implement the 64-bit side for the entire header.

            m_reader.BaseStream.Position = 0;
            Elf64Header header = m_reader.Read<Elf64Header>();
            if (m_switchEndianess)
            {
                header.ReverseEndianess();
            }

            if (!IsCompatible(GetCurrentArchitecture(), (ElfArchitecture)header.machine))
            {
                //ExceptionHelpers.ThrowUnloadbleArchitecture((ElfArchitecture)header.machine);
                //throw null!;
            }


            int programHeaderLength = header.programHeaderCount;
            if (programHeaderLength == 0 && header.entryPointRVA != 0)
            {
                ExceptionHelpers.ThrowBadImage(FSPath);
                throw null!;
            }

            switch ((ImageType)header.elfType)
            {
                case ImageType.RelocatableObject: throw new NotSupportedException("Relocatable object files are not supported.");
                case ImageType.DynamicLibrary: break;
                case ImageType.Executable: m_executable = true; break;
            }

            SetEntryPoint(header.entryPointRVA);

            Elf64ProgramHeader[] progs = new Elf64ProgramHeader[programHeaderLength];

            m_reader.BaseStream.Position = (long)header.programHeaderOffset;
            for (int i = 0; i < programHeaderLength; i++)
            {
                // Buffer first before parsing. We're going to be seeking again.
                progs[i] = m_reader.Read<Elf64ProgramHeader>();
            }

            ulong imageStartRva = ulong.MaxValue;
            ulong imageEndRva = 0;

            Elf64ProgramHeader dynamicHeader = default;
            for (int i = 0; i < programHeaderLength; i++)
            {
                Elf64ProgramHeader progHeader = progs[i];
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

            if (!AllocateImageBase((nuint)imageStartRva, (nuint)imageEndRva))
            {
                throw new InvalidOperationException("Image could not be loaded.");
            }

            m_patcher = Create64BitPatcher(header.machine);

            for (int i = 0; i < programHeaderLength; i++)
            {
                Elf64ProgramHeader progHeader = progs[i];
                // Ensure the segment fits inside the ELF file.
                if (progHeader.fileOffset > StreamLength ||
                    progHeader.fileSize > StreamLength - progHeader.fileOffset)
                {
                    throw new InvalidOperationException("Segment content went out of bounds in the stream.");
                }

                // Ensure allocated memory can contain the file data.
                if (progHeader.memorySize < progHeader.fileSize)
                {
                    throw new InvalidOperationException("Allocation is less than the segment content in the stream.");
                }

                m_reader.BaseStream.Position = (long)progHeader.fileOffset;

                ProgramHeaderFlags flags = (ProgramHeaderFlags)progHeader.flags;
                ProgramHeaderType type = (ProgramHeaderType)progHeader.type;

                if (flags == ProgramHeaderFlags.Invalid) // This should have been checked earlier, but incase of wierd bugs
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
                    if (!TryLoadSection(progHeader))
                    {
                        throw new InvalidOperationException("Expected header should load properly.");
                    }

                    continue;
                }
            }

            if (!TryLoadDynamic(m_patcher!, dynamicHeader))
            {
                throw new InvalidOperationException("Expected header should load proprly.");
            }
        }
    }
}
