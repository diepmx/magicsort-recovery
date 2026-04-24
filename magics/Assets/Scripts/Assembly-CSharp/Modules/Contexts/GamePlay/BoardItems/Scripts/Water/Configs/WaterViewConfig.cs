using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003D4 RID: 980
	[CreateAssetMenu(fileName = "WaterViewConfig", menuName = "Configs/WaterViewConfig")]
	public class WaterViewConfig : ScriptableObject
	{
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600166E RID: 5742 RVA: 0x00007D37 File Offset: 0x00005F37
		// (set) Token: 0x0600166F RID: 5743 RVA: 0x00007D3F File Offset: 0x00005F3F
		public List<WaterSpriteByBottleHeight> WaterSpriteByBottleHeights { get; private set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x00007D48 File Offset: 0x00005F48
		// (set) Token: 0x06001671 RID: 5745 RVA: 0x00007D50 File Offset: 0x00005F50
		public List<WaterPivotPositionsByBottleHeight> ValuesByHeights { get; private set; }

		// Token: 0x06001672 RID: 5746 RVA: 0x00007D59 File Offset: 0x00005F59
		public WaterPivotPositionsByBottleHeight GetWaterPivotPositionsByBottleHeight(int bottleHeight)
		{
			return null;
		}
	}
}
