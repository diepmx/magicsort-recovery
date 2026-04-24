using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A5 RID: 1701
	[Serializable]
	public class SkyJumpUserDetailsByStepsCacheModel
	{
		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003449 RID: 13385 RVA: 0x0001150D File Offset: 0x0000F70D
		// (set) Token: 0x0600344A RID: 13386 RVA: 0x00011515 File Offset: 0x0000F715
		public List<string> AllUserIds { get; set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x0001151E File Offset: 0x0000F71E
		// (set) Token: 0x0600344C RID: 13388 RVA: 0x00011526 File Offset: 0x0000F726
		public List<string> LoserUserIds { get; set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x0001152F File Offset: 0x0000F72F
		// (set) Token: 0x0600344E RID: 13390 RVA: 0x00011537 File Offset: 0x0000F737
		public int TotalUserCount { get; set; }
	}
}
