using System;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC7 RID: 2759
	public class ChampionsLeagueLeaderboardPromotionElementView : ChampionsLeagueLeaderboardElementView
	{
		// Token: 0x06005D67 RID: 23911 RVA: 0x0001E68E File Offset: 0x0001C88E
		public override void Initialize()
		{
		}

		// Token: 0x06005D68 RID: 23912 RVA: 0x0001E690 File Offset: 0x0001C890
		public override void SetModel(IChampionsLeagueLeaderboardViewModel championsLeagueLeaderboardViewModel)
		{
		}

		// Token: 0x04003667 RID: 13927
		[SerializeField]
		private GameObject _promotionParent;

		// Token: 0x04003668 RID: 13928
		[SerializeField]
		private GameObject _demotionParent;
	}
}
