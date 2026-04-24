using System;
using GoogleMobileAds.Ump.Common;

namespace GoogleMobileAds.Ump.Api
{
	public class ConsentForm
	{
		private IConsentFormClient _client;

		internal ConsentForm(IConsentFormClient client)
		{
		}

		public static void Load(Action<ConsentForm, FormError> formLoadCallback)
		{
		}

		public void Show(Action<FormError> onDismissed)
		{
		}

		public static void LoadAndShowConsentFormIfRequired(Action<FormError> onDismissed)
		{
		}

		public static void ShowPrivacyOptionsForm(Action<FormError> onDismissed)
		{
		}
	}
}
