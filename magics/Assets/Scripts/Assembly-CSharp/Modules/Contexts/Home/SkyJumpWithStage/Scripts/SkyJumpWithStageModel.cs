using System;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000670 RID: 1648
	[Serializable]
	public class SkyJumpWithStageModel
	{
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x000104DC File Offset: 0x0000E6DC
		// (set) Token: 0x06003173 RID: 12659 RVA: 0x000104E4 File Offset: 0x0000E6E4
		public SkyJumpWithStageCacheModel SkyJumpWithStageCache { get; set; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x000104ED File Offset: 0x0000E6ED
		// (set) Token: 0x06003175 RID: 12661 RVA: 0x000104F5 File Offset: 0x0000E6F5
		public SkyJumpWithStageSyncModel SkyJumpWithStageSyncModel { get; set; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06003176 RID: 12662 RVA: 0x000104FE File Offset: 0x0000E6FE
		// (set) Token: 0x06003177 RID: 12663 RVA: 0x00010506 File Offset: 0x0000E706
		public bool IsJoinPopupIntroduced { get; set; }
	}
}
