using System;
using GoogleMobileAds.Ump.Api;

namespace GoogleMobileAds.Ump.Common
{
	public interface IConsentFormClient
	{
		void Load(Action onFormLoaded, Action<FormError> onError);

		void Show(Action<FormError> onDismissed);

		void LoadAndShowConsentFormIfRequired(Action<FormError> onDismissed);

		void ShowPrivacyOptionsForm(Action<FormError> onDismissed);
	}
}
