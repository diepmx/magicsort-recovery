using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A4 RID: 1444
	[Serializable]
	public class TeamQuestTournamentCacheModel
	{
		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x0000E790 File Offset: 0x0000C990
		// (set) Token: 0x06002B7F RID: 11135 RVA: 0x0000E798 File Offset: 0x0000C998
		public string Segment { get; set; }

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x0000E7A1 File Offset: 0x0000C9A1
		// (set) Token: 0x06002B81 RID: 11137 RVA: 0x0000E7A9 File Offset: 0x0000C9A9
		public bool IsClaimed { get; set; }

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x0000E7B2 File Offset: 0x0000C9B2
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x0000E7BA File Offset: 0x0000C9BA
		public List<TeamQuestLeaderboardPlayer> TeamQuestLeaderboard { get; set; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x0000E7C3 File Offset: 0x0000C9C3
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x0000E7CB File Offset: 0x0000C9CB
		public List<TeamQuestStepModel> TeamQuestStepsModels { get; set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		public int Progress { get; set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x0000E7E5 File Offset: 0x0000C9E5
		// (set) Token: 0x06002B89 RID: 11145 RVA: 0x0000E7ED File Offset: 0x0000C9ED
		public int ScoreAtUserJoin { get; set; }
	}
}
