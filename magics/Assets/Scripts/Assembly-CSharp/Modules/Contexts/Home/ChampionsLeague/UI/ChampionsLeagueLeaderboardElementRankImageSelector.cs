using System;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ABA RID: 2746
	[Serializable]
	public class ChampionsLeagueLeaderboardElementRankImageSelector
	{
		// Token: 0x06005D19 RID: 23833 RVA: 0x0001E511 File Offset: 0x0001C711
		public void Select(int rank, bool isMe)
		{
		}

		// Token: 0x0400362D RID: 13869
		public GameObject MyRankImage;

		// Token: 0x0400362E RID: 13870
		public GameObject OtherPlayerRankImage;

		// Token: 0x0400362F RID: 13871
		public GameObject FirstPlayerRankImage;

		// Token: 0x04003630 RID: 13872
		public GameObject SecondPlayerRankImage;

		// Token: 0x04003631 RID: 13873
		public GameObject ThirdPlayerRankImage;
	}
}
