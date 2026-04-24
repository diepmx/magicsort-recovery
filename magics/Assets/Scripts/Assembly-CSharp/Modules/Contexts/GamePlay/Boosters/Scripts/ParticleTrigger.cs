using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C3 RID: 963
	public class ParticleTrigger : MonoBehaviour
	{
		// Token: 0x06001580 RID: 5504 RVA: 0x00007840 File Offset: 0x00005A40
		public void PlayParticle()
		{
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00007842 File Offset: 0x00005A42
		public void PlayGlowParticle()
		{
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x00007844 File Offset: 0x00005A44
		public void StopParticle()
		{
		}

		// Token: 0x04000B9A RID: 2970
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x04000B9B RID: 2971
		[SerializeField]
		private ParticleSystem _glowParticle;
	}
}
