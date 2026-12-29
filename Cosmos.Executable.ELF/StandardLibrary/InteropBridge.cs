using Cosmos.Kernel.System.Graphics;
using System.Runtime.InteropServices;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    public abstract unsafe class InteropBridge
    {
        private static InteropBridge? s_bridge;

        internal static InteropBridge InitializedBridge
        {
            get
            {
                if (s_bridge == null)
                {
                    throw new InvalidOperationException("No bridge was initialized.");
                }

                return s_bridge;
            }
        }

        public InteropBridge() => s_bridge = this;

        protected internal abstract NativeWindow* CreateWindow(int width, int height);

        protected internal abstract void DestroyWindow(NativeWindow* window);

        protected internal abstract GCHandle<Canvas> GetCanvasFromWindow(NativeWindow* window);

        protected internal abstract byte* GetUtf8StringFromWindow(NativeWindow* window);

        protected internal abstract void GetWindowSize(NativeWindow* window, ref int width, ref int height);

        protected internal abstract void GetWindowPosition(NativeWindow* window, ref int x, ref int y);

        protected internal abstract bool GetWindowVisibility(NativeWindow* window);

        protected internal abstract void SetWindowVisibility(NativeWindow* window, bool visible);
        
        protected internal abstract void SetUtf8StringForWindow(NativeWindow* window, byte* name);
        
        protected internal abstract int SetWindowSize(NativeWindow* window, int width, int height);
    }
}
