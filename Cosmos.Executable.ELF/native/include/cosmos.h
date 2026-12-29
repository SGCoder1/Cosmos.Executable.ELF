#pragma once
#include "cosmos.api.h"

// NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE
// 
// Developers must implement each method defined below (with a few exceptions) in their 
// COSMOS operating system. Linking will fail if any of them are missing.
//
// NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE

/*
  Description:
    The COSMOS standard library header for ELF images loaded by Cosmos.Executable.ELF

  Remarks:
    This header file defines the specification for the ELF images. All functions are
    declared weak to allow relocation to the implementation in C#.
*/

typedef struct __cosmos_file_ { unsigned long long unused; } FILE;

extern FILE* stdin;
extern FILE* stderr;
// extern FILE* stdout      Justification: putc, write and wrline already write to stdout


// ================================================================================
// Functions declarations
//=================================================================================

// Allocates contigious memory on the heap. The buffer to be returned will be zeroed out.
managed extern void* calloc(size_t objnum, size_t objsize);

// Gets the arguments passed to the process, both its count and string array.
managed extern void envargs(int* argc, char*** argv);

// Executes another ELF program with the given path and arguments. Blocks the thread until the executable returns.
managed extern int execelf(const char* path, int argc, const char* argv[]);

// Exits the process. This function is not designed to return.
managed extern void exit(int code);

// Closes and deallocates the stream object. 
managed extern void fclose(FILE* stream);

// Flushes the stream buffers to its target. 
managed extern void fflush(FILE* stream);

// Opens a file stream with the specified mode. The values for `mode` are based on 
// [the standard library](https://cppreference.com/c/io/fopen).
managed extern FILE* fopen(const char* path, const char* mode);

// Reads from the stream to the specified buffer with the specified length.
managed extern size_t fread(FILE* stream, void* buf, size_t len);

// Frees memory allocated by `malloc`, `calloc` or `realloc`.
managed extern void free(void* p);

// Halts the entire system. This function is not designed to return.
managed extern void halt(void);

// Converts an integer to its string representation. The string will need to be manually freed.
// For `fmt`: the value is based on the .NET format string values. A NULL string may be passed if none is to be specified.
managed extern const char* int_tostring(size_t num, const char* fmt);

// Allocates memory on the heap.
managed extern void* malloc(size_t len);

// Compares the given memory buffers with the given byte count. 
// Return values are based on [the standard library](https://en.cppreference.com/c/string/byte/memcmp).
managed extern int memcmp(const void* lhs, const void* rhs, size_t len);

// Copies from `src` to `dst` until either `len` bytes are copied or the first occurence of `c` is found and copied.
managed extern void* memccpy(void* restrict dst, const void* restrict src, uint8_t c, size_t len);

// DEPRECATED: While this function exists in C, .NET handles overlapping buffers. This function is deprecated and will be removed. Use `memmove` instead.
// Copies `len` bytes from `src` to `dst`.
managed extern void* memcpy(void* restrict dst, const void* restrict src, size_t len);

// Copies `len` bytes from `src` to `dst`. If buffers overlap, it is handled.
managed extern void* memmove(void* dst, const void* src, size_t len);

// Copies `c` as to the given buffer. `len` specifies how many bytes to copy.
managed extern void* memset(void* dst, uint8_t c, size_t len);

// Writes a char to the standard output.
managed extern void putc(char c);

// Reallocates memory on the heap.
managed extern void* realloc(void* p, size_t newLen);

// Reads a character from the standard input.
managed extern char rdchar();

// Reads a line from the standard input and copies the contents to `buf`. `len` specifies the maximum byte count of `buf`.
managed extern int rdline(void* buf, size_t len);

// Compares the given strings. Return values are based on [the standard library](https://en.cppreference.com/c/string/byte/strcmp). 
managed extern int strcmp(const char* lhs, const char* rhs);

// Gets the character count of the given string.
managed extern size_t strlen(const char* str);

// Compares the given strings with the given maximum amount of characters. 
// Return values are based on [the standard library](https://en.cppreference.com/c/string/byte/strncmp). 
managed extern int strncmp(const char* lhs, const char* rhs, size_t len);

// Finds the first occurence of substring `sub` in the given string `str`. 
managed extern char* substr(const char* str, const char* sub);

// Writes a UTF-8 string to the standard output.
managed extern void write(const char* str);

// Writes a UTF-8 string with a newline insterted to the standard output.
managed extern void wrline(const char* str);