using System;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C8 RID: 2504
	public class JetpackRaceLeaderboardPlayerViewModel
	{
		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x060054AE RID: 21678 RVA: 0x0001BAEB File Offset: 0x00019CEB
		// (set) Token: 0x060054AF RID: 21679 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		public int Rank { get; set; }

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x060054B0 RID: 21680 RVA: 0x0001BAFC File Offset: 0x00019CFC
		// (set) Token: 0x060054B1 RID: 21681 RVA: 0x0001BB04 File Offset: 0x00019D04
		public string UserName { get; set; }

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x0001BB0D File Offset: 0x00019D0D
		// (set) Token: 0x060054B3 RID: 21683 RVA: 0x0001BB15 File Offset: 0x00019D15
		public bool IsUser { get; set; }

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x060054B4 RID: 21684 RVA: 0x0001BB1E File Offset: 0x00019D1E
		// (set) Token: 0x060054B5 RID: 21685 RVA: 0x0001BB26 File Offset: 0x00019D26
		public int Score { get; set; }

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x060054B6 RID: 21686 RVA: 0x0001BB2F File Offset: 0x00019D2F
		// (set) Token: 0x060054B7 RID: 21687 RVA: 0x0001BB37 File Offset: 0x00019D37
		public int MaxReachableScore { get; set; }

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x0001BB40 File Offset: 0x00019D40
		// (set) Token: 0x060054B9 RID: 21689 RVA: 0x0001BB48 File Offset: 0x00019D48
		public string UserId { get; set; }

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x060054BA RID: 21690 RVA: 0x0001BB51 File Offset: 0x00019D51
		// (set) Token: 0x060054BB RID: 21691 RVA: 0x0001BB59 File Offset: 0x00019D59
		public string ProfilePictureUrl { get; set; }

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x060054BC RID: 21692 RVA: 0x0001BB62 File Offset: 0x00019D62
		// (set) Token: 0x060054BD RID: 21693 RVA: 0x0001BB6A File Offset: 0x00019D6A
		public string PictureId { get; set; }

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x060054BE RID: 21694 RVA: 0x0001BB73 File Offset: 0x00019D73
		// (set) Token: 0x060054BF RID: 21695 RVA: 0x0001BB7B File Offset: 0x00019D7B
		public bool IsBot { get; set; }

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x060054C0 RID: 21696 RVA: 0x0001BB84 File Offset: 0x00019D84
		// (set) Token: 0x060054C1 RID: 21697 RVA: 0x0001BB8C File Offset: 0x00019D8C
		public bool IsMe { get; set; }

		// Token: 0x060054C2 RID: 21698 RVA: 0x0001BB95 File Offset: 0x00019D95
		public JetpackRaceLeaderboardPlayerViewModel(int rank, string userName, bool isUser, int score, int maxReachableScore, string userId, string profilePictureUrl, string pictureId, bool isBot, bool isMe)
		{
		}
	}
}
