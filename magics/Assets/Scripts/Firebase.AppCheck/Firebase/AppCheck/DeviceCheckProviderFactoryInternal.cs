using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class DeviceCheckProviderFactoryInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		internal DeviceCheckProviderFactoryInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(DeviceCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(DeviceCheckProviderFactoryInternal obj)
		{
			return default(HandleRef);
		}

		~DeviceCheckProviderFactoryInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal static DeviceCheckProviderFactoryInternal GetInstance()
		{
			return null;
		}

		internal AppCheckProviderInternal CreateProvider(FirebaseApp app)
		{
			return null;
		}
	}
}
