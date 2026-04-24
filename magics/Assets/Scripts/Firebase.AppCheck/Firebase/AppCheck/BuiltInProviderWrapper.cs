using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Firebase.AppCheck
{
	internal class BuiltInProviderWrapper : IAppCheckProvider
	{
		private static int s_pendingGetTokenKey;

		private static Dictionary<int, TaskCompletionSource<AppCheckToken>> s_pendingGetTokens;

		private static AppCheckUtil.CompleteBuiltInGetTokenDelegate completeGetTokenDelegate;

		private AppCheckProviderInternal providerInternal;

		static BuiltInProviderWrapper()
		{
		}

		public BuiltInProviderWrapper(AppCheckProviderInternal providerInternal)
		{
		}

		private void ThrowIfNull()
		{
		}

		public Task<AppCheckToken> GetTokenAsync()
		{
			return null;
		}

		[MonoPInvokeCallback(typeof(AppCheckUtil.CompleteBuiltInGetTokenDelegate))]
		private static void CompleteBuiltInGetTokenMethod(int key, IntPtr tokenCPtr, int error, string errorMessage)
		{
		}
	}
}
