using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Contexts.Home.Profile.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B86 RID: 2950
	public class CollectionRewardAnimationService : MonoBehaviour, IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x060064DA RID: 25818 RVA: 0x00020BBD File Offset: 0x0001EDBD
		public void Initialize()
		{
		}

		// Token: 0x060064DB RID: 25819 RVA: 0x00020BBF File Offset: 0x0001EDBF
		public void Dispose()
		{
		}

		// Token: 0x060064DC RID: 25820 RVA: 0x00020BC1 File Offset: 0x0001EDC1
		public bool HasAnyCompletedThemeReward()
		{
			return false;
		}

		// Token: 0x060064DD RID: 25821 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		public List<RewardModel> GetCompletedThemeRewards()
		{
			return null;
		}

		// Token: 0x060064DE RID: 25822 RVA: 0x00020BC7 File Offset: 0x0001EDC7
		public Task ShowThemeCompletedSequence()
		{
			return null;
		}

		// Token: 0x060064DF RID: 25823 RVA: 0x00020BCA File Offset: 0x0001EDCA
		public bool HasCollectionCompletedReward()
		{
			return false;
		}

		// Token: 0x060064E0 RID: 25824 RVA: 0x00020BCD File Offset: 0x0001EDCD
		public List<RewardModel> GetCollectionCompletedRewardExceptToken()
		{
			return null;
		}

		// Token: 0x060064E1 RID: 25825 RVA: 0x00020BD0 File Offset: 0x0001EDD0
		public Task ShowCollectionCompletedSequence()
		{
			return null;
		}

		// Token: 0x060064E2 RID: 25826 RVA: 0x00020BD3 File Offset: 0x0001EDD3
		public Sequence PlayMoveRewardsToTargetAnimation(CurrencyView currencyView, RewardModel rewardModel)
		{
			return null;
		}

		// Token: 0x060064E3 RID: 25827 RVA: 0x00020BD6 File Offset: 0x0001EDD6
		private void SetFloatingCoinAmountText(int amount, Vector3 position)
		{
		}

		// Token: 0x060064E4 RID: 25828 RVA: 0x00020BD8 File Offset: 0x0001EDD8
		private Tween CoinAmountMoveUp()
		{
			return null;
		}

		// Token: 0x060064E5 RID: 25829 RVA: 0x00020BDB File Offset: 0x0001EDDB
		private Tween ScaleCoinAmountText()
		{
			return null;
		}

		// Token: 0x060064E6 RID: 25830 RVA: 0x00020BDE File Offset: 0x0001EDDE
		private List<CurrencyView> GetCoinCurrencyViews(int coinRewardAmount)
		{
			return null;
		}

		// Token: 0x060064E7 RID: 25831 RVA: 0x00020BE1 File Offset: 0x0001EDE1
		private int MapRewardToViewCount(int rewardCount, int minReward, int maxReward, int minViewCount, int maxViewCount)
		{
			return 0;
		}

		// Token: 0x060064E8 RID: 25832 RVA: 0x00020BE4 File Offset: 0x0001EDE4
		private void SetCoinSortOrders(List<CurrencyView> coinCurrencyViews, int sortOrder)
		{
		}

		// Token: 0x060064E9 RID: 25833 RVA: 0x00020BE6 File Offset: 0x0001EDE6
		private void SetCoinPositions(List<CurrencyView> coinCurrencyViews, Vector3 startPosition)
		{
		}

		// Token: 0x060064EA RID: 25834 RVA: 0x00020BE8 File Offset: 0x0001EDE8
		private Tween FadeCoinAmountText(float alpha, float duration)
		{
			return null;
		}

		// Token: 0x060064EB RID: 25835 RVA: 0x00020BEB File Offset: 0x0001EDEB
		private void OnCurrencyDisplayerActiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064EC RID: 25836 RVA: 0x00020BED File Offset: 0x0001EDED
		private void OnCurrencyDisplayerDeactiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064ED RID: 25837 RVA: 0x00020BEF File Offset: 0x0001EDEF
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003ACC RID: 15052
		[SerializeField]
		private TextMeshPro _coinAmountText;

		// Token: 0x04003ACD RID: 15053
		[SerializeField]
		private BulkRewardAnimationConfig _animationConfig;

		// Token: 0x04003ACE RID: 15054
		[SerializeField]
		private CurrencyViewFactory _defaultCurrencyViewFactory;

		// Token: 0x04003ACF RID: 15055
		private Dictionary<CurrencyType, CurrencyRewardTarget> _currencyRewardTargets;

		// Token: 0x04003AD0 RID: 15056
		private CollectionService _collectionService;

		// Token: 0x04003AD1 RID: 15057
		private InventoryService _inventoryService;

		// Token: 0x04003AD2 RID: 15058
		private ProfileSpriteService _profileSpriteService;

		// Token: 0x04003AD3 RID: 15059
		private IPopUpService _popUpService;

		// Token: 0x04003AD4 RID: 15060
		private int _playingAnimationCount;
	}
}
