using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B33 RID: 2867
	public class DailyProgressBarController : MonoBehaviour
	{
		// Token: 0x060062EA RID: 25322 RVA: 0x000203BF File Offset: 0x0001E5BF
		public void SetProgressBarStepRewards(int currentProgress, RewardModel rewardModel)
		{
		}

		// Token: 0x060062EB RID: 25323 RVA: 0x000203C1 File Offset: 0x0001E5C1
		public void Dispose()
		{
		}

		// Token: 0x060062EC RID: 25324 RVA: 0x000203C3 File Offset: 0x0001E5C3
		public Sequence PlayProgressBar(int currentDay, int targetDay)
		{
			return null;
		}

		// Token: 0x060062ED RID: 25325 RVA: 0x000203C6 File Offset: 0x0001E5C6
		public void SetProgressBarToDay(int targetDay)
		{
		}

		// Token: 0x060062EE RID: 25326 RVA: 0x000203C8 File Offset: 0x0001E5C8
		private float CalculateProgressBarSize(int targetDay)
		{
			return 0f;
		}

		// Token: 0x060062EF RID: 25327 RVA: 0x000203CF File Offset: 0x0001E5CF
		private float GetProgressBarDayXPosition(int day)
		{
			return 0f;
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x000203D6 File Offset: 0x0001E5D6
		public void SetLastStepDate(int maxProgress)
		{
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x000203D8 File Offset: 0x0001E5D8
		public void RecycleCurrencyViews()
		{
		}

		// Token: 0x060062F2 RID: 25330 RVA: 0x000203DA File Offset: 0x0001E5DA
		private Tween PlayProgressBarSize(float targetBarSizeX)
		{
			return null;
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x000203DD File Offset: 0x0001E5DD
		private Tween PlayProgressBarPivot(float targetPivotXPosition)
		{
			return null;
		}

		// Token: 0x060062F4 RID: 25332 RVA: 0x000203E0 File Offset: 0x0001E5E0
		private Tween PlayProgressBarPivotText(int targetDay)
		{
			return null;
		}

		// Token: 0x04003918 RID: 14616
		[SerializeField]
		private CurrencyViewFactory _dailyCurrencyViewFactory;

		// Token: 0x04003919 RID: 14617
		[SerializeField]
		private List<DailyProgressRewardStepView> _rewardSteps;

		// Token: 0x0400391A RID: 14618
		[SerializeField]
		private SpriteRenderer _progressBarBody;

		// Token: 0x0400391B RID: 14619
		[SerializeField]
		private SpriteRenderer _progressBarPivot;

		// Token: 0x0400391C RID: 14620
		[SerializeField]
		private TextMeshPro _progressBarPivotText;

		// Token: 0x0400391D RID: 14621
		[SerializeField]
		private DailyAnimationConfig _animationConfig;

		// Token: 0x0400391E RID: 14622
		private readonly List<CurrencyView> _usingCurrencyViews;
	}
}
