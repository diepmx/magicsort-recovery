using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A8 RID: 1960
	public class TreasureDrillProgressView : MonoBehaviour
	{
		// Token: 0x06003E53 RID: 15955 RVA: 0x0001484A File Offset: 0x00012A4A
		public void InitializeDrillView(TreasureDrillViewModel viewModel)
		{
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x0001484C File Offset: 0x00012A4C
		[Button]
		public Sequence PlayDrillProgressAnimation(int stepDifference)
		{
			return null;
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x0001484F File Offset: 0x00012A4F
		private void PlayEntranceAnimation()
		{
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x00014851 File Offset: 0x00012A51
		private bool HasDrillBeenIntroduced()
		{
			return false;
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x00014854 File Offset: 0x00012A54
		private Tween MoveDrillHead(float moveOffset, float duration)
		{
			return null;
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x00014857 File Offset: 0x00012A57
		private Tween ShakeDrillHead(float duration)
		{
			return null;
		}

		// Token: 0x06003E59 RID: 15961 RVA: 0x0001485A File Offset: 0x00012A5A
		private Tween Vibrate(float duration, int stepDifference)
		{
			return null;
		}

		// Token: 0x06003E5A RID: 15962 RVA: 0x0001485D File Offset: 0x00012A5D
		private void StopDrillProgressAnimation()
		{
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x0001485F File Offset: 0x00012A5F
		private void OnProgressAnimationFinished()
		{
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x00014861 File Offset: 0x00012A61
		private void OnEntranceAnimationFinished()
		{
		}

		// Token: 0x06003E5D RID: 15965 RVA: 0x00014863 File Offset: 0x00012A63
		private Tween HoleDrillAnimation(float offsetYSize, float duration)
		{
			return null;
		}

		// Token: 0x04002391 RID: 9105
		[SerializeField]
		private SpriteRenderer _progressHole;

		// Token: 0x04002392 RID: 9106
		[SerializeField]
		private Transform _progressHoleTransform;

		// Token: 0x04002393 RID: 9107
		[SerializeField]
		private Transform _drillPivot;

		// Token: 0x04002394 RID: 9108
		[SerializeField]
		private Transform _drillHead;

		// Token: 0x04002395 RID: 9109
		[SerializeField]
		private List<ParticleSystem> _drillSplashParticles;

		// Token: 0x04002396 RID: 9110
		[SerializeField]
		private Animator _drillSplashAnimator;

		// Token: 0x04002397 RID: 9111
		[SerializeField]
		private TreasureDrillAnimationConfig _drillAnimationConfig;

		// Token: 0x04002398 RID: 9112
		[SerializeField]
		private Transform _progressViewPivot;

		// Token: 0x04002399 RID: 9113
		private static readonly int DrillTrigger;

		// Token: 0x0400239A RID: 9114
		private static readonly int StopDrillTrigger;

		// Token: 0x0400239B RID: 9115
		private TreasureDrillViewModel _viewModel;
	}
}
