using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard
{
	// Token: 0x02000604 RID: 1540
	public class TeamArenaTeamLeaderboardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x0000F5C9 File Offset: 0x0000D7C9
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		public void SetViewModels(List<ITeamArenaLeaderboardViewModel> viewModels)
		{
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x0000F5CE File Offset: 0x0000D7CE
		public override void Initialize()
		{
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x0002961C File Offset: 0x0002781C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x00029634 File Offset: 0x00027834
		public override Vector3 GetElementSizeByIndex(int index)
		{
			return default(Vector3);
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x0000F5D0 File Offset: 0x0000D7D0
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x0000F5D3 File Offset: 0x0000D7D3
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x0000F5D5 File Offset: 0x0000D7D5
		public override void UpdateView(BasicView view, object viewModel)
		{
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x0000F5D7 File Offset: 0x0000D7D7
		public override void Reverse()
		{
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x0000F5D9 File Offset: 0x0000D7D9
		private int GetViewIdByIndex(int index)
		{
			return 0;
		}

		// Token: 0x04001A27 RID: 6695
		[SerializeField]
		private TeamArenaTeamViewFactory _factory;

		// Token: 0x04001A28 RID: 6696
		private List<ITeamArenaLeaderboardViewModel> _viewModels;
	}
}
