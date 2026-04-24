using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC3 RID: 2755
	public class ChampionsLeagueLeaderboardPlayerViewModel : IChampionsLeagueLeaderboardViewModel
	{
		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06005D48 RID: 23880 RVA: 0x0001E5B1 File Offset: 0x0001C7B1
		// (set) Token: 0x06005D49 RID: 23881 RVA: 0x0001E5B9 File Offset: 0x0001C7B9
		public bool IsMe { get; set; }

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06005D4A RID: 23882 RVA: 0x0001E5C2 File Offset: 0x0001C7C2
		// (set) Token: 0x06005D4B RID: 23883 RVA: 0x0001E5CA File Offset: 0x0001C7CA
		public int Rank { get; private set; }

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06005D4C RID: 23884 RVA: 0x0001E5D3 File Offset: 0x0001C7D3
		// (set) Token: 0x06005D4D RID: 23885 RVA: 0x0001E5DB File Offset: 0x0001C7DB
		public string Name { get; private set; }

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06005D4E RID: 23886 RVA: 0x0001E5E4 File Offset: 0x0001C7E4
		// (set) Token: 0x06005D4F RID: 23887 RVA: 0x0001E5EC File Offset: 0x0001C7EC
		public int Score { get; private set; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06005D50 RID: 23888 RVA: 0x0001E5F5 File Offset: 0x0001C7F5
		// (set) Token: 0x06005D51 RID: 23889 RVA: 0x0001E5FD File Offset: 0x0001C7FD
		public RewardModel RewardModel { get; set; }

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06005D52 RID: 23890 RVA: 0x0001E606 File Offset: 0x0001C806
		public string UserId { get; }

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06005D53 RID: 23891 RVA: 0x0001E60E File Offset: 0x0001C80E
		public string PictureId { get; }

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06005D54 RID: 23892 RVA: 0x0001E616 File Offset: 0x0001C816
		public string TokenId { get; }

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06005D55 RID: 23893 RVA: 0x0001E61E File Offset: 0x0001C81E
		public string FrameId { get; }

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06005D56 RID: 23894 RVA: 0x0001E626 File Offset: 0x0001C826
		public string NameStyleId { get; }

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06005D57 RID: 23895 RVA: 0x0001E62E File Offset: 0x0001C82E
		public string TeamName { get; }

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06005D58 RID: 23896 RVA: 0x0001E636 File Offset: 0x0001C836
		public bool IsSelectable { get; }

		// Token: 0x06005D59 RID: 23897 RVA: 0x0001E63E File Offset: 0x0001C83E
		public ChampionsLeagueLeaderboardPlayerViewModel(string name, int rank, bool isMe, int score, RewardModel rewardModel, string userId, string pictureId, string tokenId, string frameId, string nameStyleId, string teamName, bool isSelectable)
		{
		}

		// Token: 0x06005D5A RID: 23898 RVA: 0x0001E646 File Offset: 0x0001C846
		public void SetRank(int rank)
		{
		}
	}
}
