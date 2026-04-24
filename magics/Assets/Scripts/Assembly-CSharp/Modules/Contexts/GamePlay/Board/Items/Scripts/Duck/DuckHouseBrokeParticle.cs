using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x0200046B RID: 1131
	public class DuckHouseBrokeParticle : MonoBehaviour
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x0000A72B File Offset: 0x0000892B
		public ParticleSystem Particle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x0000A72E File Offset: 0x0000892E
		public void SetDuckType(DuckType duckType)
		{
		}

		// Token: 0x04001078 RID: 4216
		[SerializeField]
		private DuckHouseColorConfig _config;

		// Token: 0x04001079 RID: 4217
		[SerializeField]
		private ParticleSystem[] _circleParticles;

		// Token: 0x0400107A RID: 4218
		[SerializeField]
		private ParticleSystem _crystalParticle;

		// Token: 0x0400107B RID: 4219
		[SerializeField]
		private ParticleSystem _mainParticle;
	}
}
