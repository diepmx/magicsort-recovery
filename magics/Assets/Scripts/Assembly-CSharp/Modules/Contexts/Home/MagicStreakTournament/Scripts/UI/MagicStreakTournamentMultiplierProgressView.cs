using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000893 RID: 2195
	public class MagicStreakTournamentMultiplierProgressView : MonoBehaviour
	{
		// Token: 0x0600471D RID: 18205 RVA: 0x0001734D File Offset: 0x0001554D
		[Button]
		public void Test(int currentMultiplierIndex)
		{
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x0001734F File Offset: 0x0001554F
		public void Show(List<int> multipliers, int currentMultiplierIndex)
		{
		}

		// Token: 0x040028B0 RID: 10416
		[SerializeField]
		private List<MagicStreakMultiplierModel> _multiplierModels;
	}
}
