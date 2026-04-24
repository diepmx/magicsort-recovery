using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D6 RID: 1750
	public class SkyJumpWinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060036EF RID: 14063 RVA: 0x00012405 File Offset: 0x00010605
		private void OnDestroy()
		{
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x00012407 File Offset: 0x00010607
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x00012409 File Offset: 0x00010609
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x0001240B File Offset: 0x0001060B
		private void SubscribeButton()
		{
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x0001240D File Offset: 0x0001060D
		private void UnsubscribeButton()
		{
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x0001240F File Offset: 0x0001060F
		private void ClosePopup()
		{
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x00012411 File Offset: 0x00010611
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x00012413 File Offset: 0x00010613
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x00012416 File Offset: 0x00010616
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x00012419 File Offset: 0x00010619
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001ED1 RID: 7889
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04001ED2 RID: 7890
		[SerializeField]
		private CoinTextRevealAnimation _coinTextRevealAnimation;

		// Token: 0x04001ED3 RID: 7891
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsBeforeSkyJumpUserViews;

		// Token: 0x04001ED4 RID: 7892
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsAfterSkyJumpUserViews;

		// Token: 0x04001ED5 RID: 7893
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsSkyJumpUserViews;

		// Token: 0x04001ED6 RID: 7894
		[SerializeField]
		private List<SkyJumpUserView> _skyJumpUserViews;

		// Token: 0x04001ED7 RID: 7895
		[SerializeField]
		private SkyJumpUserView _skyJumpUserViewUser;

		// Token: 0x04001ED8 RID: 7896
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001ED9 RID: 7897
		[SerializeField]
		private TextMeshPro _youAreSharingTheRewardsWithText;

		// Token: 0x04001EDA RID: 7898
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001EDB RID: 7899
		private Sequence _sequence;

		// Token: 0x04001EDC RID: 7900
		private SkyJumpWinPopUpArguments _skyJumpWinPopUpArguments;
	}
}
