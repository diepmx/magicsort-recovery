using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007C4 RID: 1988
	[Serializable]
	public class SpecialOfferConfigModel
	{
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x00014DE0 File Offset: 0x00012FE0
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x00014DE8 File Offset: 0x00012FE8
		public bool IsEnable { get; set; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x00014DF1 File Offset: 0x00012FF1
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x00014DF9 File Offset: 0x00012FF9
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x00014E02 File Offset: 0x00013002
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x00014E0A File Offset: 0x0001300A
		public int EventType { get; set; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x00014E13 File Offset: 0x00013013
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x00014E1B File Offset: 0x0001301B
		public int ShowFrequency { get; set; }

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x00014E24 File Offset: 0x00013024
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x00014E2C File Offset: 0x0001302C
		public int MaxShowCount { get; set; }

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x00014E35 File Offset: 0x00013035
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x00014E3D File Offset: 0x0001303D
		public List<IAPConfigModel> IAPConfigModels { get; set; }

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x00014E46 File Offset: 0x00013046
		// (set) Token: 0x06003F7D RID: 16253 RVA: 0x00014E4E File Offset: 0x0001304E
		public List<RewardModel> FallBackRewardModels { get; set; }
	}
}
