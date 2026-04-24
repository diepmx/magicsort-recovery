using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts.UI
{
	// Token: 0x020007EE RID: 2030
	public class NoAdsOfferPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060040AC RID: 16556 RVA: 0x000153C8 File Offset: 0x000135C8
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x000153CA File Offset: 0x000135CA
		private void ClosePopupAfterPurchase(bool isSuccess)
		{
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x000153CC File Offset: 0x000135CC
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x000153CF File Offset: 0x000135CF
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x000153D2 File Offset: 0x000135D2
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x000153D5 File Offset: 0x000135D5
		private void OnClick()
		{
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x000153D7 File Offset: 0x000135D7
		private void ShowRewards(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x040024DA RID: 9434
		[SerializeField]
		private Button _button;

		// Token: 0x040024DB RID: 9435
		[SerializeField]
		private IAPPriceView _iapPriceView;

		// Token: 0x040024DC RID: 9436
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x040024DD RID: 9437
		[SerializeField]
		private TextMeshPro _limitlessLifeText;

		// Token: 0x040024DE RID: 9438
		[SerializeField]
		private Timer _timer;

		// Token: 0x040024DF RID: 9439
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040024E0 RID: 9440
		private NoAdsOfferViewModel _viewModel;
	}
}
