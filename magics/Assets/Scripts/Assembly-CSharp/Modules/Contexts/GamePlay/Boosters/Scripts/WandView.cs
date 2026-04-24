using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C7 RID: 967
	public class WandView : MonoBehaviour
	{
		// Token: 0x060015A7 RID: 5543 RVA: 0x0000794F File Offset: 0x00005B4F
		private void Awake()
		{
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00007951 File Offset: 0x00005B51
		private float GetMoveDuration()
		{
			return 0f;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00007958 File Offset: 0x00005B58
		private float GetMoveFinishTime()
		{
			return 0f;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0000795F File Offset: 0x00005B5F
		private float GetRevealParticleTime()
		{
			return 0f;
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00007966 File Offset: 0x00005B66
		private float GetBottleRevealTime()
		{
			return 0f;
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0000796D File Offset: 0x00005B6D
		private float GetBackgroundHideTime()
		{
			return 0f;
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00007974 File Offset: 0x00005B74
		private float GetWandFadeOutTime()
		{
			return 0f;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0000797B File Offset: 0x00005B7B
		private float GetGameObjectHideTime()
		{
			return 0f;
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00007982 File Offset: 0x00005B82
		public Tween PlayWandAnimation(Vector3 hitPosition, Action revealAction)
		{
			return null;
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00007985 File Offset: 0x00005B85
		private void ResetAnimationState()
		{
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00007987 File Offset: 0x00005B87
		private Tween PlayParticleMoveToTargetAnimation(Vector3 targetPosition)
		{
			return null;
		}

		// Token: 0x04000BB0 RID: 2992
		[SerializeField]
		private Animation _animation;

		// Token: 0x04000BB1 RID: 2993
		[SerializeField]
		private WandAnimationConfig _animationConfig;

		// Token: 0x04000BB2 RID: 2994
		[SerializeField]
		private ParticleSystem _starParticle;

		// Token: 0x04000BB3 RID: 2995
		[SerializeField]
		private ParticleSystem _movingParticle;

		// Token: 0x04000BB4 RID: 2996
		[SerializeField]
		private ParticleSystem _glowParticle;

		// Token: 0x04000BB5 RID: 2997
		[SerializeField]
		private ParticleSystem _magicTouchParticle;

		// Token: 0x04000BB6 RID: 2998
		[SerializeField]
		private ParticleSystem _localParticle;

		// Token: 0x04000BB7 RID: 2999
		private Vector3 _movingParticleStartPosition;

		// Token: 0x04000BB8 RID: 3000
		private bool _shouldAnimationPlayFast;

		// Token: 0x04000BB9 RID: 3001
		private const float WandFadeOutBufferTime = 0.5f;
	}
}
