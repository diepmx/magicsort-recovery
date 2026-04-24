using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppCheckProviderInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal AppCheckProviderInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppCheckProviderInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppCheckProviderInternal obj)
		{
			return default(HandleRef);
		}

		~AppCheckProviderInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}
	}
}
