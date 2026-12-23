using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    unsafe partial class CosmosExports
    {
        private static GCHandle<Canvas> m_fullScreenCanvas = new(Canvas.GetFullScreen()); // Declare once because of how GCHandle works. Avoid allocation deadlocks

        [UnmanagedCallersOnly(EntryPoint = "cvs_create")]
        internal static _Native_Canvas* _Mng_cvs_create(int width, int height, ColorDepth depth)
        {
            Canvas canvas = new(width, height, depth);
            GCHandle<Canvas> cvs = new(canvas);
            return (_Native_Canvas*)GCHandle<Canvas>.ToIntPtr(cvs);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_getfullscreen")]
        internal static _Native_Canvas* _Mng_cvs_getfullscreen()
        {
            return (_Native_Canvas*)GCHandle<Canvas>.ToIntPtr(m_fullScreenCanvas);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_destroy")]
        internal static void _Mng_cvs_destroy(_Native_Canvas* canvas)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            if (cvs.Equals(m_fullScreenCanvas))
            {
                // Do **not** free the fullscreen canvas
                return;
            }

            cvs.Dispose();
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_display")]
        internal static void _Mng_cvs_display(_Native_Canvas* canvas)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.Display();
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_arc")]
        internal static void _Mng_cvs_draw_arc(_Native_Canvas* canvas, _Native_Color color, int xc, int yc, int xr, int yr, int startAngle, int endAngle)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawArc(FromNativeColor(color), xc, yc, xr, yr, startAngle, endAngle);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_array")]
        internal static void _Mng_cvs_draw_array(_Native_Canvas* canvas, _Native_Color* nColors, int nColLen, int x, int y, int w, int h)
        {
            // Sometimes I wish the signatures used spans...

            Color[] colors = new Color[nColLen];
            for (int i = 0; i < nColLen; i++)
            {
                colors[i] = FromNativeColor(nColors[i]);
            }

            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawArray(colors, x, y, w, h);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_canvas")]
        internal static void _Mng_cvs_draw_canvas(_Native_Canvas* canvas, _Native_Canvas* otherCanvas, int x, int y, byte opc)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Canvas> othr = GCHandle<Canvas>.FromIntPtr((nint)otherCanvas);
            cvs.Target.DrawCanvas(othr.Target, x, y, opc);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_char")]
        internal static void _Mng_cvs_draw_char(_Native_Canvas* canvas, char c, _Native_Font* font, _Native_Color color, int x, int y)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Font> fnt = GCHandle<Font>.FromIntPtr((nint)font);
            cvs.Target.DrawChar(c, fnt.Target, FromNativeColor(color), x, y);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_circle")]
        internal static void _Mng_cvs_draw_circle(_Native_Canvas* canvas, _Native_Color color, int xc, int yc, int radius)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawCircle(FromNativeColor(color), xc, yc, radius);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_ellipse")]
        internal static void _Mng_cvs_draw_ellipse(_Native_Canvas* canvas, _Native_Color color, int xc, int yc, int xr, int yr)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawEllipse(FromNativeColor(color), xc, yc, xr, yr);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_filled_circle")]
        internal static void _Mng_cvs_draw_filled_circle(_Native_Canvas* canvas, _Native_Color color, int xc, int yc, int radius)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawFilledCircle(FromNativeColor(color), xc, yc, radius);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_filled_ellipse")]
        internal static void _Mng_cvs_draw_filled_ellipse(_Native_Canvas* canvas, _Native_Color color, int xc, int yc, int xr, int yr)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawFilledEllipse(FromNativeColor(color), xc, yc, xr, yr);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_filled_rectangle")]
        internal static void _Mng_cvs_draw_filled_rectangle(_Native_Canvas* canvas, _Native_Color color, int x, int y, int width, int height)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawFilledRectangle(FromNativeColor(color), x, y, width, height);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_image_rect")]
        internal static void _Mng_cvs_draw_image_rect(_Native_Canvas* canvas, _Native_Image* image, Rectangle dst, Rectangle src, byte opacity)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Image> img = GCHandle<Image>.FromIntPtr((nint)image);
            cvs.Target.DrawImage(img.Target, dst, src, opacity);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_image")]
        internal static void _Mng_cvs_draw_image(_Native_Canvas* canvas, _Native_Image* image, int x, int y, byte opacity)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Image> img = GCHandle<Image>.FromIntPtr((nint)image);
            cvs.Target.DrawImage(img.Target, x, y, opacity);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_image_ex")]
        internal static void _Mng_cvs_draw_image_ex(_Native_Canvas* canvas, _Native_Image* image, int x, int y, int width, int height, byte opacity)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Image> img = GCHandle<Image>.FromIntPtr((nint)image);
            cvs.Target.DrawImage(img.Target, x, y, width, height, opacity);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_line")]
        internal static void _Mng_cvs_draw_line(_Native_Canvas* canvas, _Native_Color color, int x1, int y1, int x2, int y2)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawLine(FromNativeColor(color), x1, y1, x2, y2);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_point")]
        internal static void _Mng_cvs_draw_point(_Native_Canvas* canvas, _Native_Color color, int x, int y)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawPoint(FromNativeColor(color), x, y);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_polygon")]
        internal static void _Mng_cvs_draw_polygon(_Native_Canvas* canvas, _Native_Color color, Point* points, int pointCount)
        {
            Point[] pts = new Point[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                pts[i] = points[i];
            }

            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawPolygon(FromNativeColor(color), pts);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_rectangle")]
        internal static void _Mng_cvs_draw_rectangle(_Native_Canvas* canvas, _Native_Color color, int x, int y, int width, int height)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawRectangle(FromNativeColor(color), x, y, width, height);
        }

        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_string")]
        internal static void _Mng_cvs_draw_string(_Native_Canvas* canvas, byte* pStr, _Native_Font* font, _Native_Color color, int x, int y)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<Font> fnt = GCHandle<Font>.FromIntPtr((nint)font);

            string? str = Marshal.PtrToStringAnsi((nint)pStr);
            if (str is null)
            {
                return;
            }

            cvs.Target.DrawString(str, fnt.Target, FromNativeColor(color), x, y);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_string_ttf")]
        internal static void _Mng_cvs_draw_string_ttf(_Native_Canvas* canvas, byte* pStr, _Native_Font* font, _Native_Color color, int x, int y)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            GCHandle<TrueTypeFont> fnt = GCHandle<TrueTypeFont>.FromIntPtr((nint)font);

            string? str = Marshal.PtrToStringAnsi((nint)pStr);
            if (str is null)
            {
                return;
            }

            cvs.Target.DrawString(str, fnt.Target, FromNativeColor(color), x, y);
        }
        
        [UnmanagedCallersOnly(EntryPoint = "cvs_draw_triangle")]
        internal static void _Mng_cvs_draw_triangle(_Native_Canvas* canvas, _Native_Color color, int vx1, int vy1, int vx2, int vy2, int vx3, int vy3)
        {
            GCHandle<Canvas> cvs = GCHandle<Canvas>.FromIntPtr((nint)canvas);
            cvs.Target.DrawTriangle(FromNativeColor(color), vx1, vy1, vx2, vy2, vx3, vy3);
        }

        private static Color FromNativeColor(_Native_Color color) => Color.FromArgb(Unsafe.As<_Native_Color, int>(ref color));
    }
}
