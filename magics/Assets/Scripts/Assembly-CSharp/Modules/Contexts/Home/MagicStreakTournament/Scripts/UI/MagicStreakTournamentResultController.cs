using System;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000899 RID: 2201
	public class MagicStreakTournamentResultController : MonoBehaviour
	{
		// Token: 0x06004736 RID: 18230 RVA: 0x000173BA File Offset: 0x000155BA
		public void Show()
		{
		}

		// Token: 0x06004737 RID: 18231 RVA: 0x000173BC File Offset: 0x000155BC
		public void Hide()
		{
		}

		// Token: 0x06004738 RID: 18232 RVA: 0x000173BE File Offset: 0x000155BE
		[Button]
		public void PlayRankUpAnimation(int currentRank, int lastRank, int currentHat, int lastHat)
		{
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x000173C0 File Offset: 0x000155C0
		public void Dispose()
		{
		}

		// Token: 0x040028C8 RID: 10440
		[SerializeField]
		private MagicStreakTournamentLeaderboardSwipeController _swipeController;

		// Token: 0x040028C9 RID: 10441
		[SerializeField]
		private MagicStreakTournamentResultView _resultView;
	}
}
