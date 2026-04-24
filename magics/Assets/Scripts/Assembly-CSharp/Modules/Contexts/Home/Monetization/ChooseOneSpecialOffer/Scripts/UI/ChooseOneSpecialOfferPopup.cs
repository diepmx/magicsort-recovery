using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x0200082F RID: 2095
	public class ChooseOneSpecialOfferPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x0600435E RID: 17246 RVA: 0x00016372 File Offset: 0x00014572
		// (set) Token: 0x0600435F RID: 17247 RVA: 0x0001637A File Offset: 0x0001457A
		public ChooseOneSpecialOfferPopupImpressionSource PopupSource { get; set; }

		// Token: 0x06004360 RID: 17248 RVA: 0x00016383 File Offset: 0x00014583
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x00016385 File Offset: 0x00014585
		private void ClosePopupAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x00016387 File Offset: 0x00014587
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x0001638A File Offset: 0x0001458A
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x0001638D File Offset: 0x0001458D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002648 RID: 9800
		[SerializeField]
		private ChooseOneSpecialOfferController _chooseOneSpecialOfferController;

		// Token: 0x04002649 RID: 9801
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
