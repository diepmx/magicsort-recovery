using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BB RID: 1979
	[Serializable]
	public class PawTouchOfferConfig
	{
		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06003F26 RID: 16166 RVA: 0x00014C99 File Offset: 0x00012E99
		// (set) Token: 0x06003F27 RID: 16167 RVA: 0x00014CA1 File Offset: 0x00012EA1
		public bool IsEnable { get; set; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06003F28 RID: 16168 RVA: 0x00014CAA File Offset: 0x00012EAA
		// (set) Token: 0x06003F29 RID: 16169 RVA: 0x00014CB2 File Offset: 0x00012EB2
		public int EventType { get; set; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06003F2A RID: 16170 RVA: 0x00014CBB File Offset: 0x00012EBB
		// (set) Token: 0x06003F2B RID: 16171 RVA: 0x00014CC3 File Offset: 0x00012EC3
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06003F2C RID: 16172 RVA: 0x00014CCC File Offset: 0x00012ECC
		// (set) Token: 0x06003F2D RID: 16173 RVA: 0x00014CD4 File Offset: 0x00012ED4
		public int ShowDurationInSeconds { get; set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06003F2E RID: 16174 RVA: 0x00014CDD File Offset: 0x00012EDD
		// (set) Token: 0x06003F2F RID: 16175 RVA: 0x00014CE5 File Offset: 0x00012EE5
		public List<IAPConfigModel> IAPConfigModels { get; set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06003F30 RID: 16176 RVA: 0x00014CEE File Offset: 0x00012EEE
		// (set) Token: 0x06003F31 RID: 16177 RVA: 0x00014CF6 File Offset: 0x00012EF6
		public List<RewardModel> FallBackRewardModels { get; set; }
	}
}
