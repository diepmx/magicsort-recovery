using System;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard
{
	// Token: 0x0200060C RID: 1548
	public class TeamArenaLeaderboardNoContributionView : TeamArenaLeaderboardViewBase
	{
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000296AC File Offset: 0x000278AC
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x0000F685 File Offset: 0x0000D885
		// (set) Token: 0x06002E99 RID: 11929 RVA: 0x0000F68D File Offset: 0x0000D88D
		public override int Id { get; set; }

		// Token: 0x06002E9A RID: 11930 RVA: 0x0000F696 File Offset: 0x0000D896
		public override void SetViewModel(ITeamArenaLeaderboardViewModel viewModel)
		{
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0000F698 File Offset: 0x0000D898
		public override void Initialize()
		{
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x0000F69A File Offset: 0x0000D89A
		public override void Recycle()
		{
		}

		// Token: 0x04001A52 RID: 6738
		[SerializeField]
		private BasicUIElement _uiElement;
	}
}
