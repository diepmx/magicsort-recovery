using System;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x0200095E RID: 2398
	public class PosterViewModel : IJourneyItemViewModel
	{
		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06004FF7 RID: 20471 RVA: 0x0001A129 File Offset: 0x00018329
		// (set) Token: 0x06004FF8 RID: 20472 RVA: 0x0001A131 File Offset: 0x00018331
		public int Level { get; set; }

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06004FF9 RID: 20473 RVA: 0x0001A13A File Offset: 0x0001833A
		// (set) Token: 0x06004FFA RID: 20474 RVA: 0x0001A142 File Offset: 0x00018342
		public int LevelRange { get; set; }

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06004FFB RID: 20475 RVA: 0x0001A14B File Offset: 0x0001834B
		// (set) Token: 0x06004FFC RID: 20476 RVA: 0x0001A153 File Offset: 0x00018353
		public string PosterId { get; set; }

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06004FFD RID: 20477 RVA: 0x0001A15C File Offset: 0x0001835C
		// (set) Token: 0x06004FFE RID: 20478 RVA: 0x0001A164 File Offset: 0x00018364
		public bool IsClaimed { get; set; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06004FFF RID: 20479 RVA: 0x0001A16D File Offset: 0x0001836D
		// (set) Token: 0x06005000 RID: 20480 RVA: 0x0001A175 File Offset: 0x00018375
		public bool IsSelected { get; set; }
	}
}
