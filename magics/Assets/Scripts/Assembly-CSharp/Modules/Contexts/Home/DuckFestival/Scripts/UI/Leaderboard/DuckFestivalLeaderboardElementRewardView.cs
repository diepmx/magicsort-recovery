using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard
{
	// Token: 0x02000A3E RID: 2622
	public class DuckFestivalLeaderboardElementRewardView : MonoBehaviour
	{
		// Token: 0x060058F4 RID: 22772 RVA: 0x0001D1E8 File Offset: 0x0001B3E8
		public void Show(RewardModel rewardModel)
		{
		}

		// Token: 0x060058F5 RID: 22773 RVA: 0x0001D1EA File Offset: 0x0001B3EA
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x060058F6 RID: 22774 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		public void Dispose()
		{
		}

		// Token: 0x04003318 RID: 13080
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x04003319 RID: 13081
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400331A RID: 13082
		private CurrencyView _currentCurrencyView;
	}
}
