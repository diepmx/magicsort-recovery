using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Water;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FD RID: 1021
	[Serializable]
	public class BottleByHeight
	{
		// Token: 0x04000D39 RID: 3385
		public int Height;

		// Token: 0x04000D3A RID: 3386
		public GameObject Bottle;

		// Token: 0x04000D3B RID: 3387
		public SpriteRenderer SpriteRendererFront;

		// Token: 0x04000D3C RID: 3388
		public SpriteRenderer SpriteRendererBack;

		// Token: 0x04000D3D RID: 3389
		public SpriteRenderer AdditiveSprite;

		// Token: 0x04000D3E RID: 3390
		public SpriteRenderer MultiplySprite;

		// Token: 0x04000D3F RID: 3391
		public Transform WaterLinePositionLeft;

		// Token: 0x04000D40 RID: 3392
		public Transform WaterLinePositionRight;

		// Token: 0x04000D41 RID: 3393
		public WaterLineStartView WaterLineGameObjectLeft;

		// Token: 0x04000D42 RID: 3394
		public WaterLineStartView WaterLineGameObjectRight;

		// Token: 0x04000D43 RID: 3395
		public GameObject Mask;

		// Token: 0x04000D44 RID: 3396
		public BottleOutlines BottleOutlines;

		// Token: 0x04000D45 RID: 3397
		public float BottleBoundsHeightOffset;

		// Token: 0x04000D46 RID: 3398
		public float BottleBoundsHeightExtraMargin;

		// Token: 0x04000D47 RID: 3399
		public int Variant;
	}
}
