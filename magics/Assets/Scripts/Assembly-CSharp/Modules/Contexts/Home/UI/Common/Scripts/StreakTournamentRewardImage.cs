using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000709 RID: 1801
	public class StreakTournamentRewardImage : MonoBehaviour
	{
		// Token: 0x060038C8 RID: 14536 RVA: 0x00012D37 File Offset: 0x00010F37
		public void UpdateDisplay(int rewardAmount)
		{
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00012D39 File Offset: 0x00010F39
		public void AnimateRankChange(int currentRewardAmount, int targetRewardAmount, float totalDuration)
		{
		}

		// Token: 0x0400203D RID: 8253
		[SerializeField]
		private TextMeshPro _rewardAmountText;

		// Token: 0x0400203E RID: 8254
		[SerializeField]
		private GameObject _rewardGameObject;

		// Token: 0x0400203F RID: 8255
		private Tween _rankChangeTween;
	}
}
