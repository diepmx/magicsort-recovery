using System;
using Modules.Contexts.Application.Ads.Scripts;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061A RID: 1562
	public class BundleNoAdsAvailabilityService
	{
		// Token: 0x06002EF7 RID: 12023 RVA: 0x0000F835 File Offset: 0x0000DA35
		public BundleNoAdsAvailabilityService(InAppPurchaseHistoryService inAppPurchaseHistoryService, StoreModelService storeModelService, AdService adService)
		{
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x0000F83D File Offset: 0x0000DA3D
		public bool IsNoAdsAvailableInBundle(StoreBundleModel bundleModel)
		{
			return false;
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x0000F840 File Offset: 0x0000DA40
		public bool IsNoAdsAvailableInBundle(StoreViewModel viewModel)
		{
			return false;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x0000F843 File Offset: 0x0000DA43
		public bool ShouldCloseAds(StoreBundleModel bundleModel)
		{
			return false;
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x0000F846 File Offset: 0x0000DA46
		private bool IsNoAdsAvailableWhenShouldCloseAdsActive(bool shouldCloseAds)
		{
			return false;
		}

		// Token: 0x04001A96 RID: 6806
		private readonly InAppPurchaseHistoryService _inAppPurchaseHistoryService;

		// Token: 0x04001A97 RID: 6807
		private readonly StoreModelService _storeModelService;

		// Token: 0x04001A98 RID: 6808
		private readonly AdService _adService;
	}
}
