using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppAttestProviderFactoryInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal AppAttestProviderFactoryInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppAttestProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppAttestProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		~AppAttestProviderFactoryInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal static AppAttestProviderFactoryInternal GetInstance()
		{
			return null;
		}

		internal AppCheckProviderInternal CreateProvider(FirebaseApp app)
		{
			return null;
		}
	}
}
