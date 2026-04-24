using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000707 RID: 1799
	public class StreakTournamentInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060038BC RID: 14524 RVA: 0x00012D10 File Offset: 0x00010F10
		private void OnDestroy()
		{
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x00012D12 File Offset: 0x00010F12
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x00012D14 File Offset: 0x00010F14
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x00012D16 File Offset: 0x00010F16
		private void SubscribeButton()
		{
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x00012D18 File Offset: 0x00010F18
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x00012D1A File Offset: 0x00010F1A
		private void ClosePopup()
		{
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x00012D1C File Offset: 0x00010F1C
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x00012D1E File Offset: 0x00010F1E
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x00012D21 File Offset: 0x00010F21
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x00012D24 File Offset: 0x00010F24
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002033 RID: 8243
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04002034 RID: 8244
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04002035 RID: 8245
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04002036 RID: 8246
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x04002037 RID: 8247
		private Sequence _sequence;
	}
}
