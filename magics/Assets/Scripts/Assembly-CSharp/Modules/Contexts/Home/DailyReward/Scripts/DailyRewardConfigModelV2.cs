using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A49 RID: 2633
	[Serializable]
	public class DailyRewardConfigModelV2
	{
		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06005951 RID: 22865 RVA: 0x0001D3AC File Offset: 0x0001B5AC
		// (set) Token: 0x06005952 RID: 22866 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		public bool IsEnabled { get; set; }

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06005953 RID: 22867 RVA: 0x0001D3BD File Offset: 0x0001B5BD
		// (set) Token: 0x06005954 RID: 22868 RVA: 0x0001D3C5 File Offset: 0x0001B5C5
		public int EventType { get; set; }

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06005955 RID: 22869 RVA: 0x0001D3CE File Offset: 0x0001B5CE
		// (set) Token: 0x06005956 RID: 22870 RVA: 0x0001D3D6 File Offset: 0x0001B5D6
		public int FirstLevelToShow { get; set; }

		// Token: 0x0400334F RID: 13135
		public List<DailyRewardProbabilityRewardModelV2> DayOneProbabilities;

		// Token: 0x04003350 RID: 13136
		public List<DailyRewardProbabilityRewardModelV2> HardLevelOrNoLifeProbabilities;

		// Token: 0x04003351 RID: 13137
		public List<DailyRewardProbabilityRewardModelV2> OthersProbabilities;

		// Token: 0x04003352 RID: 13138
		public List<DailyRewardProbabilityRewardModelV2> DayOneProbabilitiesWithCollection;

		// Token: 0x04003353 RID: 13139
		public List<DailyRewardProbabilityRewardModelV2> HardLevelOrNoLifeProbabilitiesWithCollection;

		// Token: 0x04003354 RID: 13140
		public List<DailyRewardProbabilityRewardModelV2> OthersProbabilitiesWithCollection;
	}
}
