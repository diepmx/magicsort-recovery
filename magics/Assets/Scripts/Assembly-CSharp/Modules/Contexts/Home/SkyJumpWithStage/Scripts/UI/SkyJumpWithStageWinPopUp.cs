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

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x020006A0 RID: 1696
	public class SkyJumpWithStageWinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003416 RID: 13334 RVA: 0x000113A8 File Offset: 0x0000F5A8
		private void OnDestroy()
		{
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x000113AA File Offset: 0x0000F5AA
		private void SetActiveAll(bool active)
		{
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x000113AC File Offset: 0x0000F5AC
		private void PlayAnimationsWithInterval()
		{
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000113AE File Offset: 0x0000F5AE
		private void SubscribeButton()
		{
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000113B0 File Offset: 0x0000F5B0
		private void UnsubscribeButton()
		{
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000113B2 File Offset: 0x0000F5B2
		private void ClosePopup()
		{
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x000113B6 File Offset: 0x0000F5B6
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x000113B9 File Offset: 0x0000F5B9
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x000113BC File Offset: 0x0000F5BC
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001D64 RID: 7524
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04001D65 RID: 7525
		[SerializeField]
		private CoinTextRevealAnimation _coinTextRevealAnimation;

		// Token: 0x04001D66 RID: 7526
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsBeforeSkyJumpWithStageUserViews;

		// Token: 0x04001D67 RID: 7527
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsAfterSkyJumpWithStageUserViews;

		// Token: 0x04001D68 RID: 7528
		[SerializeField]
		private List<RevealAnimation> _revealAnimationsSkyJumpWithStageUserViews;

		// Token: 0x04001D69 RID: 7529
		[SerializeField]
		private List<SkyJumpWithStageUserView> _SkyJumpWithStageUserViews;

		// Token: 0x04001D6A RID: 7530
		[SerializeField]
		private SkyJumpWithStageUserView _SkyJumpWithStageUserViewUser;

		// Token: 0x04001D6B RID: 7531
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04001D6C RID: 7532
		[SerializeField]
		private TextMeshPro _youAreSharingTheRewardsWithText;

		// Token: 0x04001D6D RID: 7533
		[SerializeField]
		private Transform[] _stagedChestTransforms;

		// Token: 0x04001D6E RID: 7534
		[SerializeField]
		private TextMeshPro[] _stagedChestRewardTexts;

		// Token: 0x04001D6F RID: 7535
		private SkyJumpWithStageService _service;

		// Token: 0x04001D70 RID: 7536
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001D71 RID: 7537
		private Sequence _sequence;

		// Token: 0x04001D72 RID: 7538
		private SkyJumpWithStageWinPopUpArguments _SkyJumpWithStageWinPopUpArguments;

		// Token: 0x04001D73 RID: 7539
		private const string sharing_text_localization_term = "SkyJumpWithStageWinPopupInfo";
	}
}
