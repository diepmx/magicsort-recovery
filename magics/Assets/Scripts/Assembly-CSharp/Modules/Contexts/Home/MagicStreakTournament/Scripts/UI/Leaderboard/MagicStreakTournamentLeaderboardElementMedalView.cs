using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008AA RID: 2218
	public class MagicStreakTournamentLeaderboardElementMedalView : MonoBehaviour
	{
		// Token: 0x060047F8 RID: 18424 RVA: 0x00017787 File Offset: 0x00015987
		public void Show(int rank, bool isMe)
		{
		}

		// Token: 0x060047F9 RID: 18425 RVA: 0x00017789 File Offset: 0x00015989
		public void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x060047FA RID: 18426 RVA: 0x0001778B File Offset: 0x0001598B
		public void SetRank(int rank)
		{
		}

		// Token: 0x060047FB RID: 18427 RVA: 0x0001778D File Offset: 0x0001598D
		private void SetRankFontSize(int rank)
		{
		}

		// Token: 0x04002937 RID: 10551
		[SerializeField]
		private SpriteRenderer _medalRenderer;

		// Token: 0x04002938 RID: 10552
		[SerializeField]
		private Sprite _goldMedal;

		// Token: 0x04002939 RID: 10553
		[SerializeField]
		private Sprite _silverMedal;

		// Token: 0x0400293A RID: 10554
		[SerializeField]
		private Sprite _bronzeMedal;

		// Token: 0x0400293B RID: 10555
		[SerializeField]
		private SpriteRenderer _defaultRankRenderer;

		// Token: 0x0400293C RID: 10556
		[SerializeField]
		private Sprite _otherUserRankSprite;

		// Token: 0x0400293D RID: 10557
		[SerializeField]
		private Sprite _myRankSprite;

		// Token: 0x0400293E RID: 10558
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x0400293F RID: 10559
		[SerializeField]
		private float _singleDigitFontSize;

		// Token: 0x04002940 RID: 10560
		[SerializeField]
		private float _doubleDigitFontSize;
	}
}
