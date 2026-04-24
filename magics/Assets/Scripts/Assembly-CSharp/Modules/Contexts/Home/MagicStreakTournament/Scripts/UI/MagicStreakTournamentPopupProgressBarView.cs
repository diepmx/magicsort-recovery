using System;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000898 RID: 2200
	public class MagicStreakTournamentPopupProgressBarView : MonoBehaviour
	{
		// Token: 0x0600472D RID: 18221 RVA: 0x000173A2 File Offset: 0x000155A2
		private void Awake()
		{
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x000173A4 File Offset: 0x000155A4
		public void Dispose()
		{
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x000173A6 File Offset: 0x000155A6
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x000173A8 File Offset: 0x000155A8
		public void Show(RewardModel rewardModel, int currentHat, int maxHat)
		{
		}

		// Token: 0x06004731 RID: 18225 RVA: 0x000173AA File Offset: 0x000155AA
		private void ShowInProgress()
		{
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x000173AC File Offset: 0x000155AC
		private void ShowCompleted()
		{
		}

		// Token: 0x06004733 RID: 18227 RVA: 0x000173AE File Offset: 0x000155AE
		[Button]
		private void FillProgressBar(int currentHat, int maxHat)
		{
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x000173B0 File Offset: 0x000155B0
		private void ShowReward(RewardModel rewardModel)
		{
		}

		// Token: 0x040028C0 RID: 10432
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040028C1 RID: 10433
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x040028C2 RID: 10434
		[SerializeField]
		private SpriteRenderer _progressBar;

		// Token: 0x040028C3 RID: 10435
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x040028C4 RID: 10436
		[SerializeField]
		private GameObject _completedTick;

		// Token: 0x040028C5 RID: 10437
		[SerializeField]
		private float _minFillRatio;

		// Token: 0x040028C6 RID: 10438
		private CurrencyView _currentCurrencyView;

		// Token: 0x040028C7 RID: 10439
		private Vector2 _progressBarSize;
	}
}
