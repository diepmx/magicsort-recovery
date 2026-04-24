using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AD4 RID: 2772
	public class ChampionsLeaguePromotionPopupArguments : PopUpArguments
	{
		// Token: 0x06005DAE RID: 23982 RVA: 0x0001E774 File Offset: 0x0001C974
		public ChampionsLeaguePromotionPopupArguments(PromotionInfo promotionInfo, int rank, string localizedLeagueName, int minRankToMoveUp)
		{
		}

		// Token: 0x040036A4 RID: 13988
		public readonly PromotionInfo PromotionInfo;

		// Token: 0x040036A5 RID: 13989
		public readonly int Rank;

		// Token: 0x040036A6 RID: 13990
		public string LocalizedLeagueName;

		// Token: 0x040036A7 RID: 13991
		public int MinRankToMoveUp;
	}
}
