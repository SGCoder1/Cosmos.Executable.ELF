#pragma once

/*
  Description:
    Provides some macros to simplify definitions.
*/

#define DYNAMIC_SYMBOL __attribute__((weak))
#define managed DYNAMIC_SYMBOL

typedef __UINT8_TYPE__ uint8_t;
typedef __SIZE_TYPE__ size_t;
