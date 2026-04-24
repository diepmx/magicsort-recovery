using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009BF RID: 2495
	public class JetpackRaceAreYouSureAnimationView : MonoBehaviour
	{
		// Token: 0x0600544E RID: 21582 RVA: 0x0001B923 File Offset: 0x00019B23
		public void PlayLoopedAnimation()
		{
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x0001B925 File Offset: 0x00019B25
		public void Dispose()
		{
		}

		// Token: 0x06005450 RID: 21584 RVA: 0x0001B927 File Offset: 0x00019B27
		public void AnimEvent()
		{
		}

		// Token: 0x04003053 RID: 12371
		[SerializeField]
		private JetpackRaceAreYouSureAnimationConfig _animationConfig;

		// Token: 0x04003054 RID: 12372
		[SerializeField]
		private Animator _animator;

		// Token: 0x04003055 RID: 12373
		[SerializeField]
		private ParticleSystem _burstParticle;

		// Token: 0x04003056 RID: 12374
		[SerializeField]
		private ParticleSystem _continuousParticle;

		// Token: 0x04003057 RID: 12375
		private Sequence _areYouSureSequence;
	}
}
