using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000546 RID: 1350
	public class TeamsAskCardInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060028CB RID: 10443 RVA: 0x0000DDA9 File Offset: 0x0000BFA9
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x0000DDAB File Offset: 0x0000BFAB
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x0000DDAE File Offset: 0x0000BFAE
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0000DDB1 File Offset: 0x0000BFB1
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x0000DDB4 File Offset: 0x0000BFB4
		private void OnDestroy()
		{
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0000DDB6 File Offset: 0x0000BFB6
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0000DDBA File Offset: 0x0000BFBA
		private void SubscribeButton()
		{
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x0000DDBE File Offset: 0x0000BFBE
		private void ClosePopup()
		{
		}

		// Token: 0x040015B4 RID: 5556
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040015B5 RID: 5557
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x040015B6 RID: 5558
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x040015B7 RID: 5559
		private Sequence _sequence;

		// Token: 0x040015B8 RID: 5560
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
