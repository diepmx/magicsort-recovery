using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A50 RID: 2640
	[Serializable]
	public class DailyRewardCacheModel
	{
		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x0600598A RID: 22922 RVA: 0x0001D58D File Offset: 0x0001B78D
		// (set) Token: 0x0600598B RID: 22923 RVA: 0x0001D595 File Offset: 0x0001B795
		public string EventId { get; set; }

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x0600598C RID: 22924 RVA: 0x0001D59E File Offset: 0x0001B79E
		// (set) Token: 0x0600598D RID: 22925 RVA: 0x0001D5A6 File Offset: 0x0001B7A6
		public string Segment { get; set; }

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x0600598E RID: 22926 RVA: 0x0001D5AF File Offset: 0x0001B7AF
		// (set) Token: 0x0600598F RID: 22927 RVA: 0x0001D5B7 File Offset: 0x0001B7B7
		public long StartTime { get; set; }

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06005990 RID: 22928 RVA: 0x0001D5C0 File Offset: 0x0001B7C0
		// (set) Token: 0x06005991 RID: 22929 RVA: 0x0001D5C8 File Offset: 0x0001B7C8
		public long FinishTime { get; set; }

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06005992 RID: 22930 RVA: 0x0001D5D1 File Offset: 0x0001B7D1
		// (set) Token: 0x06005993 RID: 22931 RVA: 0x0001D5D9 File Offset: 0x0001B7D9
		public bool IsClaimed { get; set; }

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06005994 RID: 22932 RVA: 0x0001D5E2 File Offset: 0x0001B7E2
		// (set) Token: 0x06005995 RID: 22933 RVA: 0x0001D5EA File Offset: 0x0001B7EA
		public List<RewardModel> DailyRewardPool { get; set; }

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06005996 RID: 22934 RVA: 0x0001D5F3 File Offset: 0x0001B7F3
		// (set) Token: 0x06005997 RID: 22935 RVA: 0x0001D5FB File Offset: 0x0001B7FB
		public List<DailyRewardSelectedRewardModel> SelectedRewards { get; set; }
	}
}
