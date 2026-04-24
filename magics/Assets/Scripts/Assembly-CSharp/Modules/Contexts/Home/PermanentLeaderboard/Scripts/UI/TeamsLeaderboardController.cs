using System;
using System.Collections.Generic;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x02000763 RID: 1891
	public class TeamsLeaderboardController : MonoBehaviour
	{
		// Token: 0x06003B95 RID: 15253 RVA: 0x00013A3A File Offset: 0x00011C3A
		public void Initialize()
		{
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x00013A3C File Offset: 0x00011C3C
		public void Dispose()
		{
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x00013A3E File Offset: 0x00011C3E
		public void Show()
		{
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x00013A40 File Offset: 0x00011C40
		public void Hide()
		{
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x00013A42 File Offset: 0x00011C42
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x00013A44 File Offset: 0x00011C44
		private void ShowWorldLeaderboard()
		{
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x00013A46 File Offset: 0x00011C46
		private void ShowCountryLeaderboard()
		{
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x00013A48 File Offset: 0x00011C48
		private void Initialize(List<LeaderboardTeam> leaderboard)
		{
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x00013A4A File Offset: 0x00011C4A
		private void OnUserTeamDataUpdated()
		{
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x00013A4C File Offset: 0x00011C4C
		private int GetUserTeamIndex(List<LeaderboardTeam> leaderboard)
		{
			return 0;
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x00013A4F File Offset: 0x00011C4F
		private void InitializeStickyElements(LeaderboardTeam userTeamData, int userTeamIndex)
		{
		}

		// Token: 0x04002238 RID: 8760
		[SerializeField]
		private List<Tab> _tabs;

		// Token: 0x04002239 RID: 8761
		[SerializeField]
		private GameObject _leaderboardGameObject;

		// Token: 0x0400223A RID: 8762
		[SerializeField]
		private GameObject _noInternetGameObject;

		// Token: 0x0400223B RID: 8763
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x0400223C RID: 8764
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x0400223D RID: 8765
		[SerializeField]
		private TeamLeaderboardViewAdapter _viewAdapter;

		// Token: 0x0400223E RID: 8766
		[SerializeField]
		private StickyScrollElementsController _stickyElements;

		// Token: 0x0400223F RID: 8767
		[SerializeField]
		private GameObject _comingSoonHolder;

		// Token: 0x04002240 RID: 8768
		private TeamsService _teamsService;

		// Token: 0x04002241 RID: 8769
		private Tab _currentTab;
	}
}
