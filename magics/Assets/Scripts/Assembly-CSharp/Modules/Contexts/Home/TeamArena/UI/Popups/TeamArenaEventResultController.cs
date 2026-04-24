using System;
using Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005FC RID: 1532
	public class TeamArenaEventResultController : MonoBehaviour
	{
		// Token: 0x06002E2D RID: 11821 RVA: 0x0000F52B File Offset: 0x0000D72B
		public void Show(TeamArenaEventResultViewModel viewModel)
		{
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x0000F52D File Offset: 0x0000D72D
		public void Hide()
		{
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x0000F52F File Offset: 0x0000D72F
		private void Awake()
		{
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x0000F531 File Offset: 0x0000D731
		private void OnDestroy()
		{
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0000F533 File Offset: 0x0000D733
		private void OnClaimButtonSelected()
		{
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x0000F535 File Offset: 0x0000D735
		private void OnTabSelected(string tabName)
		{
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x0000F537 File Offset: 0x0000D737
		public void Dipose()
		{
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0000F539 File Offset: 0x0000D739
		private void SetupNoContributionView(bool showNoContribution)
		{
		}

		// Token: 0x040019F0 RID: 6640
		[SerializeField]
		private Button _claimButton;

		// Token: 0x040019F1 RID: 6641
		[SerializeField]
		private TeamArenaLeaderboardController _leaderboardController;

		// Token: 0x040019F2 RID: 6642
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x040019F3 RID: 6643
		[SerializeField]
		private TeamArenaLeaderboardRewardView _rewardView;

		// Token: 0x040019F4 RID: 6644
		[SerializeField]
		private GameObject _noRewardView;

		// Token: 0x040019F5 RID: 6645
		[SerializeField]
		private GameObject _noContributionView;

		// Token: 0x040019F6 RID: 6646
		[SerializeField]
		private Transform _tabHolder;

		// Token: 0x040019F7 RID: 6647
		[SerializeField]
		private float _tabsDefaultPosY;

		// Token: 0x040019F8 RID: 6648
		[SerializeField]
		private float _tabsNoContributionPosY;

		// Token: 0x040019F9 RID: 6649
		private TeamArenaEventResultViewModel _viewModel;
	}
}
