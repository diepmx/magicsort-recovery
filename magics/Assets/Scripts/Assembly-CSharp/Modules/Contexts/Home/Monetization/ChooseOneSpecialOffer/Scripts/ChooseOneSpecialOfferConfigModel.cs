using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x0200081C RID: 2076
	[Serializable]
	public class ChooseOneSpecialOfferConfigModel
	{
		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060042A8 RID: 17064 RVA: 0x00015F9F File Offset: 0x0001419F
		// (set) Token: 0x060042A9 RID: 17065 RVA: 0x00015FA7 File Offset: 0x000141A7
		public bool IsEnable { get; set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060042AA RID: 17066 RVA: 0x00015FB0 File Offset: 0x000141B0
		// (set) Token: 0x060042AB RID: 17067 RVA: 0x00015FB8 File Offset: 0x000141B8
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060042AC RID: 17068 RVA: 0x00015FC1 File Offset: 0x000141C1
		// (set) Token: 0x060042AD RID: 17069 RVA: 0x00015FC9 File Offset: 0x000141C9
		public int EventType { get; set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x00015FD2 File Offset: 0x000141D2
		// (set) Token: 0x060042AF RID: 17071 RVA: 0x00015FDA File Offset: 0x000141DA
		public List<IAPConfigModel> IAPConfigModels { get; set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060042B0 RID: 17072 RVA: 0x00015FE3 File Offset: 0x000141E3
		// (set) Token: 0x060042B1 RID: 17073 RVA: 0x00015FEB File Offset: 0x000141EB
		public List<FallbackRewardMapping> FallbackRewardMappings { get; set; }
	}
}
