#pragma once
#include "cosmos.api.h"

typedef enum {
  thrd_success = 0,
  thrd_error = 1,
  thrd_busy = 0x0f,
  thrd_timedout = 0x1f,
  thrd_nomem = 0xff,
} thrd_result;

typedef int (*thrd_start_t)(void*);
typedef struct {
  size_t id;
  void* hnd;
} thrd_t;

// Creates a thread using the given start function and an argument.
managed extern thrd_result thrd_create(thrd_t* thr, thrd_start_t fn, void* arg);

// Gets the current thread identifier.
managed extern thrd_t thrd_current(void);

// Checks if both threads are equal.
managed extern bool thrd_equal(thrd_t lhs, thrd_t rhs);

// Forcefully exits the current thread.
managed extern void thrd_exit(int res);

// Detaches the given thread.
managed extern thrd_result thrd_detach(thrd_t thr);

// Block the current thread until the given thread `thr` finishes execution.
// If `res` isn't a null pointer, the result of given thread is written to it.
managed extern thrd_result thrd_join(thrd_t thr, int* res);

