using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.UI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005FB RID: 1531
	public class TeamArenaEventProgressBarController : MonoBehaviour
	{
		// Token: 0x06002E1F RID: 11807 RVA: 0x0000F501 File Offset: 0x0000D701
		public void Initialize(List<TeamArenaProgressStepViewModel> steps, int totalSteps, bool canContribute, bool completed)
		{
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x0000F503 File Offset: 0x0000D703
		public void Dispose()
		{
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x0000F505 File Offset: 0x0000D705
		private void ShowStep(TeamArenaProgressStepViewModel step, int totalSteps)
		{
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x0000F507 File Offset: 0x0000D707
		private void SetReward(RewardModel reward)
		{
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x0000F509 File Offset: 0x0000D709
		private Tween ShowStepSmooth(TeamArenaProgressStepViewModel step, int totalSteps, bool allStepsCompleted, bool isFirstRewardInSequence = false)
		{
			return null;
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x0000F50C File Offset: 0x0000D70C
		private Tween ShowStepsSmooth(List<TeamArenaProgressStepViewModel> steps, int totalSteps, bool allStepsCompleted)
		{
			return null;
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x0000F50F File Offset: 0x0000D70F
		private void SetProgressText(int current, int total, bool allStepsCompleted)
		{
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x0000F511 File Offset: 0x0000D711
		private void SetEventProgressText(int current, int total)
		{
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x0000F513 File Offset: 0x0000D713
		private void SetFill(int stepProgress, int stepTarget)
		{
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x0000F515 File Offset: 0x0000D715
		private void SetFillNormalized(float normalized)
		{
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x0000F517 File Offset: 0x0000D717
		private Tween GetRewardScaleTween(bool inScale)
		{
			return null;
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x0000F51A File Offset: 0x0000D71A
		private void SetCompleted(bool completed)
		{
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x0000F51C File Offset: 0x0000D71C
		private float GetFillAmount(float normalizedFill)
		{
			return 0f;
		}

		// Token: 0x040019E3 RID: 6627
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x040019E4 RID: 6628
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x040019E5 RID: 6629
		[SerializeField]
		private Transform _rewardPositionReference;

		// Token: 0x040019E6 RID: 6630
		[SerializeField]
		private SpriteRenderer _fillSprite;

		// Token: 0x040019E7 RID: 6631
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x040019E8 RID: 6632
		[SerializeField]
		private TMP_Text _eventProgressText;

		// Token: 0x040019E9 RID: 6633
		[SerializeField]
		private DuckFestivalProgressAnimationConfig _animationConfig;

		// Token: 0x040019EA RID: 6634
		[SerializeField]
		private ParticleSystem _completeParticle;

		// Token: 0x040019EB RID: 6635
		[SerializeField]
		private GameObject _rewardsCompletedContainer;

		// Token: 0x040019EC RID: 6636
		[SerializeField]
		private GameObject _unableToContributionOverlay;

		// Token: 0x040019ED RID: 6637
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040019EE RID: 6638
		[SerializeField]
		private int _rewardSortingOrder;

		// Token: 0x040019EF RID: 6639
		private CurrencyView _rewardCurrencyView;
	}
}
