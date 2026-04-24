using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000814 RID: 2068
	[Serializable]
	public class CompensationPackage
	{
		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x0600426F RID: 17007 RVA: 0x00015E66 File Offset: 0x00014066
		// (set) Token: 0x06004270 RID: 17008 RVA: 0x00015E6E File Offset: 0x0001406E
		public string CompensationId { get; set; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06004271 RID: 17009 RVA: 0x00015E77 File Offset: 0x00014077
		// (set) Token: 0x06004272 RID: 17010 RVA: 0x00015E7F File Offset: 0x0001407F
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06004273 RID: 17011 RVA: 0x00015E88 File Offset: 0x00014088
		// (set) Token: 0x06004274 RID: 17012 RVA: 0x00015E90 File Offset: 0x00014090
		public bool IsClaimed { get; set; }
	}
}
