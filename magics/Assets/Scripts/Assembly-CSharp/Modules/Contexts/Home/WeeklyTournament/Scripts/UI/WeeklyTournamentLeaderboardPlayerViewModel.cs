using System;
using Modules.Contexts.Home.Streak.Scripts.UI;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E4 RID: 1252
	public class WeeklyTournamentLeaderboardPlayerViewModel
	{
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06002438 RID: 9272 RVA: 0x0000C2F6 File Offset: 0x0000A4F6
		// (set) Token: 0x06002439 RID: 9273 RVA: 0x0000C2FE File Offset: 0x0000A4FE
		public LeaderboardMedalType MedalType { get; private set; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x0000C307 File Offset: 0x0000A507
		// (set) Token: 0x0600243B RID: 9275 RVA: 0x0000C30F File Offset: 0x0000A50F
		public int Rank { get; private set; }

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x0600243C RID: 9276 RVA: 0x0000C318 File Offset: 0x0000A518
		// (set) Token: 0x0600243D RID: 9277 RVA: 0x0000C320 File Offset: 0x0000A520
		public string UserName { get; private set; }

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600243E RID: 9278 RVA: 0x0000C329 File Offset: 0x0000A529
		// (set) Token: 0x0600243F RID: 9279 RVA: 0x0000C331 File Offset: 0x0000A531
		public int CoinReward { get; private set; }

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06002440 RID: 9280 RVA: 0x0000C33A File Offset: 0x0000A53A
		// (set) Token: 0x06002441 RID: 9281 RVA: 0x0000C342 File Offset: 0x0000A542
		public int Score { get; private set; }

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06002442 RID: 9282 RVA: 0x0000C34B File Offset: 0x0000A54B
		// (set) Token: 0x06002443 RID: 9283 RVA: 0x0000C353 File Offset: 0x0000A553
		public bool IsMe { get; private set; }

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06002444 RID: 9284 RVA: 0x0000C35C File Offset: 0x0000A55C
		// (set) Token: 0x06002445 RID: 9285 RVA: 0x0000C364 File Offset: 0x0000A564
		public bool IsBot { get; private set; }

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06002446 RID: 9286 RVA: 0x0000C36D File Offset: 0x0000A56D
		// (set) Token: 0x06002447 RID: 9287 RVA: 0x0000C375 File Offset: 0x0000A575
		public string UserId { get; private set; }

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002448 RID: 9288 RVA: 0x0000C37E File Offset: 0x0000A57E
		// (set) Token: 0x06002449 RID: 9289 RVA: 0x0000C386 File Offset: 0x0000A586
		public string ProfilePictureUrl { get; private set; }

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x0000C38F File Offset: 0x0000A58F
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x0000C397 File Offset: 0x0000A597
		public string PictureId { get; private set; }

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x0000C3A0 File Offset: 0x0000A5A0
		// (set) Token: 0x0600244D RID: 9293 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		public string TokenId { get; private set; }

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x0000C3B1 File Offset: 0x0000A5B1
		// (set) Token: 0x0600244F RID: 9295 RVA: 0x0000C3B9 File Offset: 0x0000A5B9
		public string FrameId { get; private set; }

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06002450 RID: 9296 RVA: 0x0000C3C2 File Offset: 0x0000A5C2
		// (set) Token: 0x06002451 RID: 9297 RVA: 0x0000C3CA File Offset: 0x0000A5CA
		public string NameStyleId { get; private set; }

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x0000C3D3 File Offset: 0x0000A5D3
		// (set) Token: 0x06002453 RID: 9299 RVA: 0x0000C3DB File Offset: 0x0000A5DB
		public string TeamName { get; private set; }

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002454 RID: 9300 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		// (set) Token: 0x06002455 RID: 9301 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		public bool IsSelectable { get; set; }

		// Token: 0x06002456 RID: 9302 RVA: 0x0000C3F5 File Offset: 0x0000A5F5
		public WeeklyTournamentLeaderboardPlayerViewModel(LeaderboardMedalType medalType, int rank, string userName, int coinReward, bool isMe, int score, string userId, string profilePictureUrl, string pictureId, bool isBot, string tokenId, string frameId, string nameStyleId, string teamName, bool isSelectable)
		{
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		public static WeeklyTournamentLeaderboardPlayerViewModel Create(int rank, string userName, int coinReward, bool isMe, int score, string userId, string profilePictureUrl, string pictureId, bool isBot, string tokenId, string frameId, string nameStyleId, string teamName, bool isSelectable)
		{
			return null;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x00029154 File Offset: 0x00027354
		private static LeaderboardMedalType DetermineMedalType(int rank)
		{
			return LeaderboardMedalType.None;
		}
	}
}
