using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x0200046A RID: 1130
	[Serializable]
	public class DuckHouseConfigForSize
	{
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001E79 RID: 7801 RVA: 0x0000A679 File Offset: 0x00008879
		// (set) Token: 0x06001E7A RID: 7802 RVA: 0x0000A681 File Offset: 0x00008881
		public float BottleAnimationsStartTime { get; private set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x0000A68A File Offset: 0x0000888A
		// (set) Token: 0x06001E7C RID: 7804 RVA: 0x0000A692 File Offset: 0x00008892
		public float AnimationLockRemoveTime { get; private set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x0000A69B File Offset: 0x0000889B
		// (set) Token: 0x06001E7E RID: 7806 RVA: 0x0000A6A3 File Offset: 0x000088A3
		public float RevealTime { get; private set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0000A6AC File Offset: 0x000088AC
		// (set) Token: 0x06001E80 RID: 7808 RVA: 0x0000A6B4 File Offset: 0x000088B4
		public float DuckHouseLayersDisableTime { get; private set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x0000A6BD File Offset: 0x000088BD
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x0000A6C5 File Offset: 0x000088C5
		public float DuckHouseBrokeTime { get; private set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x0000A6CE File Offset: 0x000088CE
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x0000A6D6 File Offset: 0x000088D6
		public float DuckHouseHideTime { get; private set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x0000A6DF File Offset: 0x000088DF
		// (set) Token: 0x06001E86 RID: 7814 RVA: 0x0000A6E7 File Offset: 0x000088E7
		public float PunchScaleDuration { get; private set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x0000A6F0 File Offset: 0x000088F0
		// (set) Token: 0x06001E88 RID: 7816 RVA: 0x0000A6F8 File Offset: 0x000088F8
		public Vector3 CoverInitialScale { get; private set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x0000A701 File Offset: 0x00008901
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x0000A709 File Offset: 0x00008909
		public Vector3 RemainingCountHolderInitialScale { get; private set; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x0000A712 File Offset: 0x00008912
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x0000A71A File Offset: 0x0000891A
		public Vector3 RemainingCountHolderInitialPos { get; private set; }
	}
}
