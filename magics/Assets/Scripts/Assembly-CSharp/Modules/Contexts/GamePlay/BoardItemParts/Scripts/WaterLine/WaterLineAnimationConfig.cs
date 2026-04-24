using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.WaterLine
{
	// Token: 0x02000422 RID: 1058
	[CreateAssetMenu(fileName = "WaterLineAnimationConfig", menuName = "Configs/WaterLineAnimationConfig")]
	public class WaterLineAnimationConfig : ScriptableObject
	{
		// Token: 0x04000DF6 RID: 3574
		public float StartToDropAnimationDuration;

		// Token: 0x04000DF7 RID: 3575
		public float DropTheLineAnimationDuration;

		// Token: 0x04000DF8 RID: 3576
		public Sprite[] WaterLineSprites;

		// Token: 0x04000DF9 RID: 3577
		public float FirstSpriteMaxHeight;

		// Token: 0x04000DFA RID: 3578
		public float SecondSpriteMaxHeight;

		// Token: 0x04000DFB RID: 3579
		public float XSize;

		// Token: 0x04000DFC RID: 3580
		public float YOffset;

		// Token: 0x04000DFD RID: 3581
		public float DistanceOffset;
	}
}
