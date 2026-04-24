using System;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A98 RID: 2712
	public class CollectionProgressView : MonoBehaviour
	{
		// Token: 0x06005C2F RID: 23599 RVA: 0x0001E0B0 File Offset: 0x0001C2B0
		public void UpdateProgress(int currentProgress, int maxProgress)
		{
		}

		// Token: 0x06005C30 RID: 23600 RVA: 0x0001E0B2 File Offset: 0x0001C2B2
		public void UpdateReward(RewardModel rewardModel)
		{
		}

		// Token: 0x06005C31 RID: 23601 RVA: 0x0001E0B4 File Offset: 0x0001C2B4
		public bool IsRewardViewInitialized()
		{
			return false;
		}

		// Token: 0x06005C32 RID: 23602 RVA: 0x0001E0B7 File Offset: 0x0001C2B7
		private void UpdateFillAmount(float progressRatio)
		{
		}

		// Token: 0x06005C33 RID: 23603 RVA: 0x0001E0B9 File Offset: 0x0001C2B9
		public Tween PlayCompleteAnimation(float duration)
		{
			return null;
		}

		// Token: 0x0400357A RID: 13690
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x0400357B RID: 13691
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x0400357C RID: 13692
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x0400357D RID: 13693
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x0400357E RID: 13694
		[SerializeField]
		private Transform _progressBarParent;

		// Token: 0x0400357F RID: 13695
		[SerializeField]
		private Transform _completedIcon;

		// Token: 0x04003580 RID: 13696
		[SerializeField]
		private Transform _themeRewardParent;

		// Token: 0x04003581 RID: 13697
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04003582 RID: 13698
		private CurrencyView _rewardCurrencyView;

		// Token: 0x04003583 RID: 13699
		private float _fullDistance;
	}
}
