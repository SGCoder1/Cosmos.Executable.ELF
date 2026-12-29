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
typedef __UINT16_TYPE__ uint16_t;
typedef __UINT32_TYPE__ uint32_t;
typedef __UINT64_TYPE__ uint64_t;
typedef __SIZE_TYPE__ size_t;
typedef _Bool bool;