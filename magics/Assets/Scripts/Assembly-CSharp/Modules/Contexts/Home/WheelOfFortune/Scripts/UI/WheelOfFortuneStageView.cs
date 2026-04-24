using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004BD RID: 1213
	public class WheelOfFortuneStageView : MonoBehaviour
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x0000BBDE File Offset: 0x00009DDE
		public void Initialize(WheelOfFortuneViewModel viewModel, int id)
		{
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		public void UpdateView(WheelOfFortuneViewModel viewModel, int id)
		{
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x0000BBE2 File Offset: 0x00009DE2
		public Sequence PlayStageClaimedAnimation()
		{
			return null;
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x0000BBE5 File Offset: 0x00009DE5
		private Sequence PlayStageTickAnimation()
		{
			return null;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000290F4 File Offset: 0x000272F4
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		public Tween PlayUnlockedAnimation()
		{
			return null;
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x0000BBEB File Offset: 0x00009DEB
		public Tween PlayTintRevealAnimation()
		{
			return null;
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x0000BBEE File Offset: 0x00009DEE
		public Sequence PlayChosenAnimation(int index)
		{
			return null;
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0000BBF1 File Offset: 0x00009DF1
		[Button]
		public void Reset()
		{
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0000BBF3 File Offset: 0x00009DF3
		[Button]
		public Sequence StartSpin(int spinIndex, WheelOfFortuneSpinStrategy spinStrategy)
		{
			return null;
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x0000BBF6 File Offset: 0x00009DF6
		public void PlayButtonClaimableAnimation()
		{
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public void PlayWatchButtonEnabledAnimation()
		{
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x0000BBFA File Offset: 0x00009DFA
		private void SetLockStatus(WheelOfFortuneStageViewModel stageViewModel)
		{
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0000BBFC File Offset: 0x00009DFC
		private void CloseLockandOpenFade()
		{
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0000BBFE File Offset: 0x00009DFE
		private void OnLockClicked()
		{
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x0000BC00 File Offset: 0x00009E00
		private void ShakeLockKnob()
		{
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x0000BC02 File Offset: 0x00009E02
		private void ShowInfoText()
		{
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x0000BC04 File Offset: 0x00009E04
		public void Dispose()
		{
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x0000BC06 File Offset: 0x00009E06
		private void PlaceRewards(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x04001282 RID: 4738
		[SerializeField]
		private List<WheelOfFortuneRewardContainer> _allRewards;

		// Token: 0x04001283 RID: 4739
		[SerializeField]
		private WheelOfFortuneWheelController _wheelController;

		// Token: 0x04001284 RID: 4740
		[SerializeField]
		private WheelOfFortuneButtonController _buttonController;

		// Token: 0x04001285 RID: 4741
		[SerializeField]
		private Button _lockButton;

		// Token: 0x04001286 RID: 4742
		[SerializeField]
		private Transform _lockKnob;

		// Token: 0x04001287 RID: 4743
		[SerializeField]
		private Transform _lockParent;

		// Token: 0x04001288 RID: 4744
		[SerializeField]
		private Transform _lockObject;

		// Token: 0x04001289 RID: 4745
		[SerializeField]
		private SpriteRenderer _lockShadow;

		// Token: 0x0400128A RID: 4746
		[SerializeField]
		private ParticleSystem _lockParticle;

		// Token: 0x0400128B RID: 4747
		[SerializeField]
		private Transform _tick;

		// Token: 0x0400128C RID: 4748
		[SerializeField]
		private WheelOfFortuneAnimationConfig _animationConfig;

		// Token: 0x0400128D RID: 4749
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x0400128E RID: 4750
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x0400128F RID: 4751
		private WheelOfFortuneStageViewModel _stageViewModel;

		// Token: 0x04001290 RID: 4752
		private bool _lockShakeAnimationIsPlaying;

		// Token: 0x04001291 RID: 4753
		private Sequence _lockShakeSequence;
	}
}
