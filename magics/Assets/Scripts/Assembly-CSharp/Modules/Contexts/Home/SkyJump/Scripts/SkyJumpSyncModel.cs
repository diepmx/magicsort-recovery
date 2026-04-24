using System;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A6 RID: 1702
	[Serializable]
	public class SkyJumpSyncModel
	{
		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06003450 RID: 13392 RVA: 0x00011548 File Offset: 0x0000F748
		// (set) Token: 0x06003451 RID: 13393 RVA: 0x00011550 File Offset: 0x0000F750
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06003452 RID: 13394 RVA: 0x00011559 File Offset: 0x0000F759
		// (set) Token: 0x06003453 RID: 13395 RVA: 0x00011561 File Offset: 0x0000F761
		public int WinRecord { get; set; }
	}
}
