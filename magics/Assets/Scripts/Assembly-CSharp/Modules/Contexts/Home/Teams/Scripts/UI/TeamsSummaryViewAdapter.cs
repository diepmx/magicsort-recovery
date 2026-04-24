using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000584 RID: 1412
	public class TeamsSummaryViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0000E38C File Offset: 0x0000C58C
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x0000E38F File Offset: 0x0000C58F
		public override void Initialize()
		{
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x0000E391 File Offset: 0x0000C591
		public void SetViewModels(List<TeamViewModel> viewModels)
		{
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x0002946C File Offset: 0x0002766C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x0000E393 File Offset: 0x0000C593
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x0000E396 File Offset: 0x0000C596
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0000E398 File Offset: 0x0000C598
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0000E39A File Offset: 0x0000C59A
		public override void Reverse()
		{
		}

		// Token: 0x0400174C RID: 5964
		[SerializeField]
		private TeamSummaryViewFactory _factory;

		// Token: 0x0400174D RID: 5965
		private List<TeamViewModel> _viewModels;
	}
}
