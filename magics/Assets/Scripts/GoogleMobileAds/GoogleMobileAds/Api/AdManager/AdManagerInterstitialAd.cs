using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api.AdManager
{
	public class AdManagerInterstitialAd : InterstitialAd
	{
		public event Action<AppEvent> OnAppEventReceived
		{
			add
			{
			}
			remove
			{
			}
		}

		private AdManagerInterstitialAd(IAdManagerInterstitialClient client)
		{
		}

		public new static bool IsAdAvailable(string adUnitId)
		{
			return false;
		}

		public new static InterstitialAd PollAd(string adUnitId)
		{
			return null;
		}

		public static void Load(string adUnitId, AdRequest request, Action<AdManagerInterstitialAd, LoadAdError> adLoadCallback)
		{
		}

		protected internal override void RegisterAdEvents()
		{
		}
	}
}
