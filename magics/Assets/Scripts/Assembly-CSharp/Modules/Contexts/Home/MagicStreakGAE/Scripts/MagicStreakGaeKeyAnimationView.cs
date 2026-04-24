using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008CB RID: 2251
	public class MagicStreakGaeKeyAnimationView : MonoBehaviour
	{
		// Token: 0x06004A00 RID: 18944 RVA: 0x00018414 File Offset: 0x00016614
		private void Awake()
		{
		}

		// Token: 0x06004A01 RID: 18945 RVA: 0x00018416 File Offset: 0x00016616
		public void DisposeAnimations()
		{
		}

		// Token: 0x06004A02 RID: 18946 RVA: 0x00018418 File Offset: 0x00016618
		[Button]
		public void PlayKeyMultiplyAnimationTest()
		{
		}

		// Token: 0x06004A03 RID: 18947 RVA: 0x0001841A File Offset: 0x0001661A
		public Sequence PlayHatMultiplyAnimation(int streakMultiplier, int defaultKeyCount, List<int> multipliers)
		{
			return null;
		}

		// Token: 0x06004A04 RID: 18948 RVA: 0x0001841D File Offset: 0x0001661D
		private Sequence MultiplierJumpSequence(int defaultKeyCount, int streakMultiplier)
		{
			return null;
		}

		// Token: 0x06004A05 RID: 18949 RVA: 0x00018420 File Offset: 0x00016620
		private Tween SampleScale(Transform target, float duration, AnimationCurve xCurve, AnimationCurve yCurve)
		{
			return null;
		}

		// Token: 0x06004A06 RID: 18950 RVA: 0x00018423 File Offset: 0x00016623
		private Tween MoveKeyToBar()
		{
			return null;
		}

		// Token: 0x04002A6F RID: 10863
		[SerializeField]
		private MagicStreakGaeKeyAnimationConfig _animationConfig;

		// Token: 0x04002A70 RID: 10864
		[SerializeField]
		private Transform _tagMultiplierSpawnPosition;

		// Token: 0x04002A71 RID: 10865
		[SerializeField]
		private Transform _levelMultiplierSpawnPosition;

		// Token: 0x04002A72 RID: 10866
		[SerializeField]
		private Transform _keyStartTransform;

		// Token: 0x04002A73 RID: 10867
		[SerializeField]
		private Transform _keyTransform;

		// Token: 0x04002A74 RID: 10868
		[SerializeField]
		private Transform _keyTargetPosition;

		// Token: 0x04002A75 RID: 10869
		[SerializeField]
		private Transform _magicStreakGaeTagParent;

		// Token: 0x04002A76 RID: 10870
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x04002A77 RID: 10871
		[SerializeField]
		private Animator _animator;

		// Token: 0x04002A78 RID: 10872
		[SerializeField]
		private Animator _progressBarKeyMultiplierAnimator;

		// Token: 0x04002A79 RID: 10873
		[SerializeField]
		private TextMeshPro _progressbarTagMultiplierCountText;

		// Token: 0x04002A7A RID: 10874
		[SerializeField]
		private TextMeshPro _currentKeyCountText;

		// Token: 0x04002A7B RID: 10875
		[SerializeField]
		private TextMeshPro _tagMultiplierCountText;

		// Token: 0x04002A7C RID: 10876
		[SerializeField]
		private ParticleSystem _keyCenterParticle;

		// Token: 0x04002A7D RID: 10877
		[SerializeField]
		private ParticleSystem _multiplierHitParticle;

		// Token: 0x04002A7E RID: 10878
		[SerializeField]
		private ParticleSystem _keyHitToBarParticle;

		// Token: 0x04002A7F RID: 10879
		[SerializeField]
		private ParticleSystem _keyBackgroundParticle;

		// Token: 0x04002A80 RID: 10880
		[SerializeField]
		private ParticleSystem _tagSpawnParticle;

		// Token: 0x04002A81 RID: 10881
		private Sequence _animationSequence;
	}
}
