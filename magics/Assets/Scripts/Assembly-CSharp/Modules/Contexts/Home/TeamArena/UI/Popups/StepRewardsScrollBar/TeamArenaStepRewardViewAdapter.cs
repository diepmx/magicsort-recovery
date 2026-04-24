using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.StepRewardsScrollBar
{
	// Token: 0x02000608 RID: 1544
	public class TeamArenaStepRewardViewAdapter : ScrollViewAdapter
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x0000F632 File Offset: 0x0000D832
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x0000F635 File Offset: 0x0000D835
		public void SetViewModels(List<TeamArenaStepRewardViewModel> viewModels)
		{
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x0000F637 File Offset: 0x0000D837
		public override void Initialize()
		{
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x0002967C File Offset: 0x0002787C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0000F639 File Offset: 0x0000D839
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x0000F63C File Offset: 0x0000D83C
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x0000F63E File Offset: 0x0000D83E
		public override void UpdateView(BasicView view, object viewModel)
		{
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x0000F640 File Offset: 0x0000D840
		public override void Reverse()
		{
		}

		// Token: 0x04001A48 RID: 6728
		[SerializeField]
		private TeamArenaStepRewardViewFactory _factory;

		// Token: 0x04001A49 RID: 6729
		private List<TeamArenaStepRewardViewModel> _viewModels;
	}
}
