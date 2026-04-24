using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008AD RID: 2221
	public class MagicStreakTournamentLeaderboardElementRewardView : MonoBehaviour
	{
		// Token: 0x06004805 RID: 18437 RVA: 0x000177B4 File Offset: 0x000159B4
		public void Show(RewardModel rewardModel)
		{
		}

		// Token: 0x06004806 RID: 18438 RVA: 0x000177B6 File Offset: 0x000159B6
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x000177B8 File Offset: 0x000159B8
		public void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x000177BA File Offset: 0x000159BA
		public void Dispose()
		{
		}

		// Token: 0x0400294A RID: 10570
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x0400294B RID: 10571
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400294C RID: 10572
		private CurrencyView _currentCurrencyView;
	}
}
