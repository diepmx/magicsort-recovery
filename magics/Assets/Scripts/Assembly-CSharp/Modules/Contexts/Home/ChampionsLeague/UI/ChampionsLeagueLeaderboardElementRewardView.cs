using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ABB RID: 2747
	public class ChampionsLeagueLeaderboardElementRewardView : MonoBehaviour
	{
		// Token: 0x06005D1B RID: 23835 RVA: 0x0001E51B File Offset: 0x0001C71B
		public void Show(RewardModel rewardModel)
		{
		}

		// Token: 0x06005D1C RID: 23836 RVA: 0x0001E51D File Offset: 0x0001C71D
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x06005D1D RID: 23837 RVA: 0x0001E51F File Offset: 0x0001C71F
		public void Dispose()
		{
		}

		// Token: 0x04003632 RID: 13874
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x04003633 RID: 13875
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04003634 RID: 13876
		private CurrencyView _currentCurrencyView;
	}
}
