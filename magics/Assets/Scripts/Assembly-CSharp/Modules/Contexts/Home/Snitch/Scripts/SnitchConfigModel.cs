using System;

namespace Modules.Contexts.Home.Snitch.Scripts
{
	// Token: 0x02000659 RID: 1625
	[Serializable]
	public class SnitchConfigModel
	{
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x0001002F File Offset: 0x0000E22F
		// (set) Token: 0x0600308E RID: 12430 RVA: 0x00010037 File Offset: 0x0000E237
		public bool IsEnabled { get; set; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x00010040 File Offset: 0x0000E240
		// (set) Token: 0x06003090 RID: 12432 RVA: 0x00010048 File Offset: 0x0000E248
		public int FirstLevelToShow { get; set; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x00010051 File Offset: 0x0000E251
		// (set) Token: 0x06003092 RID: 12434 RVA: 0x00010059 File Offset: 0x0000E259
		public int TargetLevelProgress { get; set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x00010062 File Offset: 0x0000E262
		// (set) Token: 0x06003094 RID: 12436 RVA: 0x0001006A File Offset: 0x0000E26A
		public bool IsFallbackPremiumHitActive { get; set; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x00010073 File Offset: 0x0000E273
		// (set) Token: 0x06003096 RID: 12438 RVA: 0x0001007B File Offset: 0x0000E27B
		public bool IsWaterColorChangeActive { get; set; }
	}
}
