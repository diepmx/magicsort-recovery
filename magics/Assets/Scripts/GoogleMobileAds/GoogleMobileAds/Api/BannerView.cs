using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class BannerView
	{
		protected internal IBannerClient _client;

		public bool IsDestroyed => false;

		public event Action OnBannerAdLoaded
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<LoadAdError> OnBannerAdLoadFailed
		{
			add
			{
			}
			remove
			{
			}
		}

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

		protected internal BannerView()
		{
		}

		public BannerView(string adUnitId, AdSize adSize, AdPosition position)
		{
		}

		public BannerView(string adUnitId, AdSize adSize, int x, int y)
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

		public float GetHeightInPixels()
		{
			return 0f;
		}

		public float GetWidthInPixels()
		{
			return 0f;
		}

		public void LoadAd(AdRequest request)
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void SetPosition(AdPosition adPosition)
		{
		}

		public void SetPosition(int x, int y)
		{
		}

		public bool IsCollapsible()
		{
			return false;
		}

		protected internal virtual void ConfigureBannerEvents()
		{
		}
	}
}
