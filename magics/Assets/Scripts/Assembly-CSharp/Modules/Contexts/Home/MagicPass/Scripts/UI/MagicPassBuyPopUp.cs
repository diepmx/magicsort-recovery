using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F5 RID: 2293
	public class MagicPassBuyPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C1D RID: 19485 RVA: 0x00018E0D File Offset: 0x0001700D
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C1E RID: 19486 RVA: 0x00018E0F File Offset: 0x0001700F
		private void OnBuyButtonClicked()
		{
		}

		// Token: 0x06004C1F RID: 19487 RVA: 0x00018E11 File Offset: 0x00017011
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C20 RID: 19488 RVA: 0x00018E14 File Offset: 0x00017014
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x00018E17 File Offset: 0x00017017
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002BA4 RID: 11172
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002BA5 RID: 11173
		[SerializeField]
		private Button _buyButton;

		// Token: 0x04002BA6 RID: 11174
		[SerializeField]
		private IAPPriceView _priceView;

		// Token: 0x04002BA7 RID: 11175
		[SerializeField]
		private ProfileImageView[] _profileImageViews;

		// Token: 0x04002BA8 RID: 11176
		private MagicPassActivationSource _impressionSource;

		// Token: 0x04002BA9 RID: 11177
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002BAA RID: 11178
		private const string localization_finished_term = "MagicPassIsFinished";
	}
}
