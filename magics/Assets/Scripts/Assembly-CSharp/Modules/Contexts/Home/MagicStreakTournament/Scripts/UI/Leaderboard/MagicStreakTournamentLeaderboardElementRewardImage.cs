using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008AC RID: 2220
	public class MagicStreakTournamentLeaderboardElementRewardImage : MonoBehaviour
	{
		// Token: 0x06004802 RID: 18434 RVA: 0x000177A8 File Offset: 0x000159A8
		public void UpdateDisplay(int rewardAmount)
		{
		}

		// Token: 0x06004803 RID: 18435 RVA: 0x000177AA File Offset: 0x000159AA
		public void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x04002948 RID: 10568
		[SerializeField]
		private TextMeshPro _rewardAmountText;

		// Token: 0x04002949 RID: 10569
		private Tween _rankChangeTween;
	}
}
