using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Popups.TeamLeaderboard
{
	// Token: 0x02000603 RID: 1539
	public class TeamArenaLeaderboardRewardView : MonoBehaviour
	{
		// Token: 0x06002E5D RID: 11869 RVA: 0x0000F5BB File Offset: 0x0000D7BB
		public void SetReward(RewardModel rewardModel)
		{
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x0000F5BD File Offset: 0x0000D7BD
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x0000F5BF File Offset: 0x0000D7BF
		public void Dispose()
		{
		}

		// Token: 0x04001A22 RID: 6690
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x04001A23 RID: 6691
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04001A24 RID: 6692
		[SerializeField]
		private bool _setSortingOrder;

		// Token: 0x04001A25 RID: 6693
		[SerializeField]
		private int _sortingOrder;

		// Token: 0x04001A26 RID: 6694
		private CurrencyView _currentCurrencyView;
	}
}
