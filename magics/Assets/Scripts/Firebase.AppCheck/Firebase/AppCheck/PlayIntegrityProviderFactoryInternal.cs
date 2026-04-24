using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class PlayIntegrityProviderFactoryInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal PlayIntegrityProviderFactoryInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(PlayIntegrityProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(PlayIntegrityProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		~PlayIntegrityProviderFactoryInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal static PlayIntegrityProviderFactoryInternal GetInstance()
		{
			return null;
		}

		internal AppCheckProviderInternal CreateProvider(FirebaseApp app)
		{
			return null;
		}
	}
}
