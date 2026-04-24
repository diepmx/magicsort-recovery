using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.Leaderboard
{
	// Token: 0x020005CE RID: 1486
	public class TeamQuestLeaderboardPlayerViewModel : ITeamQuestLeaderboardItemViewModel
	{
		// Token: 0x06002CED RID: 11501 RVA: 0x0000EEAA File Offset: 0x0000D0AA
		public TeamQuestLeaderboardPlayerViewModel(string name, int rank, bool isMe, int score, string userId, string pictureId, string profilePictureUrl, string tokenId, string nameStyleId, string frameId, bool isSelectable = false)
		{
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x0000EEB2 File Offset: 0x0000D0B2
		// (set) Token: 0x06002CEF RID: 11503 RVA: 0x0000EEBA File Offset: 0x0000D0BA
		public int Rank { get; set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x0000EEC3 File Offset: 0x0000D0C3
		// (set) Token: 0x06002CF1 RID: 11505 RVA: 0x0000EECB File Offset: 0x0000D0CB
		public bool IsMe { get; set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06002CF2 RID: 11506 RVA: 0x0000EED4 File Offset: 0x0000D0D4
		// (set) Token: 0x06002CF3 RID: 11507 RVA: 0x0000EEDC File Offset: 0x0000D0DC
		public string TokenId { get; set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x0000EEE5 File Offset: 0x0000D0E5
		// (set) Token: 0x06002CF5 RID: 11509 RVA: 0x0000EEED File Offset: 0x0000D0ED
		public int Score { get; set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x0000EEF6 File Offset: 0x0000D0F6
		// (set) Token: 0x06002CF7 RID: 11511 RVA: 0x0000EEFE File Offset: 0x0000D0FE
		public string Name { get; set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x0000EF07 File Offset: 0x0000D107
		// (set) Token: 0x06002CF9 RID: 11513 RVA: 0x0000EF0F File Offset: 0x0000D10F
		public string UserId { get; set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x0000EF18 File Offset: 0x0000D118
		// (set) Token: 0x06002CFB RID: 11515 RVA: 0x0000EF20 File Offset: 0x0000D120
		public string PictureId { get; set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002CFC RID: 11516 RVA: 0x0000EF29 File Offset: 0x0000D129
		// (set) Token: 0x06002CFD RID: 11517 RVA: 0x0000EF31 File Offset: 0x0000D131
		public string ProfilePictureUrl { get; private set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x0000EF3A File Offset: 0x0000D13A
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x0000EF42 File Offset: 0x0000D142
		public string NameStyleId { get; set; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x0000EF4B File Offset: 0x0000D14B
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x0000EF53 File Offset: 0x0000D153
		public string FrameId { get; set; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x0000EF5C File Offset: 0x0000D15C
		// (set) Token: 0x06002D03 RID: 11523 RVA: 0x0000EF64 File Offset: 0x0000D164
		public bool IsSelectable { get; set; }

		// Token: 0x06002D04 RID: 11524 RVA: 0x0000EF6D File Offset: 0x0000D16D
		public void SetRank(int rank)
		{
		}
	}
}
