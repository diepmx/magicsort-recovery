using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key
{
	// Token: 0x020003E9 RID: 1001
	public class KeyView : AItemView
	{
		// Token: 0x0600175A RID: 5978 RVA: 0x000082D2 File Offset: 0x000064D2
		public override void Initialize()
		{
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x000082D4 File Offset: 0x000064D4
		public override void Spawn()
		{
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x000082D6 File Offset: 0x000064D6
		public void Prepare(int height, KeyLockType keyLockType, Sorting sorting)
		{
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x000082D8 File Offset: 0x000064D8
		public override void Recycle()
		{
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000082DA File Offset: 0x000064DA
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x000082DC File Offset: 0x000064DC
		private void SetType(KeyLockType keyLockType)
		{
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000082DE File Offset: 0x000064DE
		public void PlayUnlockAnimationQuick(Vector3 targetPosition, float delay)
		{
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x000082E0 File Offset: 0x000064E0
		private Tween RotateAnim()
		{
			return null;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x000082E3 File Offset: 0x000064E3
		private Tween ScaleAnim()
		{
			return null;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000082E6 File Offset: 0x000064E6
		public override void Hide()
		{
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000082E8 File Offset: 0x000064E8
		public override void Show()
		{
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x000082EA File Offset: 0x000064EA
		public Sequence ShowWithAnimation()
		{
			return null;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000082ED File Offset: 0x000064ED
		public Sequence HideWithAnimation()
		{
			return null;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000082F0 File Offset: 0x000064F0
		private void SetAlpha(float alpha)
		{
		}

		// Token: 0x04000CA1 RID: 3233
		[SerializeField]
		private SpriteRenderer _keySpriteRenderer;

		// Token: 0x04000CA2 RID: 3234
		[SerializeField]
		private KeyAnimationConfig _config;

		// Token: 0x04000CA3 RID: 3235
		[SerializeField]
		private Animator _keyAnimator;

		// Token: 0x04000CA4 RID: 3236
		[SerializeField]
		private SpriteLibrary _keySpriteLibrary;

		// Token: 0x04000CA5 RID: 3237
		[SerializeField]
		private ParticleSystem _keyRevealParticle;

		// Token: 0x04000CA6 RID: 3238
		[SerializeField]
		private ParticleSystem _keyTrailParticle;

		// Token: 0x04000CA7 RID: 3239
		private Vector3 _inLevelLocalPosition;

		// Token: 0x04000CA8 RID: 3240
		private Sequence _mainSequence;

		// Token: 0x04000CA9 RID: 3241
		private int _bottleHeight;
	}
}
