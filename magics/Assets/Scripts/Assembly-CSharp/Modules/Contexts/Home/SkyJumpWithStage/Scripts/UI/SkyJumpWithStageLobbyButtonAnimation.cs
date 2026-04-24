using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000691 RID: 1681
	public class SkyJumpWithStageLobbyButtonAnimation : MonoBehaviour
	{
		// Token: 0x06003384 RID: 13188 RVA: 0x000111E0 File Offset: 0x0000F3E0
		private void Update()
		{
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000111E2 File Offset: 0x0000F3E2
		public void RiseStartEvent()
		{
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000111E4 File Offset: 0x0000F3E4
		public void OnPillowSitOn()
		{
		}

		// Token: 0x04001D03 RID: 7427
		[SerializeField]
		private float _animationTypeInterval;

		// Token: 0x04001D04 RID: 7428
		[SerializeField]
		private List<ParticleSystem> _riseStartParticles;

		// Token: 0x04001D05 RID: 7429
		[SerializeField]
		private List<ParticleSystem> _riseEndParticles;

		// Token: 0x04001D06 RID: 7430
		[SerializeField]
		private ParticleSystem _smokeParticle;

		// Token: 0x04001D07 RID: 7431
		private float _timeSinceLastAction;
	}
}
