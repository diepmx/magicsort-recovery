using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B4 RID: 1204
	public class WheelOfFortuneProgressBarStageView : MonoBehaviour
	{
		// Token: 0x0600226A RID: 8810 RVA: 0x0000BB1F File Offset: 0x00009D1F
		public void Initialize(WheelOfFortuneViewModel viewModel, WheelOfFortuneStageViewModel stageViewModel, WheelOfFortuneUserType userType, int taskAmount)
		{
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x0000BB21 File Offset: 0x00009D21
		public void UpdateView(WheelOfFortuneViewModel viewModel, WheelOfFortuneStageViewModel stageViewModel, WheelOfFortuneUserType userType, int taskAmount)
		{
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x0000BB23 File Offset: 0x00009D23
		private void SetTaskView(WheelOfFortuneUserType userType, int taskAmount)
		{
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x0000BB25 File Offset: 0x00009D25
		public Tween SetSpinButtonScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x0000BB28 File Offset: 0x00009D28
		public Tween SetLockScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x0000BB2B File Offset: 0x00009D2B
		private Tween SetTickScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x0000BB2E File Offset: 0x00009D2E
		public Tween SetTaskViewScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0000BB31 File Offset: 0x00009D31
		public Tween SetGlow(float duration = 0f)
		{
			return null;
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x0000BB34 File Offset: 0x00009D34
		private void OnSpinButtonClicked()
		{
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x0000BB36 File Offset: 0x00009D36
		public Tween PlayClaimedAnimation()
		{
			return null;
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x0000BB39 File Offset: 0x00009D39
		public Sequence PlayTaskRevealAnimation()
		{
			return null;
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x0000BB3C File Offset: 0x00009D3C
		public void SetSeparatorToGreen()
		{
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public void Dispose()
		{
		}

		// Token: 0x04001249 RID: 4681
		[SerializeField]
		private Transform _taskParentTransform;

		// Token: 0x0400124A RID: 4682
		[SerializeField]
		private Transform _taskWithLevelTransform;

		// Token: 0x0400124B RID: 4683
		[SerializeField]
		private Transform _taskWithAdTransform;

		// Token: 0x0400124C RID: 4684
		[SerializeField]
		private Transform _stageText;

		// Token: 0x0400124D RID: 4685
		[SerializeField]
		private TextMeshPro _levelTaskAmountText;

		// Token: 0x0400124E RID: 4686
		[SerializeField]
		private TextMeshPro _adTaskAmountText;

		// Token: 0x0400124F RID: 4687
		[SerializeField]
		private SpriteRenderer _separatorSpriteRenderer;

		// Token: 0x04001250 RID: 4688
		[SerializeField]
		private Button _spinButton;

		// Token: 0x04001251 RID: 4689
		[SerializeField]
		private Transform _tickTransform;

		// Token: 0x04001252 RID: 4690
		[SerializeField]
		private Transform _wheelGlow;

		// Token: 0x04001253 RID: 4691
		[SerializeField]
		private Transform _wheelFade;

		// Token: 0x04001254 RID: 4692
		[SerializeField]
		private Transform _lock;

		// Token: 0x04001255 RID: 4693
		[SerializeField]
		private Sprite _separatorGreen;

		// Token: 0x04001256 RID: 4694
		[SerializeField]
		private Sprite _separatorBlack;

		// Token: 0x04001257 RID: 4695
		private WheelOfFortuneStageViewModel _stageViewModel;

		// Token: 0x04001258 RID: 4696
		private WheelOfFortuneViewModel _viewModel;

		// Token: 0x04001259 RID: 4697
		private Sequence _claimSequence;

		// Token: 0x0400125A RID: 4698
		private Sequence _revealTaskSequence;
	}
}
