using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards
{
	// Token: 0x020008A1 RID: 2209
	public class MagicStreakTournamentRewardsViewAdapter : ScrollViewAdapter
	{
		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06004766 RID: 18278 RVA: 0x000174A4 File Offset: 0x000156A4
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x000174A7 File Offset: 0x000156A7
		public override void Initialize()
		{
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x00029F4C File Offset: 0x0002814C
		public override Vector3 GetElementSize()
		{
			return default(Vector3);
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x000174A9 File Offset: 0x000156A9
		public override BasicView GetView(int index = -1)
		{
			return null;
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x000174AC File Offset: 0x000156AC
		public override void UpdateView(BasicView view, int index)
		{
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x000174AE File Offset: 0x000156AE
		public override void UpdateView(BasicView basicView, object viewModel)
		{
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x000174B0 File Offset: 0x000156B0
		public MagicStreakProgressbarRewardElementViewModel GetViewModelAt(int index)
		{
			return null;
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x000174B3 File Offset: 0x000156B3
		public override void Reverse()
		{
		}

		// Token: 0x040028ED RID: 10477
		[SerializeField]
		private MagicStreakTournamentRewardsFactory _factory;

		// Token: 0x040028EE RID: 10478
		private List<MagicStreakProgressbarRewardElementViewModel> _viewModels;
	}
}
