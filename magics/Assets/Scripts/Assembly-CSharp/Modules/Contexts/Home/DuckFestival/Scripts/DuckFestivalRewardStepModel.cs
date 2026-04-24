using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A15 RID: 2581
	[Serializable]
	public class DuckFestivalRewardStepModel
	{
		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x0001C86E File Offset: 0x0001AA6E
		// (set) Token: 0x0600571B RID: 22299 RVA: 0x0001C876 File Offset: 0x0001AA76
		public int NeededDuckCount { get; set; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x0600571C RID: 22300 RVA: 0x0001C87F File Offset: 0x0001AA7F
		// (set) Token: 0x0600571D RID: 22301 RVA: 0x0001C887 File Offset: 0x0001AA87
		public RewardModel RewardModel { get; set; }
	}
}
