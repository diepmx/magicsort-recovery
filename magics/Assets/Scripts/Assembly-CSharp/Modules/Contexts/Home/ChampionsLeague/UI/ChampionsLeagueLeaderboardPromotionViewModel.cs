using System;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC4 RID: 2756
	public class ChampionsLeagueLeaderboardPromotionViewModel : IChampionsLeagueLeaderboardViewModel
	{
		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06005D5B RID: 23899 RVA: 0x0001E648 File Offset: 0x0001C848
		public bool IsPromotion { get; }

		// Token: 0x06005D5C RID: 23900 RVA: 0x0001E650 File Offset: 0x0001C850
		public ChampionsLeagueLeaderboardPromotionViewModel(bool isPromotion)
		{
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06005D5D RID: 23901 RVA: 0x0001E658 File Offset: 0x0001C858
		// (set) Token: 0x06005D5E RID: 23902 RVA: 0x0001E660 File Offset: 0x0001C860
		public bool IsMe { get; set; }

		// Token: 0x06005D5F RID: 23903 RVA: 0x0001E669 File Offset: 0x0001C869
		public void SetRank(int indexOf)
		{
		}
	}
}
