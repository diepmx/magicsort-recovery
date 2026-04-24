using System;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000785 RID: 1925
	public class WatchAndWinRewardView : MonoBehaviour
	{
		// Token: 0x06003CCC RID: 15564 RVA: 0x0001403E File Offset: 0x0001223E
		public void SetRewardSprite(Sprite rewardSprite)
		{
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x00014040 File Offset: 0x00012240
		public void SetRewardCount(RewardModel rewardModel)
		{
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x00014042 File Offset: 0x00012242
		private void SetAmountText(string text)
		{
		}

		// Token: 0x040022DD RID: 8925
		[SerializeField]
		private SpriteRenderer _rewardSpriteRenderer;

		// Token: 0x040022DE RID: 8926
		[SerializeField]
		private TextMeshPro _amountText;
	}
}
