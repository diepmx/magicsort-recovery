using System;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200066C RID: 1644
	[Serializable]
	public class SkyJumpWithStageConfigModel
	{
		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x00010313 File Offset: 0x0000E513
		// (set) Token: 0x0600313D RID: 12605 RVA: 0x0001031B File Offset: 0x0000E51B
		public bool IsEnabled { get; set; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x0600313E RID: 12606 RVA: 0x00010324 File Offset: 0x0000E524
		// (set) Token: 0x0600313F RID: 12607 RVA: 0x0001032C File Offset: 0x0000E52C
		public int EventType { get; set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x00010335 File Offset: 0x0000E535
		// (set) Token: 0x06003141 RID: 12609 RVA: 0x0001033D File Offset: 0x0000E53D
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06003142 RID: 12610 RVA: 0x00010346 File Offset: 0x0000E546
		// (set) Token: 0x06003143 RID: 12611 RVA: 0x0001034E File Offset: 0x0000E54E
		public int Stage1RewardsAsCoin { get; set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x00010357 File Offset: 0x0000E557
		// (set) Token: 0x06003145 RID: 12613 RVA: 0x0001035F File Offset: 0x0000E55F
		public int Stage2RewardsAsCoin { get; set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x00010368 File Offset: 0x0000E568
		// (set) Token: 0x06003147 RID: 12615 RVA: 0x00010370 File Offset: 0x0000E570
		public int Stage3RewardsAsCoin { get; set; }
	}
}
