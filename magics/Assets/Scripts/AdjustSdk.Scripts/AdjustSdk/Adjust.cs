using System;
using System.Collections.Generic;
using UnityEngine;

namespace AdjustSdk
{
	public class Adjust : MonoBehaviour
	{
		private const string errorMsgEditor = "[Adjust]: SDK can not be used in Editor.";

		private const string errorMsgStart = "[Adjust]: SDK not started. Start it manually using the 'start' method.";

		private const string errorMsgPlatform = "[Adjust]: SDK can only be used in Android and iOS apps.";

		[HideInInspector]
		public bool startManually;

		[HideInInspector]
		public string appToken;

		[HideInInspector]
		public AdjustEnvironment environment;

		[HideInInspector]
		public AdjustLogLevel logLevel;

		[HideInInspector]
		public bool coppaCompliance;

		[HideInInspector]
		public bool sendInBackground;

		[HideInInspector]
		public bool launchDeferredDeeplink;

		[HideInInspector]
		public bool costDataInAttribution;

		[HideInInspector]
		public bool linkMe;

		[HideInInspector]
		public bool deviceIdsReadingOnce;

		[HideInInspector]
		public int eventDeduplicationIdsMaxSize;

		[HideInInspector]
		public bool firstSessionDelay;

		[HideInInspector]
		public string defaultTracker;

		[HideInInspector]
		public string storeName;

		[HideInInspector]
		public string storeAppId;

		[HideInInspector]
		public List<string> urlStrategyDomains;

		[HideInInspector]
		public bool shouldUseSubdomains;

		[HideInInspector]
		public bool isDataResidency;

		[HideInInspector]
		public bool preinstallTracking;

		[HideInInspector]
		public string preinstallFilePath;

		[HideInInspector]
		public string fbAppId;

		[HideInInspector]
		public bool adServices;

		[HideInInspector]
		public bool idfaReading;

		[HideInInspector]
		public bool idfvReading;

		[HideInInspector]
		public bool skanAttribution;

		[HideInInspector]
		public bool appTrackingTransparencyUsage;

		[HideInInspector]
		public int attConsentWaitingInterval;

		private void Awake()
		{
		}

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

		public static void IsEnabled(Action<bool> callback)
		{
		}

		public static void SwitchToOfflineMode()
		{
		}

		public static void SwitchBackToOnlineMode()
		{
		}

		public static void SetPushToken(string pushToken)
		{
		}

		public static void GdprForgetMe()
		{
		}

		public static void ProcessDeeplink(AdjustDeeplink deeplink)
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

		public static void TrackAdRevenue(AdjustAdRevenue adRevenue)
		{
		}

		public static void TrackAppStoreSubscription(AdjustAppStoreSubscription subscription)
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

		public static void RequestAppTrackingAuthorization(Action<int> callback)
		{
		}

		public static void UpdateSkanConversionValue(int conversionValue, string coarseValue, bool lockWindow, Action<string> callback)
		{
		}

		public static int GetAppTrackingAuthorizationStatus()
		{
			return 0;
		}

		public static void GetAdid(Action<string> callback)
		{
		}

		public static void GetAttribution(Action<AdjustAttribution> callback)
		{
		}

		public static void GetIdfa(Action<string> callback)
		{
		}

		public static void GetIdfv(Action<string> callback)
		{
		}

		public static void GetGoogleAdId(Action<string> callback)
		{
		}

		public static void GetAmazonAdId(Action<string> callback)
		{
		}

		public static void GetSdkVersion(Action<string> callback)
		{
		}

		public static void GetLastDeeplink(Action<string> callback)
		{
		}

		public static void VerifyAppStorePurchase(AdjustAppStorePurchase purchase, Action<AdjustPurchaseVerificationResult> callback)
		{
		}

		public static void VerifyPlayStorePurchase(AdjustPlayStorePurchase purchase, Action<AdjustPurchaseVerificationResult> verificationResultCallback)
		{
		}

		public static void ProcessAndResolveDeeplink(AdjustDeeplink deeplink, Action<string> callback)
		{
		}

		public static void VerifyAndTrackAppStorePurchase(AdjustEvent adjustEvent, Action<AdjustPurchaseVerificationResult> callback)
		{
		}

		public static void VerifyAndTrackPlayStorePurchase(AdjustEvent adjustEvent, Action<AdjustPurchaseVerificationResult> verificationResultCallback)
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

		public static void EnablePlayStoreKidsComplianceInDelay()
		{
		}

		public static void DisablePlayStoreKidsComplianceInDelay()
		{
		}

		public static void SetExternalDeviceIdInDelay(string externalDeviceId)
		{
		}

		private static bool IsEditor()
		{
			return false;
		}

		public static void SetTestOptions(Dictionary<string, string> testOptions)
		{
		}
	}
}
