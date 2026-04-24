using System;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000999 RID: 2457
	public class JetpackRaceWithStageLeaderboardPlayerViewModel
	{
		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600527D RID: 21117 RVA: 0x0001AEC3 File Offset: 0x000190C3
		// (set) Token: 0x0600527E RID: 21118 RVA: 0x0001AECB File Offset: 0x000190CB
		public int Rank { get; set; }

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x0600527F RID: 21119 RVA: 0x0001AED4 File Offset: 0x000190D4
		// (set) Token: 0x06005280 RID: 21120 RVA: 0x0001AEDC File Offset: 0x000190DC
		public string UserName { get; set; }

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06005281 RID: 21121 RVA: 0x0001AEE5 File Offset: 0x000190E5
		// (set) Token: 0x06005282 RID: 21122 RVA: 0x0001AEED File Offset: 0x000190ED
		public bool IsUser { get; set; }

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06005283 RID: 21123 RVA: 0x0001AEF6 File Offset: 0x000190F6
		// (set) Token: 0x06005284 RID: 21124 RVA: 0x0001AEFE File Offset: 0x000190FE
		public int Score { get; set; }

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06005285 RID: 21125 RVA: 0x0001AF07 File Offset: 0x00019107
		// (set) Token: 0x06005286 RID: 21126 RVA: 0x0001AF0F File Offset: 0x0001910F
		public int MaxReachableScore { get; set; }

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06005287 RID: 21127 RVA: 0x0001AF18 File Offset: 0x00019118
		// (set) Token: 0x06005288 RID: 21128 RVA: 0x0001AF20 File Offset: 0x00019120
		public string UserId { get; set; }

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06005289 RID: 21129 RVA: 0x0001AF29 File Offset: 0x00019129
		// (set) Token: 0x0600528A RID: 21130 RVA: 0x0001AF31 File Offset: 0x00019131
		public string ProfilePictureUrl { get; set; }

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x0600528B RID: 21131 RVA: 0x0001AF3A File Offset: 0x0001913A
		// (set) Token: 0x0600528C RID: 21132 RVA: 0x0001AF42 File Offset: 0x00019142
		public string PictureId { get; set; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x0600528D RID: 21133 RVA: 0x0001AF4B File Offset: 0x0001914B
		// (set) Token: 0x0600528E RID: 21134 RVA: 0x0001AF53 File Offset: 0x00019153
		public bool IsBot { get; set; }

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x0600528F RID: 21135 RVA: 0x0001AF5C File Offset: 0x0001915C
		// (set) Token: 0x06005290 RID: 21136 RVA: 0x0001AF64 File Offset: 0x00019164
		public bool IsMe { get; set; }

		// Token: 0x06005291 RID: 21137 RVA: 0x0001AF6D File Offset: 0x0001916D
		public JetpackRaceWithStageLeaderboardPlayerViewModel(int rank, string userName, bool isUser, int score, int maxReachableScore, string userId, string profilePictureUrl, string pictureId, bool isBot, bool isMe)
		{
		}
	}
}
