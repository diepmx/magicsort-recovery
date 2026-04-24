using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Curtain
{
	// Token: 0x020003EC RID: 1004
	[Serializable]
	public class CurtainVariant
	{
		// Token: 0x04000CAF RID: 3247
		[SerializeField]
		public int CurtainVariantId;

		// Token: 0x04000CB0 RID: 3248
		[SerializeField]
		public Transform RootObject;

		// Token: 0x04000CB1 RID: 3249
		[SerializeField]
		public SpriteRenderer Renderer;

		// Token: 0x04000CB2 RID: 3250
		[SerializeField]
		public Animation CurtainAnimator;

		// Token: 0x04000CB3 RID: 3251
		[SerializeField]
		public string IdleAnimationKey;

		// Token: 0x04000CB4 RID: 3252
		[SerializeField]
		public string RevealAnimationKey;
	}
}
