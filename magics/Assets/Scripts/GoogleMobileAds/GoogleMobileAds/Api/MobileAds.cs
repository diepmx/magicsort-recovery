using System;
using System.Collections.Generic;
using System.Threading;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class MobileAds
	{
		public static class Utils
		{
			public static float GetDeviceScale()
			{
				return 0f;
			}

			public static int GetDeviceSafeWidth()
			{
				return 0;
			}
		}

		private readonly IMobileAdsClient client;

		private static IClientFactory clientFactory;

		private static SynchronizationContext _synchronizationContext;

		private static int _unityMainThreadId;

		private static MobileAds instance;

		public static MobileAds Instance => null;

		public static bool RaiseAdEventsOnUnityMainThread { get; set; }

		static MobileAds()
		{
		}

		public static void Initialize(Action<InitializationStatus> initCompleteAction)
		{
		}

		public static void DisableMediationInitialization()
		{
		}

		public static void SetApplicationMuted(bool muted)
		{
		}

		public static void SetRequestConfiguration(RequestConfiguration requestConfiguration)
		{
		}

		public static RequestConfiguration GetRequestConfiguration()
		{
			return null;
		}

		public static void SetApplicationVolume(float volume)
		{
		}

		public static void SetiOSAppPauseOnBackground(bool pause)
		{
		}

		public static void DisableSDKCrashReporting()
		{
		}

		public static Version GetPlatformVersion()
		{
			return null;
		}

		public static Version GetVersion()
		{
			return null;
		}

		public static void Preload(List<PreloadConfiguration> configurations, Action<PreloadConfiguration> onAdAvailable, Action<PreloadConfiguration> onAdsExhausted)
		{
		}

		public static void OpenAdInspector(Action<AdInspectorError> adInspectorClosedAction)
		{
		}

		internal static IClientFactory GetClientFactory()
		{
			return null;
		}

		internal static void SetClientFactory(IClientFactory clientFactory)
		{
		}

		internal static void RaiseAction(Action action)
		{
		}

		internal static void SetUnityMainThreadSynchronizationContext()
		{
		}

		private static IMobileAdsClient GetMobileAdsClient()
		{
			return null;
		}
	}
}
