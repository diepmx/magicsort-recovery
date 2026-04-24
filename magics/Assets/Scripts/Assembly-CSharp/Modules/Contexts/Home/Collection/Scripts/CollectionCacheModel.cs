using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A75 RID: 2677
	[Serializable]
	public class CollectionCacheModel
	{
		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06005A8F RID: 23183 RVA: 0x0001DA98 File Offset: 0x0001BC98
		// (set) Token: 0x06005A90 RID: 23184 RVA: 0x0001DAA0 File Offset: 0x0001BCA0
		public string EventId { get; set; }

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06005A91 RID: 23185 RVA: 0x0001DAA9 File Offset: 0x0001BCA9
		// (set) Token: 0x06005A92 RID: 23186 RVA: 0x0001DAB1 File Offset: 0x0001BCB1
		public string Segment { get; set; }

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06005A93 RID: 23187 RVA: 0x0001DABA File Offset: 0x0001BCBA
		// (set) Token: 0x06005A94 RID: 23188 RVA: 0x0001DAC2 File Offset: 0x0001BCC2
		public long StartTime { get; set; }

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06005A95 RID: 23189 RVA: 0x0001DACB File Offset: 0x0001BCCB
		// (set) Token: 0x06005A96 RID: 23190 RVA: 0x0001DAD3 File Offset: 0x0001BCD3
		public long FinishTime { get; set; }

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06005A97 RID: 23191 RVA: 0x0001DADC File Offset: 0x0001BCDC
		// (set) Token: 0x06005A98 RID: 23192 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		public bool IsClaimed { get; set; }

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06005A99 RID: 23193 RVA: 0x0001DAED File Offset: 0x0001BCED
		// (set) Token: 0x06005A9A RID: 23194 RVA: 0x0001DAF5 File Offset: 0x0001BCF5
		public bool IsClaimedActivationReward { get; set; }

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06005A9B RID: 23195 RVA: 0x0001DAFE File Offset: 0x0001BCFE
		// (set) Token: 0x06005A9C RID: 23196 RVA: 0x0001DB06 File Offset: 0x0001BD06
		public List<CardInventoryDataModel> CardInventory { get; set; }

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06005A9D RID: 23197 RVA: 0x0001DB0F File Offset: 0x0001BD0F
		// (set) Token: 0x06005A9E RID: 23198 RVA: 0x0001DB17 File Offset: 0x0001BD17
		public int NewCardOpeningBoost { get; set; }

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06005A9F RID: 23199 RVA: 0x0001DB20 File Offset: 0x0001BD20
		// (set) Token: 0x06005AA0 RID: 23200 RVA: 0x0001DB28 File Offset: 0x0001BD28
		public bool IsGoldCollectionActive { get; set; }

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x0001DB31 File Offset: 0x0001BD31
		// (set) Token: 0x06005AA2 RID: 23202 RVA: 0x0001DB39 File Offset: 0x0001BD39
		public List<string> CompletedThemeIds { get; set; }

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x0001DB42 File Offset: 0x0001BD42
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x0001DB4A File Offset: 0x0001BD4A
		public List<CardHelpDataModel> SentCards { get; set; }

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06005AA5 RID: 23205 RVA: 0x0001DB53 File Offset: 0x0001BD53
		// (set) Token: 0x06005AA6 RID: 23206 RVA: 0x0001DB5B File Offset: 0x0001BD5B
		public List<CardHelpDataModel> ReceivedCards { get; set; }
	}
}
