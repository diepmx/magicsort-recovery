using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B09 RID: 2825
	public class BroomStreakBannerView : MonoBehaviour
	{
		// Token: 0x06006132 RID: 24882 RVA: 0x0001FC43 File Offset: 0x0001DE43
		public void CreateSteps(List<BroomStreakStepViewModel> streakStepViewModels)
		{
		}

		// Token: 0x06006133 RID: 24883 RVA: 0x0001FC45 File Offset: 0x0001DE45
		[Button]
		public void Show()
		{
		}

		// Token: 0x06006134 RID: 24884 RVA: 0x0001FC47 File Offset: 0x0001DE47
		private void PlayBannerAnimations(int newStep, int oldStep, List<BroomStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x06006135 RID: 24885 RVA: 0x0001FC49 File Offset: 0x0001DE49
		private void UnlockPastSteps(int newStep)
		{
		}

		// Token: 0x06006136 RID: 24886 RVA: 0x0001FC4B File Offset: 0x0001DE4B
		private Sequence PlayCatMove(int newStep, int oldStep, List<BroomStreakStepViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x06006137 RID: 24887 RVA: 0x0001FC4E File Offset: 0x0001DE4E
		private void SetInitialProgressBarFill(int step)
		{
		}

		// Token: 0x06006138 RID: 24888 RVA: 0x0001FC50 File Offset: 0x0001DE50
		private int GetMainStepCount(List<BroomStreakStepViewModel> viewModels)
		{
			return 0;
		}

		// Token: 0x06006139 RID: 24889 RVA: 0x0001FC53 File Offset: 0x0001DE53
		private void SetProgressBarBackSize(List<BroomStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x0600613A RID: 24890 RVA: 0x0001FC55 File Offset: 0x0001DE55
		private Tween PlayProgressBarFill(int newStep)
		{
			return null;
		}

		// Token: 0x0600613B RID: 24891 RVA: 0x0001FC58 File Offset: 0x0001DE58
		private Tween PlayProgressPivotMove(Vector3 endPosition)
		{
			return null;
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x0001FC5B File Offset: 0x0001DE5B
		private float GetProgressBarFillValue(int step)
		{
			return 0f;
		}

		// Token: 0x0600613D RID: 24893 RVA: 0x0001FC62 File Offset: 0x0001DE62
		private void SetInitialContainerPosition(List<BroomStreakStepViewModel> viewModels, int newStep)
		{
		}

		// Token: 0x0600613E RID: 24894 RVA: 0x0001FC64 File Offset: 0x0001DE64
		public void Hide()
		{
		}

		// Token: 0x0600613F RID: 24895 RVA: 0x0001FC66 File Offset: 0x0001DE66
		private void OnDestroy()
		{
		}

		// Token: 0x06006140 RID: 24896 RVA: 0x0001FC68 File Offset: 0x0001DE68
		private void Dispose()
		{
		}

		// Token: 0x0400381F RID: 14367
		[SerializeField]
		private BroomStreakCatView _catView;

		// Token: 0x04003820 RID: 14368
		[SerializeField]
		private BroomStreakBannerConfig _config;

		// Token: 0x04003821 RID: 14369
		[SerializeField]
		private Transform _stepContainerLeftPivot;

		// Token: 0x04003822 RID: 14370
		[SerializeField]
		private SpriteRenderer _progressBar;

		// Token: 0x04003823 RID: 14371
		[SerializeField]
		private SpriteRenderer _progressBarBack;

		// Token: 0x04003824 RID: 14372
		[SerializeField]
		private Transform _progressFrontPivot;

		// Token: 0x04003825 RID: 14373
		[SerializeField]
		private ParticleSystem _unlockParticle;

		// Token: 0x04003826 RID: 14374
		[SerializeField]
		private ChestSpriteConfig _chestSpriteConfig;

		// Token: 0x04003827 RID: 14375
		private readonly List<IBroomStreakStepView> _allSteps;

		// Token: 0x04003828 RID: 14376
		private bool _isAnimPlaying;

		// Token: 0x04003829 RID: 14377
		private Sequence _mainSequence;
	}
}
