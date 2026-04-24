using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000470 RID: 1136
	public class DuckHouseCompleteView : MonoBehaviour
	{
		// Token: 0x06001E95 RID: 7829 RVA: 0x0000A75E File Offset: 0x0000895E
		[Button]
		public void SetDuckType(DuckType duckType)
		{
		}

		// Token: 0x0400108C RID: 4236
		[SerializeField]
		private List<SpriteRenderer> _lineSprites;

		// Token: 0x0400108D RID: 4237
		[SerializeField]
		private List<SpriteRenderer> _glowSprites;

		// Token: 0x0400108E RID: 4238
		[SerializeField]
		private List<ParticleSystem> _particles;

		// Token: 0x0400108F RID: 4239
		[SerializeField]
		private List<ParticleSystem> _glowParticles;

		// Token: 0x04001090 RID: 4240
		[SerializeField]
		private SpriteRenderer _centerGlow;

		// Token: 0x04001091 RID: 4241
		[SerializeField]
		private DuckHouseColorConfig _config;
	}
}
