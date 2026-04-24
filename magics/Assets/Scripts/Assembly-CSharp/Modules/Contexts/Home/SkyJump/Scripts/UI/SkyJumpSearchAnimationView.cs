using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006CE RID: 1742
	public class SkyJumpSearchAnimationView : MonoBehaviour
	{
		// Token: 0x06003684 RID: 13956 RVA: 0x000122B9 File Offset: 0x000104B9
		public Tween Initialize(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x000122BC File Offset: 0x000104BC
		private void DisableViews()
		{
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x000122BE File Offset: 0x000104BE
		private void RemoveExcessViewModels(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x000122C0 File Offset: 0x000104C0
		private void SetUserViewModels(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x000122C2 File Offset: 0x000104C2
		public Sequence PlaySearchCountText()
		{
			return null;
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x000122C5 File Offset: 0x000104C5
		public Sequence SearchAnimation(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x000122C8 File Offset: 0x000104C8
		private Sequence RevealTransformsSequence(List<SkyJumpLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x000122CB File Offset: 0x000104CB
		public void Dispose()
		{
		}

		// Token: 0x04001E8F RID: 7823
		[SerializeField]
		private List<SkyJumpUserView> _userViews;

		// Token: 0x04001E90 RID: 7824
		[SerializeField]
		private List<RevealAnimation> _userViewsRevealAnimations;

		// Token: 0x04001E91 RID: 7825
		[SerializeField]
		private SkyJumpAnimationConfig _animationConfig;

		// Token: 0x04001E92 RID: 7826
		[SerializeField]
		private TextMeshPro _userCountText;

		// Token: 0x04001E93 RID: 7827
		private Sequence _mainSequence;
	}
}
