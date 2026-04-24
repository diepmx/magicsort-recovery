using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B3A RID: 2874
	public class DailyStuckPopUpVariantC : ADailyStuckPopUpVariant
	{
		// Token: 0x06006348 RID: 25416 RVA: 0x00020560 File Offset: 0x0001E760
		private void OnEntranceComplete()
		{
		}

		// Token: 0x06006349 RID: 25417 RVA: 0x00020562 File Offset: 0x0001E762
		private void OnAnyCloseButtonClicked()
		{
		}

		// Token: 0x0600634A RID: 25418 RVA: 0x00020564 File Offset: 0x0001E764
		public override void PlayEnterAnimation()
		{
		}

		// Token: 0x0600634B RID: 25419 RVA: 0x00020566 File Offset: 0x0001E766
		private void HideBoostersAndLevelText()
		{
		}

		// Token: 0x0600634C RID: 25420 RVA: 0x00020568 File Offset: 0x0001E768
		private Tween PlayHeaderTextEnterAnimation()
		{
			return null;
		}

		// Token: 0x0600634D RID: 25421 RVA: 0x0002056B File Offset: 0x0001E76B
		private Tween PlayCoinEnterAnimation()
		{
			return null;
		}

		// Token: 0x0600634E RID: 25422 RVA: 0x0002056E File Offset: 0x0001E76E
		private Tween PlayPlayOnButtonEnterAnimation()
		{
			return null;
		}

		// Token: 0x0600634F RID: 25423 RVA: 0x00020571 File Offset: 0x0001E771
		private Tween PlayGiveUpButtonEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006350 RID: 25424 RVA: 0x00020574 File Offset: 0x0001E774
		private Tween PlayBackgroundEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006351 RID: 25425 RVA: 0x00020577 File Offset: 0x0001E777
		private Tween PlayEnterAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x06006352 RID: 25426 RVA: 0x0002057A File Offset: 0x0001E77A
		public override void PlayGiveUpAnimation()
		{
		}

		// Token: 0x06006353 RID: 25427 RVA: 0x0002057C File Offset: 0x0001E77C
		private void CloseAndEnterLoseState()
		{
		}

		// Token: 0x06006354 RID: 25428 RVA: 0x0002057E File Offset: 0x0001E77E
		private Tween PlayGiveUpAnimations()
		{
			return null;
		}

		// Token: 0x06006355 RID: 25429 RVA: 0x00020581 File Offset: 0x0001E781
		private Tween PlayHeaderTextMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x06006356 RID: 25430 RVA: 0x00020584 File Offset: 0x0001E784
		private Tween PlayPlayOnButtonMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x06006357 RID: 25431 RVA: 0x00020587 File Offset: 0x0001E787
		private Tween PlayGiveUpButtonMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x06006358 RID: 25432 RVA: 0x0002058A File Offset: 0x0001E78A
		private Tween PlayMoveDownAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x06006359 RID: 25433 RVA: 0x0002058D File Offset: 0x0001E78D
		private Tween PlayBackgroundMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x0600635A RID: 25434 RVA: 0x00020590 File Offset: 0x0001E790
		public override void PlayPlayOnAnimation()
		{
		}

		// Token: 0x0600635B RID: 25435 RVA: 0x00020592 File Offset: 0x0001E792
		private void ClosePopUp()
		{
		}

		// Token: 0x0600635C RID: 25436 RVA: 0x00020594 File Offset: 0x0001E794
		private Tween OnPlayOnAnimations()
		{
			return null;
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x00020597 File Offset: 0x0001E797
		private Tween PlayHeaderTextExitAnimation()
		{
			return null;
		}

		// Token: 0x0600635E RID: 25438 RVA: 0x0002059A File Offset: 0x0001E79A
		private Tween PlayCoinPlayOnAnimation()
		{
			return null;
		}

		// Token: 0x0600635F RID: 25439 RVA: 0x0002059D File Offset: 0x0001E79D
		private Tween PlayPlayOnButtonExitAnimation()
		{
			return null;
		}

		// Token: 0x06006360 RID: 25440 RVA: 0x000205A0 File Offset: 0x0001E7A0
		private Tween PlayGiveUpButtonExitAnimation()
		{
			return null;
		}

		// Token: 0x06006361 RID: 25441 RVA: 0x000205A3 File Offset: 0x0001E7A3
		private Tween PlayBackgroundExitAnimation()
		{
			return null;
		}

		// Token: 0x06006362 RID: 25442 RVA: 0x000205A6 File Offset: 0x0001E7A6
		private Tween PlayExitAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x06006363 RID: 25443 RVA: 0x0002AA5C File Offset: 0x00028C5C
		private Vector3 GetTargetPosition(AnimationDirection animationDirection, Vector3 initialPosition)
		{
			return default(Vector3);
		}

		// Token: 0x04003941 RID: 14657
		[SerializeField]
		private Transform _headerText;

		// Token: 0x04003942 RID: 14658
		[SerializeField]
		private Transform _playOnButtonTransform;

		// Token: 0x04003943 RID: 14659
		[SerializeField]
		private Transform _giveUpButtonTransform;

		// Token: 0x04003944 RID: 14660
		[SerializeField]
		private PlayOnButton _playOnButton;

		// Token: 0x04003945 RID: 14661
		[SerializeField]
		private Button _giveUpButton;
	}
}
