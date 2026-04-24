using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x0200088F RID: 2191
	public class MagicStreakHeroImageAnimationView : MonoBehaviour
	{
		// Token: 0x06004703 RID: 18179 RVA: 0x00017301 File Offset: 0x00015501
		private void Update()
		{
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x00017303 File Offset: 0x00015503
		private void PlayHatJumpAnimator()
		{
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x00017305 File Offset: 0x00015505
		private void PlayAnimatorClip(Animator animator)
		{
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x00017307 File Offset: 0x00015507
		private void OnDisable()
		{
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x00017309 File Offset: 0x00015509
		private void OnDestroy()
		{
		}

		// Token: 0x04002898 RID: 10392
		[SerializeField]
		private MagicStreakHeroImageAnimationConfig _animationConfig;

		// Token: 0x04002899 RID: 10393
		[SerializeField]
		private List<Animator> _animators;

		// Token: 0x0400289A RID: 10394
		private float _elapsedTime;

		// Token: 0x0400289B RID: 10395
		private bool _isSequenceRunning;

		// Token: 0x0400289C RID: 10396
		private Sequence _mainSequence;
	}
}
