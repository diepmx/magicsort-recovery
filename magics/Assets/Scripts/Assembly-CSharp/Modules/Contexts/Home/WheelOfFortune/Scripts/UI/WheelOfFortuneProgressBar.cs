using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B2 RID: 1202
	public class WheelOfFortuneProgressBar : MonoBehaviour
	{
		// Token: 0x06002250 RID: 8784 RVA: 0x0000BACD File Offset: 0x00009CCD
		public void Initialize(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0000BACF File Offset: 0x00009CCF
		public Tween PlayStageClaimedAnimation(int index)
		{
			return null;
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0000BAD2 File Offset: 0x00009CD2
		public void IndicateProgressPassedStage(int stage)
		{
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0000BAD4 File Offset: 0x00009CD4
		public Tween AnimateProgressUntilGivenStage(int stage, int previousProgress)
		{
			return null;
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0000BAD7 File Offset: 0x00009CD7
		public Tween AnimateProgressWithoutStageCompletion(int target, int maximum, int previousProgress)
		{
			return null;
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x0000BADA File Offset: 0x00009CDA
		private Tween PlayProgressBarFillAmount(int stageIndex, int target, int max, float duration, Ease ease)
		{
			return null;
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0000BADD File Offset: 0x00009CDD
		private float GetTargetProgressBarWidth(int stageIndex, int target, int max)
		{
			return 0f;
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		private float GetMoveDistanceOfProgress(int stageIndex, int target, int max)
		{
			return 0f;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x0000BAEB File Offset: 0x00009CEB
		private Tween PlayProgressView(int stageIndex, int current, int target, int max, float duration)
		{
			return null;
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x0000BAEE File Offset: 0x00009CEE
		private void InitializeProgressBar()
		{
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		private void SetProgressBarToFilled()
		{
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x0000BAF2 File Offset: 0x00009CF2
		private void InitializeProgressBarStages()
		{
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x0000BAF4 File Offset: 0x00009CF4
		public void UpdateProgressBarStages(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x0000BAF6 File Offset: 0x00009CF6
		private void InitializeProgressView()
		{
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x0000BAF8 File Offset: 0x00009CF8
		public void Dispose()
		{
		}

		// Token: 0x0400123A RID: 4666
		[SerializeField]
		private List<WheelOfFortuneProgressBarStageController> _stages;

		// Token: 0x0400123B RID: 4667
		[SerializeField]
		private WheelOfFortuneProgressView _progressView;

		// Token: 0x0400123C RID: 4668
		[SerializeField]
		private SpriteRenderer _progressBarSpriteRenderer;

		// Token: 0x0400123D RID: 4669
		[SerializeField]
		private WheelOfFortuneAnimationConfig _animationConfig;

		// Token: 0x0400123E RID: 4670
		[SerializeField]
		private WheelOfFortunePopUpConfig _popUpConfig;

		// Token: 0x0400123F RID: 4671
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x04001240 RID: 4672
		private WheelOfFortuneUserType _userType;
	}
}
