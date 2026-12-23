/*
  Description:
    The startup source file for all ELF images parsed by Cosmos.Executable.ELF.
  
  Note:
    This file has to be manually linked until a way for auto-linking this is found.
*/

#include "..\include\cosmos.h"

extern int main(int argc, char* argv[]);

void _cosmos_entry(void) {
    int argc;
    char** argv;

    envargs(&argc, &argv);

    int result = main(argc, argv);
    exit(result);
    halt();
}