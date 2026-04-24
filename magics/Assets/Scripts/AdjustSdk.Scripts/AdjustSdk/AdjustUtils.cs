using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace AdjustSdk
{
	public class AdjustUtils
	{
		public static string KeyAdid;

		public static string KeyMessage;

		public static string KeyNetwork;

		public static string KeyAdgroup;

		public static string KeyCampaign;

		public static string KeyCreative;

		public static string KeyWillRetry;

		public static string KeyTimestamp;

		public static string KeyCallbackId;

		public static string KeyEventToken;

		public static string KeyClickLabel;

		public static string KeyTrackerName;

		public static string KeyTrackerToken;

		public static string KeyJsonResponse;

		public static string KeyCostType;

		public static string KeyCostAmount;

		public static string KeyCostCurrency;

		public static string KeyFbInstallReferrer;

		public static string KeySkanConversionValue;

		public static string KeySkanCoarseValue;

		public static string KeySkanLockWindow;

		public static string KeyCode;

		public static string KeyVerificationStatus;

		public static string KeyTestOptionsBaseUrl;

		public static string KeyTestOptionsGdprUrl;

		public static string KeyTestOptionsSubscriptionUrl;

		public static string KeyTestOptionsPurchaseVerificationUrl;

		public static string KeyTestOptionsOverwriteUrl;

		public static string KeyTestOptionsExtraPath;

		public static string KeyTestOptionsBasePath;

		public static string KeyTestOptionsGdprPath;

		public static string KeyTestOptionsDeleteState;

		public static string KeyTestOptionsUseTestConnectionOptions;

		public static string KeyTestOptionsTimerIntervalInMilliseconds;

		public static string KeyTestOptionsTimerStartInMilliseconds;

		public static string KeyTestOptionsSessionIntervalInMilliseconds;

		public static string KeyTestOptionsSubsessionIntervalInMilliseconds;

		public static string KeyTestOptionsTeardown;

		public static string KeyTestOptionsNoBackoffWait;

		public static string KeyTestOptionsAdServicesFrameworkEnabled;

		public static string KeyTestOptionsAttStatus;

		public static string KeyTestOptionsIdfa;

		public static string KeyTestOptionsIgnoreSystemLifecycleBootstrap;

		public static int ConvertLogLevel(AdjustLogLevel? logLevel)
		{
			return 0;
		}

		public static int ConvertBool(bool? value)
		{
			return 0;
		}

		public static double ConvertDouble(double? value)
		{
			return 0.0;
		}

		public static int ConvertInt(int? value)
		{
			return 0;
		}

		public static long ConvertLong(long? value)
		{
			return 0L;
		}

		public static string ConvertReadOnlyCollectionToJson(ReadOnlyCollection<string> list)
		{
			return null;
		}

		public static string ConvertReadOnlyCollectionOfPairsToJson(ReadOnlyCollection<string> list)
		{
			return null;
		}

		public static string ConvertReadOnlyCollectionOfTripletsToJson(ReadOnlyCollection<string> list)
		{
			return null;
		}

		public static string GetJsonResponseCompact(Dictionary<string, object> dictionary)
		{
			return null;
		}

		public static string GetJsonString(JSONNode node, string key)
		{
			return null;
		}

		public static void WriteJsonResponseDictionary(JSONClass jsonObject, Dictionary<string, object> output)
		{
		}

		public static string TryGetValue(Dictionary<string, string> dictionary, string key)
		{
			return null;
		}

		public static Dictionary<string, string> GetSkanUpdateDataDictionary(string skanUpdateData)
		{
			return null;
		}

		public static Dictionary<string, object> GetAttributionJsonResponse(string attributionJsonResponse)
		{
			return null;
		}

		public static string GetValueOrEmptyToNull(string value)
		{
			return null;
		}

		public static AndroidJavaObject TestOptionsMap2AndroidJavaObject(Dictionary<string, string> testOptionsMap, AndroidJavaObject ajoCurrentActivity)
		{
			return null;
		}
	}
}
