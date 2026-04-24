using System;
using DG.Tweening;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000909 RID: 2313
	public class MagicPassVaultElementView : MagicPassElementView
	{
		// Token: 0x06004CCC RID: 19660 RVA: 0x00019089 File Offset: 0x00017289
		public void Initialize(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004CCD RID: 19661 RVA: 0x0001908B File Offset: 0x0001728B
		private void OnEnable()
		{
		}

		// Token: 0x06004CCE RID: 19662 RVA: 0x0001908D File Offset: 0x0001728D
		private void OnDisable()
		{
		}

		// Token: 0x06004CCF RID: 19663 RVA: 0x0001908F File Offset: 0x0001728F
		private void OnToolbarButtonClicked()
		{
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x0002A144 File Offset: 0x00028344
		private MagicPassVaultElementView.VaultState GetVaultState(MagicPassViewModel viewModel)
		{
			return MagicPassVaultElementView.VaultState.Locked;
		}

		// Token: 0x06004CD1 RID: 19665 RVA: 0x00019091 File Offset: 0x00017291
		public Tween UpdateFillAmountByCurrentStep()
		{
			return null;
		}

		// Token: 0x04002C3F RID: 11327
		[SerializeField]
		private MagicPassVaultProgressBarView _progressBarView;

		// Token: 0x04002C40 RID: 11328
		[SerializeField]
		private ToolbarButton _lockedIconToolbarButton;

		// Token: 0x04002C41 RID: 11329
		[SerializeField]
		private Transform _vaultLockedInfo;

		// Token: 0x04002C42 RID: 11330
		[SerializeField]
		private Transform _vaultInProgressInfo;

		// Token: 0x04002C43 RID: 11331
		[SerializeField]
		private Transform _vaultFullInfo;

		// Token: 0x04002C44 RID: 11332
		private MagicPassVaultElementView.VaultState _vaultState;

		// Token: 0x04002C45 RID: 11333
		private const string localization_activate_term = "MagicPassTooltipActivate";

		// Token: 0x02001082 RID: 4226
		private enum VaultState
		{
			// Token: 0x04004D6C RID: 19820
			Locked,
			// Token: 0x04004D6D RID: 19821
			InProgress,
			// Token: 0x04004D6E RID: 19822
			Full
		}
	}
}
