using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C3 RID: 1731
	public class SkyJumpInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003638 RID: 13880 RVA: 0x0001219A File Offset: 0x0001039A
		private void OnDestroy()
		{
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x0001219C File Offset: 0x0001039C
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x0001219E File Offset: 0x0001039E
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000121A0 File Offset: 0x000103A0
		private void SubscribeButton()
		{
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000121A2 File Offset: 0x000103A2
		private void UnsubscribeButton()
		{
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000121A4 File Offset: 0x000103A4
		private void ClosePopup()
		{
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000121A6 File Offset: 0x000103A6
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000121A8 File Offset: 0x000103A8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000121AB File Offset: 0x000103AB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000121AE File Offset: 0x000103AE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001E64 RID: 7780
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001E65 RID: 7781
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04001E66 RID: 7782
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001E67 RID: 7783
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001E68 RID: 7784
		private Sequence _sequence;
	}
}
