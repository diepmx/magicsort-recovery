using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Firebase.AppCheck
{
	internal class AppCheckInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal AppCheckInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppCheckInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppCheckInternal obj)
		{
			return default(HandleRef);
		}

		~AppCheckInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal static AppCheckInternal GetInstance(FirebaseApp app)
		{
			return null;
		}

		internal static void SetAppCheckProviderFactory(AppCheckProviderFactoryInternal factory)
		{
		}

		public FirebaseApp app()
		{
			return null;
		}

		public void SetTokenAutoRefreshEnabled(bool isTokenAutoRefreshEnabled)
		{
		}

		public Task<AppCheckTokenInternal> GetAppCheckTokenAsync(bool forceRefresh)
		{
			return null;
		}

		internal void AddAppCheckListener(AppCheckListenerInternal listener)
		{
		}

		internal void RemoveAppCheckListener(AppCheckListenerInternal listener)
		{
		}
	}
}
