using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005D7 RID: 1495
	[Serializable]
	public class TeamArenaConfigModel
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x0000F00B File Offset: 0x0000D20B
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x0000F013 File Offset: 0x0000D213
		public bool IsEnabled { get; set; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x0000F01C File Offset: 0x0000D21C
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x0000F024 File Offset: 0x0000D224
		public int TournamentType { get; set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x0000F02D File Offset: 0x0000D22D
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x0000F035 File Offset: 0x0000D235
		public int FirstLevelToShow { get; set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x0000F03E File Offset: 0x0000D23E
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x0000F046 File Offset: 0x0000D246
		public int MinimumUserToJoinEvent { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x0000F04F File Offset: 0x0000D24F
		// (set) Token: 0x06002D35 RID: 11573 RVA: 0x0000F057 File Offset: 0x0000D257
		public int NormalScore { get; set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x0000F060 File Offset: 0x0000D260
		// (set) Token: 0x06002D37 RID: 11575 RVA: 0x0000F068 File Offset: 0x0000D268
		public int HardScore { get; set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x0000F071 File Offset: 0x0000D271
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x0000F079 File Offset: 0x0000D279
		public int SuperHardScore { get; set; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x0000F082 File Offset: 0x0000D282
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x0000F08A File Offset: 0x0000D28A
		public List<TeamArenaStepModel> Steps { get; set; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x0000F093 File Offset: 0x0000D293
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x0000F09B File Offset: 0x0000D29B
		public List<TeamArenaStepModel> StepsWithCollection { get; set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x0000F0A4 File Offset: 0x0000D2A4
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x0000F0AC File Offset: 0x0000D2AC
		public List<RewardModel> LeaderboardRewards { get; set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x0000F0B5 File Offset: 0x0000D2B5
		// (set) Token: 0x06002D41 RID: 11585 RVA: 0x0000F0BD File Offset: 0x0000D2BD
		public List<RewardModel> LeaderboardRewardsWithCollection { get; set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002D42 RID: 11586 RVA: 0x0000F0C6 File Offset: 0x0000D2C6
		// (set) Token: 0x06002D43 RID: 11587 RVA: 0x0000F0CE File Offset: 0x0000D2CE
		public List<RewardModel> TeamLeaderboardRewards { get; set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x0000F0D7 File Offset: 0x0000D2D7
		// (set) Token: 0x06002D45 RID: 11589 RVA: 0x0000F0DF File Offset: 0x0000D2DF
		public List<RewardModel> TeamLeaderboardRewardsWithCollection { get; set; }
	}
}
