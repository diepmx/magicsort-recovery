using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Difficulty;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts.UI;
using Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.StuckAreYouSurePopUpNs.Scripts
{
	// Token: 0x020002D9 RID: 729
	public class StuckAreYouSurePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x000051F9 File Offset: 0x000033F9
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x000051FB File Offset: 0x000033FB
		private void CacheValues()
		{
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000051FD File Offset: 0x000033FD
		private void ShowPlayOnOfferContainer()
		{
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000051FF File Offset: 0x000033FF
		private void ShowAreYouSureCatView()
		{
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00005201 File Offset: 0x00003401
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00005204 File Offset: 0x00003404
		private void ConfigureViewVisibilityBasedOnDifficulty(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00005206 File Offset: 0x00003406
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00005209 File Offset: 0x00003409
		public Task HideWithMoveDown()
		{
			return null;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0000520C File Offset: 0x0000340C
		public Task HideWithMoveUp()
		{
			return null;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0000520F File Offset: 0x0000340F
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x00005212 File Offset: 0x00003412
		private void ResetToInitialValues()
		{
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00005214 File Offset: 0x00003414
		private void PlayContainerEnterAnimation()
		{
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00005216 File Offset: 0x00003416
		private Task PlayContainerMoveUpAnimation()
		{
			return null;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00005219 File Offset: 0x00003419
		private Task PlayContainerMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0000521C File Offset: 0x0000341C
		private Task PlayDarkBackgroundAlphaExitAnimation()
		{
			return null;
		}

		// Token: 0x04000642 RID: 1602
		[SerializeField]
		private List<AreYouSureContainer> _areYouSureContainers;

		// Token: 0x04000643 RID: 1603
		[SerializeField]
		private Transform _centerContainer;

		// Token: 0x04000644 RID: 1604
		[SerializeField]
		private Transform _closeButton;

		// Token: 0x04000645 RID: 1605
		[SerializeField]
		private Transform topPosition;

		// Token: 0x04000646 RID: 1606
		[SerializeField]
		private Transform bottomPosition;

		// Token: 0x04000647 RID: 1607
		[SerializeField]
		private Transform _coinTransform;

		// Token: 0x04000648 RID: 1608
		[SerializeField]
		private Transform _coinLeftPosition;

		// Token: 0x04000649 RID: 1609
		[SerializeField]
		private Transform _coinTargetPosition;

		// Token: 0x0400064A RID: 1610
		[SerializeField]
		private DifficultySpriteConfig _difficultySpriteConfig;

		// Token: 0x0400064B RID: 1611
		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer;

		// Token: 0x0400064C RID: 1612
		[SerializeField]
		private SpriteRenderer darkBackgroundRenderer;

		// Token: 0x0400064D RID: 1613
		[SerializeField]
		private Transform _bottomContainer;

		// Token: 0x0400064E RID: 1614
		[SerializeField]
		private PawTouchOfferContainerView _pawTouchOfferContainer;

		// Token: 0x0400064F RID: 1615
		[SerializeField]
		private TextMeshPro _headerText;

		// Token: 0x04000650 RID: 1616
		[SerializeField]
		private List<PlayOnView> _playOnViews;

		// Token: 0x04000651 RID: 1617
		[SerializeField]
		private AreYouSureCatView _areYouSureCatView;

		// Token: 0x04000652 RID: 1618
		[SerializeField]
		private MagicPassOfferView _magicPassOfferView;

		// Token: 0x04000653 RID: 1619
		[SerializeField]
		private EgoAreYouSureButtonController _egoAreYouSureButtonController;

		// Token: 0x04000654 RID: 1620
		private FailFlowAnimationConfig _animationConfig;

		// Token: 0x04000655 RID: 1621
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04000656 RID: 1622
		private Vector3 _centerContainerStartPosition;

		// Token: 0x04000657 RID: 1623
		private Vector3 _bottomContainerStartPosition;

		// Token: 0x04000658 RID: 1624
		private Vector3 _bottomContainerStartScale;

		// Token: 0x04000659 RID: 1625
		private float _backgroundStartAlpha;

		// Token: 0x0400065A RID: 1626
		private bool _areValuesCached;
	}
}
