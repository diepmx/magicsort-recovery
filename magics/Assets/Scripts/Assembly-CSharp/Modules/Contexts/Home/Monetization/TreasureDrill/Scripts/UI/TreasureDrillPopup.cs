using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A2 RID: 1954
	public class TreasureDrillPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06003E2E RID: 15918 RVA: 0x0001478E File Offset: 0x0001298E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003E2F RID: 15919 RVA: 0x00014790 File Offset: 0x00012990
		private void OnPurchaseButtonClicked()
		{
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x00014792 File Offset: 0x00012992
		private void ClaimStep(int index)
		{
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x00014794 File Offset: 0x00012994
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x00014796 File Offset: 0x00012996
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x00014799 File Offset: 0x00012999
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x0001479C File Offset: 0x0001299C
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x0001479F File Offset: 0x0001299F
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x000147A2 File Offset: 0x000129A2
		private void SetGrandPrize()
		{
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x000147A4 File Offset: 0x000129A4
		private void SetOfferPriceView()
		{
		}

		// Token: 0x04002373 RID: 9075
		[SerializeField]
		private TreasureDrillController _treasureDrillController;

		// Token: 0x04002374 RID: 9076
		[SerializeField]
		private TreasureDrillTimer _timer;

		// Token: 0x04002375 RID: 9077
		[SerializeField]
		private TreasureDrillHeader _header;

		// Token: 0x04002376 RID: 9078
		[SerializeField]
		private IAPPriceView _priceView;

		// Token: 0x04002377 RID: 9079
		[SerializeField]
		private TextMeshPro _grandPrizeText;

		// Token: 0x04002378 RID: 9080
		[SerializeField]
		private Button _buyButton;

		// Token: 0x04002379 RID: 9081
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400237A RID: 9082
		private TreasureDrillService _service;

		// Token: 0x0400237B RID: 9083
		private TreasureDrillViewModel _viewModel;
	}
}
