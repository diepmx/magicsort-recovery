using System;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class NativeOverlayAd
	{
		private INativeOverlayAdClient _client;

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

		private NativeOverlayAd(INativeOverlayAdClient client)
		{
		}

		public static void Load(string adUnitId, AdRequest request, NativeAdOptions options, Action<NativeOverlayAd, LoadAdError> adLoadCallback)
		{
		}

		public void RenderTemplate(NativeTemplateStyle nativeTemplateStyle, AdSize adSize, AdPosition adPosition)
		{
		}

		public void RenderTemplate(NativeTemplateStyle nativeTemplateStyle, AdSize adSize, int x, int y)
		{
		}

		public void RenderTemplate(NativeTemplateStyle nativeTemplateStyle, AdPosition adPosition)
		{
		}

		public void RenderTemplate(NativeTemplateStyle nativeTemplateStyle, int x, int y)
		{
		}

		public void Destroy()
		{
		}

		public void Hide()
		{
		}

		public void Show()
		{
		}

		public void SetTemplatePosition(AdPosition position)
		{
		}

		public void SetTemplatePosition(int x, int y)
		{
		}

		public ResponseInfo GetResponseInfo()
		{
			return null;
		}

		public float GetTemplateHeightInPixels()
		{
			return 0f;
		}

		public float GetTemplateWidthInPixels()
		{
			return 0f;
		}

		private void RegisterAdEvents()
		{
		}
	}
}
