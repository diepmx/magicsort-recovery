using System;
using System.Collections.Generic;
using UnityEngine;

namespace AdjustSdk
{
	public class AdjustAndroid
	{
		private class AttributionChangedListener : AndroidJavaProxy
		{
			private Action<AdjustAttribution> callback;

			public AttributionChangedListener(Action<AdjustAttribution> pCallback)
				: base((string)null)
			{
			}

			public void onAttributionChanged(AndroidJavaObject ajoAttribution)
			{
			}
		}

		private class DeferredDeeplinkListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public DeferredDeeplinkListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public bool launchReceivedDeeplink(AndroidJavaObject deeplink)
			{
				return false;
			}
		}

		private class EventTrackingSucceededListener : AndroidJavaProxy
		{
			private Action<AdjustEventSuccess> callback;

			public EventTrackingSucceededListener(Action<AdjustEventSuccess> pCallback)
				: base((string)null)
			{
			}

			public void onEventTrackingSucceeded(AndroidJavaObject eventSuccessData)
			{
			}
		}

		private class EventTrackingFailedListener : AndroidJavaProxy
		{
			private Action<AdjustEventFailure> callback;

			public EventTrackingFailedListener(Action<AdjustEventFailure> pCallback)
				: base((string)null)
			{
			}

			public void onEventTrackingFailed(AndroidJavaObject eventFailureData)
			{
			}
		}

		private class SessionTrackingSucceededListener : AndroidJavaProxy
		{
			private Action<AdjustSessionSuccess> callback;

			public SessionTrackingSucceededListener(Action<AdjustSessionSuccess> pCallback)
				: base((string)null)
			{
			}

			public void onSessionTrackingSucceeded(AndroidJavaObject sessionSuccessData)
			{
			}
		}

		private class SessionTrackingFailedListener : AndroidJavaProxy
		{
			private Action<AdjustSessionFailure> callback;

			public SessionTrackingFailedListener(Action<AdjustSessionFailure> pCallback)
				: base((string)null)
			{
			}

			public void onSessionTrackingFailed(AndroidJavaObject sessionFailureData)
			{
			}
		}

		private class GoogleAdIdReadListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public GoogleAdIdReadListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public void onGoogleAdIdRead(string adid)
			{
			}
		}

		private class VerificationResultListener : AndroidJavaProxy
		{
			private Action<AdjustPurchaseVerificationResult> callback;

			public VerificationResultListener(Action<AdjustPurchaseVerificationResult> pCallback)
				: base((string)null)
			{
			}

			public void onVerificationFinished(AndroidJavaObject ajoVerificationInfo)
			{
			}
		}

		private class DeeplinkResolutionListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public DeeplinkResolutionListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public void onDeeplinkResolved(string resolvedLink)
			{
			}
		}

		private class AdidReadListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public AdidReadListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public void onAdidRead(string adid)
			{
			}
		}

		private class AttributionReadListener : AndroidJavaProxy
		{
			private Action<AdjustAttribution> callback;

			public AttributionReadListener(Action<AdjustAttribution> pCallback)
				: base((string)null)
			{
			}

			public void onAttributionRead(AndroidJavaObject ajoAttribution)
			{
			}
		}

		private class AmazonAdIdReadListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public AmazonAdIdReadListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public void onAmazonAdIdRead(string amazonAdId)
			{
			}
		}

		private class SdkVersionReadListener : AndroidJavaProxy
		{
			private Action<string> callback;

			private string sdkPrefix;

			public SdkVersionReadListener(Action<string> pCallback, string sdkPrefix)
				: base((string)null)
			{
			}

			public void onSdkVersionRead(string sdkVersion)
			{
			}
		}

		private class IsEnabledListener : AndroidJavaProxy
		{
			private Action<bool> callback;

			public IsEnabledListener(Action<bool> pCallback)
				: base((string)null)
			{
			}

			public void onIsEnabledRead(bool isEnabled)
			{
			}
		}

		private class LastDeeplinkListener : AndroidJavaProxy
		{
			private Action<string> callback;

			public LastDeeplinkListener(Action<string> pCallback)
				: base((string)null)
			{
			}

			public void onLastDeeplinkRead(AndroidJavaObject ajoLastDeeplink)
			{
			}
		}

		private const string sdkPrefix = "unity5.4.5";

		private static bool isDeferredDeeplinkOpeningEnabled;

		private static AndroidJavaClass ajcAdjust;

		private static AndroidJavaObject ajoCurrentActivity;

		private static DeferredDeeplinkListener onDeferredDeeplinkListener;

		private static AttributionChangedListener onAttributionChangedListener;

		private static EventTrackingFailedListener onEventTrackingFailedListener;

		private static EventTrackingSucceededListener onEventTrackingSucceededListener;

		private static SessionTrackingFailedListener onSessionTrackingFailedListener;

		private static SessionTrackingSucceededListener onSessionTrackingSucceededListener;

		private static DeeplinkResolutionListener onDeeplinkResolvedListener;

		public static void InitSdk(AdjustConfig adjustConfig)
		{
		}

		public static void TrackEvent(AdjustEvent adjustEvent)
		{
		}

		public static void Enable()
		{
		}

		public static void Disable()
		{
		}

		public static void SwitchToOfflineMode()
		{
		}

		public static void SwitchBackToOnlineMode()
		{
		}

		public static void EnableCoppaCompliance()
		{
		}

		public static void DisableCoppaCompliance()
		{
		}

		public static void EnablePlayStoreKidsApp()
		{
		}

		public static void DisablePlayStoreKidsApp()
		{
		}

		public static void SetPushToken(string pushToken)
		{
		}

		public static void GdprForgetMe()
		{
		}

		public static void AddGlobalPartnerParameter(string key, string value)
		{
		}

		public static void AddGlobalCallbackParameter(string key, string value)
		{
		}

		public static void RemoveGlobalPartnerParameter(string key)
		{
		}

		public static void RemoveGlobalCallbackParameter(string key)
		{
		}

		public static void RemoveGlobalPartnerParameters()
		{
		}

		public static void RemoveGlobalCallbackParameters()
		{
		}

		public static void ProcessDeeplink(AdjustDeeplink deeplink)
		{
		}

		public static void TrackAdRevenue(AdjustAdRevenue adRevenue)
		{
		}

		public static void TrackPlayStoreSubscription(AdjustPlayStoreSubscription subscription)
		{
		}

		public static void TrackThirdPartySharing(AdjustThirdPartySharing thirdPartySharing)
		{
		}

		public static void TrackMeasurementConsent(bool measurementConsent)
		{
		}

		public static void IsEnabled(Action<bool> onIsEnabled)
		{
		}

		public static void GetAdid(Action<string> onAdidRead)
		{
		}

		public static void GetAttribution(Action<AdjustAttribution> onAttributionRead)
		{
		}

		public static void GetSdkVersion(Action<string> onSdkVersionRead)
		{
		}

		public static void GetLastDeeplink(Action<string> onLastDeeplinkRead)
		{
		}

		public static void EndFirstSessionDelay()
		{
		}

		public static void EnableCoppaComplianceInDelay()
		{
		}

		public static void DisableCoppaComplianceInDelay()
		{
		}

		public static void SetExternalDeviceIdInDelay(string externalDeviceId)
		{
		}

		public static void GetGoogleAdId(Action<string> onDeviceIdsRead)
		{
		}

		public static void GetAmazonAdId(Action<string> onAmazonAdIdRead)
		{
		}

		public static void VerifyPlayStorePurchase(AdjustPlayStorePurchase purchase, Action<AdjustPurchaseVerificationResult> verificationInfoCallback)
		{
		}

		public static void ProcessAndResolveDeeplink(AdjustDeeplink deeplink, Action<string> resolvedLinkCallback)
		{
		}

		public static void VerifyAndTrackPlayStorePurchase(AdjustEvent adjustEvent, Action<AdjustPurchaseVerificationResult> verificationInfoCallback)
		{
		}

		public static void EnablePlayStoreKidsComplianceInDelay()
		{
		}

		public static void DisablePlayStoreKidsComplianceInDelay()
		{
		}

		public static void SetTestOptions(Dictionary<string, string> testOptions)
		{
		}

		public static void OnResume(string testingArgument = null)
		{
		}

		public static void OnPause(string testingArgument = null)
		{
		}
	}
}
