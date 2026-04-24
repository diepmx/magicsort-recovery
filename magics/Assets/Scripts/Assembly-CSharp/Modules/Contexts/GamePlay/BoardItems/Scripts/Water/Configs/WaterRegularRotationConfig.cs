using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003D3 RID: 979
	[CreateAssetMenu(fileName = "WaterRegularRotationConfig", menuName = "Configs/WaterRegularRotationConfig")]
	public class WaterRegularRotationConfig : ScriptableObject
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x00007D17 File Offset: 0x00005F17
		// (set) Token: 0x0600166B RID: 5739 RVA: 0x00007D1F File Offset: 0x00005F1F
		public List<float> WaterPivotScaleMultiplierByHeight { get; private set; }

		// Token: 0x0600166C RID: 5740 RVA: 0x00007D28 File Offset: 0x00005F28
		public float GetScaleMultiplierForBottleHeight(int bottleHeight)
		{
			return 0f;
		}
	}
}
