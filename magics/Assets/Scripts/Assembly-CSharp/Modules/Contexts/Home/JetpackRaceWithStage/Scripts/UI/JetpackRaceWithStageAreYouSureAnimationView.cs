using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x0200098F RID: 2447
	public class JetpackRaceWithStageAreYouSureAnimationView : MonoBehaviour
	{
		// Token: 0x0600521A RID: 21018 RVA: 0x0001ACE2 File Offset: 0x00018EE2
		public void PlayLoopedAnimation()
		{
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x0001ACE4 File Offset: 0x00018EE4
		public void Dispose()
		{
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x0001ACE6 File Offset: 0x00018EE6
		public void AnimEvent()
		{
		}

		// Token: 0x04002F1C RID: 12060
		[SerializeField]
		private JetpackRaceWithStageAreYouSureAnimationConfig _animationConfig;

		// Token: 0x04002F1D RID: 12061
		[SerializeField]
		private Animator _animator;

		// Token: 0x04002F1E RID: 12062
		[SerializeField]
		private ParticleSystem _burstParticle;

		// Token: 0x04002F1F RID: 12063
		[SerializeField]
		private ParticleSystem _continuousParticle;

		// Token: 0x04002F20 RID: 12064
		private Sequence _areYouSureSequence;
	}
}
