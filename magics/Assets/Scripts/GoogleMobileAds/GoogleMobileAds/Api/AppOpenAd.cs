using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class AppOpenAd
	{
		private IAppOpenAdClient _client;

		private bool _canShowAd;

		public event Action<AdValue> OnAdPaid
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdClicked
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdImpressionRecorded
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdFullScreenContentOpened
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnAdFullScreenContentClosed
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<AdError> OnAdFullScreenContentFailed
		{
			add
			{
			}
			remove
			{
			}
		}

		private AppOpenAd(IAppOpenAdClient client)
		{
		}

		public static bool IsAdAvailable(string adUnitId)
		{
			return false;
		}

		public static AppOpenAd PollAd(string adUnitId)
		{
			return null;
		}

		public static void Load(string adUnitId, AdRequest request, Action<AppOpenAd, LoadAdError> adLoadCallback)
		{
		}

		public bool CanShowAd()
		{
			return false;
		}

		public void Show()
		{
		}

		public void Destroy()
		{
		}

		public string GetAdUnitID()
		{
			return null;
		}

		public ResponseInfo GetResponseInfo()
		{
			return null;
		}

		private void RegisterAdEvents()
		{
		}
	}
}
