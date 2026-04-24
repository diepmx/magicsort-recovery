using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A2F RID: 2607
	public class DuckFestivalProgressView : MonoBehaviour
	{
		// Token: 0x0600586C RID: 22636 RVA: 0x0001CFA5 File Offset: 0x0001B1A5
		public void UpdateProgress(DuckFestivalProgressViewModel progressModel)
		{
		}

		// Token: 0x0600586D RID: 22637 RVA: 0x0001CFA7 File Offset: 0x0001B1A7
		private void UpdateProgressInstant(DuckFestivalProgressViewModel progressModel)
		{
		}

		// Token: 0x0600586E RID: 22638 RVA: 0x0001CFA9 File Offset: 0x0001B1A9
		public Sequence GetTotalProgressTween(List<DuckFestivalProgressViewModel> progressModels)
		{
			return null;
		}

		// Token: 0x0600586F RID: 22639 RVA: 0x0001CFAC File Offset: 0x0001B1AC
		private Tween GetProgressTween(DuckFestivalProgressViewModel progressModel, bool isFirstComplete, bool isLastComplete)
		{
			return null;
		}

		// Token: 0x06005870 RID: 22640 RVA: 0x0001CFAF File Offset: 0x0001B1AF
		private Tween SampleScale(bool inScale)
		{
			return null;
		}

		// Token: 0x06005871 RID: 22641 RVA: 0x0001CFB2 File Offset: 0x0001B1B2
		private void SetCompleted(bool isCompleted)
		{
		}

		// Token: 0x06005872 RID: 22642 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		private void SetStepText(int progressModelStepIndex, int totalStepCount)
		{
		}

		// Token: 0x06005873 RID: 22643 RVA: 0x0001CFB6 File Offset: 0x0001B1B6
		private void SetSlider(float progressRatio)
		{
		}

		// Token: 0x06005874 RID: 22644 RVA: 0x0001CFB8 File Offset: 0x0001B1B8
		private void SetText(int currentProgress, int maxProgress)
		{
		}

		// Token: 0x06005875 RID: 22645 RVA: 0x0001CFBA File Offset: 0x0001B1BA
		public void UpdateReward(RewardModel rewardModel)
		{
		}

		// Token: 0x06005876 RID: 22646 RVA: 0x0001CFBC File Offset: 0x0001B1BC
		private float GetFillAmount(float progressRatio)
		{
			return 0f;
		}

		// Token: 0x06005877 RID: 22647 RVA: 0x0001CFC3 File Offset: 0x0001B1C3
		public void Dispose()
		{
		}

		// Token: 0x0400329A RID: 12954
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x0400329B RID: 12955
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x0400329C RID: 12956
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x0400329D RID: 12957
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x0400329E RID: 12958
		[SerializeField]
		private Transform _rewardParent;

		// Token: 0x0400329F RID: 12959
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040032A0 RID: 12960
		[SerializeField]
		private TextMeshPro _rewardStepText;

		// Token: 0x040032A1 RID: 12961
		[SerializeField]
		private GameObject _completedText;

		// Token: 0x040032A2 RID: 12962
		[SerializeField]
		private GameObject _inProgressText;

		// Token: 0x040032A3 RID: 12963
		[SerializeField]
		private GameObject _completedTick;

		// Token: 0x040032A4 RID: 12964
		[SerializeField]
		private float _rewardScaleMultiplier;

		// Token: 0x040032A5 RID: 12965
		[SerializeField]
		private DuckFestivalProgressAnimationConfig _animationConfig;

		// Token: 0x040032A6 RID: 12966
		[SerializeField]
		private ParticleSystem _completeParticle;

		// Token: 0x040032A7 RID: 12967
		private CurrencyView _rewardCurrencyView;
	}
}
