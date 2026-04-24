using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A3 RID: 1443
	[Serializable]
	public class TeamQuestDataModel
	{
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x0000E722 File Offset: 0x0000C922
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x0000E72A File Offset: 0x0000C92A
		public bool IsEventEverIntroduced { get; set; }

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x0000E733 File Offset: 0x0000C933
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x0000E73B File Offset: 0x0000C93B
		public bool IsEventIntroduced { get; set; }

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x0000E744 File Offset: 0x0000C944
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x0000E74C File Offset: 0x0000C94C
		public bool TeamChatElementVisible { get; set; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x0000E755 File Offset: 0x0000C955
		// (set) Token: 0x06002B78 RID: 11128 RVA: 0x0000E75D File Offset: 0x0000C95D
		public TeamQuestTournamentCacheModel TournamentCacheModel { get; set; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06002B79 RID: 11129 RVA: 0x0000E766 File Offset: 0x0000C966
		// (set) Token: 0x06002B7A RID: 11130 RVA: 0x0000E76E File Offset: 0x0000C96E
		public TeamQuestStatusCacheModel StatusCacheModel { get; set; }

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x0000E777 File Offset: 0x0000C977
		// (set) Token: 0x06002B7C RID: 11132 RVA: 0x0000E77F File Offset: 0x0000C97F
		public TeamQuestTournamentProgress CurrentTournamentProgress { get; set; }
	}
}
