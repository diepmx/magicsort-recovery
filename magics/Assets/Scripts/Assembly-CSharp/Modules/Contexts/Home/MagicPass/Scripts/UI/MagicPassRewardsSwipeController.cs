using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000906 RID: 2310
	public class MagicPassRewardsSwipeController : MonoBehaviour, IDisposable
	{
		// Token: 0x06004CA8 RID: 19624 RVA: 0x0001902D File Offset: 0x0001722D
		public void Initialize(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x0001902F File Offset: 0x0001722F
		private void InitializeScrollBar()
		{
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x00019031 File Offset: 0x00017231
		private void InitializeSeparatorView()
		{
		}

		// Token: 0x06004CAB RID: 19627 RVA: 0x00019033 File Offset: 0x00017233
		private void InitializeVerticalProgressBarView()
		{
		}

		// Token: 0x06004CAC RID: 19628 RVA: 0x00019035 File Offset: 0x00017235
		public Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x06004CAD RID: 19629 RVA: 0x00019038 File Offset: 0x00017238
		public Tween PlayInitialProgressAnimation()
		{
			return null;
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x0001903B File Offset: 0x0001723B
		private void ShowClaimButtons(int startIndex, int endIndex)
		{
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x0001903D File Offset: 0x0001723D
		private Tween UpdateStepIcons(int startIndex, int endIndex, float duration)
		{
			return null;
		}

		// Token: 0x06004CB0 RID: 19632 RVA: 0x00019040 File Offset: 0x00017240
		public void UpdateViewModel(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004CB1 RID: 19633 RVA: 0x00019042 File Offset: 0x00017242
		public void Dispose()
		{
		}

		// Token: 0x04002C28 RID: 11304
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002C29 RID: 11305
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002C2A RID: 11306
		[SerializeField]
		private MagicPassRewardsViewAdapter _viewAdapter;

		// Token: 0x04002C2B RID: 11307
		[SerializeField]
		private MagicPassVerticalProgressBarView _verticalProgressBarView;

		// Token: 0x04002C2C RID: 11308
		[SerializeField]
		private MagicPassStepSeparatorView _stepSeparatorView;

		// Token: 0x04002C2D RID: 11309
		[SerializeField]
		private MagicPassAnimationConfig _animationConfig;

		// Token: 0x04002C2E RID: 11310
		private MagicPassViewModel _viewModel;
	}
}
