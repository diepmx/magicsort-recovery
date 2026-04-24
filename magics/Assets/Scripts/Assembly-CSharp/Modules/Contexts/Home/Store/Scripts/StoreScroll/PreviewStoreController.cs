using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x0200063F RID: 1599
	public class PreviewStoreController : MonoBehaviour
	{
		// Token: 0x0600301C RID: 12316 RVA: 0x0000FE4E File Offset: 0x0000E04E
		private void Awake()
		{
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x0000FE50 File Offset: 0x0000E050
		public void Show(List<StoreViewModel> storeViewModels, int raycastOrder, IAPContext context)
		{
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x0000FE52 File Offset: 0x0000E052
		private void StartAnimation()
		{
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0000FE54 File Offset: 0x0000E054
		public void Hide()
		{
		}

		// Token: 0x04001B31 RID: 6961
		[SerializeField]
		private StoreBaseView _item1NoAds;

		// Token: 0x04001B32 RID: 6962
		[SerializeField]
		private StoreBaseView _item1;

		// Token: 0x04001B33 RID: 6963
		[SerializeField]
		private StoreBaseView _item1SpecialOffer;

		// Token: 0x04001B34 RID: 6964
		[SerializeField]
		private StoreBaseView _item2NoAds;

		// Token: 0x04001B35 RID: 6965
		[SerializeField]
		private StoreBaseView _item2;

		// Token: 0x04001B36 RID: 6966
		[SerializeField]
		private StoreBaseView _item3;

		// Token: 0x04001B37 RID: 6967
		[SerializeField]
		private StoreBaseView _item4;

		// Token: 0x04001B38 RID: 6968
		[SerializeField]
		private GameObject _item5;

		// Token: 0x04001B39 RID: 6969
		[SerializeField]
		private ScrollItemsEnterAnimator _scrollItemsEnterAnimator;

		// Token: 0x04001B3A RID: 6970
		private List<Transform> _animationItems;
	}
}
