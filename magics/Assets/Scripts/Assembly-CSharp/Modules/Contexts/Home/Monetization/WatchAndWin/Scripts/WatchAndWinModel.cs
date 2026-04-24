using System;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x02000776 RID: 1910
	[Serializable]
	public class WatchAndWinModel
	{
		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06003C30 RID: 15408 RVA: 0x00013CEE File Offset: 0x00011EEE
		// (set) Token: 0x06003C31 RID: 15409 RVA: 0x00013CF6 File Offset: 0x00011EF6
		public WatchAndWinResponse WatchAndWinResponse { get; set; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06003C32 RID: 15410 RVA: 0x00013CFF File Offset: 0x00011EFF
		// (set) Token: 0x06003C33 RID: 15411 RVA: 0x00013D07 File Offset: 0x00011F07
		public int PopupTriggerCount { get; set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06003C34 RID: 15412 RVA: 0x00013D10 File Offset: 0x00011F10
		// (set) Token: 0x06003C35 RID: 15413 RVA: 0x00013D18 File Offset: 0x00011F18
		public bool IsPopupShown { get; set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x00013D21 File Offset: 0x00011F21
		// (set) Token: 0x06003C37 RID: 15415 RVA: 0x00013D29 File Offset: 0x00011F29
		public int AdProgress { get; set; }
	}
}
