using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A03 RID: 2563
	public class FacebookSignInRewardView : MonoBehaviour
	{
		// Token: 0x0600567B RID: 22139 RVA: 0x0001C590 File Offset: 0x0001A790
		public void SetReward(RewardModel rewardModel)
		{
		}

		// Token: 0x0600567C RID: 22140 RVA: 0x0001C592 File Offset: 0x0001A792
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x0600567D RID: 22141 RVA: 0x0001C594 File Offset: 0x0001A794
		public void Dispose()
		{
		}

		// Token: 0x04003179 RID: 12665
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x0400317A RID: 12666
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400317B RID: 12667
		[SerializeField]
		private bool _setSortingOrder;

		// Token: 0x0400317C RID: 12668
		[SerializeField]
		private int _sortingOrder;

		// Token: 0x0400317D RID: 12669
		private CurrencyView _currentCurrencyView;
	}
}
