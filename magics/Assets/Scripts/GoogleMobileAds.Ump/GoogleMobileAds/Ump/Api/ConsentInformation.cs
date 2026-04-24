using System;
using GoogleMobileAds.Ump.Common;

namespace GoogleMobileAds.Ump.Api
{
	public class ConsentInformation
	{
		private static IUmpClientFactory _clientFactory;

		internal static IUmpClientFactory ClientFactory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static ConsentStatus ConsentStatus => default(ConsentStatus);

		public static PrivacyOptionsRequirementStatus PrivacyOptionsRequirementStatus => default(PrivacyOptionsRequirementStatus);

		public static void Update(ConsentRequestParameters request, Action<FormError> consentInfoUpdateCallback)
		{
		}

		public static bool CanRequestAds()
		{
			return false;
		}

		public static void Reset()
		{
		}

		public static bool IsConsentFormAvailable()
		{
			return false;
		}
	}
}
