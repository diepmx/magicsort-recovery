using System;
using Tests;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water
{
	// Token: 0x020003CC RID: 972
	public class WaterShapeRendererDaily : WaterShapeRenderer
	{
		// Token: 0x06001631 RID: 5681 RVA: 0x00007C1C File Offset: 0x00005E1C
		public override void PlayDailyBlobBelowWaterShake()
		{
		}

		// Token: 0x04000C04 RID: 3076
		[SerializeField]
		protected EclipseAnimationConfig _dailyBelowWaterStart;
	}
}
