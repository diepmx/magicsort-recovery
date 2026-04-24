using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ABF RID: 2751
	public class ChampionsLeagueLeaderboardHeroImageView : MonoBehaviour
	{
		// Token: 0x06005D2E RID: 23854 RVA: 0x0001E562 File Offset: 0x0001C762
		public void SetEloCup(int eloIndex)
		{
		}

		// Token: 0x0400363A RID: 13882
		[SerializeField]
		private List<Sprite> _cupSprites;

		// Token: 0x0400363B RID: 13883
		[SerializeField]
		private SpriteRenderer _cupRenderer;
	}
}
