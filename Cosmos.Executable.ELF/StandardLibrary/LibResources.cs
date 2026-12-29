using Cosmos.Kernel.System.Graphics;
using System.Drawing;
using unsafe NativeThreadStart = delegate* unmanaged<void*, int>;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    internal unsafe static class LibResources
    {
        internal static Dictionary<string, nint> ExportedSymbols = new()
        {
            //
            // cosmos.h
            //
            { "calloc", (nint)(delegate* unmanaged<nuint, nuint, void*>)&CosmosExports._Mng_calloc },
            { "envargs", (nint)(delegate* unmanaged<int*, byte***, void>)&CosmosExports._Mng_envargs },
            { "exit", (nint)(delegate* unmanaged<int, void>)&CosmosExports._Mng_exit },
            { "execelf", (nint)(delegate* unmanaged<byte*, int, byte**, NFuncCallResult>)&CosmosExports._Mng_execelf },
            { "fclose", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fclose },
            { "fflush", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fflush },
            { "fopen", (nint)(delegate* unmanaged<char*, char*, FILE*>)&CosmosExports._Mng_fopen },
            { "fread", (nint)(delegate* unmanaged<FILE*, void*, nuint, nuint>)&CosmosExports._Mng_fread },
            { "free", (nint)(delegate* unmanaged<void*, void>)&CosmosExports._Mng_free },
            { "halt", (nint)(delegate* unmanaged<void>)&CosmosExports._Mng_halt },
            { "int_tostring", (nint)(delegate* unmanaged<int, byte*, byte*>)&CosmosExports._Mng_int_tostring },
            { "malloc", (nint)(delegate* unmanaged<nuint, void*>)&CosmosExports._Mng_malloc },
            { "memcmp", (nint)(delegate* unmanaged<void*, void*, nuint, int>)&CosmosExports._Mng_memcmp },
            { "memccpy", (nint)(delegate* unmanaged<void*, void*, byte, nuint, void*>)&CosmosExports._Mng_memccpy },
            { "memcpy", (nint)(delegate* unmanaged<void*, void*, nuint, void*>)&CosmosExports._Mng_memcpy },
            { "memmove", (nint)(delegate* unmanaged<void*, void*, nuint, void*>)&CosmosExports._Mng_memmove },
            { "memset", (nint)(delegate* unmanaged<void*, byte, nuint, void*>)&CosmosExports._Mng_memset },
            { "putc", (nint)(delegate* unmanaged<byte, void>)&CosmosExports._Mng_putc },
            { "realloc", (nint)(delegate* unmanaged<void*, nuint, void*>)&CosmosExports._Mng_realloc },
            { "rdchar", (nint)(delegate* unmanaged<char>)&CosmosExports._Mng_rdchar },
            { "rdline", (nint)(delegate* unmanaged<void*, nuint, int>)&CosmosExports._Mng_rdline },
            { "strcmp", (nint)(delegate* unmanaged<char*, char*, int>)&CosmosExports._Mng_strcmp },
            { "strlen", (nint)(delegate* unmanaged<byte*, nuint>)&CosmosExports._Mng_strlen },
            { "strncmp", (nint)(delegate* unmanaged<void*, void*, nuint, int>)&CosmosExports._Mng_strncmp },
            { "substr", (nint)(delegate* unmanaged<byte*, byte*, byte*>)&CosmosExports._Mng_substr },
            { "write", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_write },
            { "wrline", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_wrline },

            //
            // cosmos.graphics.h
            //
            { "cvs_create", (nint)(delegate* unmanaged<int, int, ColorDepth, _NativeCanvas*>)&CosmosExports._Mng_cvs_create },
            { "cvs_getfullscreen", (nint)(delegate* unmanaged<_NativeCanvas*>)&CosmosExports._Mng_cvs_getfullscreen },
            { "cvs_destroy", (nint)(delegate* unmanaged<_NativeCanvas*, void>)&CosmosExports._Mng_cvs_destroy },
            { "cvs_display", (nint)(delegate* unmanaged<_NativeCanvas*, void>)&CosmosExports._Mng_cvs_display },
            { "cvs_draw_arc", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_arc },
            { "cvs_draw_array", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor*, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_array },
            { "cvs_draw_canvas", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeCanvas*, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_canvas },
            { "cvs_draw_char", (nint)(delegate* unmanaged<_NativeCanvas*, char, _NativeFont*, _NativeColor, int, int, void>)&CosmosExports._Mng_cvs_draw_char },
            { "cvs_draw_circle", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, void>)&CosmosExports._Mng_cvs_draw_circle },
            { "cvs_draw_ellipse", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_ellipse },
            { "cvs_draw_filled_circle", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_circle },
            { "cvs_draw_filled_ellipse", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_ellipse },
            { "cvs_draw_filled_rectangle", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_rectangle },
            { "cvs_draw_image_rect", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeImage*, Rectangle, Rectangle, byte, void>)&CosmosExports._Mng_cvs_draw_image_rect },
            { "cvs_draw_image", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeImage*, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_image },
            { "cvs_draw_image_ex", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeImage*, int, int, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_image_ex },
            { "cvs_draw_line", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_line },
            { "cvs_draw_point", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, void>)&CosmosExports._Mng_cvs_draw_point },
            { "cvs_draw_polygon", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, Point*, int, void>)&CosmosExports._Mng_cvs_draw_polygon },
            { "cvs_draw_rectangle", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_rectangle },
            { "cvs_draw_string", (nint)(delegate* unmanaged<_NativeCanvas*, byte*, _NativeFont*, _NativeColor, int, int, void>)&CosmosExports._Mng_cvs_draw_string },
            { "cvs_draw_string_ttf", (nint)(delegate* unmanaged<_NativeCanvas*, byte*, _NativeFont*, _NativeColor, int, int, void>)&CosmosExports._Mng_cvs_draw_string_ttf },
            { "cvs_draw_triangle", (nint)(delegate* unmanaged<_NativeCanvas*, _NativeColor, int, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_triangle },

            //
            // cosmos.graphics.h -- Window API
            //
            { "win_create", (nint)(delegate* unmanaged<int, int, NativeWindow*>)&CosmosExports._Mng_win_create },
            { "win_destroy", (nint)(delegate* unmanaged<NativeWindow*, void>)&CosmosExports._Mng_win_destroy },
            { "win_get_content", (nint)(delegate* unmanaged<NativeWindow*, _NativeCanvas*>)&CosmosExports._Mng_win_get_content },
            { "win_get_name", (nint)(delegate* unmanaged<NativeWindow*, byte*>)&CosmosExports._Mng_win_get_name },
            { "win_get_pos", (nint)(delegate* unmanaged<NativeWindow*, int*, int*, void>)&CosmosExports._Mng_win_get_pos },
            { "win_get_size", (nint)(delegate* unmanaged<NativeWindow*, int*, int*, void>)&CosmosExports._Mng_win_get_size },
            { "win_hide", (nint)(delegate* unmanaged<NativeWindow*, void>)&CosmosExports._Mng_win_hide },
            { "win_set_name", (nint)(delegate* unmanaged<NativeWindow*, byte*, void>)&CosmosExports._Mng_win_set_name },
            { "win_set_size", (nint)(delegate* unmanaged<NativeWindow*, int, int, void>)&CosmosExports._Mng_win_set_size },
            { "win_show", (nint)(delegate* unmanaged<NativeWindow*, void>)&CosmosExports._Mng_win_show },
            { "win_visible", (nint)(delegate* unmanaged<NativeWindow*, int*, int*, bool>)&CosmosExports._Mng_win_visible },

            //
            // cosmos.input.h
            //
            { "kb_poll_flags", (nint)(delegate* unmanaged<KeyFlags>)&CosmosExports._Mng_kb_poll_flags },
            { "kb_rdkey", (nint)(delegate* unmanaged<NativeKeyEvent*, bool>)&CosmosExports._Mng_kb_rdkey },
            { "kb_rdkeyb", (nint)(delegate* unmanaged<NativeKeyEvent>)&CosmosExports._Mng_kb_rdkeyb },
            { "ms_poll_info", (nint)(delegate* unmanaged<NativeMouseInfo*, void>)&CosmosExports._Mng_ms_poll_info },
            { "ms_get_pos", (nint)(delegate* unmanaged<int*, int*, void>)&CosmosExports._Mng_ms_get_pos },
            { "ms_get_screensize", (nint)(delegate* unmanaged<int*, int*, void>)&CosmosExports._Mng_ms_get_screensize },
            { "ms_get_sensitivity", (nint)(delegate* unmanaged<float>)&CosmosExports._Mng_ms_get_sensitivity },
            { "ms_reset_scroll", (nint)(delegate* unmanaged<void>)&CosmosExports._Mng_ms_reset_scroll },
            { "ms_set_pos", (nint)(delegate* unmanaged<int, int, void>)&CosmosExports._Mng_ms_set_pos },
            { "ms_set_screensize", (nint)(delegate* unmanaged<int, int, void>)&CosmosExports._Mng_ms_set_screensize },

            //
            // cosmos.thread.h
            //
            { "thrd_create", (nint)(delegate* unmanaged<NativeThread*, NativeThreadStart, void*, ThreadResult>)&CosmosExports._Mng_thrd_create },
            { "thrd_current", (nint)(delegate* unmanaged<NativeThread>)&CosmosExports._Mng_thrd_current },
            { "thrd_equal", (nint)(delegate* unmanaged<NativeThread, NativeThread, bool>)&CosmosExports._Mng_thrd_equal },
            { "thrd_exit", (nint)(delegate* unmanaged<int, void>)&CosmosExports._Mng_thrd_exit },
            { "thrd_detach", (nint)(delegate* unmanaged<NativeThread, ThreadResult>)&CosmosExports._Mng_thrd_detach },
            { "thrd_join", (nint)(delegate* unmanaged<NativeThread, int*, ThreadResult>)&CosmosExports._Mng_thrd_join } 
        };
    }
}
