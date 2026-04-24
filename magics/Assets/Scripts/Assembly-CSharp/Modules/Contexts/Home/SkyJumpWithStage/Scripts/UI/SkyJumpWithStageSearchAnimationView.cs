using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000697 RID: 1687
	public class SkyJumpWithStageSearchAnimationView : MonoBehaviour
	{
		// Token: 0x060033AA RID: 13226 RVA: 0x00011254 File Offset: 0x0000F454
		public Tween Initialize(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x00011257 File Offset: 0x0000F457
		private void DisableViews()
		{
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x00011259 File Offset: 0x0000F459
		private void RemoveExcessViewModels(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x0001125B File Offset: 0x0000F45B
		private void SetUserViewModels(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x0001125D File Offset: 0x0000F45D
		public Sequence PlaySearchCountText()
		{
			return null;
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x00011260 File Offset: 0x0000F460
		public Sequence SearchAnimation(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x00011263 File Offset: 0x0000F463
		private Sequence RevealTransformsSequence(List<SkyJumpWithStageLeaderboardPlayerViewModel> viewModels)
		{
			return null;
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x00011266 File Offset: 0x0000F466
		public void Dispose()
		{
		}

		// Token: 0x04001D17 RID: 7447
		[SerializeField]
		private List<SkyJumpWithStageUserView> _userViews;

		// Token: 0x04001D18 RID: 7448
		[SerializeField]
		private List<RevealAnimation> _userViewsRevealAnimations;

		// Token: 0x04001D19 RID: 7449
		[SerializeField]
		private SkyJumpWithStageAnimationConfig _animationConfig;

		// Token: 0x04001D1A RID: 7450
		[SerializeField]
		private TextMeshPro _userCountText;

		// Token: 0x04001D1B RID: 7451
		private Sequence _mainSequence;
	}
}
