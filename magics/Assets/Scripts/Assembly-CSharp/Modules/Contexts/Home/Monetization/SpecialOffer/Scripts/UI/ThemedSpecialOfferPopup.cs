using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007DD RID: 2013
	public class ThemedSpecialOfferPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600403D RID: 16445 RVA: 0x000151DF File Offset: 0x000133DF
		// (set) Token: 0x0600403E RID: 16446 RVA: 0x000151E7 File Offset: 0x000133E7
		public SpecialOfferPopupImpressionSource PopupSource { get; set; }

		// Token: 0x0600403F RID: 16447 RVA: 0x000151F0 File Offset: 0x000133F0
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x000151F2 File Offset: 0x000133F2
		private void ClosePopupAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x000151F4 File Offset: 0x000133F4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x000151F7 File Offset: 0x000133F7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x000151FA File Offset: 0x000133FA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x00029CF4 File Offset: 0x00027EF4
		private IAPContext GetIAPContext()
		{
			return IAPContext.None;
		}

		// Token: 0x040024A5 RID: 9381
		[SerializeField]
		private SpecialOfferThemeController _specialOfferController;

		// Token: 0x040024A6 RID: 9382
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
