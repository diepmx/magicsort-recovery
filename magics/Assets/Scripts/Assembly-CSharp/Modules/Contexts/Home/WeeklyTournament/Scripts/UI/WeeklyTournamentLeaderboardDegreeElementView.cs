using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts.UI
{
	// Token: 0x020004E2 RID: 1250
	public class WeeklyTournamentLeaderboardDegreeElementView : MonoBehaviour
	{
		// Token: 0x0600242A RID: 9258 RVA: 0x0000C2CF File Offset: 0x0000A4CF
		public void SetModel(WeeklyTournamentLeaderboardPlayerViewModel model)
		{
		}

		// Token: 0x04001361 RID: 4961
		[SerializeField]
		private LeaderboardElementNameView _name;

		// Token: 0x04001362 RID: 4962
		[SerializeField]
		private ProfileImageView _profileImageView;
	}
}
