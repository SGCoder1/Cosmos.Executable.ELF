#include "cosmos.internal.h"
#include "../include/cosmos.managed.h"

void __i_write_bridge_failure(const char* fncname)
{
    __cosmos_serial_write("[COSMOS_C_Int] The calling function was not bridged. It will have no effect.\n");
    __cosmos_serial_write("[COSMOS_C_Int] Method being called: ");
    __cosmos_serial_write(fncname);
    __cosmos_serial_write("\n");
}