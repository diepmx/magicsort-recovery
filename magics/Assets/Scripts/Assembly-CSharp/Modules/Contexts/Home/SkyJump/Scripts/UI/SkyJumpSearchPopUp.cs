using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006CF RID: 1743
	public class SkyJumpSearchPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600368D RID: 13965 RVA: 0x000122D5 File Offset: 0x000104D5
		private void SubscribeButton()
		{
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x000122D7 File Offset: 0x000104D7
		private void UnsubscribeButton()
		{
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x000122D9 File Offset: 0x000104D9
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x000122DC File Offset: 0x000104DC
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x000122DE File Offset: 0x000104DE
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x000122E0 File Offset: 0x000104E0
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x000122E2 File Offset: 0x000104E2
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x000122E4 File Offset: 0x000104E4
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x000122E7 File Offset: 0x000104E7
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001E94 RID: 7828
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04001E95 RID: 7829
		[SerializeField]
		private RevealAnimation _continueButtonRevealAnimation;

		// Token: 0x04001E96 RID: 7830
		[SerializeField]
		private SkyJumpSearchAnimationView _animationView;

		// Token: 0x04001E97 RID: 7831
		[SerializeField]
		private List<RevealAnimation> _revealAnimations;

		// Token: 0x04001E98 RID: 7832
		[SerializeField]
		private SkyJumpUserView _skyJumpUserView;

		// Token: 0x04001E99 RID: 7833
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001E9A RID: 7834
		private Sequence _sequence;
	}
}
