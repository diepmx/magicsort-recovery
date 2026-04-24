using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x0200089A RID: 2202
	public class MagicStreakTournamentResultView : MonoBehaviour
	{
		// Token: 0x0600473B RID: 18235 RVA: 0x000173CA File Offset: 0x000155CA
		public void Dispose()
		{
		}

		// Token: 0x0600473C RID: 18236 RVA: 0x000173CC File Offset: 0x000155CC
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x000173CE File Offset: 0x000155CE
		public void Show(string rank, RewardModel rewardModel)
		{
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x000173D0 File Offset: 0x000155D0
		private void ShowReward(RewardModel rewardModel)
		{
		}

		// Token: 0x040028CA RID: 10442
		[SerializeField]
		private TextMeshPro _rankResultText;

		// Token: 0x040028CB RID: 10443
		[SerializeField]
		private GameObject _noRewardText;

		// Token: 0x040028CC RID: 10444
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x040028CD RID: 10445
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040028CE RID: 10446
		private CurrencyView _currentCurrencyView;
	}
}
