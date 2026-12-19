# Cosmos.Executable.ELF
A library that implements an ELF loader to the COSMOS toolkit.

## Features
Aside from sophistication, not too many. You are able to create an actual linked executable and load **WITHOUT** function pointers. Prefer function pointers? See [NewELF](https://github.com/Epiczhul/NewElf) instead.  

## Getting Started
A release will be made soon. To get working with this, have a set of the C includes.  
Compile with `-fPIC`, `-freestanding`, and `-c`, and link with `-pie`, `--no-dynamic-linker`, and `-z now`.  

### Quick Command Arguments Overview
`-fPIC`: Specifies the object file be position-independent.  
`-freestanding`: Disables all aspects of the standard library. You are running in a bare metal environment.    
`-c`: Compiles only to an object file. Necessary because you will be linking with the startup code.  
`-pie`: Links a Position-Independent Executable. `-static` isn't possible here because it disables PLT/GOT.  
`--no-dynamic-linker`: Self explanatory. Cosmos.Executable.ELF stands in as one already. A seperate file for it will not exist in your COSMOS kernel.  
`-z now`: Argument combination that disables lazy binding.

### Implementing the Standard Library
Implementing is a fairly simple task to do. It is called in to .NET so it can be implemented from there with ease.
Just simply derive from `Cosmos.Executable.ELF.StandardLibrary.InteropBridge` in your kernel and implement the 
functions from there. Some functions may be already implemented for you.

## Limitations
+ This library is made before userland exists (see the [Userland Pull Request](https://github.com/CosmosOS/Cosmos/issues/3350) for more info). All programs will be executed on the highest privilege.  
