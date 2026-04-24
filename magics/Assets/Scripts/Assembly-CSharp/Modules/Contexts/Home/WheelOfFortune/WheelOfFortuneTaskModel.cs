using System;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049C RID: 1180
	[Serializable]
	public class WheelOfFortuneTaskModel
	{
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0000B367 File Offset: 0x00009567
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x0000B36F File Offset: 0x0000956F
		public WheelOfFortuneTaskType WheelOfFortuneTaskType { get; set; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x0000B378 File Offset: 0x00009578
		// (set) Token: 0x060020D6 RID: 8406 RVA: 0x0000B380 File Offset: 0x00009580
		public int RequiredAmount { get; set; }
	}
}
