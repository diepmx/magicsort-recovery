using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004AA RID: 1194
	public class WheelOfFortuneFinishedClaimPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x0000B9BB File Offset: 0x00009BBB
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x0000B9BD File Offset: 0x00009BBD
		private void OnNoButtonClicked()
		{
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0000B9BF File Offset: 0x00009BBF
		private void OnStayButtonClicked()
		{
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0000B9C1 File Offset: 0x00009BC1
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0000B9C4 File Offset: 0x00009BC4
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0000B9C7 File Offset: 0x00009BC7
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001216 RID: 4630
		[SerializeField]
		private Button _stayButton;

		// Token: 0x04001217 RID: 4631
		[SerializeField]
		private Button _noButton;

		// Token: 0x04001218 RID: 4632
		private WheelOfFortuneService _service;

		// Token: 0x04001219 RID: 4633
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
