using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F1 RID: 2289
	public class MagicPassActivationPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C0C RID: 19468 RVA: 0x00018DBC File Offset: 0x00016FBC
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x00018DBE File Offset: 0x00016FBE
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x00018DC0 File Offset: 0x00016FC0
		private void SubscribeButton()
		{
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x00018DC2 File Offset: 0x00016FC2
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06004C10 RID: 19472 RVA: 0x00018DC4 File Offset: 0x00016FC4
		private void ClosePopup()
		{
		}

		// Token: 0x06004C11 RID: 19473 RVA: 0x00018DC6 File Offset: 0x00016FC6
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06004C12 RID: 19474 RVA: 0x00018DC8 File Offset: 0x00016FC8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C13 RID: 19475 RVA: 0x00018DCB File Offset: 0x00016FCB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x00018DCE File Offset: 0x00016FCE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x00018DD1 File Offset: 0x00016FD1
		private void OnDestroy()
		{
		}

		// Token: 0x04002B79 RID: 11129
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002B7A RID: 11130
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002B7B RID: 11131
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002B7C RID: 11132
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002B7D RID: 11133
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002B7E RID: 11134
		private Sequence _sequence;
	}
}
