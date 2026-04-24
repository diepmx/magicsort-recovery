using System;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000905 RID: 2309
	public class MagicPassRewardElementView : MagicPassElementView
	{
		// Token: 0x06004C95 RID: 19605 RVA: 0x00019000 File Offset: 0x00017200
		public void Initialize(MagicPassRewardElementViewModel viewModel)
		{
		}

		// Token: 0x06004C96 RID: 19606 RVA: 0x00019002 File Offset: 0x00017202
		private void InitializeStepView()
		{
		}

		// Token: 0x06004C97 RID: 19607 RVA: 0x00019004 File Offset: 0x00017204
		private void InitializeFreeReward()
		{
		}

		// Token: 0x06004C98 RID: 19608 RVA: 0x00019006 File Offset: 0x00017206
		private void InitializePaidReward()
		{
		}

		// Token: 0x06004C99 RID: 19609 RVA: 0x00019008 File Offset: 0x00017208
		private void InitializeFreeToolbarButton()
		{
		}

		// Token: 0x06004C9A RID: 19610 RVA: 0x0001900A File Offset: 0x0001720A
		private void InitializePaidToolbarButton()
		{
		}

		// Token: 0x06004C9B RID: 19611 RVA: 0x0001900C File Offset: 0x0001720C
		private void OnEnable()
		{
		}

		// Token: 0x06004C9C RID: 19612 RVA: 0x0001900E File Offset: 0x0001720E
		private void OnDisable()
		{
		}

		// Token: 0x06004C9D RID: 19613 RVA: 0x00019010 File Offset: 0x00017210
		private void OnFreeClaimButtonClicked()
		{
		}

		// Token: 0x06004C9E RID: 19614 RVA: 0x00019012 File Offset: 0x00017212
		private void OnPaidClaimButtonClicked()
		{
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x00019014 File Offset: 0x00017214
		private void OnPaidToolbarButtonClicked()
		{
		}

		// Token: 0x06004CA0 RID: 19616 RVA: 0x00019016 File Offset: 0x00017216
		private void PlayRevealAnimation(CurrencyView currencyView, RewardModel rewardModel)
		{
		}

		// Token: 0x06004CA1 RID: 19617 RVA: 0x00019018 File Offset: 0x00017218
		public Tween SetClaimButtonsScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x0001901B File Offset: 0x0001721B
		public void SetStepImage(bool isUnlocked)
		{
		}

		// Token: 0x06004CA3 RID: 19619 RVA: 0x0001901D File Offset: 0x0001721D
		private void OpenBuyPopUp()
		{
		}

		// Token: 0x06004CA4 RID: 19620 RVA: 0x0001901F File Offset: 0x0001721F
		public override void Recycle()
		{
		}

		// Token: 0x06004CA5 RID: 19621 RVA: 0x00019021 File Offset: 0x00017221
		public void UpdateIcon()
		{
		}

		// Token: 0x04002C0D RID: 11277
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04002C0E RID: 11278
		[SerializeField]
		private Transform _freeRewardParent;

		// Token: 0x04002C0F RID: 11279
		[SerializeField]
		private Transform _freeClaimedIcon;

		// Token: 0x04002C10 RID: 11280
		[SerializeField]
		private Transform _freeClaimButtonParent;

		// Token: 0x04002C11 RID: 11281
		[SerializeField]
		private Transform _paidRewardParent;

		// Token: 0x04002C12 RID: 11282
		[SerializeField]
		private Transform _paidClaimedIcon;

		// Token: 0x04002C13 RID: 11283
		[SerializeField]
		private Transform _paidClaimButtonParent;

		// Token: 0x04002C14 RID: 11284
		[SerializeField]
		private Transform _paidLockedIcon;

		// Token: 0x04002C15 RID: 11285
		[SerializeField]
		private Transform _separator;

		// Token: 0x04002C16 RID: 11286
		[SerializeField]
		private Transform _unlockedStepImage;

		// Token: 0x04002C17 RID: 11287
		[SerializeField]
		private Transform _lockedStepImage;

		// Token: 0x04002C18 RID: 11288
		[SerializeField]
		private Transform _initialStepImage;

		// Token: 0x04002C19 RID: 11289
		[SerializeField]
		private Button _freeClaimButton;

		// Token: 0x04002C1A RID: 11290
		[SerializeField]
		private Button _paidClaimButton;

		// Token: 0x04002C1B RID: 11291
		[SerializeField]
		private ToolbarButton _freeToolbarButton;

		// Token: 0x04002C1C RID: 11292
		[SerializeField]
		private ToolbarButton _paidToolbarButton;

		// Token: 0x04002C1D RID: 11293
		[SerializeField]
		private TextMeshPro _unlockedStepText;

		// Token: 0x04002C1E RID: 11294
		[SerializeField]
		private TextMeshPro _lockedStepText;

		// Token: 0x04002C1F RID: 11295
		private CurrencyView _freeRewardCurrencyView;

		// Token: 0x04002C20 RID: 11296
		private CurrencyView _paidRewardCurrencyView;

		// Token: 0x04002C21 RID: 11297
		private ChestView _freeChestView;

		// Token: 0x04002C22 RID: 11298
		private ChestView _paidChestView;

		// Token: 0x04002C23 RID: 11299
		private MagicPassRewardElementViewModel _viewModel;

		// Token: 0x04002C24 RID: 11300
		private const string localization_collected_term = "MagicPassTooltipAlreadyCollected";

		// Token: 0x04002C25 RID: 11301
		private const string localization_collect_more_term = "MagicPassTooltipCollectMore";

		// Token: 0x04002C26 RID: 11302
		private const string localization_collect_more_paid_term = "MagicPassTooltipCollectMorePaid";

		// Token: 0x04002C27 RID: 11303
		private const string localization_activate_term = "MagicPassTooltipActivate";
	}
}
