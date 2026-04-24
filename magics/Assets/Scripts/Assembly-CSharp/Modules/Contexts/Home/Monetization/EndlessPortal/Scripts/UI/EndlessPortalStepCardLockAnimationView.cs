using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000809 RID: 2057
	public class EndlessPortalStepCardLockAnimationView : MonoBehaviour
	{
		// Token: 0x06004204 RID: 16900 RVA: 0x00015C1B File Offset: 0x00013E1B
		private void Awake()
		{
		}

		// Token: 0x06004205 RID: 16901 RVA: 0x00015C1D File Offset: 0x00013E1D
		public Sequence PlayLockFallAnimation()
		{
			return null;
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x00015C20 File Offset: 0x00013E20
		private void ResetSortOrder()
		{
		}

		// Token: 0x06004207 RID: 16903 RVA: 0x00015C22 File Offset: 0x00013E22
		public void Dispose()
		{
		}

		// Token: 0x040025A6 RID: 9638
		[SerializeField]
		private SpriteRenderer _lockBottom;

		// Token: 0x040025A7 RID: 9639
		[SerializeField]
		private SpriteRenderer _lockTop;

		// Token: 0x040025A8 RID: 9640
		[SerializeField]
		private Transform _lockParent;

		// Token: 0x040025A9 RID: 9641
		[SerializeField]
		private ParticleSystem _lockParticle;

		// Token: 0x040025AA RID: 9642
		[SerializeField]
		private EndlessPortalAnimationConfig _animationConfig;

		// Token: 0x040025AB RID: 9643
		private Sequence _sequence;

		// Token: 0x040025AC RID: 9644
		private int _bottomInitialSortOrder;

		// Token: 0x040025AD RID: 9645
		private int _topInitialSortOrder;
	}
}
