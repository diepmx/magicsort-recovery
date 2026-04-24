using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000510 RID: 1296
	public class TowerWinStreakBannerView : MonoBehaviour
	{
		// Token: 0x060026A7 RID: 9895 RVA: 0x0000D170 File Offset: 0x0000B370
		public void CreateSteps(List<TowerWinStreakStepViewModel> streakStepViewModels)
		{
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0000D172 File Offset: 0x0000B372
		[Button]
		public void Show()
		{
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0000D174 File Offset: 0x0000B374
		private void PlayBannerAnimations(int newStep, int oldStep, List<TowerWinStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0000D176 File Offset: 0x0000B376
		private void UnlockPastSteps(int newStep)
		{
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0000D178 File Offset: 0x0000B378
		private Sequence PlayCatMove(int newStep, int oldStep, List<TowerWinStreakStepViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0000D17B File Offset: 0x0000B37B
		private void SetInitialProgressBarFill(int step)
		{
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0000D17D File Offset: 0x0000B37D
		private int GetMainStepCount(List<TowerWinStreakStepViewModel> viewModels)
		{
			return 0;
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0000D180 File Offset: 0x0000B380
		private void SetProgressBarBackSize(List<TowerWinStreakStepViewModel> viewModels)
		{
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0000D182 File Offset: 0x0000B382
		private Tween PlayProgressBarFill(int newStep)
		{
			return null;
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0000D185 File Offset: 0x0000B385
		private Tween PlayProgressPivotMove(Vector3 endPosition)
		{
			return null;
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0000D188 File Offset: 0x0000B388
		private float GetProgressBarFillValue(int step)
		{
			return 0f;
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x0000D18F File Offset: 0x0000B38F
		private void SetInitialContainerPosition(List<TowerWinStreakStepViewModel> viewModels, int newStep)
		{
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x0000D191 File Offset: 0x0000B391
		public void Hide()
		{
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x0000D193 File Offset: 0x0000B393
		private void OnDestroy()
		{
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x0000D195 File Offset: 0x0000B395
		private void Dispose()
		{
		}

		// Token: 0x040014AA RID: 5290
		[SerializeField]
		private TowerCatView _catView;

		// Token: 0x040014AB RID: 5291
		[SerializeField]
		private TowerWinStreakBannerConfig _config;

		// Token: 0x040014AC RID: 5292
		[SerializeField]
		private Transform _stepContainerLeftPivot;

		// Token: 0x040014AD RID: 5293
		[SerializeField]
		private SpriteRenderer _progressBar;

		// Token: 0x040014AE RID: 5294
		[SerializeField]
		private SpriteRenderer _progressBarBack;

		// Token: 0x040014AF RID: 5295
		[SerializeField]
		private Transform _progressFrontPivot;

		// Token: 0x040014B0 RID: 5296
		[SerializeField]
		private ParticleSystem _unlockParticle;

		// Token: 0x040014B1 RID: 5297
		private readonly List<ITowerStepView> _allSteps;

		// Token: 0x040014B2 RID: 5298
		private bool _isAnimPlaying;

		// Token: 0x040014B3 RID: 5299
		private Sequence _mainSequence;
	}
}
