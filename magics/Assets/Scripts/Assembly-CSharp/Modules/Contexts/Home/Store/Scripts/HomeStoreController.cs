using System;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061B RID: 1563
	public class HomeStoreController : MonoBehaviour
	{
		// Token: 0x06002EFC RID: 12028 RVA: 0x0000F849 File Offset: 0x0000DA49
		private void Awake()
		{
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x0000F84B File Offset: 0x0000DA4B
		private void OnDestroy()
		{
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x0000F84D File Offset: 0x0000DA4D
		private void OnPagePeek(PageType pageType)
		{
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x0000F84F File Offset: 0x0000DA4F
		private void OnNavigationPageButtonClicked(PageType pageType)
		{
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x0000F851 File Offset: 0x0000DA51
		private void OnContextChanged()
		{
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x0000F853 File Offset: 0x0000DA53
		public void Initialize()
		{
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x0000F855 File Offset: 0x0000DA55
		private void UpdateStoreAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x0000F857 File Offset: 0x0000DA57
		private void UpdateStore()
		{
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x0000F859 File Offset: 0x0000DA59
		public void Dispose()
		{
		}

		// Token: 0x04001A99 RID: 6809
		[SerializeField]
		private StoreScrollController _storeScrollController;

		// Token: 0x04001A9A RID: 6810
		[SerializeField]
		private StoreBaseViewFactory _factory;

		// Token: 0x04001A9B RID: 6811
		[SerializeField]
		private SwipeMenuManager _swipeMenuManager;

		// Token: 0x04001A9C RID: 6812
		[SerializeField]
		[Header("New Store Scroll Controller")]
		private StoreScrollControllerV2 _storeScrollControllerV2;

		// Token: 0x04001A9D RID: 6813
		[SerializeField]
		private StoreBaseViewFactory _factoryV2;

		// Token: 0x04001A9E RID: 6814
		private IStoreScrollController _currentStoreScrollController;

		// Token: 0x04001A9F RID: 6815
		private StoreBaseViewFactory _currentFactory;

		// Token: 0x04001AA0 RID: 6816
		private bool _noAdsState;
	}
}
