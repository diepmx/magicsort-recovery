using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B0C RID: 2828
	public class BroomStreakInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600614C RID: 24908 RVA: 0x0001FC97 File Offset: 0x0001DE97
		private void OnDestroy()
		{
		}

		// Token: 0x0600614D RID: 24909 RVA: 0x0001FC99 File Offset: 0x0001DE99
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x0600614E RID: 24910 RVA: 0x0001FC9B File Offset: 0x0001DE9B
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x0001FC9D File Offset: 0x0001DE9D
		private void SubscribeButton()
		{
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x0001FC9F File Offset: 0x0001DE9F
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x0001FCA1 File Offset: 0x0001DEA1
		private void ClosePopup()
		{
		}

		// Token: 0x06006152 RID: 24914 RVA: 0x0001FCA3 File Offset: 0x0001DEA3
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x0001FCA5 File Offset: 0x0001DEA5
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006154 RID: 24916 RVA: 0x0001FCA8 File Offset: 0x0001DEA8
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006155 RID: 24917 RVA: 0x0001FCAB File Offset: 0x0001DEAB
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400382C RID: 14380
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400382D RID: 14381
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400382E RID: 14382
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400382F RID: 14383
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003830 RID: 14384
		private Sequence _sequence;
	}
}
