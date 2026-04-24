using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x0200079C RID: 1948
	public class TreasureDrillController : MonoBehaviour
	{
		// Token: 0x06003DFD RID: 15869 RVA: 0x000146FF File Offset: 0x000128FF
		public void Initialize()
		{
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x00014701 File Offset: 0x00012901
		public void Dispose()
		{
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x00014703 File Offset: 0x00012903
		private void OnClaimStep()
		{
		}

		// Token: 0x06003E00 RID: 15872 RVA: 0x00014705 File Offset: 0x00012905
		private void OnUnlocked()
		{
		}

		// Token: 0x06003E01 RID: 15873 RVA: 0x00014707 File Offset: 0x00012907
		private void OnProgressbarAnimation()
		{
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x00014709 File Offset: 0x00012909
		private void UpdatePurchasePanelView(bool isPurchased)
		{
		}

		// Token: 0x06003E03 RID: 15875 RVA: 0x0001470B File Offset: 0x0001290B
		private Tween ClosePrePurchaseRibbon()
		{
			return null;
		}

		// Token: 0x06003E04 RID: 15876 RVA: 0x0001470E File Offset: 0x0001290E
		[Button]
		public void PlayUnlockedAnimation(bool isSuccess)
		{
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x00014710 File Offset: 0x00012910
		public void PlayClaimAnimation(int index)
		{
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x00014712 File Offset: 0x00012912
		private void PlayProgressAnimation()
		{
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x00014714 File Offset: 0x00012914
		private Sequence PlayProgressBarAnimation()
		{
			return null;
		}

		// Token: 0x06003E08 RID: 15880 RVA: 0x00014717 File Offset: 0x00012917
		private Sequence PlayProgressBarAndTaskCompleteTaskIfNeeded(TreasureDrillStepElementView stepView, float progressBarAnimationDuration)
		{
			return null;
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x0001471A File Offset: 0x0001291A
		[Button]
		private Sequence PlayDrillProgressAnimation()
		{
			return null;
		}

		// Token: 0x04002354 RID: 9044
		[SerializeField]
		private TreasureDrillScrollController _drillScrollController;

		// Token: 0x04002355 RID: 9045
		[SerializeField]
		private TreasureDrillProgressView _treasureDrillProgressView;

		// Token: 0x04002356 RID: 9046
		[SerializeField]
		private TreasureDrillAnimationConfig _animationConfig;

		// Token: 0x04002357 RID: 9047
		[SerializeField]
		private Transform _ribbonPrePurchase;

		// Token: 0x04002358 RID: 9048
		[SerializeField]
		private Transform _ribbonPostPurchase;

		// Token: 0x04002359 RID: 9049
		private TreasureDrillViewModel _viewModel;

		// Token: 0x0400235A RID: 9050
		private Sequence _unlockAnimationSequence;

		// Token: 0x0400235B RID: 9051
		private Sequence _progressAnimationSequence;

		// Token: 0x0400235C RID: 9052
		private List<Sequence> _claimAnimationSequences;

		// Token: 0x0400235D RID: 9053
		private TreasureDrillService _service;
	}
}
