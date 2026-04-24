using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004AF RID: 1199
	public class WheelOfFortuneInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06002231 RID: 8753 RVA: 0x0000BA08 File Offset: 0x00009C08
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x0000BA0A File Offset: 0x00009C0A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x0000BA0C File Offset: 0x00009C0C
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x0000BA0E File Offset: 0x00009C0E
		private void OnDestroy()
		{
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x0000BA10 File Offset: 0x00009C10
		private void SubscribeButton()
		{
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0000BA12 File Offset: 0x00009C12
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0000BA14 File Offset: 0x00009C14
		private void ClosePopup()
		{
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0000BA16 File Offset: 0x00009C16
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x0000BA19 File Offset: 0x00009C19
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0000BA1C File Offset: 0x00009C1C
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001228 RID: 4648
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04001229 RID: 4649
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400122A RID: 4650
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400122B RID: 4651
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400122C RID: 4652
		private Sequence _sequence;
	}
}
