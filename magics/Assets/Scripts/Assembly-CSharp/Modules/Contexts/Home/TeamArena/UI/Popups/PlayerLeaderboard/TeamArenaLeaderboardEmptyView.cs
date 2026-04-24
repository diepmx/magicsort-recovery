using System;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard
{
	// Token: 0x0200060B RID: 1547
	public class TeamArenaLeaderboardEmptyView : TeamArenaLeaderboardViewBase
	{
		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x00029694 File Offset: 0x00027894
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002E91 RID: 11921 RVA: 0x0000F666 File Offset: 0x0000D866
		// (set) Token: 0x06002E92 RID: 11922 RVA: 0x0000F66E File Offset: 0x0000D86E
		public override int Id { get; set; }

		// Token: 0x06002E93 RID: 11923 RVA: 0x0000F677 File Offset: 0x0000D877
		public override void Initialize()
		{
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x0000F679 File Offset: 0x0000D879
		public override void SetViewModel(ITeamArenaLeaderboardViewModel viewModel)
		{
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x0000F67B File Offset: 0x0000D87B
		public override void Recycle()
		{
		}

		// Token: 0x04001A50 RID: 6736
		[SerializeField]
		private BasicUIElement _basicUIElement;
	}
}
