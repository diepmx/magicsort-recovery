using System;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A7 RID: 1703
	[Serializable]
	public class SkyJumpModel
	{
		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x00011572 File Offset: 0x0000F772
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x0001157A File Offset: 0x0000F77A
		public SkyJumpCacheModel SkyJumpCache { get; set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x00011583 File Offset: 0x0000F783
		// (set) Token: 0x06003458 RID: 13400 RVA: 0x0001158B File Offset: 0x0000F78B
		public SkyJumpSyncModel SkyJumpSyncModel { get; set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x00011594 File Offset: 0x0000F794
		// (set) Token: 0x0600345A RID: 13402 RVA: 0x0001159C File Offset: 0x0000F79C
		public bool IsJoinPopupIntroduced { get; set; }
	}
}
