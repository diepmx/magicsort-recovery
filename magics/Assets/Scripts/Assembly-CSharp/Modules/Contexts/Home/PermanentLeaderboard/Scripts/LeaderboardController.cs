using System;
using System.Collections.Generic;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000751 RID: 1873
	public class LeaderboardController : MonoBehaviour
	{
		// Token: 0x06003ACD RID: 15053 RVA: 0x0001363C File Offset: 0x0001183C
		public void Initialize()
		{
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x0001363E File Offset: 0x0001183E
		public void Dispose()
		{
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x00013640 File Offset: 0x00011840
		public void Show()
		{
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x00013642 File Offset: 0x00011842
		public void Hide()
		{
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x00013644 File Offset: 0x00011844
		public bool WeeklyTabSelected()
		{
			return false;
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x00013647 File Offset: 0x00011847
		private void OnPageSelected(PageType pageType)
		{
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x00013649 File Offset: 0x00011849
		private void OnWeeklyTournamentSeenByUser()
		{
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x0001364B File Offset: 0x0001184B
		private void UpdateView()
		{
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x0001364D File Offset: 0x0001184D
		private void SelectWeeklyTournamentTab()
		{
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x0001364F File Offset: 0x0001184F
		private void OnTabSelectedByUser(Tab selectedTab)
		{
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x00013651 File Offset: 0x00011851
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x040021C0 RID: 8640
		[SerializeField]
		private List<Tab> _tabs;

		// Token: 0x040021C1 RID: 8641
		[SerializeField]
		private WeeklyTournamentLeaderboardController _weeklyTournamentLeaderboardController;

		// Token: 0x040021C2 RID: 8642
		[SerializeField]
		private PlayersLeaderboardController _playersLeaderboardController;

		// Token: 0x040021C3 RID: 8643
		[SerializeField]
		private TeamsLeaderboardController _teamsLeaderboardController;

		// Token: 0x040021C4 RID: 8644
		[SerializeField]
		private FriendsLeaderboardController _friendsLeaderboardController;

		// Token: 0x040021C5 RID: 8645
		private Tab _currentTab;

		// Token: 0x040021C6 RID: 8646
		[SerializeField]
		private GameObject _lockedGameObject;

		// Token: 0x040021C7 RID: 8647
		[SerializeField]
		private GameObject _unlockedGameObject;

		// Token: 0x040021C8 RID: 8648
		private WeeklyTournamentService _weeklyTournamentService;
	}
}
