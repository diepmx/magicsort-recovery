using System;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x0200095F RID: 2399
	public class CloudViewModel : IJourneyItemViewModel
	{
		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x0001A186 File Offset: 0x00018386
		// (set) Token: 0x06005003 RID: 20483 RVA: 0x0001A18E File Offset: 0x0001838E
		public int Level { get; set; }

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x0001A197 File Offset: 0x00018397
		// (set) Token: 0x06005005 RID: 20485 RVA: 0x0001A19F File Offset: 0x0001839F
		public bool IsClaimed { get; set; }
	}
}
