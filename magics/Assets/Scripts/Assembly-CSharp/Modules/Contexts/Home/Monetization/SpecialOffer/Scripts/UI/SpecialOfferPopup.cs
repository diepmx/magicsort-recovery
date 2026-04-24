using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D6 RID: 2006
	public class SpecialOfferPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600401D RID: 16413 RVA: 0x0001515B File Offset: 0x0001335B
		// (set) Token: 0x0600401E RID: 16414 RVA: 0x00015163 File Offset: 0x00013363
		public SpecialOfferPopupImpressionSource PopupSource { get; set; }

		// Token: 0x0600401F RID: 16415 RVA: 0x0001516C File Offset: 0x0001336C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x0001516E File Offset: 0x0001336E
		private void ClosePopupAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x00015170 File Offset: 0x00013370
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004022 RID: 16418 RVA: 0x00015173 File Offset: 0x00013373
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x00015176 File Offset: 0x00013376
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x00029CC4 File Offset: 0x00027EC4
		private IAPContext GetIAPContext()
		{
			return IAPContext.None;
		}

		// Token: 0x0400248D RID: 9357
		[SerializeField]
		private SpecialOfferController _specialOfferController;

		// Token: 0x0400248E RID: 9358
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
