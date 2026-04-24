using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A6 RID: 1446
	[Serializable]
	public class TeamQuestStepModel
	{
		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002B9A RID: 11162 RVA: 0x0000E87D File Offset: 0x0000CA7D
		// (set) Token: 0x06002B9B RID: 11163 RVA: 0x0000E885 File Offset: 0x0000CA85
		public int ChestID { get; set; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002B9C RID: 11164 RVA: 0x0000E88E File Offset: 0x0000CA8E
		// (set) Token: 0x06002B9D RID: 11165 RVA: 0x0000E896 File Offset: 0x0000CA96
		public bool IsClaimed { get; set; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0000E89F File Offset: 0x0000CA9F
		// (set) Token: 0x06002B9F RID: 11167 RVA: 0x0000E8A7 File Offset: 0x0000CAA7
		public bool CompletedSeen { get; set; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
		// (set) Token: 0x06002BA1 RID: 11169 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		public RewardModel RewardModel { get; set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x0000E8C1 File Offset: 0x0000CAC1
		// (set) Token: 0x06002BA3 RID: 11171 RVA: 0x0000E8C9 File Offset: 0x0000CAC9
		public RewardModel RewardModelWithCollection { get; set; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x0000E8D2 File Offset: 0x0000CAD2
		// (set) Token: 0x06002BA5 RID: 11173 RVA: 0x0000E8DA File Offset: 0x0000CADA
		public int RequiredTeamScore { get; set; }
	}
}
