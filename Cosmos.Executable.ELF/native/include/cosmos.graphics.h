#pragma once
#include "cosmos.api.h"

/*
  Description:
    The entire CGS (via the Canvas) translated to C. This also includes the window API that must be implemented by the
    developer's kernel.  

  Remarks:
    C does **not** support optional parameters. The macros right below fill in their default values instead.
*/

// Draws a arc on the given canvas supplied with the default values.
#define cvs_draw_arc_simple(cvs, col, xc, yc, xr, yr) cvs_draw_arc(cvs, col, xc, yc, xr, yr, 0, 360)

// Draws a canvas (`othr`) onto the given canvas (`cvs`) supplied with the default values.
#define cvs_draw_canvas_simple(cvs, othr, x, y) cvs_draw_canvas(cvs, othr, x, y, 255)

// Draws from the `src` region of the image streched onto the `dst` region on the given canvas supplied with the default values.
#define cvs_draw_image_rect_simple(cvs, img, dst, src) cvs_draw_image_rect(cvs, img, dst, src, 255)

// Draws an image onto the given canvas supplied with default values.
#define cvs_draw_image_simple(cvs, img, x, y) cvs_draw_image(cvs, img, x, y, 255)

// Draws an image onto the given canvas including width and height. Default values are supplied.
#define cvs_draw_image_ex_simple(cvs, img, x, y, w, h) cvs_draw_image_ex(cvs, img, x, y, w, h, 255)

typedef enum {
    COLOR_DEPTH_4  = 4,
    COLOR_DEPTH_8  = 8,
    COLOR_DEPTH_16 = 16,
    COLOR_DEPTH_24 = 24,
    COLOR_DEPTH_32 = 32
} ColorDepth;

typedef struct __cosmos_opaque_g_hnd_ { int unused; } Font, TrueTypeFont, Image, Canvas, Window;

typedef struct __cosmos_point_ {
  int x;
  int y;
} Point;

typedef struct __cosmos_rect_ {
  int x;
  int y;
  int w;
  int h;
} Rectangle;

typedef struct __cosmos_color_ {
  char a;
  char r;
  char g;
  char b;
} Color; // Blittable form of the ARGB


/*
  ========================================================================================

  Function declarations taken from the Canvas class. 
  See https://cosmosos.github.io/api/Cosmos.Kernel.System.Graphics.Canvas for more info.

  ========================================================================================  
*/

// Allocates a COSMOS Canvas.
managed Canvas* cvs_create(int w, int h, ColorDepth depth);

// Gets the Canvas instance for the entire screen. 
managed Canvas* cvs_getfullscreen(void);

// Destroys the Canvas created by `cvs_create`. 
// If `canvas` points to the instance from `cvs_getfullscreen`, nothing happens.
managed extern void cvs_destroy(Canvas* cvs);

// Flushes the underlying buffer of the given canvas to display, if there is one.
managed extern void cvs_display(Canvas* cvs);

// Draws an arc on the given canvas.
managed extern void cvs_draw_arc(Canvas* cvs, Color col, int xcent, int ycent, int xr, int yr, int strAng, int endAng);

// Draws an array of pixels on the given canvas using the specified coordinates. No blending is done.
managed extern void cvs_draw_array(Canvas* cvs, Color cols[], int colLen, int x, int y, int w, int h);

// Draws another canvas (`other`) onto the given canvas (`cvs`) from the specified position.
managed extern void cvs_draw_canvas(Canvas* cvs, Canvas* other, int x, int y, uint8_t opc);

// Draws the charater on the given canvas using the given font.
managed extern void cvs_draw_char(Canvas* cvs, char c, Font* fnt, Color col, int x, int y);

// Draws a circle on the given canvas using the given center coordinates and radius. 
managed extern void cvs_draw_circle(Canvas* cvs, Color col, int xcent, int ycent, int rad);

// Draws an ellipse on the given canvas.
managed extern void cvs_draw_ellipse(Canvas* cvs, Color col, int xcent, int ycent, int xr, int yr);

// Draws a filled circle on the given canvas using the given center coordinates and radius.
managed extern void cvs_draw_filled_circle(Canvas* cvs, Color col, int xcent, int ycent, int rad);

// Draws a filled ellipse on the given canvas.
managed extern void cvs_draw_filled_ellipse(Canvas* cvs, Color col, int xcent, int ycent, int xr, int yr);

// Draws a filled rectangle on the given canvas. No blending is done.
managed extern void cvs_draw_filled_rectangle(Canvas* cvs, Color col, int xstrt, int ystrt, int w, int h);

// Draws from the `src` region of `img` stretched onto the `dst` region of the given canvas.
managed extern void cvs_draw_image_rect(Canvas* cvs, Image* img, Rectangle dst, Rectangle src, uint8_t opc);

// Draws the image from the given coordinates onto the given canvas.
managed extern void cvs_draw_image(Canvas* cvs, Image* img, int x, int y, uint8_t opc);

// Draws the image from the given coordinates using the given size onto the given canvas.
managed extern void cvs_draw_image_ex(Canvas* cvs, Image* img, int x, int y, int w, int h, uint8_t opc);

// Draws a line between the given coordinates on the given canvas.
managed extern void cvs_draw_line(Canvas* cvs, Color col, int x1, int y1, int x2, int y2);

// Sets a pixel onto the given canvas using the given coordinates.
managed extern void cvs_draw_point(Canvas* cvs, Color col, int x, int y);

// Draws a polygon onto the given canvas.
managed extern void cvs_draw_polygon(Canvas* cvs, Color col, Point pts[], int ptlen);

// Draws an outline of the rectangle onto the given canvas.
managed extern void cvs_draw_rectangle(Canvas* cvs, Color color, int x, int y, int w, int h);

// Draws a string using the given bitmap font onto the given canvas.
managed extern void cvs_draw_string(Canvas* cvs, const char* str, Font* fnt, Color col, int x, int y);

// Draws a string using the given TrueType font onto the given canvas.
managed extern void cvs_draw_string_ttf(Canvas* cvs, const char* str, TrueTypeFont* font, int sizePx, Color color, int x, int y);

// Draws a triangle onto the given canvas.
managed extern void cvs_draw_triangle(Canvas* cvs, Color col, int v1x, int v1y, int v2x, int v2y, int v3x, int v3y);

/*
  ========================================================================================

  Function declarations for the window API. Kernel developers must implement this themselves via InteropBridge.

  ========================================================================================  
*/

// Creates a window with the given size.
managed extern Window* win_create(int w, int h);

// Deallocates the given window. 
managed extern void win_destroy(Window* w);

// Gets the canvas to the content rectangle of the Window
managed extern Canvas* win_get_content(Window* w);

// Gets the name for the given window as a UTF-8 string.
// Do NOT free the returned string as the window owns it.
managed extern const char* win_get_name(Window* w);

// Gets the position of the given window.
managed extern void win_get_pos(Window* win, int* x, int* y);

// Gets the size of the given window.
managed extern void win_get_size(Window* win, int* w, int* h);

// Hides the given window from view.
managed extern void win_hide(Window* w);

// Sets the name as a UTF-8 string of the given winow.
managed extern void win_set_name(Window* w, const char* newName);

// Sets the new size of the given window.
managed extern void win_set_size(Window* w, int nw, int nh);

// Brings the given window into view.
managed extern void win_show(Window* w);

// Gets whether the window is visible (shown).
managed extern bool win_visible(Window* w);