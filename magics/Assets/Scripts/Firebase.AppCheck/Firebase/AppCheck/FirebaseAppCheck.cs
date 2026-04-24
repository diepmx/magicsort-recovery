using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Firebase.AppCheck
{
	public sealed class FirebaseAppCheck
	{
		private AppCheckInternal appCheckInternal;

		private static Dictionary<string, FirebaseAppCheck> appCheckMap;

		private static IAppCheckProviderFactory appCheckFactory;

		private static Dictionary<string, IAppCheckProvider> providerMap;

		private static AppCheckUtil.GetTokenFromCSharpDelegate getTokenDelegate;

		private static AppCheckUtil.TokenChangedDelegate tokenChangedDelegate;

		public static FirebaseAppCheck DefaultInstance => null;

		private event EventHandler<TokenChangedEventArgs> TokenChangedImpl
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler<TokenChangedEventArgs> TokenChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		private FirebaseAppCheck(AppCheckInternal internalObject)
		{
		}

		private void ThrowIfNull()
		{
		}

		public static FirebaseAppCheck GetInstance(FirebaseApp app)
		{
			return null;
		}

		public static void SetAppCheckProviderFactory(IAppCheckProviderFactory factory)
		{
		}

		public void SetTokenAutoRefreshEnabled(bool isTokenAutoRefreshEnabled)
		{
		}

		public Task<AppCheckToken> GetAppCheckTokenAsync(bool forceRefresh)
		{
			return null;
		}

		internal void OnTokenChanged(AppCheckToken token)
		{
		}

		[MonoPInvokeCallback(typeof(AppCheckUtil.GetTokenFromCSharpDelegate))]
		private static void GetTokenFromCSharpMethod(string appName, int key)
		{
		}

		[MonoPInvokeCallback(typeof(AppCheckUtil.TokenChangedDelegate))]
		private static void TokenChangedMethod(string appName, IntPtr tokenCPtr)
		{
		}
	}
}
