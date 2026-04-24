using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C8 RID: 1736
	public class SkyJumpLobbyButtonAnimation : MonoBehaviour
	{
		// Token: 0x0600365E RID: 13918 RVA: 0x00012245 File Offset: 0x00010445
		private void Update()
		{
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x00012247 File Offset: 0x00010447
		public void RiseStartEvent()
		{
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x00012249 File Offset: 0x00010449
		public void OnPillowSitOn()
		{
		}

		// Token: 0x04001E7B RID: 7803
		[SerializeField]
		private float _animationTypeInterval;

		// Token: 0x04001E7C RID: 7804
		[SerializeField]
		private List<ParticleSystem> _riseStartParticles;

		// Token: 0x04001E7D RID: 7805
		[SerializeField]
		private List<ParticleSystem> _riseEndParticles;

		// Token: 0x04001E7E RID: 7806
		[SerializeField]
		private ParticleSystem _smokeParticle;

		// Token: 0x04001E7F RID: 7807
		private float _timeSinceLastAction;
	}
}
