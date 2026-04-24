using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppCheckTokenInternal : IDisposable
	{
		private HandleRef swigCPtr;

		protected bool swigCMemOwn;

		public string token
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long expire_time_millis
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		internal AppCheckTokenInternal(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		internal static HandleRef getCPtr(AppCheckTokenInternal obj)
		{
			return default(HandleRef);
		}

		internal static HandleRef swigRelease(AppCheckTokenInternal obj)
		{
			return default(HandleRef);
		}

		~AppCheckTokenInternal()
		{
		}

		public void Dispose()
		{
		}

		public virtual void Dispose(bool disposing)
		{
		}

		internal AppCheckTokenInternal()
		{
		}
	}
}
