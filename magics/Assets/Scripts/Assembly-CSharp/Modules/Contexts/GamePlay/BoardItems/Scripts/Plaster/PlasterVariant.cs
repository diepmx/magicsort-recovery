using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Plaster
{
	// Token: 0x020003E0 RID: 992
	[Serializable]
	public class PlasterVariant
	{
		// Token: 0x04000C48 RID: 3144
		[SerializeField]
		public int PlasterVariantId;

		// Token: 0x04000C49 RID: 3145
		[SerializeField]
		public Sprite PlasterSprite;

		// Token: 0x04000C4A RID: 3146
		[SerializeField]
		public ParticleSystem PlasterParticleSystem;
	}
}
