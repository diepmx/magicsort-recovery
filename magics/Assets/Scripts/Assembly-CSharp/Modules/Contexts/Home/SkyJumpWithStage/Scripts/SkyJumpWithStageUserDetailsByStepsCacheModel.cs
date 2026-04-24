using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200066E RID: 1646
	[Serializable]
	public class SkyJumpWithStageUserDetailsByStepsCacheModel
	{
		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x00010477 File Offset: 0x0000E677
		// (set) Token: 0x06003167 RID: 12647 RVA: 0x0001047F File Offset: 0x0000E67F
		public List<string> AllUserIds { get; set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x00010488 File Offset: 0x0000E688
		// (set) Token: 0x06003169 RID: 12649 RVA: 0x00010490 File Offset: 0x0000E690
		public List<string> LoserUserIds { get; set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x00010499 File Offset: 0x0000E699
		// (set) Token: 0x0600316B RID: 12651 RVA: 0x000104A1 File Offset: 0x0000E6A1
		public int TotalUserCount { get; set; }
	}
}
