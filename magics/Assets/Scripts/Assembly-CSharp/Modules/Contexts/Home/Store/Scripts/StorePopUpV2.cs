using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200063B RID: 1595
	public class StorePopUpV2 : MonoBehaviour, IPopUp
	{
		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002FFB RID: 12283 RVA: 0x00029754 File Offset: 0x00027954
		public StorePopUpSource StorePopUpSource
		{
			get
			{
				return StorePopUpSource.None;
			}
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x0000FDC7 File Offset: 0x0000DFC7
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x0000FDC9 File Offset: 0x0000DFC9
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x0000FDCF File Offset: 0x0000DFCF
		private void CloseStoreAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x0000FDD1 File Offset: 0x0000DFD1
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x0000FDD4 File Offset: 0x0000DFD4
		public void ShowMore()
		{
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x0002976C File Offset: 0x0002796C
		private IAPContext GetContext()
		{
			return IAPContext.None;
		}

		// Token: 0x04001B1C RID: 6940
		private StorePopUpArguments _storePopUpArguments;

		// Token: 0x04001B1D RID: 6941
		[SerializeField]
		private PreviewStoreControllerV2 _previewStoreController;

		// Token: 0x04001B1E RID: 6942
		[SerializeField]
		private StoreScrollControllerV2 _storeScrollController;

		// Token: 0x04001B1F RID: 6943
		[SerializeField]
		private int _storeButtonsRaycastOrder;

		// Token: 0x04001B20 RID: 6944
		[SerializeField]
		private StoreBaseViewFactory _factory;

		// Token: 0x04001B21 RID: 6945
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
