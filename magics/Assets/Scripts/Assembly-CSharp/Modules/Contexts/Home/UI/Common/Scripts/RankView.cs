using System;
using DG.Tweening;
using Modules.Contexts.Home.Streak.Scripts.UI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000705 RID: 1797
	public class RankView : MonoBehaviour
	{
		// Token: 0x060038B5 RID: 14517 RVA: 0x00012CF5 File Offset: 0x00010EF5
		private Sprite GetMedalSprite(LeaderboardMedalType medalType)
		{
			return null;
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x00012CF8 File Offset: 0x00010EF8
		public void SetRank(int rank, bool isMe)
		{
		}

		// Token: 0x0400202B RID: 8235
		private Tween _rankChangeTween;

		// Token: 0x0400202C RID: 8236
		[SerializeField]
		private SpriteRenderer _medalSpriteRenderer;

		// Token: 0x0400202D RID: 8237
		[SerializeField]
		private Sprite _goldMedalSprite;

		// Token: 0x0400202E RID: 8238
		[SerializeField]
		private Sprite _silverMedalSprite;

		// Token: 0x0400202F RID: 8239
		[SerializeField]
		private Sprite _bronzeMedalSprite;

		// Token: 0x04002030 RID: 8240
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002031 RID: 8241
		[SerializeField]
		private TextMeshPro _myRankText;
	}
}
