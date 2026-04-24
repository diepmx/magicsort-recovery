using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard
{
	// Token: 0x0200060D RID: 1549
	public abstract class TeamArenaLeaderboardViewBase : BasicView
	{
		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002E9E RID: 11934
		public abstract Vector3 Size { get; }

		// Token: 0x06002E9F RID: 11935
		public abstract void SetViewModel(ITeamArenaLeaderboardViewModel viewModel);
	}
}
