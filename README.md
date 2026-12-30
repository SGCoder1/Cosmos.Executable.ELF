# Cosmos.Executable.ELF
A library that implements an ELF loader to the COSMOS toolkit.

## Features
Aside from sophistication, not too many. You are able to create an actual linked executable and load **WITHOUT** function pointers. Prefer function pointers? See [NewELF](https://github.com/Epiczhul/NewElf) instead.  

## Getting Started

### From Managed Code (.NET)
First install the [NuGet package](https://www.nuget.org/packages/Cosmos.Executable.ELF/). On this side of the code, you
will implement the standard library as C will call into it. `Cosmos.Executable.ELF.StandardLibrary.InteropBridge` contains
all the necessary functions that will need to be implemented. Note that some will be implemented for you.

### From Native Code (C)
Grab a [release](https://github.com/SGCoder1/Cosmos.Executable.ELF/releases) which contains the needed files for how you will build the native executable. 
`clang` and `ld.lld` is required, but should be already installed with [COSMOS](https://github.com/CosmosOS/Cosmos).  
**Clang:** Compile with `-fPIC`, `-ffreestanding`, and `-c`.  
**LLD:** Link with `-pie`, `--no-dynamic-linker`, and `-z now`.  

### Clang Targets
Clang uses the triple system: `<arch><sub?>-<vendor>-<sys>-<env?>` where `sub` and `env` are optional. For Clang to compile correctly, specify the target in
this manner: `<arch><sub>-unknown-none-elf`. `<vendor>` is `unknown` because nothing specific is needed. `<sys>` must be `none` because this will run on **your kernel**, or bare metal in other words. Therefore, `<env>` is not optional in this case because an object format must be specified (in this case an ELF image).

### Quick Command Arguments Overview
`-fPIC`: Specifies the object file be position-independent.  
`-ffreestanding`: Disables all aspects of the standard library. You are running in a bare metal environment.    
`-c`: Compiles only to an object file. Necessary because you will be linking with the startup code.  
`-pie`: Links a Position-Independent Executable. `-static` isn't possible here because it disables PLT/GOT.  
`--no-dynamic-linker`: Self explanatory. Cosmos.Executable.ELF stands in as one already. A seperate file for it will not exist in your COSMOS kernel.  
`-z now`: Argument combination that disables lazy binding.

## Limitations
+ This library is made before userland exists (see the [Userland Pull Request](https://github.com/CosmosOS/Cosmos/issues/3350) for more info). All programs will be executed on the highest privilege.  
