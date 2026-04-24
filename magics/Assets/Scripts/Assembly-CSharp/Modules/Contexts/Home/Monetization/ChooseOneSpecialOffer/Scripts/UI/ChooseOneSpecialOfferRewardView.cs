using System;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x02000832 RID: 2098
	public class ChooseOneSpecialOfferRewardView : MonoBehaviour
	{
		// Token: 0x0600436A RID: 17258 RVA: 0x000163B9 File Offset: 0x000145B9
		public void SetRewardSprite(Sprite rewardSprite)
		{
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x000163BB File Offset: 0x000145BB
		public void SetRewardCount(RewardModel rewardModel)
		{
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x000163BD File Offset: 0x000145BD
		private void SetAmountText(string text)
		{
		}

		// Token: 0x04002650 RID: 9808
		[SerializeField]
		private SpriteRenderer _rewardSpriteRenderer;

		// Token: 0x04002651 RID: 9809
		[SerializeField]
		private TextMeshPro _amountText;
	}
}
