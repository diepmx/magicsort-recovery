using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000908 RID: 2312
	public class MagicPassStepSeparatorView : MonoBehaviour
	{
		// Token: 0x06004CC2 RID: 19650 RVA: 0x0001906E File Offset: 0x0001726E
		public void Lock()
		{
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x00019070 File Offset: 0x00017270
		public void LockInstant()
		{
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x00019072 File Offset: 0x00017272
		public void Unlock()
		{
		}

		// Token: 0x06004CC5 RID: 19653 RVA: 0x00019074 File Offset: 0x00017274
		public void UnlockInstant()
		{
		}

		// Token: 0x06004CC6 RID: 19654 RVA: 0x00019076 File Offset: 0x00017276
		private void PlayAnimation(AnimationClip animationClip)
		{
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x00019078 File Offset: 0x00017278
		public void SetYPosition(float yPosition)
		{
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x0001907A File Offset: 0x0001727A
		public Tween MoveY(float yPosition, float duration)
		{
			return null;
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x0001907D File Offset: 0x0001727D
		public void PlayMoveParticles()
		{
		}

		// Token: 0x06004CCA RID: 19658 RVA: 0x0001907F File Offset: 0x0001727F
		public void StopMoveParticles()
		{
		}

		// Token: 0x04002C38 RID: 11320
		[SerializeField]
		private Transform _separator;

		// Token: 0x04002C39 RID: 11321
		[SerializeField]
		private Animation _animation;

		// Token: 0x04002C3A RID: 11322
		[SerializeField]
		private AnimationClip _lockAnimation;

		// Token: 0x04002C3B RID: 11323
		[SerializeField]
		private AnimationClip _lockInstantAnimation;

		// Token: 0x04002C3C RID: 11324
		[SerializeField]
		private AnimationClip _unlockAnimation;

		// Token: 0x04002C3D RID: 11325
		[SerializeField]
		private AnimationClip _unlockInstantAnimation;

		// Token: 0x04002C3E RID: 11326
		[SerializeField]
		private ParticleSystem _moveParticles;
	}
}
