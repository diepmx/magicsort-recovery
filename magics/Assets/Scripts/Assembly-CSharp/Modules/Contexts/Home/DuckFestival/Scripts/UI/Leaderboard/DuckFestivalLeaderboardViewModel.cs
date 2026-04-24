using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A44 RID: 2628
	public class DuckFestivalLeaderboardViewModel
	{
		// Token: 0x06005920 RID: 22816 RVA: 0x0001D272 File Offset: 0x0001B472
		public DuckFestivalLeaderboardViewModel(string name, int rank, bool isMe, int score, RewardModel rewardModel, string userId, string pictureId, string tokenId, string teamName, bool isClickable, string frameId, string nameStyleId, string ımageUrl)
		{
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06005921 RID: 22817 RVA: 0x0001D27A File Offset: 0x0001B47A
		// (set) Token: 0x06005922 RID: 22818 RVA: 0x0001D282 File Offset: 0x0001B482
		public int Rank { get; set; }

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06005923 RID: 22819 RVA: 0x0001D28B File Offset: 0x0001B48B
		// (set) Token: 0x06005924 RID: 22820 RVA: 0x0001D293 File Offset: 0x0001B493
		public bool IsMe { get; set; }

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06005925 RID: 22821 RVA: 0x0001D29C File Offset: 0x0001B49C
		// (set) Token: 0x06005926 RID: 22822 RVA: 0x0001D2A4 File Offset: 0x0001B4A4
		public string TeamName { get; set; }

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06005927 RID: 22823 RVA: 0x0001D2AD File Offset: 0x0001B4AD
		// (set) Token: 0x06005928 RID: 22824 RVA: 0x0001D2B5 File Offset: 0x0001B4B5
		public string TokenId { get; set; }

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06005929 RID: 22825 RVA: 0x0001D2BE File Offset: 0x0001B4BE
		// (set) Token: 0x0600592A RID: 22826 RVA: 0x0001D2C6 File Offset: 0x0001B4C6
		public int Score { get; set; }

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x0600592B RID: 22827 RVA: 0x0001D2CF File Offset: 0x0001B4CF
		// (set) Token: 0x0600592C RID: 22828 RVA: 0x0001D2D7 File Offset: 0x0001B4D7
		public RewardModel RewardModel { get; set; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x0600592D RID: 22829 RVA: 0x0001D2E0 File Offset: 0x0001B4E0
		// (set) Token: 0x0600592E RID: 22830 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		public string Name { get; set; }

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x0600592F RID: 22831 RVA: 0x0001D2F1 File Offset: 0x0001B4F1
		// (set) Token: 0x06005930 RID: 22832 RVA: 0x0001D2F9 File Offset: 0x0001B4F9
		public string UserId { get; set; }

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06005931 RID: 22833 RVA: 0x0001D302 File Offset: 0x0001B502
		// (set) Token: 0x06005932 RID: 22834 RVA: 0x0001D30A File Offset: 0x0001B50A
		public string PictureId { get; set; }

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x0001D313 File Offset: 0x0001B513
		// (set) Token: 0x06005934 RID: 22836 RVA: 0x0001D31B File Offset: 0x0001B51B
		public bool IsClickable { get; set; }

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06005935 RID: 22837 RVA: 0x0001D324 File Offset: 0x0001B524
		// (set) Token: 0x06005936 RID: 22838 RVA: 0x0001D32C File Offset: 0x0001B52C
		public string FrameId { get; set; }

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06005937 RID: 22839 RVA: 0x0001D335 File Offset: 0x0001B535
		// (set) Token: 0x06005938 RID: 22840 RVA: 0x0001D33D File Offset: 0x0001B53D
		public string NameStyleId { get; set; }

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x0001D346 File Offset: 0x0001B546
		// (set) Token: 0x0600593A RID: 22842 RVA: 0x0001D34E File Offset: 0x0001B54E
		public string ImageUrl { get; set; }

		// Token: 0x0600593B RID: 22843 RVA: 0x0001D357 File Offset: 0x0001B557
		public void SetRank(int rank)
		{
		}
	}
}
