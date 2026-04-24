using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.PlayerLeaderboard
{
	// Token: 0x0200060E RID: 1550
	public class TeamArenaPlayerLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x0000F6AC File Offset: 0x0000D8AC
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x0000F6AF File Offset: 0x0000D8AF
		public void SetViewModels(List<ITeamArenaLeaderboardViewModel> viewModels)
		{
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x0000F6B1 File Offset: 0x0000D8B1
		public override void Initialize()
		{
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000296C4 File Offset: 0x000278C4
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000296DC File Offset: 0x000278DC
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x0000F6B3 File Offset: 0x0000D8B3
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x0000F6B6 File Offset: 0x0000D8B6
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x0000F6B8 File Offset: 0x0000D8B8
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x0000F6BA File Offset: 0x0000D8BA
		public override void Reverse()
		{
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x0000F6BC File Offset: 0x0000D8BC
		private int GetViewIdByIndex(int index)
		{
			return 0;
		}

		// Token: 0x04001A54 RID: 6740
		[SerializeField]
		private TeamArenaPlayerLeaderboardViewFactory _factory;

		// Token: 0x04001A55 RID: 6741
		private List<ITeamArenaLeaderboardViewModel> _viewModels;
	}
}
