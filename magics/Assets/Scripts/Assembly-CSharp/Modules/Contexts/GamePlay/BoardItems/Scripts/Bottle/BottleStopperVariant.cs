using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FB RID: 1019
	[Serializable]
	public class BottleStopperVariant
	{
		// Token: 0x04000D2F RID: 3375
		[SerializeField]
		public int VariantId;

		// Token: 0x04000D30 RID: 3376
		[SerializeField]
		public Transform RootObject;

		// Token: 0x04000D31 RID: 3377
		[SerializeField]
		public string PlayAnimationKey;

		// Token: 0x04000D32 RID: 3378
		[SerializeField]
		public string NewPlayAnimationKey;

		// Token: 0x04000D33 RID: 3379
		[SerializeField]
		public string HideAnimationKey;

		// Token: 0x04000D34 RID: 3380
		[SerializeField]
		public Animation Animation;

		// Token: 0x04000D35 RID: 3381
		[SerializeField]
		public SpriteRenderer StopperGlowRenderer;
	}
}
