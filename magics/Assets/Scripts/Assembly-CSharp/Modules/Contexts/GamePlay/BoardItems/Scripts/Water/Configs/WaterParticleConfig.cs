using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003D0 RID: 976
	[CreateAssetMenu(fileName = "WaterParticleConfig", menuName = "Configs/WaterParticleConfig")]
	public class WaterParticleConfig : ScriptableObject
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x00007CAA File Offset: 0x00005EAA
		// (set) Token: 0x0600165E RID: 5726 RVA: 0x00007CB2 File Offset: 0x00005EB2
		public List<int> RingCycleCountByHeight { get; private set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x00007CBB File Offset: 0x00005EBB
		// (set) Token: 0x06001660 RID: 5728 RVA: 0x00007CC3 File Offset: 0x00005EC3
		public Vector2Int DailyWaterDenseBurstCountMinMax { get; private set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x00007CCC File Offset: 0x00005ECC
		// (set) Token: 0x06001662 RID: 5730 RVA: 0x00007CD4 File Offset: 0x00005ED4
		public Vector2Int DailyWaterBiggerDenseBurstCountMinMax { get; private set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x00007CDD File Offset: 0x00005EDD
		// (set) Token: 0x06001664 RID: 5732 RVA: 0x00007CE5 File Offset: 0x00005EE5
		public int DailyConstantRingBurstCount { get; private set; }
	}
}
