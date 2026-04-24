using System;

namespace Firebase.AppCheck
{
	internal sealed class AppCheckUtil
	{
		internal delegate void GetTokenFromCSharpDelegate(string appName, int key);

		internal delegate void TokenChangedDelegate(string appName, IntPtr tokenCPtr);

		internal delegate void CompleteBuiltInGetTokenDelegate(int key, IntPtr tokenCPtr, int error, string errorMessage);

		public static void ExportFix()
		{
		}

		public static void SetGetTokenCallback(GetTokenFromCSharpDelegate getTokenCallback)
		{
		}

		public static void FinishGetTokenCallback(int key, string token, long expireMs, int errorCode, string errorMessage)
		{
		}

		internal static void SetTokenChangedCallback(AppCheckInternal app_check, TokenChangedDelegate token_changed_callback)
		{
		}

		public static void SetCompleteBuiltInGetTokenCallback(CompleteBuiltInGetTokenDelegate arg0)
		{
		}

		internal static void GetTokenFromBuiltInProvider(AppCheckProviderInternal provider, int key)
		{
		}
	}
}
