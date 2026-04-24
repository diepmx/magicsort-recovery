using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppCheckProviderFactoryInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal AppCheckProviderFactoryInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		~AppCheckProviderFactoryInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal virtual AppCheckProviderInternal CreateProvider(FirebaseApp app)
		{
			return null;
		}
	}
}
