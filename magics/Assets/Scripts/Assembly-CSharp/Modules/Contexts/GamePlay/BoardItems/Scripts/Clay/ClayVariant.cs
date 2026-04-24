using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Clay
{
	// Token: 0x020003F0 RID: 1008
	[Serializable]
	public class ClayVariant
	{
		// Token: 0x04000CC3 RID: 3267
		[SerializeField]
		public int ClayVariantId;

		// Token: 0x04000CC4 RID: 3268
		[SerializeField]
		public Sprite ClayImage;

		// Token: 0x04000CC5 RID: 3269
		[SerializeField]
		public Vector3 ClayPosition;

		// Token: 0x04000CC6 RID: 3270
		[SerializeField]
		public Vector3 ClayScale;

		// Token: 0x04000CC7 RID: 3271
		[SerializeField]
		public ParticleSystem ClayParticleSystem;
	}
}
