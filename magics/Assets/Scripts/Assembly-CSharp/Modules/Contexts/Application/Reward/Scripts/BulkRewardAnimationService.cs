using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B84 RID: 2948
	public class BulkRewardAnimationService : MonoBehaviour, IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x0600649F RID: 25759 RVA: 0x00020B25 File Offset: 0x0001ED25
		public void Initialize()
		{
		}

		// Token: 0x060064A0 RID: 25760 RVA: 0x00020B27 File Offset: 0x0001ED27
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x060064A1 RID: 25761 RVA: 0x00020B29 File Offset: 0x0001ED29
		private void CacheLayoutPositions()
		{
		}

		// Token: 0x060064A2 RID: 25762 RVA: 0x00020B2B File Offset: 0x0001ED2B
		public void OnCurrencyDisplayerActiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064A3 RID: 25763 RVA: 0x00020B2D File Offset: 0x0001ED2D
		public void OnCurrencyDisplayerDeactiveSignal(CurrencyType currencyType, CurrencyRewardTarget currencyRewardTarget)
		{
		}

		// Token: 0x060064A4 RID: 25764 RVA: 0x00020B2F File Offset: 0x0001ED2F
		public Task ShowRewards(List<RewardModel> rewards, CurrencyEarnReason currencyEarnReason)
		{
			return null;
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x00020B32 File Offset: 0x0001ED32
		private void SetTextAccordingToCurrencyEarnReason(CurrencyEarnReason currencyEarnReason)
		{
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x00020B34 File Offset: 0x0001ED34
		private void TryInstantiateContinueButton()
		{
		}

		// Token: 0x060064A7 RID: 25767 RVA: 0x00020B36 File Offset: 0x0001ED36
		private void TryInstantiateClaimCardsButton()
		{
		}

		// Token: 0x060064A8 RID: 25768 RVA: 0x00020B38 File Offset: 0x0001ED38
		private void TryInstantiateSkipButton()
		{
		}

		// Token: 0x060064A9 RID: 25769 RVA: 0x00020B3A File Offset: 0x0001ED3A
		private void ShowRewardsAnimations(CurrencyEarnReason currencyEarnReason)
		{
		}

		// Token: 0x060064AA RID: 25770 RVA: 0x00020B3C File Offset: 0x0001ED3C
		private Tween SetTextAndPlayTextSequence(CurrencyEarnReason currencyEarnReason)
		{
			return null;
		}

		// Token: 0x060064AB RID: 25771 RVA: 0x00020B3F File Offset: 0x0001ED3F
		private void OnClaimMoveCurrencies()
		{
		}

		// Token: 0x060064AC RID: 25772 RVA: 0x00020B41 File Offset: 0x0001ED41
		private Sequence RevealRewards()
		{
			return null;
		}

		// Token: 0x060064AD RID: 25773 RVA: 0x00020B44 File Offset: 0x0001ED44
		private Sequence GatherRewards()
		{
			return null;
		}

		// Token: 0x060064AE RID: 25774 RVA: 0x00020B47 File Offset: 0x0001ED47
		private void ResetCurrencyTextScales()
		{
		}

		// Token: 0x060064AF RID: 25775 RVA: 0x00020B49 File Offset: 0x0001ED49
		private void SetFloatingCoinAmountText(int amount, Vector3 position)
		{
		}

		// Token: 0x060064B0 RID: 25776 RVA: 0x00020B4B File Offset: 0x0001ED4B
		public int MapRewardToViewCount(int rewardCount, int minReward, int maxReward, int minViewCount, int maxViewCount)
		{
			return 0;
		}

		// Token: 0x060064B1 RID: 25777 RVA: 0x00020B4E File Offset: 0x0001ED4E
		private List<CurrencyView> GetCoinCurrencyViews(int coinRewardAmount)
		{
			return null;
		}

		// Token: 0x060064B2 RID: 25778 RVA: 0x00020B51 File Offset: 0x0001ED51
		private List<int> GetRewardsAmountsForCoins(int amount)
		{
			return null;
		}

		// Token: 0x060064B3 RID: 25779 RVA: 0x00020B54 File Offset: 0x0001ED54
		private void SetCoinSortOrders(List<CurrencyView> coinCurrencyViews, int sortOrder)
		{
		}

		// Token: 0x060064B4 RID: 25780 RVA: 0x00020B56 File Offset: 0x0001ED56
		private void SetCoinPositions(List<CurrencyView> coinCurrencyViews, Vector3 startPosition)
		{
		}

		// Token: 0x060064B5 RID: 25781 RVA: 0x00020B58 File Offset: 0x0001ED58
		private void SetRewardAmountsText()
		{
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x00020B5A File Offset: 0x0001ED5A
		private void SetRewardPositions()
		{
		}

		// Token: 0x060064B7 RID: 25783 RVA: 0x00020B5C File Offset: 0x0001ED5C
		private void SetDynamicRewardPositions()
		{
		}

		// Token: 0x060064B8 RID: 25784 RVA: 0x00020B5E File Offset: 0x0001ED5E
		private Vector3[] GetDynamicRewardPositions(int count, float maxWidth = 6f, float maxHeight = 6f)
		{
			return null;
		}

		// Token: 0x060064B9 RID: 25785 RVA: 0x00020B61 File Offset: 0x0001ED61
		private void GetCurrencyViews()
		{
		}

		// Token: 0x060064BA RID: 25786 RVA: 0x00020B63 File Offset: 0x0001ED63
		private Tween BottomTextScaleIn()
		{
			return null;
		}

		// Token: 0x060064BB RID: 25787 RVA: 0x00020B66 File Offset: 0x0001ED66
		private Tween BottomTextScaleOut()
		{
			return null;
		}

		// Token: 0x060064BC RID: 25788 RVA: 0x00020B69 File Offset: 0x0001ED69
		private Tween FadeInBackground()
		{
			return null;
		}

		// Token: 0x060064BD RID: 25789 RVA: 0x00020B6C File Offset: 0x0001ED6C
		private Tween FadeOutBackground()
		{
			return null;
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x00020B6F File Offset: 0x0001ED6F
		private List<RewardModel> GetRandomRewards()
		{
			return null;
		}

		// Token: 0x060064BF RID: 25791 RVA: 0x00020B72 File Offset: 0x0001ED72
		private void StopAllParticles()
		{
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x00020B74 File Offset: 0x0001ED74
		private Tween ScaleCoinAmountText()
		{
			return null;
		}

		// Token: 0x060064C1 RID: 25793 RVA: 0x00020B77 File Offset: 0x0001ED77
		private Tween FadeCoinAmountText(float alpha, float duration)
		{
			return null;
		}

		// Token: 0x060064C2 RID: 25794 RVA: 0x00020B7A File Offset: 0x0001ED7A
		private Tween CoinAmountMoveUp()
		{
			return null;
		}

		// Token: 0x060064C3 RID: 25795 RVA: 0x00020B7D File Offset: 0x0001ED7D
		private void UpdateOpenedCardPacks(CurrencyEarnReason currencyEarnReason)
		{
		}

		// Token: 0x060064C4 RID: 25796 RVA: 0x00020B7F File Offset: 0x0001ED7F
		private void StartCollectionPackOpeningSequence()
		{
		}

		// Token: 0x060064C5 RID: 25797 RVA: 0x00020B81 File Offset: 0x0001ED81
		private Tween PlayActiveCardPackOpenSequence()
		{
			return null;
		}

		// Token: 0x060064C6 RID: 25798 RVA: 0x00020B84 File Offset: 0x0001ED84
		private List<CurrencyView> GetCurrencyViewsToScaleOut()
		{
			return null;
		}

		// Token: 0x060064C7 RID: 25799 RVA: 0x00020B87 File Offset: 0x0001ED87
		private void OnClaimCardsButtonDown()
		{
		}

		// Token: 0x060064C8 RID: 25800 RVA: 0x00020B89 File Offset: 0x0001ED89
		private void OnSkipButtonDown()
		{
		}

		// Token: 0x060064C9 RID: 25801 RVA: 0x00020B8B File Offset: 0x0001ED8B
		private void ResetCurrencyParents()
		{
		}

		// Token: 0x060064CA RID: 25802 RVA: 0x00020B8D File Offset: 0x0001ED8D
		public void Dispose()
		{
		}

		// Token: 0x060064CB RID: 25803 RVA: 0x00020B8F File Offset: 0x0001ED8F
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003AAD RID: 15021
		[SerializeField]
		private SpriteRenderer _backGround;

		// Token: 0x04003AAE RID: 15022
		[SerializeField]
		private TextMeshPro _bottomText;

		// Token: 0x04003AAF RID: 15023
		[SerializeField]
		private TextMeshPro _coinAmountText;

		// Token: 0x04003AB0 RID: 15024
		[SerializeField]
		private List<Transform> _layoutTransformParents;

		// Token: 0x04003AB1 RID: 15025
		[SerializeField]
		private CurrencyViewFactory _bulkRewardCurrencyViewFactory;

		// Token: 0x04003AB2 RID: 15026
		[SerializeField]
		private CurrencyViewFactory _defaultCurrencyViewFactory;

		// Token: 0x04003AB3 RID: 15027
		[SerializeField]
		private BulkRewardAnimationConfig _animationConfig;

		// Token: 0x04003AB4 RID: 15028
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04003AB5 RID: 15029
		[SerializeField]
		private Transform _duplicatedStarsMoveTransform;

		// Token: 0x04003AB6 RID: 15030
		[SerializeField]
		private CollectionAnimationConfig _collectionAnimationConfig;

		// Token: 0x04003AB7 RID: 15031
		private Dictionary<int, List<Transform>> _layoutTransforms;

		// Token: 0x04003AB8 RID: 15032
		private InventoryService _inventoryService;

		// Token: 0x04003AB9 RID: 15033
		private Dictionary<CurrencyType, CurrencyRewardTarget> _currencyRewardTargets;

		// Token: 0x04003ABA RID: 15034
		private List<RewardModel> _rewardModels;

		// Token: 0x04003ABB RID: 15035
		private readonly List<CurrencyView> _usingCurrencyViews;

		// Token: 0x04003ABC RID: 15036
		private TaskCompletionSource<bool> _claimCompletionSource;

		// Token: 0x04003ABD RID: 15037
		private Sequence _revealSequence;

		// Token: 0x04003ABE RID: 15038
		private Sequence _gatherSequence;

		// Token: 0x04003ABF RID: 15039
		private Sequence _collectionPackSequence;

		// Token: 0x04003AC0 RID: 15040
		private Sequence _instantlyOpenCardPackSequence;

		// Token: 0x04003AC1 RID: 15041
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04003AC2 RID: 15042
		[SerializeField]
		private Button _continueButtonPrefab;

		// Token: 0x04003AC3 RID: 15043
		[SerializeField]
		private ParticleSystem _instantlyOpenCardPackParticles;

		// Token: 0x04003AC4 RID: 15044
		private CollectionService _collectionService;

		// Token: 0x04003AC5 RID: 15045
		private List<(OpenedCardPackData openedCardPack, CurrencyView view)> _openedCardPacks;

		// Token: 0x04003AC6 RID: 15046
		private int _activeCardPackIndex;

		// Token: 0x04003AC7 RID: 15047
		private bool _isPopUpOpen;

		// Token: 0x04003AC8 RID: 15048
		private Button _claimCardsButton;

		// Token: 0x04003AC9 RID: 15049
		private Button _skipButton;

		// Token: 0x04003ACA RID: 15050
		private Transform _dynamicLayoutParent;
	}
}
