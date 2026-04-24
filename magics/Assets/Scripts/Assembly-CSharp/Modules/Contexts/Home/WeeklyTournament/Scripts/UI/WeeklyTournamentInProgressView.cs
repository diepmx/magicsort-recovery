using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004DF RID: 1247
	public class WeeklyTournamentInProgressView : MonoBehaviour
	{
		// Token: 0x0600240D RID: 9229 RVA: 0x0000C283 File Offset: 0x0000A483
		public void Initialize(List<WeeklyTournamentLeaderboardPlayerViewModel> viewModels, List<WeeklyTournamentLeaderboardPlayerViewModel> degreeViewModels)
		{
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x0000C285 File Offset: 0x0000A485
		public void Dispose()
		{
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x0000C287 File Offset: 0x0000A487
		public void Show()
		{
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x0000C289 File Offset: 0x0000A489
		public void Hide()
		{
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x0000C28B File Offset: 0x0000A48B
		private void UpdateView()
		{
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x0000C28D File Offset: 0x0000A48D
		private void UpdateScrollbar()
		{
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x0000C28F File Offset: 0x0000A48F
		private void UpdateDegrees()
		{
		}

		// Token: 0x0400133F RID: 4927
		private WeeklyTournamentService _weeklyTournamentService;

		// Token: 0x04001340 RID: 4928
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001341 RID: 4929
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001342 RID: 4930
		[SerializeField]
		private WeeklyTournamentLeaderboardViewAdapter _viewAdapter;

		// Token: 0x04001343 RID: 4931
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _viewModels;

		// Token: 0x04001344 RID: 4932
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _degreeViewModels;

		// Token: 0x04001345 RID: 4933
		[SerializeField]
		private List<WeeklyTournamentLeaderboardDegreeElementView> _leaderboardDegrees;

		// Token: 0x04001346 RID: 4934
		[SerializeField]
		private StickyScrollElementsController _stickyScrollElementsController;
	}
}
