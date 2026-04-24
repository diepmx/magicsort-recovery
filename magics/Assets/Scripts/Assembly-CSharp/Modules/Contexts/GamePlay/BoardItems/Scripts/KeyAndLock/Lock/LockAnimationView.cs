using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock
{
	// Token: 0x020003E3 RID: 995
	public class LockAnimationView : MonoBehaviour
	{
		// Token: 0x060016C8 RID: 5832 RVA: 0x00007EEB File Offset: 0x000060EB
		public void PlayUnlockAnimation()
		{
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00007EED File Offset: 0x000060ED
		public void SetLocked()
		{
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00007EEF File Offset: 0x000060EF
		public void ArrangeView(float localPositionX)
		{
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x00007EF1 File Offset: 0x000060F1
		public Sequence ArrangeViewWithAnimation(float localPositionX, float duration)
		{
			return null;
		}

		// Token: 0x04000C55 RID: 3157
		[SerializeField]
		private Animator _animator;

		// Token: 0x04000C56 RID: 3158
		[SerializeField]
		public SpriteLibrary spriteLibrary;

		// Token: 0x04000C57 RID: 3159
		[SerializeField]
		private Transform _leftCapTransform;

		// Token: 0x04000C58 RID: 3160
		[SerializeField]
		private Transform _rightCapTransform;

		// Token: 0x04000C59 RID: 3161
		[SerializeField]
		private Transform _ropesTransform;
	}
}
