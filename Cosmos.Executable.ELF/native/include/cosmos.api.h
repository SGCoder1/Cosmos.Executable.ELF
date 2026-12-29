#pragma once

/*
  Description:
    Provides some macros to simplify definitions.
*/

#define DYNAMIC_SYMBOL __attribute__((weak))
#define managed DYNAMIC_SYMBOL

#define NULL (void*)0
#define true 1
#define false 0

#ifndef __cplusplus
#define nullptr NULL
#endif

typedef __UINT8_TYPE__ uint8_t;
typedef __SIZE_TYPE__ size_t;
typedef _Bool bool;