using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200063A RID: 1594
	public class StoreViewService
	{
		// Token: 0x06002FEF RID: 12271 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		public StoreViewService(StoreModelService storeModelService)
		{
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
		public void Initialize()
		{
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x0000FDAA File Offset: 0x0000DFAA
		public List<StoreViewModel> GetHomeStoreViews()
		{
			return null;
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x0000FDAD File Offset: 0x0000DFAD
		public List<StoreViewModel> GetPopupStoreViews()
		{
			return null;
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		public List<StoreViewModel> GetPopupStorePreviewViews()
		{
			return null;
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x0000FDB3 File Offset: 0x0000DFB3
		private List<StoreViewModel> FillStoreViewItems(List<object> bundles)
		{
			return null;
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x0000FDB6 File Offset: 0x0000DFB6
		private void ReturnToPool()
		{
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		private StoreViewModel GetStoreViewItem()
		{
			return null;
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x0000FDBB File Offset: 0x0000DFBB
		private List<object> GetSpecialBundles(bool withHeader)
		{
			return null;
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x0000FDBE File Offset: 0x0000DFBE
		private List<object> GetHorizontalBundle(bool withHeader)
		{
			return null;
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x0000FDC1 File Offset: 0x0000DFC1
		private List<object> GetPermanentBundles(bool withHeader, bool inverseOrder = false, int count = -1, int startIndex = 0, List<int> excludedIndexes = null)
		{
			return null;
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
		private List<object> GetCoinBundles(bool withHeader, int count = -1, int startIndex = 0)
		{
			return null;
		}

		// Token: 0x04001B18 RID: 6936
		private readonly StoreModelService _storeModelService;

		// Token: 0x04001B19 RID: 6937
		private readonly List<StoreViewModel> _storeViewItems;

		// Token: 0x04001B1A RID: 6938
		private readonly List<StoreViewModel> _storeViewItemsPool;

		// Token: 0x04001B1B RID: 6939
		private IAPService _iapService;
	}
}
