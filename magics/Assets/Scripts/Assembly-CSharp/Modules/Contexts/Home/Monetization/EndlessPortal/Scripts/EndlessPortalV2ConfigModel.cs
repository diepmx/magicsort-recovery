using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F2 RID: 2034
	[Serializable]
	public class EndlessPortalV2ConfigModel
	{
		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x000153FE File Offset: 0x000135FE
		// (set) Token: 0x060040BA RID: 16570 RVA: 0x00015406 File Offset: 0x00013606
		public bool IsEnable { get; set; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x0001540F File Offset: 0x0001360F
		// (set) Token: 0x060040BC RID: 16572 RVA: 0x00015417 File Offset: 0x00013617
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x00015420 File Offset: 0x00013620
		// (set) Token: 0x060040BE RID: 16574 RVA: 0x00015428 File Offset: 0x00013628
		public int EventType { get; set; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060040BF RID: 16575 RVA: 0x00015431 File Offset: 0x00013631
		// (set) Token: 0x060040C0 RID: 16576 RVA: 0x00015439 File Offset: 0x00013639
		public List<EndlessPortalRewardStepModel> FallbackSteps { get; set; }

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x00015442 File Offset: 0x00013642
		// (set) Token: 0x060040C2 RID: 16578 RVA: 0x0001544A File Offset: 0x0001364A
		public List<EndlessPortalRewardStepModel> FallbackStepsForUniqueInApps { get; set; }
	}
}
