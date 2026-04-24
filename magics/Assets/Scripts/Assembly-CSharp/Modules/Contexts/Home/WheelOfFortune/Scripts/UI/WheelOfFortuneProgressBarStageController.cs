using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B3 RID: 1203
	public class WheelOfFortuneProgressBarStageController : MonoBehaviour
	{
		// Token: 0x06002260 RID: 8800 RVA: 0x0000BB02 File Offset: 0x00009D02
		public void Initialize(WheelOfFortuneViewModel viewModel, WheelOfFortuneStageViewModel stageViewModel, int taskAmount, WheelOfFortuneUserType userType)
		{
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0000BB04 File Offset: 0x00009D04
		private void ResetViews()
		{
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x0000BB06 File Offset: 0x00009D06
		public Sequence PlayClaimableAnimation()
		{
			return null;
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0000BB09 File Offset: 0x00009D09
		public void UpdateStages(WheelOfFortuneViewModel viewModel, WheelOfFortuneStageViewModel stageViewModel, int taskAmount, WheelOfFortuneUserType userType)
		{
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x0000BB0B File Offset: 0x00009D0B
		public Sequence PlayTaskRevealAnimation()
		{
			return null;
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x0000BB0E File Offset: 0x00009D0E
		public Tween PlayClaimedAnimation()
		{
			return null;
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0000BB11 File Offset: 0x00009D11
		public void SetSeparatorGreen()
		{
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0000BB13 File Offset: 0x00009D13
		public void Dispose()
		{
		}

		// Token: 0x04001241 RID: 4673
		[SerializeField]
		private WheelOfFortuneProgressBarStageView _lockedStageView;

		// Token: 0x04001242 RID: 4674
		[SerializeField]
		private WheelOfFortuneProgressBarStageView _claimableStageView;

		// Token: 0x04001243 RID: 4675
		[SerializeField]
		private WheelOfFortuneProgressBarStageView _claimedStageView;

		// Token: 0x04001244 RID: 4676
		private WheelOfFortuneProgressBarStageView _activeStageView;

		// Token: 0x04001245 RID: 4677
		private WheelOfFortuneStageViewModel _stageViewModel;

		// Token: 0x04001246 RID: 4678
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x04001247 RID: 4679
		private WheelOfFortuneUserType _userType;

		// Token: 0x04001248 RID: 4680
		private int _taskAmount;
	}
}
