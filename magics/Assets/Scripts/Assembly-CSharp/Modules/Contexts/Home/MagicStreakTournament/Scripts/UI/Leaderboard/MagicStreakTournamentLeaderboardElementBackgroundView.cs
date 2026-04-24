using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008A9 RID: 2217
	public class MagicStreakTournamentLeaderboardElementBackgroundView : MonoBehaviour
	{
		// Token: 0x060047F5 RID: 18421 RVA: 0x0001777A File Offset: 0x0001597A
		public void Show(bool isMe)
		{
		}

		// Token: 0x060047F6 RID: 18422 RVA: 0x0001777C File Offset: 0x0001597C
		public SpriteRenderer GetBackgroundRenderer()
		{
			return null;
		}

		// Token: 0x04002931 RID: 10545
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer;

		// Token: 0x04002932 RID: 10546
		[SerializeField]
		private SpriteRenderer _rankTextBackgroundSpriteRenderer;

		// Token: 0x04002933 RID: 10547
		[SerializeField]
		private Sprite _myBackgroundSprite;

		// Token: 0x04002934 RID: 10548
		[SerializeField]
		private Sprite _otherUserBackgroundSprite;

		// Token: 0x04002935 RID: 10549
		[SerializeField]
		private Sprite _myRankBackgroundSprite;

		// Token: 0x04002936 RID: 10550
		[SerializeField]
		private Sprite _otherRankBackgroundSprite;
	}
}
