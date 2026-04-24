using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x0200071B RID: 1819
	public class ChestView : MonoBehaviour
	{
		// Token: 0x06003925 RID: 14629 RVA: 0x00012EE3 File Offset: 0x000110E3
		private void Awake()
		{
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x00012EE5 File Offset: 0x000110E5
		public void SetChestSprite(int chestId)
		{
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x00012EE7 File Offset: 0x000110E7
		[Button]
		public Sequence PlayRevealAnimations(bool shouldParent = false)
		{
			return null;
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x00012EEA File Offset: 0x000110EA
		public void SetRewardModel(RewardModel rewardModel)
		{
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x00012EEC File Offset: 0x000110EC
		public void SetChestToolbarModel(RewardModel rewardModel, string text = null)
		{
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x00012EEE File Offset: 0x000110EE
		public void SetChestToolbarAssetColor(ToolbarAssetColor color)
		{
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x00012EF0 File Offset: 0x000110F0
		public void SetChestToolbarModelOnClaimed(string text)
		{
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x00012EF2 File Offset: 0x000110F2
		public void OpenToolbar()
		{
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x00012EF4 File Offset: 0x000110F4
		public void ToggleGreenTick(bool value)
		{
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x00012EF6 File Offset: 0x000110F6
		public void PlayGreenTick(Vector3 startScale, Vector3 endScale, float duration, AnimationCurve curve)
		{
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x00012EF8 File Offset: 0x000110F8
		public void PlayParticle()
		{
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x00012EFA File Offset: 0x000110FA
		public void PlayChestUnlockAnimation()
		{
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x00012EFC File Offset: 0x000110FC
		public void PlayChestOpenAnimation()
		{
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x00012EFE File Offset: 0x000110FE
		public void Dispose()
		{
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x00012F00 File Offset: 0x00011100
		public void SetChestTypeForAnimation(int viewModelChestType)
		{
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x00012F02 File Offset: 0x00011102
		public void SetFlipped(bool status)
		{
		}

		// Token: 0x04002087 RID: 8327
		[SerializeField]
		private SpriteRenderer _greenTickSprite;

		// Token: 0x04002088 RID: 8328
		[SerializeField]
		private SpriteRenderer _chestSpriteRenderer;

		// Token: 0x04002089 RID: 8329
		[SerializeField]
		private ToolbarButton _chestToolbarButton;

		// Token: 0x0400208A RID: 8330
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400208B RID: 8331
		[SerializeField]
		private ParticleSystem _chestRevealParticle;

		// Token: 0x0400208C RID: 8332
		[SerializeField]
		private ChestSpriteConfig _chestSpriteConfig;

		// Token: 0x0400208D RID: 8333
		[SerializeField]
		private RevealAnimationView _revealAnimationView;

		// Token: 0x0400208E RID: 8334
		[SerializeField]
		private Animation _chestAnimator;

		// Token: 0x0400208F RID: 8335
		[SerializeField]
		private SpriteLibrary _chestSpriteLibrary;

		// Token: 0x04002090 RID: 8336
		private RewardModel _rewardModel;

		// Token: 0x04002091 RID: 8337
		private Tween _tween;
	}
}
