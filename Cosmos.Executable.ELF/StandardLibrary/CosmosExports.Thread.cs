using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using unsafe NativeThreadStart = delegate* unmanaged<void*, int>;

namespace Cosmos.Executable.ELF.StandardLibrary
{
    unsafe partial class CosmosExports
    {
        private static List<nuint> s_detachedIds = [];

        [UnmanagedCallersOnly(EntryPoint = "thrd_create")]
        internal static ThreadResult _Mng_thrd_create(NativeThread* thr, NativeThreadStart fn, void* arg)
        {
            NativeThreadState* state = (NativeThreadState*)NativeMemory.Alloc((nuint)Unsafe.SizeOf<NativeThreadState>());
            state->result = 0;
            state->detached = false;

            Thread t = new(() =>
            {
                try
                {
                    thr->state->result = fn(arg);
                }
                catch (ImageExitException e)
                {
                    thr->state->result = e.Code;
                }

                thr->state->returned = true;
            });

            state->threadHnd = GCHandle<Thread>.ToIntPtr(new(t));
            thr->state = state;
            thr->id = (nuint)t.ManagedThreadId;
            t.Start();
            return ThreadResult.Success;
        }

        [UnmanagedCallersOnly(EntryPoint = "thrd_current")]
        internal static NativeThread _Mng_thrd_current()
        {
            Thread t = Thread.CurrentThread;
            return new()
            {
                id = (nuint)t.ManagedThreadId
            };
        }

        [UnmanagedCallersOnly(EntryPoint = "thrd_equal")]
        internal static bool _Mng_thrd_equal(NativeThread lhs, NativeThread rhs)
        {
            return lhs.id == rhs.id && lhs.state == rhs.state;
        }

        [UnmanagedCallersOnly(EntryPoint = "thrd_exit")]
        internal static void _Mng_thrd_exit(int res)
        {
            throw new ImageExitException(res);
        }

        [UnmanagedCallersOnly(EntryPoint = "thrd_detach")]
        internal static ThreadResult _Mng_thrd_detach(NativeThread thr)
        {
            thr.state->detached = true;
            return ThreadResult.Success;
        }
        
        [UnmanagedCallersOnly(EntryPoint = "thrd_join")]
        internal static ThreadResult _Mng_thrd_join(NativeThread thr, int* res)
        {
            if (thr.state->detached)
            {
                return ThreadResult.Error;
            }

            GCHandle<Thread> gct = GCHandle<Thread>.FromIntPtr(thr.state->threadHnd);
            gct.Target.Join();

            if (res != null)
            {
                *res = thr.state->result;
            }

            gct.Dispose();
            if (thr.state->returned)
            {
                NativeMemory.Free(thr.state);
            }

            return ThreadResult.Success;
        }
    }
}
