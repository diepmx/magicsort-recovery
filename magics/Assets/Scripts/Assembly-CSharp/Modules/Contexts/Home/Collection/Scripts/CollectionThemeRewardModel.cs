using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A73 RID: 2675
	[Serializable]
	public class CollectionThemeRewardModel
	{
		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06005A85 RID: 23173 RVA: 0x0001DA44 File Offset: 0x0001BC44
		// (set) Token: 0x06005A86 RID: 23174 RVA: 0x0001DA4C File Offset: 0x0001BC4C
		public string ThemeId { get; set; }

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06005A87 RID: 23175 RVA: 0x0001DA55 File Offset: 0x0001BC55
		// (set) Token: 0x06005A88 RID: 23176 RVA: 0x0001DA5D File Offset: 0x0001BC5D
		public RewardModel ThemeReward { get; set; }
	}
}
