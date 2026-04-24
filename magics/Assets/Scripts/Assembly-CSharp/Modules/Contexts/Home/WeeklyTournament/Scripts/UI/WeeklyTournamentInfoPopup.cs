using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004DE RID: 1246
	public class WeeklyTournamentInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002402 RID: 9218 RVA: 0x0000C264 File Offset: 0x0000A464
		private void OnDestroy()
		{
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x0000C266 File Offset: 0x0000A466
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x0000C268 File Offset: 0x0000A468
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0000C26A File Offset: 0x0000A46A
		private void SubscribeButton()
		{
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x0000C26C File Offset: 0x0000A46C
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x0000C26E File Offset: 0x0000A46E
		private void ClosePopup()
		{
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x0000C270 File Offset: 0x0000A470
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x0000C272 File Offset: 0x0000A472
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x0000C275 File Offset: 0x0000A475
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x0000C278 File Offset: 0x0000A478
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400133A RID: 4922
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400133B RID: 4923
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400133C RID: 4924
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400133D RID: 4925
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x0400133E RID: 4926
		private Sequence _sequence;
	}
}
