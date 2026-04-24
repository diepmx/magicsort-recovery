using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A1 RID: 1953
	public class TreasureDrillLockAnimationView : MonoBehaviour
	{
		// Token: 0x06003E27 RID: 15911 RVA: 0x00014778 File Offset: 0x00012978
		private void Awake()
		{
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x0001477A File Offset: 0x0001297A
		public Tween PlayLockShakeAnimation()
		{
			return null;
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x0001477D File Offset: 0x0001297D
		public Sequence PlayLockFallAnimation()
		{
			return null;
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x00014780 File Offset: 0x00012980
		private void ResetSortOrder()
		{
		}

		// Token: 0x0400236C RID: 9068
		[SerializeField]
		private SpriteRenderer _lockBottom;

		// Token: 0x0400236D RID: 9069
		[SerializeField]
		private SpriteRenderer _lockTop;

		// Token: 0x0400236E RID: 9070
		[SerializeField]
		private Transform _lockParent;

		// Token: 0x0400236F RID: 9071
		[SerializeField]
		private TreasureDrillAnimationConfig _animationConfig;

		// Token: 0x04002370 RID: 9072
		[SerializeField]
		private ParticleSystem _lockParticle;

		// Token: 0x04002371 RID: 9073
		private int _bottomInitialSortOrder;

		// Token: 0x04002372 RID: 9074
		private int _topInitialSortOrder;
	}
}
