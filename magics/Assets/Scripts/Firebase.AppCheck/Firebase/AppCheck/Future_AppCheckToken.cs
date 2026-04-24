using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Firebase.AppCheck
{
	internal class Future_AppCheckToken : FutureBase
	{
		public delegate void Action();

		internal delegate void SWIG_CompletionDelegate(int index);

		private HandleRef swigCPtr;

		private static Dictionary<int, Action> Callbacks;

		private static int CallbackIndex;

		private static object CallbackLock;

		private IntPtr callbackData;

		private SWIG_CompletionDelegate SWIG_CompletionCB;

		internal Future_AppCheckToken(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(Future_AppCheckToken obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(Future_AppCheckToken obj)
		{
			return default(HandleRef);
		}

		public override void Dispose(bool disposing)
		{
		}

		public static Task<AppCheckTokenInternal> GetTask(Future_AppCheckToken fu)
		{
			return null;
		}

		private void ThrowIfDisposed()
		{
		}

		public void SetOnCompletionCallback(Action userCompletionCallback)
		{
		}

		private void SetCompletionData(IntPtr data)
		{
		}

		[MonoPInvokeCallback(typeof(SWIG_CompletionDelegate))]
		private static void SWIG_CompletionDispatcher(int key)
		{
		}

		public Future_AppCheckToken()
		{
		}

		internal IntPtr SWIG_OnCompletion(SWIG_CompletionDelegate cs_callback, int cs_key)
		{
			return (IntPtr)0;
		}

		public static void SWIG_FreeCompletionData(IntPtr data)
		{
		}

		internal AppCheckTokenInternal GetResult()
		{
			return null;
		}
	}
}
