using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000512 RID: 1298
	public class TowerWinStreakInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060026BD RID: 9917 RVA: 0x0000D1B6 File Offset: 0x0000B3B6
		private void OnDestroy()
		{
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x0000D1B8 File Offset: 0x0000B3B8
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0000D1BA File Offset: 0x0000B3BA
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		private void SubscribeButton()
		{
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x0000D1BE File Offset: 0x0000B3BE
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		private void ClosePopup()
		{
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x0000D1C2 File Offset: 0x0000B3C2
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0000D1C7 File Offset: 0x0000B3C7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x0000D1CA File Offset: 0x0000B3CA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040014B5 RID: 5301
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x040014B6 RID: 5302
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x040014B7 RID: 5303
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040014B8 RID: 5304
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040014B9 RID: 5305
		private Sequence _sequence;
	}
}
