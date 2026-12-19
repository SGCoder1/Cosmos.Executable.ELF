using System;
using System.Collections.Generic;
using System.Text;

namespace Cosmos.Executable.ELF
{
    internal sealed partial class Elf32Reader : ElfReader
    {
        internal Elf32Reader(Stream stream) : base(stream)
        {
        }

        public override void LoadDependency(string fileName, ElfReader reader)
        {
            throw new NotImplementedException();
        }

        public override void UnloadDependency(string fileName)
        {
            throw new NotImplementedException();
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

            m_executable = (ImageType)header.elfType == ImageType.Executable;
            SetEntryPoint(header.entryPointRVA);

            Elf32ProgramHeader[] progs = new Elf32ProgramHeader[programHeaderLength];

            m_reader.BaseStream.Position = header.programHeaderOffset;
            for (int i = 0; i < programHeaderLength; i++)
            {
                // Buffer first before parsing. We're going to be seeking again.
                progs[i] = m_reader.Read<Elf32ProgramHeader>();
            }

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

                }

                if (type == ProgramHeaderType.Loadable)
                {
                    if (!TryLoadSection(progHeader))
                    {
                        throw new InvalidOperationException("Expected header should load properly.");
                    }
                }
            }
        }

    }
}
