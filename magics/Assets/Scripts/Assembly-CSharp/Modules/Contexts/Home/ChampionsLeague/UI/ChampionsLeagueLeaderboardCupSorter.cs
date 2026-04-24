using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB7 RID: 2743
	public class ChampionsLeagueLeaderboardCupSorter : MonoBehaviour
	{
		// Token: 0x06005CFD RID: 23805 RVA: 0x0001E4BF File Offset: 0x0001C6BF
		[Button]
		public void Prepare(int elo)
		{
		}

		// Token: 0x06005CFE RID: 23806 RVA: 0x0001E4C1 File Offset: 0x0001C6C1
		private List<float> DistributePositions(float baseStep, int itemCount, int index, float multiplier)
		{
			return null;
		}

		// Token: 0x0400361C RID: 13852
		[SerializeField]
		private List<ChampionsLeagueLeaderboardCupView> _cupViews;

		// Token: 0x0400361D RID: 13853
		[SerializeField]
		private float _scaleMultiplier;

		// Token: 0x0400361E RID: 13854
		[SerializeField]
		private float _distance;

		// Token: 0x0400361F RID: 13855
		[SerializeField]
		private List<SpriteRenderer> _arrows;
	}
}
