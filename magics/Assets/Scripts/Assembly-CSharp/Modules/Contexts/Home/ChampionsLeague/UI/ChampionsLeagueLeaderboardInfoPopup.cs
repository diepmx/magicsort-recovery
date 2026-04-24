using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC0 RID: 2752
	public class ChampionsLeagueLeaderboardInfoPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06005D30 RID: 23856 RVA: 0x0001E56C File Offset: 0x0001C76C
		private void OnDestroy()
		{
		}

		// Token: 0x06005D31 RID: 23857 RVA: 0x0001E56E File Offset: 0x0001C76E
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06005D32 RID: 23858 RVA: 0x0001E570 File Offset: 0x0001C770
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06005D33 RID: 23859 RVA: 0x0001E572 File Offset: 0x0001C772
		private void SubscribeButton()
		{
		}

		// Token: 0x06005D34 RID: 23860 RVA: 0x0001E574 File Offset: 0x0001C774
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06005D35 RID: 23861 RVA: 0x0001E576 File Offset: 0x0001C776
		private void ClosePopup()
		{
		}

		// Token: 0x06005D36 RID: 23862 RVA: 0x0001E578 File Offset: 0x0001C778
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005D37 RID: 23863 RVA: 0x0001E57A File Offset: 0x0001C77A
		private void SetInfoTextState()
		{
		}

		// Token: 0x06005D38 RID: 23864 RVA: 0x0001E57C File Offset: 0x0001C77C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005D39 RID: 23865 RVA: 0x0001E57F File Offset: 0x0001C77F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005D3A RID: 23866 RVA: 0x0001E582 File Offset: 0x0001C782
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400363C RID: 13884
		[SerializeField]
		private StreakTournamentInfoPopupAnimationConfig _animationConfig;

		// Token: 0x0400363D RID: 13885
		[SerializeField]
		private List<Transform> _transforms;

		// Token: 0x0400363E RID: 13886
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400363F RID: 13887
		[SerializeField]
		private GameObject _leagueInfoParent;

		// Token: 0x04003640 RID: 13888
		[SerializeField]
		private TextMeshPro _leagueInfoText;

		// Token: 0x04003641 RID: 13889
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003642 RID: 13890
		private Sequence _sequence;
	}
}
