using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppCheckListenerInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal AppCheckListenerInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppCheckListenerInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppCheckListenerInternal obj)
		{
			return default(HandleRef);
		}

		~AppCheckListenerInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal virtual void OnAppCheckTokenChanged(AppCheckTokenInternal token)
		{
		}
	}
}
