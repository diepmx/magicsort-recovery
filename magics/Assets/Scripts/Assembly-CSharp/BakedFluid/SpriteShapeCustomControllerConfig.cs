using System;
using System.Collections.Generic;
using UnityEngine;

namespace BakedFluid
{
	// Token: 0x0200003B RID: 59
	[CreateAssetMenu(fileName = "SpriteShapeCustomControllerConfig", menuName = "Configs/SpriteShapeCustomControllerConfig")]
	public class SpriteShapeCustomControllerConfig : ScriptableObject
	{
		// Token: 0x0600013D RID: 317 RVA: 0x000025D8 File Offset: 0x000007D8
		public float GetDistanceToBottleIfBottomWater(int bottleHeight, int selfHeight)
		{
			return 0f;
		}

		// Token: 0x0400015D RID: 349
		[SerializeField]
		private List<DistanceBySelfHeight> _distanceToBottleIfBottomWater;

		// Token: 0x0400015E RID: 350
		[SerializeField]
		private List<DistanceBySelfHeight> _distanceToBottleIfBottomWaterFor2Unit;

		// Token: 0x0400015F RID: 351
		[SerializeField]
		private List<DistanceBySelfHeight> _distanceToBottleIfBottomWaterFor1Unit;
	}
}
