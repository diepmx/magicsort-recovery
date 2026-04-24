using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x02000953 RID: 2387
	public class JourneyLoopRewardsConfig
	{
		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x0001A014 File Offset: 0x00018214
		// (set) Token: 0x06004FBC RID: 20412 RVA: 0x0001A01C File Offset: 0x0001821C
		public int LevelInterval { get; set; }

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06004FBD RID: 20413 RVA: 0x0001A025 File Offset: 0x00018225
		// (set) Token: 0x06004FBE RID: 20414 RVA: 0x0001A02D File Offset: 0x0001822D
		public List<RewardModel> Rewards { get; set; }
	}
}
