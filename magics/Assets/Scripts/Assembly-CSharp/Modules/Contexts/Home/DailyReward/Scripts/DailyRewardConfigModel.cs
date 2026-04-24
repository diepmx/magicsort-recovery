using System;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A4B RID: 2635
	[Serializable]
	public class DailyRewardConfigModel
	{
		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x0600595D RID: 22877 RVA: 0x0001D411 File Offset: 0x0001B611
		// (set) Token: 0x0600595E RID: 22878 RVA: 0x0001D419 File Offset: 0x0001B619
		public bool IsEnabled { get; set; }

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x0600595F RID: 22879 RVA: 0x0001D422 File Offset: 0x0001B622
		// (set) Token: 0x06005960 RID: 22880 RVA: 0x0001D42A File Offset: 0x0001B62A
		public int EventType { get; set; }

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06005961 RID: 22881 RVA: 0x0001D433 File Offset: 0x0001B633
		// (set) Token: 0x06005962 RID: 22882 RVA: 0x0001D43B File Offset: 0x0001B63B
		public int FirstLevelToShow { get; set; }

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06005963 RID: 22883 RVA: 0x0001D444 File Offset: 0x0001B644
		// (set) Token: 0x06005964 RID: 22884 RVA: 0x0001D44C File Offset: 0x0001B64C
		public DailyRewardProbabilityModel ProbabilityModel { get; set; }
	}
}
