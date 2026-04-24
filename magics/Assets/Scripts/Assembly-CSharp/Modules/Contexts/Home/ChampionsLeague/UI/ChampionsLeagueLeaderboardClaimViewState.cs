using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB6 RID: 2742
	public class ChampionsLeagueLeaderboardClaimViewState : MonoBehaviour
	{
		// Token: 0x06005CF6 RID: 23798 RVA: 0x0001E4AB File Offset: 0x0001C6AB
		private void Awake()
		{
		}

		// Token: 0x06005CF7 RID: 23799 RVA: 0x0001E4AD File Offset: 0x0001C6AD
		private void OnDestroy()
		{
		}

		// Token: 0x06005CF8 RID: 23800 RVA: 0x0001E4AF File Offset: 0x0001C6AF
		public void Show()
		{
		}

		// Token: 0x06005CF9 RID: 23801 RVA: 0x0001E4B1 File Offset: 0x0001C6B1
		public void Hide()
		{
		}

		// Token: 0x06005CFA RID: 23802 RVA: 0x0001E4B3 File Offset: 0x0001C6B3
		private void OnClaimButtonDown()
		{
		}

		// Token: 0x06005CFB RID: 23803 RVA: 0x0001E4B5 File Offset: 0x0001C6B5
		public void Dispose()
		{
		}

		// Token: 0x04003614 RID: 13844
		[SerializeField]
		private ChampionsLeagueLeaderboardElementPlacementController _placementController;

		// Token: 0x04003615 RID: 13845
		[SerializeField]
		private TextMeshPro _rankValueText;

		// Token: 0x04003616 RID: 13846
		[SerializeField]
		private ChampionsLeagueLeaderboardElementRewardView _championsLeagueLeaderboardElementRewardView;

		// Token: 0x04003617 RID: 13847
		[SerializeField]
		private Button _claimButton;

		// Token: 0x04003618 RID: 13848
		[SerializeField]
		private Transform _parent;

		// Token: 0x04003619 RID: 13849
		[SerializeField]
		private GameObject _noRewardsObject;

		// Token: 0x0400361A RID: 13850
		[SerializeField]
		private TextMeshPro _continueText;

		// Token: 0x0400361B RID: 13851
		[SerializeField]
		private TextMeshPro _claimText;
	}
}
