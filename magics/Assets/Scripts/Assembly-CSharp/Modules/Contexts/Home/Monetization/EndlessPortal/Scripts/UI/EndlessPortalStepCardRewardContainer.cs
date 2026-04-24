using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x0200080A RID: 2058
	public class EndlessPortalStepCardRewardContainer : MonoBehaviour
	{
		// Token: 0x0600420A RID: 16906 RVA: 0x00015C2E File Offset: 0x00013E2E
		private static bool IsChest(List<RewardModel> rewardModels)
		{
			return false;
		}

		// Token: 0x0600420B RID: 16907 RVA: 0x00015C31 File Offset: 0x00013E31
		public void Show(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x00015C33 File Offset: 0x00013E33
		public void Recycle()
		{
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x00015C35 File Offset: 0x00013E35
		private void RecycleCurrencyViews()
		{
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x00015C37 File Offset: 0x00013E37
		private void ShowTripleReward(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x00015C39 File Offset: 0x00013E39
		private void ShowDoubleReward(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x00015C3B File Offset: 0x00013E3B
		private void ShowSingleReward(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x00015C3D File Offset: 0x00013E3D
		private CurrencyView CreateCurrencyView(Transform rewardParent, RewardModel rewardModel)
		{
			return null;
		}

		// Token: 0x06004212 RID: 16914 RVA: 0x00015C40 File Offset: 0x00013E40
		private void ShowChest(RewardModel rewardModel)
		{
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x00015C42 File Offset: 0x00013E42
		private void HideChest()
		{
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x00015C44 File Offset: 0x00013E44
		public Sequence PlayRevealAnimations(List<RewardModel> rewardModels)
		{
			return null;
		}

		// Token: 0x040025AE RID: 9646
		[SerializeField]
		private ChestView _chestView;

		// Token: 0x040025AF RID: 9647
		[SerializeField]
		private Transform _singleRewardContainer;

		// Token: 0x040025B0 RID: 9648
		[SerializeField]
		private Transform _doubleRewardContainer1;

		// Token: 0x040025B1 RID: 9649
		[SerializeField]
		private Transform _doubleRewardContainer2;

		// Token: 0x040025B2 RID: 9650
		[SerializeField]
		private Transform _tripleRewardContainer1;

		// Token: 0x040025B3 RID: 9651
		[SerializeField]
		private Transform _tripleRewardContainer2;

		// Token: 0x040025B4 RID: 9652
		[SerializeField]
		private Transform _tripleRewardContainer3;

		// Token: 0x040025B5 RID: 9653
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040025B6 RID: 9654
		[SerializeField]
		private RevealAnimationConfig _animationsConfig;

		// Token: 0x040025B7 RID: 9655
		private List<CurrencyView> _currencyViews;

		// Token: 0x040025B8 RID: 9656
		private Sequence _revealSequence;
	}
}
