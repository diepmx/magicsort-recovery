using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards
{
	// Token: 0x02000A35 RID: 2613
	public class DuckFestivalRewardsViewAdapter : ScrollViewAdapter
	{
		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600589B RID: 22683 RVA: 0x0001D07C File Offset: 0x0001B27C
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600589C RID: 22684 RVA: 0x0001D07F File Offset: 0x0001B27F
		public override void Initialize()
		{
		}

		// Token: 0x0600589D RID: 22685 RVA: 0x0002A534 File Offset: 0x00028734
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x0600589E RID: 22686 RVA: 0x0001D081 File Offset: 0x0001B281
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x0600589F RID: 22687 RVA: 0x0001D084 File Offset: 0x0001B284
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x060058A0 RID: 22688 RVA: 0x0001D086 File Offset: 0x0001B286
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x060058A1 RID: 22689 RVA: 0x0001D088 File Offset: 0x0001B288
		public DuckFestivalProgressbarRewardElementViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x060058A2 RID: 22690 RVA: 0x0001D08B File Offset: 0x0001B28B
		public override void Reverse()
		{
		}

		// Token: 0x040032CE RID: 13006
		[SerializeField]
		private DuckFestivalTournamentRewardsFactory _factory;

		// Token: 0x040032CF RID: 13007
		private List<DuckFestivalProgressbarRewardElementViewModel> _viewModels;
	}
}
