using System;
using DG.Tweening;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008AB RID: 2219
	public class MagicStreakTournamentLeaderboardElementRankView : MonoBehaviour
	{
		// Token: 0x060047FD RID: 18429 RVA: 0x00017797 File Offset: 0x00015997
		private Sprite GetMedalSprite(int rank)
		{
			return null;
		}

		// Token: 0x060047FE RID: 18430 RVA: 0x0001779A File Offset: 0x0001599A
		public void SetRank(int rank)
		{
		}

		// Token: 0x060047FF RID: 18431 RVA: 0x0001779C File Offset: 0x0001599C
		public void AnimateRankChange(int currentRank, int targetRank, float totalDuration)
		{
		}

		// Token: 0x04002941 RID: 10561
		[SerializeField]
		private MagicStreakTournamentSpriteConfig _spriteConfig;

		// Token: 0x04002942 RID: 10562
		private Tween _rankChangeTween;

		// Token: 0x04002943 RID: 10563
		[SerializeField]
		private GameObject _withMedalRankGameObject;

		// Token: 0x04002944 RID: 10564
		[SerializeField]
		private SpriteRenderer _medalSpriteRenderer;

		// Token: 0x04002945 RID: 10565
		[SerializeField]
		private TextMeshPro _withMedalText;

		// Token: 0x04002946 RID: 10566
		[SerializeField]
		private GameObject _notWithMedalRankGameObject;

		// Token: 0x04002947 RID: 10567
		[SerializeField]
		private TextMeshPro _notWithMedalText;
	}
}
