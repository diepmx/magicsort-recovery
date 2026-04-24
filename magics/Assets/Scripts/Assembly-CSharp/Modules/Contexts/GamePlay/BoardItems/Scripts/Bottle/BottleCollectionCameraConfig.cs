using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F3 RID: 1011
	[CreateAssetMenu(fileName = "BottleCollectionCameraConfig", menuName = "Configs/BottleCollectionCameraConfig")]
	public class BottleCollectionCameraConfig : ScriptableObject
	{
		// Token: 0x04000CDB RID: 3291
		public float BoundCenterYOffset;

		// Token: 0x04000CDC RID: 3292
		public float BoundCenterYOffsetFor3Row;

		// Token: 0x04000CDD RID: 3293
		public float DistanceBetweenBottlesFor6Bottle;

		// Token: 0x04000CDE RID: 3294
		public float DistanceBetweenBottles;

		// Token: 0x04000CDF RID: 3295
		public float DistanceBetweenRows;

		// Token: 0x04000CE0 RID: 3296
		public float DistanceBetweenRowsFor3Row;

		// Token: 0x04000CE1 RID: 3297
		public float BottleWidth;

		// Token: 0x04000CE2 RID: 3298
		public float CameraPadding;

		// Token: 0x04000CE3 RID: 3299
		public float MinWidth;

		// Token: 0x04000CE4 RID: 3300
		public float CameraHeightMarginFor3Row;

		// Token: 0x04000CE5 RID: 3301
		public float CameraHeightMargin;
	}
}
