using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x0200064E RID: 1614
	public class PreviewStoreControllerV2 : MonoBehaviour
	{
		// Token: 0x06003057 RID: 12375 RVA: 0x0000FF3B File Offset: 0x0000E13B
		private void Awake()
		{
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x0000FF3D File Offset: 0x0000E13D
		public void Show(List<StoreViewModel> storeViewModels, int raycastOrder, IAPContext context)
		{
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x0000FF3F File Offset: 0x0000E13F
		private void StartAnimation()
		{
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x0000FF41 File Offset: 0x0000E141
		public void Hide()
		{
		}

		// Token: 0x04001B6B RID: 7019
		[SerializeField]
		private StoreBaseView _item1NoAds;

		// Token: 0x04001B6C RID: 7020
		[SerializeField]
		private StoreBaseView _item1;

		// Token: 0x04001B6D RID: 7021
		[SerializeField]
		private StoreBaseView _item1SpecialOffer;

		// Token: 0x04001B6E RID: 7022
		[SerializeField]
		private StoreBaseView _item2NoAds;

		// Token: 0x04001B6F RID: 7023
		[SerializeField]
		private StoreBaseView _item2;

		// Token: 0x04001B70 RID: 7024
		[SerializeField]
		private StoreBaseView _item3;

		// Token: 0x04001B71 RID: 7025
		[SerializeField]
		private StoreBaseView _item4;

		// Token: 0x04001B72 RID: 7026
		[SerializeField]
		private StoreBaseView _storeItem5;

		// Token: 0x04001B73 RID: 7027
		[SerializeField]
		private GameObject _item5;

		// Token: 0x04001B74 RID: 7028
		[SerializeField]
		private ScrollItemsEnterAnimatorV2 _scrollItemsEnterAnimator;

		// Token: 0x04001B75 RID: 7029
		private List<Transform> _animationItems;
	}
}
