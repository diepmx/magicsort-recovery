using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class RewardedAd
	{
		private IRewardedAdClient _client;

		private bool _canShowAd;

		private Action<Reward> _userRewardEarnedCallback;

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

		private RewardedAd(IRewardedAdClient client)
		{
		}

		public static bool IsAdAvailable(string adUnitId)
		{
			return false;
		}

		public static RewardedAd PollAd(string adUnitId)
		{
			return null;
		}

		public static void Load(string adUnitId, AdRequest request, Action<RewardedAd, LoadAdError> adLoadCallback)
		{
		}

		public bool CanShowAd()
		{
			return false;
		}

		public void Show(Action<Reward> userRewardEarnedCallback)
		{
		}

		public void SetServerSideVerificationOptions(ServerSideVerificationOptions options)
		{
		}

		public Reward GetRewardItem()
		{
			return null;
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
