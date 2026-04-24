using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B87 RID: 2951
	public class OrderedRewardAnimationService : IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x060064F0 RID: 25840 RVA: 0x00020BFC File Offset: 0x0001EDFC
		public OrderedRewardAnimationService(CurrencyViewFactory currencyViewFactory, InventoryService inventoryService, CurrencyAnimationConfig currencyAnimationConfig)
		{
		}

		// Token: 0x060064F1 RID: 25841 RVA: 0x00020C04 File Offset: 0x0001EE04
		public void Initialize()
		{
		}

		// Token: 0x060064F2 RID: 25842 RVA: 0x00020C06 File Offset: 0x0001EE06
		public CurrencyRewardTarget GetCurrencyRewardTarget(CurrencyType currencyType)
		{
			return null;
		}

		// Token: 0x060064F3 RID: 25843 RVA: 0x00020C09 File Offset: 0x0001EE09
		public void OnCurrencyDisplayerActiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064F4 RID: 25844 RVA: 0x00020C0B File Offset: 0x0001EE0B
		public void OnCurrencyDisplayerDeactiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064F5 RID: 25845 RVA: 0x00020C0D File Offset: 0x0001EE0D
		public Task PlayRewardAnimationAndEarnOnAnimationCompleteAsync(RewardModel rewardModel, Vector3? initialPosition = null)
		{
			return null;
		}

		// Token: 0x060064F6 RID: 25846 RVA: 0x00020C10 File Offset: 0x0001EE10
		public Tween PlayRewardAnimationAndEarnOnAnimationComplete(RewardModel rewardModel, Vector3? initialPosition = null)
		{
			return null;
		}

		// Token: 0x060064F7 RID: 25847 RVA: 0x00020C13 File Offset: 0x0001EE13
		private void GiveAmountRewards(RewardModel rewardModel, CurrencyType currencyType, Sequence sequence, Vector3? initialPosition = null)
		{
		}

		// Token: 0x060064F8 RID: 25848 RVA: 0x00020C15 File Offset: 0x0001EE15
		private List<int> GetRewardsAmountsForBoosters(int amount)
		{
			return null;
		}

		// Token: 0x060064F9 RID: 25849 RVA: 0x00020C18 File Offset: 0x0001EE18
		private void GiveDurationRewards(RewardModel rewardModel, CurrencyType currencyType, Sequence sequence, Vector3? initialPosition = null)
		{
		}

		// Token: 0x060064FA RID: 25850 RVA: 0x00020C1A File Offset: 0x0001EE1A
		private List<int> GetRewardsAmountsForCoins(int amount)
		{
			return null;
		}

		// Token: 0x060064FB RID: 25851 RVA: 0x00020C1D File Offset: 0x0001EE1D
		public void Dispose()
		{
		}

		// Token: 0x060064FC RID: 25852 RVA: 0x00020C1F File Offset: 0x0001EE1F
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x060064FD RID: 25853 RVA: 0x00020C22 File Offset: 0x0001EE22
		public void Reset()
		{
		}

		// Token: 0x04003AD5 RID: 15061
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04003AD6 RID: 15062
		private InventoryService _inventoryService;

		// Token: 0x04003AD7 RID: 15063
		private Dictionary<CurrencyType, CurrencyRewardTarget> _currencyRewardTargets;

		// Token: 0x04003AD8 RID: 15064
		private CurrencyAnimationConfig _currencyAnimationConfig;

		// Token: 0x04003AD9 RID: 15065
		private bool _isAnimationPlaying;
	}
}
