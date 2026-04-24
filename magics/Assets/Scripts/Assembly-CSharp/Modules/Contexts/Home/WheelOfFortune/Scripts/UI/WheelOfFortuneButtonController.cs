using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004A8 RID: 1192
	public class WheelOfFortuneButtonController : MonoBehaviour
	{
		// Token: 0x060021F9 RID: 8697 RVA: 0x0000B959 File Offset: 0x00009B59
		public void Initialize(WheelOfFortuneViewModel viewModel, WheelOfFortuneStageViewModel stageViewModel)
		{
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x0000B95B File Offset: 0x00009B5B
		private void ResetViews()
		{
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0000B95D File Offset: 0x00009B5D
		public Sequence PlayClaimableAnimation()
		{
			return null;
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x0000B960 File Offset: 0x00009B60
		public Sequence PlayWatchButtonEnabledAnimation()
		{
			return null;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0000B963 File Offset: 0x00009B63
		private void OnSpinButtonClicked()
		{
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0000B965 File Offset: 0x00009B65
		public Sequence PlayClaimedAnimation()
		{
			return null;
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0000B968 File Offset: 0x00009B68
		private void OnWatchButtonClicked()
		{
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x0000B96A File Offset: 0x00009B6A
		private void OnLockedSpinButtonClicked()
		{
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0000B96C File Offset: 0x00009B6C
		private void OnLockedWatchButtonClicked()
		{
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0000B96E File Offset: 0x00009B6E
		private void OnClaimedButtonClicked()
		{
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0000B970 File Offset: 0x00009B70
		public void Dispose()
		{
		}

		// Token: 0x040011FF RID: 4607
		[SerializeField]
		private Button _spinButton;

		// Token: 0x04001200 RID: 4608
		[SerializeField]
		private Button _lockedSpinButton;

		// Token: 0x04001201 RID: 4609
		[SerializeField]
		private Button _claimedButton;

		// Token: 0x04001202 RID: 4610
		[SerializeField]
		private Button _watchButton;

		// Token: 0x04001203 RID: 4611
		[SerializeField]
		private Button _lockedWatchButton;

		// Token: 0x04001204 RID: 4612
		[SerializeField]
		private Transform _spinButtonContainer;

		// Token: 0x04001205 RID: 4613
		[SerializeField]
		private Transform _lockedSpinButtonContainer;

		// Token: 0x04001206 RID: 4614
		[SerializeField]
		private Transform _claimedButtonContainer;

		// Token: 0x04001207 RID: 4615
		[SerializeField]
		private Transform _watchButtonContainer;

		// Token: 0x04001208 RID: 4616
		[SerializeField]
		private Transform _lockedWatchButtonContainer;

		// Token: 0x04001209 RID: 4617
		private WheelOfFortuneUserType _userType;

		// Token: 0x0400120A RID: 4618
		private WheelOfFortuneStageViewModel _stageViewModel;

		// Token: 0x0400120B RID: 4619
		private WheelOfFortuneViewModel _viewModel;
	}
}
