using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A25 RID: 2597
	public class DuckFestivalInfoPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060057E0 RID: 22496 RVA: 0x0001CBB0 File Offset: 0x0001ADB0
		private void OnDestroy()
		{
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x0001CBB2 File Offset: 0x0001ADB2
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060057E2 RID: 22498 RVA: 0x0001CBB4 File Offset: 0x0001ADB4
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060057E3 RID: 22499 RVA: 0x0001CBB6 File Offset: 0x0001ADB6
		private void SubscribeButton()
		{
		}

		// Token: 0x060057E4 RID: 22500 RVA: 0x0001CBB8 File Offset: 0x0001ADB8
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060057E5 RID: 22501 RVA: 0x0001CBBA File Offset: 0x0001ADBA
		private void ClosePopup()
		{
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x0001CBBC File Offset: 0x0001ADBC
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060057E7 RID: 22503 RVA: 0x0001CBBE File Offset: 0x0001ADBE
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060057E8 RID: 22504 RVA: 0x0001CBC1 File Offset: 0x0001ADC1
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060057E9 RID: 22505 RVA: 0x0001CBC4 File Offset: 0x0001ADC4
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003241 RID: 12865
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x04003242 RID: 12866
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x04003243 RID: 12867
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04003244 RID: 12868
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003245 RID: 12869
		private Sequence _sequence;
	}
}
