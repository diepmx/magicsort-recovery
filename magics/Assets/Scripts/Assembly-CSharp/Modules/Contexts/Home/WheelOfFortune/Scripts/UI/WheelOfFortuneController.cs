using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004A9 RID: 1193
	public class WheelOfFortuneController : MonoBehaviour
	{
		// Token: 0x0600220A RID: 8714 RVA: 0x0000B984 File Offset: 0x00009B84
		public void Initialize(WheelOfFortuneViewModel viewModel)
		{
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0000B986 File Offset: 0x00009B86
		public Sequence PlayProgressAnimationForIAPUser()
		{
			return null;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0000B989 File Offset: 0x00009B89
		private void PlayProgressAnimationForAdRoasUserSequence()
		{
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0000B98B File Offset: 0x00009B8B
		private Sequence PlayStateChangedAnimationForAdRoasUser()
		{
			return null;
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x0000B98E File Offset: 0x00009B8E
		private Sequence PlayStageUnlockedAnimationSequence()
		{
			return null;
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x0000B991 File Offset: 0x00009B91
		private void PlayStageClaimableAnimation()
		{
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x0000B993 File Offset: 0x00009B93
		private Sequence PlayStateChangedAnimationForIapUser()
		{
			return null;
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x0000B996 File Offset: 0x00009B96
		private void PlayStageButtonClaimableAnimation()
		{
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x0000B998 File Offset: 0x00009B98
		private void UpdateStageViews()
		{
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x0000B99A File Offset: 0x00009B9A
		private Sequence PlayStageClaimedAnimation()
		{
			return null;
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x0000B99D File Offset: 0x00009B9D
		private Sequence PlayProgressedWithoutStageChangedAnimation()
		{
			return null;
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		public void MoveNextStageFromCollectionReturn()
		{
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x0000B9A2 File Offset: 0x00009BA2
		private void PlayProgressAnimationForAdRoasUser()
		{
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x0000B9A4 File Offset: 0x00009BA4
		private void PlaySpinClickedAnimation(int spinIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x0000B9A6 File Offset: 0x00009BA6
		private void PlayMoveToNextStageAnimation()
		{
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x0000B9A8 File Offset: 0x00009BA8
		private void UpdateViewModel()
		{
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x0000B9AA File Offset: 0x00009BAA
		private void ScrollNextToAvailableStage()
		{
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x0000B9AC File Offset: 0x00009BAC
		private int GetNextClaimableStageIndex()
		{
			return 0;
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x0000B9AF File Offset: 0x00009BAF
		private void PlayWatchButtonEnabledAnimation()
		{
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x0000B9B1 File Offset: 0x00009BB1
		public void Dispose()
		{
		}

		// Token: 0x0400120C RID: 4620
		[SerializeField]
		private WheelOfFortuneProgressBar _progressBar;

		// Token: 0x0400120D RID: 4621
		[SerializeField]
		private WheelOfFortuneScrollController _scrollController;

		// Token: 0x0400120E RID: 4622
		[SerializeField]
		private WheelOfFortuneHeaderLightsController _headerLightsController;

		// Token: 0x0400120F RID: 4623
		[SerializeField]
		private WheelOfFortuneViewAdapter _viewAdapter;

		// Token: 0x04001210 RID: 4624
		[SerializeField]
		private WheelOfFortuneAnimationConfig _animationConfig;

		// Token: 0x04001211 RID: 4625
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x04001212 RID: 4626
		private WheelOfFortuneService _service;

		// Token: 0x04001213 RID: 4627
		private Sequence _progressSequence;

		// Token: 0x04001214 RID: 4628
		private Sequence _continueNextStageSequence;

		// Token: 0x04001215 RID: 4629
		private Sequence _continueNextStageSequenceFromCollection;
	}
}
