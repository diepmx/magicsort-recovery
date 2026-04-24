using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B1C RID: 2844
	[Serializable]
	public class DailyConfigModel
	{
		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x060061FE RID: 25086 RVA: 0x0001FF7F File Offset: 0x0001E17F
		// (set) Token: 0x060061FF RID: 25087 RVA: 0x0001FF87 File Offset: 0x0001E187
		public bool IsEnable { get; set; }

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06006200 RID: 25088 RVA: 0x0001FF90 File Offset: 0x0001E190
		// (set) Token: 0x06006201 RID: 25089 RVA: 0x0001FF98 File Offset: 0x0001E198
		public int FirstLevelToShow { get; set; }

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06006202 RID: 25090 RVA: 0x0001FFA1 File Offset: 0x0001E1A1
		// (set) Token: 0x06006203 RID: 25091 RVA: 0x0001FFA9 File Offset: 0x0001E1A9
		public RewardModel DailyLevelRewardModel { get; set; }

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06006204 RID: 25092 RVA: 0x0001FFB2 File Offset: 0x0001E1B2
		// (set) Token: 0x06006205 RID: 25093 RVA: 0x0001FFBA File Offset: 0x0001E1BA
		public List<RewardModel> ProgressBarRewards { get; set; }

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06006206 RID: 25094 RVA: 0x0001FFC3 File Offset: 0x0001E1C3
		// (set) Token: 0x06006207 RID: 25095 RVA: 0x0001FFCB File Offset: 0x0001E1CB
		public bool IsNotificationEnabled { get; set; }
	}
}
