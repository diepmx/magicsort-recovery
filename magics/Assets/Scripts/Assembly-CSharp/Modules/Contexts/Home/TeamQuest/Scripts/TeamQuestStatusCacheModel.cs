using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A5 RID: 1445
	[Serializable]
	public class TeamQuestStatusCacheModel
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0000E7FE File Offset: 0x0000C9FE
		// (set) Token: 0x06002B8C RID: 11148 RVA: 0x0000E806 File Offset: 0x0000CA06
		public long StartTime { get; set; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x0000E80F File Offset: 0x0000CA0F
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x0000E817 File Offset: 0x0000CA17
		public long EndTime { get; set; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x0000E820 File Offset: 0x0000CA20
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x0000E828 File Offset: 0x0000CA28
		public string TournamentId { get; set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x0000E831 File Offset: 0x0000CA31
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x0000E839 File Offset: 0x0000CA39
		public string TeamId { get; set; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x0000E842 File Offset: 0x0000CA42
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x0000E84A File Offset: 0x0000CA4A
		public bool IsFinished { get; set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x0000E853 File Offset: 0x0000CA53
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x0000E85B File Offset: 0x0000CA5B
		public bool IsJoined { get; set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x0000E864 File Offset: 0x0000CA64
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x0000E86C File Offset: 0x0000CA6C
		public bool IsJoinWindowEnded { get; set; }
	}
}
