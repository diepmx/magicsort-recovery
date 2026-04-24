using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E0 RID: 1248
	public class WeeklyTournamentInResultView : MonoBehaviour
	{
		// Token: 0x06002415 RID: 9237 RVA: 0x0000C299 File Offset: 0x0000A499
		public void Awake()
		{
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x0000C29B File Offset: 0x0000A49B
		public void OnDestroy()
		{
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0000C29D File Offset: 0x0000A49D
		public void Initialize(List<WeeklyTournamentLeaderboardPlayerViewModel> viewModels, List<WeeklyTournamentLeaderboardPlayerViewModel> degreeViewModels)
		{
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0000C29F File Offset: 0x0000A49F
		public void Dispose()
		{
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x0000C2A1 File Offset: 0x0000A4A1
		public void Show()
		{
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0000C2A3 File Offset: 0x0000A4A3
		public void Hide()
		{
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x0000C2A5 File Offset: 0x0000A4A5
		private void UpdateView()
		{
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x0000C2A7 File Offset: 0x0000A4A7
		private void UpdateScrollbar()
		{
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0000C2A9 File Offset: 0x0000A4A9
		private void UpdateDegrees()
		{
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x0000C2AB File Offset: 0x0000A4AB
		private void UpdateResultView()
		{
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x0000C2AD File Offset: 0x0000A4AD
		private void OnClaimButtonClicked()
		{
		}

		// Token: 0x04001347 RID: 4935
		private WeeklyTournamentService _weeklyTournamentService;

		// Token: 0x04001348 RID: 4936
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001349 RID: 4937
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x0400134A RID: 4938
		[SerializeField]
		private WeeklyTournamentLeaderboardViewAdapter _viewAdapter;

		// Token: 0x0400134B RID: 4939
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _viewModels;

		// Token: 0x0400134C RID: 4940
		private List<WeeklyTournamentLeaderboardPlayerViewModel> _degreeViewModels;

		// Token: 0x0400134D RID: 4941
		[SerializeField]
		private List<WeeklyTournamentLeaderboardDegreeElementView> _leaderboardDegrees;

		// Token: 0x0400134E RID: 4942
		[SerializeField]
		private GameObject _resultPanel;

		// Token: 0x0400134F RID: 4943
		[SerializeField]
		private Button _claimButton;

		// Token: 0x04001350 RID: 4944
		[SerializeField]
		private TextMeshPro _claimButtonText;

		// Token: 0x04001351 RID: 4945
		private RewardModel _shownRewardModel;

		// Token: 0x04001352 RID: 4946
		private int _rank;

		// Token: 0x04001353 RID: 4947
		[SerializeField]
		private TextMeshPro _currentRankText;

		// Token: 0x04001354 RID: 4948
		[SerializeField]
		private GameObject _coinRewardGameObject;

		// Token: 0x04001355 RID: 4949
		[SerializeField]
		private TextMeshPro _coinRewardText;

		// Token: 0x04001356 RID: 4950
		[SerializeField]
		private GameObject _thereIsNoRewardGameObject;
	}
}
