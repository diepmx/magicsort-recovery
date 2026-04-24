using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.UI.Chest.Scripts;
using Modules.Infrastructure.Common.Scripts.DoTweenHelper;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x0200096F RID: 2415
	public class JourneyRewardElementView : JourneyElementView
	{
		// Token: 0x0600506D RID: 20589 RVA: 0x0001A2DF File Offset: 0x000184DF
		public override void Initialize()
		{
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x0001A2E1 File Offset: 0x000184E1
		public override void SetModel(IJourneyItemViewModel journeyItemViewModel)
		{
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x0001A2E3 File Offset: 0x000184E3
		private void SetModelInternal(RewardViewModel journeyItemViewModel)
		{
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x0001A2E5 File Offset: 0x000184E5
		public void SetUnclaimed()
		{
		}

		// Token: 0x06005071 RID: 20593 RVA: 0x0001A2E7 File Offset: 0x000184E7
		private void PrepareRewards(RewardViewModel journeyItemViewModel)
		{
		}

		// Token: 0x06005072 RID: 20594 RVA: 0x0001A2E9 File Offset: 0x000184E9
		private List<Transform> GetProperHolderForRewards(int rewardCount)
		{
			return null;
		}

		// Token: 0x06005073 RID: 20595 RVA: 0x0001A2EC File Offset: 0x000184EC
		public override void Recycle()
		{
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x0001A2EE File Offset: 0x000184EE
		private void SetClaimedState(bool isClaimed)
		{
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x0001A2F0 File Offset: 0x000184F0
		[Button]
		public Tween PlayClaimAnimations()
		{
			return null;
		}

		// Token: 0x06005076 RID: 20598 RVA: 0x0001A2F3 File Offset: 0x000184F3
		private void RecycleCurrencyViews()
		{
		}

		// Token: 0x04002E57 RID: 11863
		[SerializeField]
		private List<RewardCountPositionSettings> _rewardHolderPositions;

		// Token: 0x04002E58 RID: 11864
		[SerializeField]
		private TextMeshPro _levelText;

		// Token: 0x04002E59 RID: 11865
		[SerializeField]
		private SpriteRenderer _claimedSpriteRenderer;

		// Token: 0x04002E5A RID: 11866
		[SerializeField]
		private SpriteRenderer _claimableSpriteRenderer;

		// Token: 0x04002E5B RID: 11867
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04002E5C RID: 11868
		[SerializeField]
		private Transform _revealAnimationParent;

		// Token: 0x04002E5D RID: 11869
		[SerializeField]
		private Transform _maskTransform;

		// Token: 0x04002E5E RID: 11870
		[SerializeField]
		private RevealAnimationView _revealAnimationView;

		// Token: 0x04002E5F RID: 11871
		private List<CurrencyView> _currencyViews;

		// Token: 0x04002E60 RID: 11872
		private RewardViewModel _rewardViewModel;

		// Token: 0x04002E61 RID: 11873
		[SerializeField]
		[Header("RewardView")]
		private Vector3Options _rewardViewStartScaleOptions;

		// Token: 0x04002E62 RID: 11874
		[SerializeField]
		private Vector3Options _rewardViewLandScaleOptions;

		// Token: 0x04002E63 RID: 11875
		[SerializeField]
		private PunchOptions _rewardViewLandPunchOptions;

		// Token: 0x04002E64 RID: 11876
		[Header("Checkmark")]
		[SerializeField]
		private Vector3Options _checkmarkStartScaleOptions;

		// Token: 0x04002E65 RID: 11877
		[Header("Mask")]
		[SerializeField]
		private FloatOptions _maskMoveYOptions;

		// Token: 0x04002E66 RID: 11878
		[SerializeField]
		private FloatOptions _maskScaleYOptions;
	}
}
