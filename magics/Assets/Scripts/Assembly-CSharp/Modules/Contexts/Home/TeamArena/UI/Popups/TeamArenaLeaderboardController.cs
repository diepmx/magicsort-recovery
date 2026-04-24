using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI;
using Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard;
using Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x02000601 RID: 1537
	public class TeamArenaLeaderboardController : MonoBehaviour
	{
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06002E4D RID: 11853 RVA: 0x0000F58F File Offset: 0x0000D78F
		// (remove) Token: 0x06002E4E RID: 11854 RVA: 0x0000F591 File Offset: 0x0000D791
		public event Action<string> OnTabSelectedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x0000F593 File Offset: 0x0000D793
		public void Initialize(List<ITeamArenaLeaderboardViewModel> playerLeaderboard, List<ITeamArenaLeaderboardViewModel> teamsLeaderboard)
		{
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0000F595 File Offset: 0x0000D795
		public void Dispose()
		{
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x0000F597 File Offset: 0x0000D797
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x0000F599 File Offset: 0x0000D799
		private void ShowTeamsLeaderboard()
		{
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x0000F59B File Offset: 0x0000D79B
		private void ShowPlayersLeaderboard()
		{
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x0000F59D File Offset: 0x0000D79D
		private void SetPlayersLeaderboard(List<ITeamArenaLeaderboardViewModel> viewModels)
		{
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x0000F59F File Offset: 0x0000D79F
		private void SetTeamsLeaderboard(List<ITeamArenaLeaderboardViewModel> viewModels)
		{
		}

		// Token: 0x04001A10 RID: 6672
		[SerializeField]
		private Tab[] _tabs;

		// Token: 0x04001A11 RID: 6673
		[SerializeField]
		private GameObject _teamsLeaderboardContainer;

		// Token: 0x04001A12 RID: 6674
		[SerializeField]
		private GameObject _playersLeaderboardContainer;

		// Token: 0x04001A13 RID: 6675
		[SerializeField]
		private ScrollBar _playersLeaderboardScrollBar;

		// Token: 0x04001A14 RID: 6676
		[SerializeField]
		private BasicScrollAdapter _playersScrollAdapter;

		// Token: 0x04001A15 RID: 6677
		[SerializeField]
		private TeamArenaPlayerLeaderboardViewAdapter _playersLeaderboardViewAdapter;

		// Token: 0x04001A16 RID: 6678
		[SerializeField]
		private ScrollBar _teamsLeaderboardScrollBar;

		// Token: 0x04001A17 RID: 6679
		[SerializeField]
		private BasicScrollAdapter _teamsScrollAdapter;

		// Token: 0x04001A18 RID: 6680
		[SerializeField]
		private TeamArenaTeamLeaderboardViewAdapter _teamsLeaderboardViewAdapter;

		// Token: 0x04001A19 RID: 6681
		private Tab _currentTab;
	}
}
