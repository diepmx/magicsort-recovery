using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C3 RID: 2243
	public class MagicStreakGaeController : MonoBehaviour, IService, IInitializable, IDisposable
	{
		// Token: 0x0600494F RID: 18767 RVA: 0x00017FAD File Offset: 0x000161AD
		private void Awake()
		{
		}

		// Token: 0x06004950 RID: 18768 RVA: 0x00017FAF File Offset: 0x000161AF
		public void Initialize()
		{
		}

		// Token: 0x06004951 RID: 18769 RVA: 0x00017FB1 File Offset: 0x000161B1
		public void Dispose()
		{
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x00017FB3 File Offset: 0x000161B3
		public void DisposeAnimations()
		{
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x00017FB5 File Offset: 0x000161B5
		public void UpdateView()
		{
		}

		// Token: 0x06004954 RID: 18772 RVA: 0x00017FB7 File Offset: 0x000161B7
		private void OpenMagicStreakGaePopup()
		{
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x00017FB9 File Offset: 0x000161B9
		private void SetMultiplierViewModel(MagicStreakGaeProgressViewModel viewModel, List<int> multipliers, bool isAllClaimedAndNoAnimation)
		{
		}

		// Token: 0x06004956 RID: 18774 RVA: 0x00017FBB File Offset: 0x000161BB
		public Tween PlayHatMultiplyAnimation(int streakMultiplier, int defaultKeyCount, List<int> multipliers)
		{
			return null;
		}

		// Token: 0x06004957 RID: 18775 RVA: 0x00017FBE File Offset: 0x000161BE
		public void HideOnLastStepRewardComplete()
		{
		}

		// Token: 0x06004958 RID: 18776 RVA: 0x00017FC0 File Offset: 0x000161C0
		public Tween PlayStepIncreaseAnimation(List<MagicStreakGaeStepViewModel> animationSteps, bool isAllStepsClaimed)
		{
			return null;
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x00017FC3 File Offset: 0x000161C3
		public Sequence PlayMultiplierChange(bool isAllStepsClaimed)
		{
			return null;
		}

		// Token: 0x04002A1F RID: 10783
		[SerializeField]
		private MagicStreakGaeKeyAnimationView _magicStreakGaeKeyAnimationView;

		// Token: 0x04002A20 RID: 10784
		[SerializeField]
		private MagicStreakGaeProgressBarView _progressBarView;

		// Token: 0x04002A21 RID: 10785
		[SerializeField]
		private MagicStreakGaeMultiplierBarView _multiplierView;

		// Token: 0x04002A22 RID: 10786
		[SerializeField]
		private Button _popupButton;

		// Token: 0x04002A23 RID: 10787
		[SerializeField]
		private Button _multiplierButton;

		// Token: 0x04002A24 RID: 10788
		[SerializeField]
		private MagicStreakGaeTimer _magicStreakGaeTimer;

		// Token: 0x04002A25 RID: 10789
		[SerializeField]
		private Transform _progressBarContainer;

		// Token: 0x04002A26 RID: 10790
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04002A27 RID: 10791
		private MagicStreakGaeService _magicStreakGaeService;

		// Token: 0x04002A28 RID: 10792
		private bool _isMultiplierOpen;

		// Token: 0x04002A29 RID: 10793
		[SerializeField]
		private int _initialSortingOrder;

		// Token: 0x04002A2A RID: 10794
		[SerializeField]
		private int _frontSortingOrder;

		// Token: 0x04002A2B RID: 10795
		private MagicStreakGaeViewCache _viewCache;
	}
}
