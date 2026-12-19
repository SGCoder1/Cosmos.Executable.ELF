using System;
using System.Collections.Generic;
using System.Text;

namespace Cosmos.Executable.ELF
{
    partial class ElfReader
    {
        public abstract void LoadImage();

        public abstract void LoadDependency(string fileName, ElfReader reader);

        public abstract void UnloadDependency(string fileName);
    }
}
