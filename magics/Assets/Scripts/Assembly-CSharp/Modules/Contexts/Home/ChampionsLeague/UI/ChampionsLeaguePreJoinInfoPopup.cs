using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ACC RID: 2764
	public class ChampionsLeaguePreJoinInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005D81 RID: 23937 RVA: 0x0001E6D6 File Offset: 0x0001C8D6
		private void OnDestroy()
		{
		}

		// Token: 0x06005D82 RID: 23938 RVA: 0x0001E6D8 File Offset: 0x0001C8D8
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06005D83 RID: 23939 RVA: 0x0001E6DA File Offset: 0x0001C8DA
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06005D84 RID: 23940 RVA: 0x0001E6DC File Offset: 0x0001C8DC
		private void SubscribeButton()
		{
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x0001E6DE File Offset: 0x0001C8DE
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06005D86 RID: 23942 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
		private void ClosePopup()
		{
		}

		// Token: 0x06005D87 RID: 23943 RVA: 0x0001E6E2 File Offset: 0x0001C8E2
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005D88 RID: 23944 RVA: 0x0001E6E4 File Offset: 0x0001C8E4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005D89 RID: 23945 RVA: 0x0001E6E7 File Offset: 0x0001C8E7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005D8A RID: 23946 RVA: 0x0001E6EA File Offset: 0x0001C8EA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400366D RID: 13933
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400366E RID: 13934
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400366F RID: 13935
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04003670 RID: 13936
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003671 RID: 13937
		private Sequence _sequence;
	}
}
