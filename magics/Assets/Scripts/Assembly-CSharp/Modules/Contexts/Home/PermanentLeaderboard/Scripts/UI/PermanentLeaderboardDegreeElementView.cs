using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075D RID: 1885
	public class PermanentLeaderboardDegreeElementView : MonoBehaviour
	{
		// Token: 0x06003B58 RID: 15192 RVA: 0x0001390F File Offset: 0x00011B0F
		public void SetModel(PermanentLeaderboardPlayerViewModel model)
		{
		}

		// Token: 0x04002215 RID: 8725
		[SerializeField]
		private LeaderboardElementNameView _name;

		// Token: 0x04002216 RID: 8726
		[SerializeField]
		private ProfileImageView _profileImageView;
	}
}
