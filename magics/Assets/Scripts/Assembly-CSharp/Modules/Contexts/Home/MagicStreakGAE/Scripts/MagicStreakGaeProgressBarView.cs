using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D1 RID: 2257
	public class MagicStreakGaeProgressBarView : MonoBehaviour
	{
		// Token: 0x06004A39 RID: 19001 RVA: 0x00018538 File Offset: 0x00016738
		private void Awake()
		{
		}

		// Token: 0x06004A3A RID: 19002 RVA: 0x0001853A File Offset: 0x0001673A
		public void DisposeAnimations()
		{
		}

		// Token: 0x06004A3B RID: 19003 RVA: 0x0001853C File Offset: 0x0001673C
		public void SetViewModel(MagicStreakGaeStepViewModel viewModel, bool isAllStepsClaimed)
		{
		}

		// Token: 0x06004A3C RID: 19004 RVA: 0x0001853E File Offset: 0x0001673E
		public Tween PlayStepIncreaseAnimation(List<MagicStreakGaeStepViewModel> animationSteps, bool isAllStepsClaimed)
		{
			return null;
		}

		// Token: 0x06004A3D RID: 19005 RVA: 0x00018541 File Offset: 0x00016741
		private Sequence PlayFloatingCurrencyView(RewardModel rewardModel)
		{
			return null;
		}

		// Token: 0x06004A3E RID: 19006 RVA: 0x00018544 File Offset: 0x00016744
		private Tween SampleScale(Transform target, bool inScale)
		{
			return null;
		}

		// Token: 0x06004A3F RID: 19007 RVA: 0x00018547 File Offset: 0x00016747
		private void PlayStepCompleteParticle()
		{
		}

		// Token: 0x06004A40 RID: 19008 RVA: 0x00018549 File Offset: 0x00016749
		private Tween PlayProgressBarTextIncrease(int current, int target, int max, AnimationCurve curve, float duration)
		{
			return null;
		}

		// Token: 0x06004A41 RID: 19009 RVA: 0x0001854C File Offset: 0x0001674C
		[Button]
		private Tween PlayProgressBarFillAmount(int target, int max, AnimationCurve curve, float duration)
		{
			return null;
		}

		// Token: 0x06004A42 RID: 19010 RVA: 0x0001854F File Offset: 0x0001674F
		[Button]
		private void SetProgressBarFillAmount(int current, int max)
		{
		}

		// Token: 0x06004A43 RID: 19011 RVA: 0x00018551 File Offset: 0x00016751
		private CurrencyView SetAndGetCurrencyView(MagicStreakGaeStepViewModel stepViewModel, bool withAnimation)
		{
			return null;
		}

		// Token: 0x06004A44 RID: 19012 RVA: 0x00018554 File Offset: 0x00016754
		public void ReturnCurrencyViews()
		{
		}

		// Token: 0x04002AA7 RID: 10919
		[SerializeField]
		private MagicStreakGaeAnimationConfig _animationConfig;

		// Token: 0x04002AA8 RID: 10920
		[SerializeField]
		private CurrencyViewFactory _magicStreakGaeCurrencyViewFactory;

		// Token: 0x04002AA9 RID: 10921
		[SerializeField]
		private CurrencyViewFactory _defaultCurrencyViewFactory;

		// Token: 0x04002AAA RID: 10922
		[SerializeField]
		private CurrencyViewFactory _outlineCurrencyViewFactory;

		// Token: 0x04002AAB RID: 10923
		[SerializeField]
		private TextMeshPro _currentProgressText;

		// Token: 0x04002AAC RID: 10924
		[SerializeField]
		private Transform _rewardPosition;

		// Token: 0x04002AAD RID: 10925
		[SerializeField]
		private Transform _currencyViewTargetPosition;

		// Token: 0x04002AAE RID: 10926
		[SerializeField]
		private Transform _currencyViewScaleParent;

		// Token: 0x04002AAF RID: 10927
		[SerializeField]
		private SpriteRenderer _progressBar;

		// Token: 0x04002AB0 RID: 10928
		[SerializeField]
		private ParticleSystem _stepCompleteParticle;

		// Token: 0x04002AB1 RID: 10929
		[SerializeField]
		private ParticleSystem _currencyOnPlaceParticle;

		// Token: 0x04002AB2 RID: 10930
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04002AB3 RID: 10931
		[SerializeField]
		private GameObject _allStepsClaimedGameObject;

		// Token: 0x04002AB4 RID: 10932
		[SerializeField]
		private Vector3 _collectionPackCustomPosition;

		// Token: 0x04002AB5 RID: 10933
		private const string _allStepsCompletedLocalizationKey = "PurchaseResultPopupSuccessTitle";

		// Token: 0x04002AB6 RID: 10934
		private readonly List<CurrencyView> _usingCurrencyViews;

		// Token: 0x04002AB7 RID: 10935
		private Sequence _rewardSequence;

		// Token: 0x04002AB8 RID: 10936
		private CurrencyView _activeCurrencyView;

		// Token: 0x04002AB9 RID: 10937
		private CurrencyView _soloCurrencyView;

		// Token: 0x04002ABA RID: 10938
		private RewardModel _soloCurrencyRewardModel;

		// Token: 0x04002ABB RID: 10939
		private InventoryService _inventoryService;

		// Token: 0x04002ABC RID: 10940
		private Sequence _stepIncreaseSequence;
	}
}
