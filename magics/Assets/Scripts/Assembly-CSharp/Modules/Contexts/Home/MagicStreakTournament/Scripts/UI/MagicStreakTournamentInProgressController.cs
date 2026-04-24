using System;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000891 RID: 2193
	public class MagicStreakTournamentInProgressController : MonoBehaviour
	{
		// Token: 0x0600470E RID: 18190 RVA: 0x00017323 File Offset: 0x00015523
		public void Show(MagicStreakTournamentPopupStateType magicStreakTournamentPopupStateType)
		{
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x00017325 File Offset: 0x00015525
		private void IntroduceFeature(MagicStreakTournamentPopupStateType magicStreakTournamentPopupStateType)
		{
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x00017327 File Offset: 0x00015527
		public void Hide()
		{
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x00017329 File Offset: 0x00015529
		private void TryShowRankUpAnimation()
		{
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x0001732B File Offset: 0x0001552B
		[Button]
		public void PlayRankUpAnimation(int currentRank, int lastRank, int currentHat, int lastHat)
		{
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x0001732D File Offset: 0x0001552D
		public void Dispose()
		{
		}

		// Token: 0x0400289E RID: 10398
		[SerializeField]
		private GameObject _scrollWithProgressBar;

		// Token: 0x0400289F RID: 10399
		[SerializeField]
		private GameObject _scrollWithoutProgressBar;

		// Token: 0x040028A0 RID: 10400
		[SerializeField]
		private MagicStreakTournamentLeaderboardSwipeController _swipeController;

		// Token: 0x040028A1 RID: 10401
		[SerializeField]
		private MagicStreakTournamentLeaderboardSwipeController _swipeControllerWithoutProgressBar;

		// Token: 0x040028A2 RID: 10402
		[SerializeField]
		private MagicStreakTournamentRewardsSwipeController _rewardsSwipeController;

		// Token: 0x040028A3 RID: 10403
		[SerializeField]
		private MagicStreakTournamentLastRewardView _lastRewardView;

		// Token: 0x040028A4 RID: 10404
		[SerializeField]
		private MagicStreakTournamentPopupProgressBarView _progressBarView;

		// Token: 0x040028A5 RID: 10405
		[SerializeField]
		private MagicStreakTournamentMultiplierProgressView _multiplierProgressView;

		// Token: 0x040028A6 RID: 10406
		private MagicStreakService _magicStreakService;
	}
}
