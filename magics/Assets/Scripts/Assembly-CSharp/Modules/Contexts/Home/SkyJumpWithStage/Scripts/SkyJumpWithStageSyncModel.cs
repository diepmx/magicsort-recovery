using System;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200066F RID: 1647
	[Serializable]
	public class SkyJumpWithStageSyncModel
	{
		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x0600316D RID: 12653 RVA: 0x000104B2 File Offset: 0x0000E6B2
		// (set) Token: 0x0600316E RID: 12654 RVA: 0x000104BA File Offset: 0x0000E6BA
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x0600316F RID: 12655 RVA: 0x000104C3 File Offset: 0x0000E6C3
		// (set) Token: 0x06003170 RID: 12656 RVA: 0x000104CB File Offset: 0x0000E6CB
		public int WinRecord { get; set; }
	}
}
