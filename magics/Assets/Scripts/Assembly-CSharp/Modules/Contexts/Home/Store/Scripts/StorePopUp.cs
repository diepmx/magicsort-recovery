using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000631 RID: 1585
	public class StorePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x0002970C File Offset: 0x0002790C
		public StorePopUpSource StorePopUpSource
		{
			get
			{
				return StorePopUpSource.None;
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x0000FC1D File Offset: 0x0000DE1D
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0000FC1F File Offset: 0x0000DE1F
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x0000FC22 File Offset: 0x0000DE22
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x0000FC25 File Offset: 0x0000DE25
		private void CloseStoreAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x0000FC27 File Offset: 0x0000DE27
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x0000FC2A File Offset: 0x0000DE2A
		public void ShowMore()
		{
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00029724 File Offset: 0x00027924
		private IAPContext GetContext()
		{
			return IAPContext.None;
		}

		// Token: 0x04001AE7 RID: 6887
		private StorePopUpArguments _storePopUpArguments;

		// Token: 0x04001AE8 RID: 6888
		[SerializeField]
		private PreviewStoreController _previewStoreController;

		// Token: 0x04001AE9 RID: 6889
		[SerializeField]
		private StoreScrollController _storeScrollController;

		// Token: 0x04001AEA RID: 6890
		[SerializeField]
		private int _storeButtonsRaycastOrder;

		// Token: 0x04001AEB RID: 6891
		[SerializeField]
		private StoreBaseViewFactory _factory;

		// Token: 0x04001AEC RID: 6892
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
