using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x02000404 RID: 1028
	public class WinParticle : MonoBehaviour
	{
		// Token: 0x06001911 RID: 6417 RVA: 0x0000897B File Offset: 0x00006B7B
		private void Awake()
		{
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0000897D File Offset: 0x00006B7D
		public void SetColorOfWinParticles(ColorAndColorId color, bool isNewParticlesEnabled)
		{
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x0000897F File Offset: 0x00006B7F
		private void SetColorOverLifetime(IEnumerable<ParticleSystem> particles, Gradient color)
		{
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x00008981 File Offset: 0x00006B81
		public void PlayRevealParticles()
		{
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x00008983 File Offset: 0x00006B83
		public void PlayParticle()
		{
		}

		// Token: 0x04000D7B RID: 3451
		[SerializeField]
		private ParticleSystem[] _allParticles;

		// Token: 0x04000D7C RID: 3452
		[SerializeField]
		private ParticleSystem[] _gradientParticles1;

		// Token: 0x04000D7D RID: 3453
		[SerializeField]
		private ParticleSystem[] _gradientParticles2;

		// Token: 0x04000D7E RID: 3454
		[SerializeField]
		private ParticleSystem[] _gradientParticles3;

		// Token: 0x04000D7F RID: 3455
		[SerializeField]
		private ParticleSystem[] _gradientParticles4;

		// Token: 0x04000D80 RID: 3456
		[SerializeField]
		private ParticleSystem[] _revealParticles;

		// Token: 0x04000D81 RID: 3457
		private ParticleSystem _parentParticle;
	}
}
