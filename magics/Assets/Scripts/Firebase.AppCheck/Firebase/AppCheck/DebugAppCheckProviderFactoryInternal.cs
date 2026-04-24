using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class DebugAppCheckProviderFactoryInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal DebugAppCheckProviderFactoryInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(DebugAppCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(DebugAppCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		~DebugAppCheckProviderFactoryInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal static DebugAppCheckProviderFactoryInternal GetInstance()
		{
			return null;
		}

		internal AppCheckProviderInternal CreateProvider(FirebaseApp app)
		{
			return null;
		}

		public void SetDebugToken(string token)
		{
		}
	}
}
