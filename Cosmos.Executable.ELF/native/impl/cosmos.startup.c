/*
  Description:
    The startup source file for all ELF images parsed by Cosmos.Executable.ELF.
  
  Note:
    This file has to be manually linked until a way for auto-linking this is found.
*/

#include "cosmos.h"
#include "cosmos.managed.h"

extern int main(int argc, char* argv[]);
// __attribute__((weak)) int main(int argc, char* argv[]) {
//   __cosmos_serial_write("[COSMOS_C_Int] No user-defined main() exists...");
//   return 0x0;
// }

void _cosmos_entry(void) {
    int argc;
    char** argv;

//    __cosmos_serial_write("[COSMOS_C_Int] Entry point called.");
    envargs(&argc, &argv);

    int result = main(argc, argv);
    exit(result);
    halt();
}