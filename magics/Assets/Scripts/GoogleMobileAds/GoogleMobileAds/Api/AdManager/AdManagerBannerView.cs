using System;
using System.Collections.Generic;

namespace GoogleMobileAds.Api.AdManager
{
	public class AdManagerBannerView : BannerView
	{
		public List<AdSize> ValidAdSizes
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event Action<AppEvent> OnAppEventReceived
		{
			add
			{
			}
			remove
			{
			}
		}

		public AdManagerBannerView(string adUnitId, AdSize adSize, AdPosition position)
		{
		}

		public AdManagerBannerView(string adUnitId, AdSize adSize, int x, int y)
		{
		}

		protected internal override void ConfigureBannerEvents()
		{
		}
	}
}
