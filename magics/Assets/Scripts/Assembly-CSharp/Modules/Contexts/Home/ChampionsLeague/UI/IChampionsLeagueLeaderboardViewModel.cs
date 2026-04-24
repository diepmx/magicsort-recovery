using System;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ACA RID: 2762
	public interface IChampionsLeagueLeaderboardViewModel
	{
		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06005D7B RID: 23931
		// (set) Token: 0x06005D7C RID: 23932
		bool IsMe { get; set; }

		// Token: 0x06005D7D RID: 23933
		void SetRank(int indexOf);
	}
}
