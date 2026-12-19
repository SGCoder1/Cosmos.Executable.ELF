#pragma once

// NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE NOTE
// 
// Developers must implement each method defined below in their COSMOS operating system.
// Linking will fail if any of them are missing.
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

// Gets the arguments passed to the process, both its count and string array.
__attribute__((weak)) extern void envargs(int* argc, char*** argv);

// Exits the process. This function is not designed to return.
__attribute__((weak)) extern void exit(int code);

// Closes and deallocates the stream object. 
__attribute__((weak)) extern void fclose(FILE* stream);

// Flushes the stream buffers to its target. 
__attribute__((weak)) extern void fflush(FILE* stream);

// Opens a file stream with the specified mode. See the [doc]() for more info.
__attribute__((weak)) extern FILE* fopen(const char* path, const char* mode);

// Reads from the stream to the specified buffer with the specified length.
__attribute__((weak)) extern void fread(FILE* stream, void* buf, unsigned long long len);

// Halts the entire system. This function is not designed to return.
__attribute__((weak)) extern void halt(void);

// Writes a char to the standard output.
__attribute__((weak)) extern void putc(char c);

// Restarts the system. This function is not designed to return.
__attribute__((weak)) extern void restart(void);

// Shuts down the system. This function is not designed to return.
__attribute__((weak)) extern void shutdown(void);

// Writes a string to the standard output.
__attribute__((weak)) extern void write(const char* str);

// Writes a string with a newline insterted to the standard output.
__attribute__((weak)) extern void wrline(const char* str);