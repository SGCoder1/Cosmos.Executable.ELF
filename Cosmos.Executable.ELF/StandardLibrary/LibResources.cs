using Cosmos.Kernel.System.Graphics;
using System.Drawing;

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
            { "fclose", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fclose },
            { "fflush", (nint)(delegate* unmanaged<FILE*, void>)&CosmosExports._Mng_fflush },
            { "fopen", (nint)(delegate* unmanaged<char*, char*, FILE*>)&CosmosExports._Mng_fopen },
            { "fread", (nint)(delegate* unmanaged<FILE*, void*, nuint, nuint>)&CosmosExports._Mng_fread },
            { "free", (nint)(delegate* unmanaged<void*, void>)&CosmosExports._Mng_free },
            { "halt", (nint)(delegate* unmanaged<void>)&CosmosExports._Mng_halt },
            { "int_tostring", (nint)(delegate* unmanaged<int, byte*, byte*>)&CosmosExports._Mng_int_tostring },
            { "malloc", (nint)(delegate* unmanaged<nuint, void*>)&CosmosExports._Mng_malloc },
            { "putc", (nint)(delegate* unmanaged<byte, void>)&CosmosExports._Mng_putc },
            { "realloc", (nint)(delegate* unmanaged<void*, nuint, void*>)&CosmosExports._Mng_realloc },
            { "write", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_write },
            { "wrline", (nint)(delegate* unmanaged<byte*, void>)&CosmosExports._Mng_wrline },

            //
            // cosmos.graphics.h
            //
            { "cvs_create", (nint)(delegate* unmanaged<int, int, ColorDepth, _Native_Canvas*>)&CosmosExports._Mng_cvs_create },
            { "cvs_getfullscreen", (nint)(delegate* unmanaged<_Native_Canvas*>)&CosmosExports._Mng_cvs_getfullscreen },
            { "cvs_destroy", (nint)(delegate* unmanaged<_Native_Canvas*, void>)&CosmosExports._Mng_cvs_destroy },
            { "cvs_display", (nint)(delegate* unmanaged<_Native_Canvas*, void>)&CosmosExports._Mng_cvs_display },
            { "cvs_draw_arc", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_arc },
            { "cvs_draw_array", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color*, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_array },
            { "cvs_draw_canvas", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Canvas*, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_canvas },
            { "cvs_draw_char", (nint)(delegate* unmanaged<_Native_Canvas*, char, _Native_Font*, _Native_Color, int, int, void>)&CosmosExports._Mng_cvs_draw_char },
            { "cvs_draw_circle", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, void>)&CosmosExports._Mng_cvs_draw_circle },
            { "cvs_draw_ellipse", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_ellipse },
            { "cvs_draw_filled_circle", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_circle },
            { "cvs_draw_filled_ellipse", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_ellipse },
            { "cvs_draw_filled_rectangle", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_filled_rectangle },
            { "cvs_draw_image_rect", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Image*, Rectangle, Rectangle, byte, void>)&CosmosExports._Mng_cvs_draw_image_rect },
            { "cvs_draw_image", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Image*, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_image },
            { "cvs_draw_image_ex", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Image*, int, int, int, int, byte, void>)&CosmosExports._Mng_cvs_draw_image_ex },
            { "cvs_draw_line", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_line },
            { "cvs_draw_point", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, void>)&CosmosExports._Mng_cvs_draw_point },
            { "cvs_draw_polygon", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, Point*, int, void>)&CosmosExports._Mng_cvs_draw_polygon },
            { "cvs_draw_rectangle", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_rectangle },
            { "cvs_draw_string", (nint)(delegate* unmanaged<_Native_Canvas*, byte*, _Native_Font*, _Native_Color, int, int, void>)&CosmosExports._Mng_cvs_draw_string },
            { "cvs_draw_string_ttf", (nint)(delegate* unmanaged<_Native_Canvas*, byte*, _Native_Font*, _Native_Color, int, int, void>)&CosmosExports._Mng_cvs_draw_string_ttf },
            { "cvs_draw_triangle", (nint)(delegate* unmanaged<_Native_Canvas*, _Native_Color, int, int, int, int, int, int, void>)&CosmosExports._Mng_cvs_draw_triangle },

            //
            // cosmos.graphics.h -- Window API
            //

        };
    }
}
