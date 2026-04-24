using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x0200071D RID: 1821
	public class RevealAnimationView : MonoBehaviour
	{
		// Token: 0x06003941 RID: 14657 RVA: 0x00012F69 File Offset: 0x00011169
		[Button]
		public Sequence PlayRevealAnimations(RewardModel rewardModel, bool shouldParent = false)
		{
			return null;
		}

		// Token: 0x06003942 RID: 14658 RVA: 0x00012F6C File Offset: 0x0001116C
		private void SetWorldScaleToOne(Transform obj)
		{
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x00012F6E File Offset: 0x0001116E
		[Button]
		public Sequence PlayRevealAnimation(int currencyType, string amountText, bool shouldParent = false, RewardModel rewardModel = null, int stepIndex = -1)
		{
			return null;
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x00029B14 File Offset: 0x00027D14
		private Vector3 GetPositionForCurrencyView(int index, int totalRewards)
		{
			return default(Vector3);
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x00029B2C File Offset: 0x00027D2C
		private Vector3 GetDynamicLayoutPosition(int index, int totalRewards, Vector3 mainPivot)
		{
			return default(Vector3);
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x00012F71 File Offset: 0x00011171
		public void Dispose()
		{
		}

		// Token: 0x04002097 RID: 8343
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04002098 RID: 8344
		[SerializeField]
		private RevealAnimationConfig _animationsConfig;

		// Token: 0x04002099 RID: 8345
		[SerializeField]
		private CurrencyRevealAnimationConfig _currencyRevealAnimationConfig;

		// Token: 0x0400209A RID: 8346
		private readonly List<CurrencyView> _usingCurrencyViews;

		// Token: 0x0400209B RID: 8347
		private Sequence _revealSequence;
	}
}
