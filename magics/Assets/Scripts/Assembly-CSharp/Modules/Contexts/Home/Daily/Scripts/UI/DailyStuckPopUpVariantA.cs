using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B39 RID: 2873
	public class DailyStuckPopUpVariantA : ADailyStuckPopUpVariant
	{
		// Token: 0x0600632C RID: 25388 RVA: 0x00020512 File Offset: 0x0001E712
		private void OnEntranceComplete()
		{
		}

		// Token: 0x0600632D RID: 25389 RVA: 0x00020514 File Offset: 0x0001E714
		private void OnAnyButtonClicked()
		{
		}

		// Token: 0x0600632E RID: 25390 RVA: 0x00020516 File Offset: 0x0001E716
		public override void PlayEnterAnimation()
		{
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x00020518 File Offset: 0x0001E718
		private void HideBoostersAndLevelText()
		{
		}

		// Token: 0x06006330 RID: 25392 RVA: 0x0002051A File Offset: 0x0001E71A
		private Tween PlayHeaderTextEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006331 RID: 25393 RVA: 0x0002051D File Offset: 0x0001E71D
		private Tween PlayCoinEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006332 RID: 25394 RVA: 0x00020520 File Offset: 0x0001E720
		private Tween PlayPlayOnButtonEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006333 RID: 25395 RVA: 0x00020523 File Offset: 0x0001E723
		private Tween PlayGiveUpButtonEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006334 RID: 25396 RVA: 0x00020526 File Offset: 0x0001E726
		private Tween PlayBackgroundEnterAnimation()
		{
			return null;
		}

		// Token: 0x06006335 RID: 25397 RVA: 0x00020529 File Offset: 0x0001E729
		private Tween PlayEnterAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x06006336 RID: 25398 RVA: 0x0002052C File Offset: 0x0001E72C
		public override void PlayGiveUpAnimation()
		{
		}

		// Token: 0x06006337 RID: 25399 RVA: 0x0002052E File Offset: 0x0001E72E
		private void CloseAndEnterLoseState()
		{
		}

		// Token: 0x06006338 RID: 25400 RVA: 0x00020530 File Offset: 0x0001E730
		private Tween PlayGiveUpAnimations()
		{
			return null;
		}

		// Token: 0x06006339 RID: 25401 RVA: 0x00020533 File Offset: 0x0001E733
		private Tween PlayHeaderTextMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x0600633A RID: 25402 RVA: 0x00020536 File Offset: 0x0001E736
		private Tween PlayPlayOnButtonMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x0600633B RID: 25403 RVA: 0x00020539 File Offset: 0x0001E739
		private Tween PlayGiveUpButtonMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x0600633C RID: 25404 RVA: 0x0002053C File Offset: 0x0001E73C
		private Tween PlayMoveDownAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x0600633D RID: 25405 RVA: 0x0002053F File Offset: 0x0001E73F
		private Tween PlayBackgroundMoveDownAnimation()
		{
			return null;
		}

		// Token: 0x0600633E RID: 25406 RVA: 0x00020542 File Offset: 0x0001E742
		public override void PlayPlayOnAnimation()
		{
		}

		// Token: 0x0600633F RID: 25407 RVA: 0x00020544 File Offset: 0x0001E744
		private void ClosePopUp()
		{
		}

		// Token: 0x06006340 RID: 25408 RVA: 0x00020546 File Offset: 0x0001E746
		private Tween OnPlayOnAnimations()
		{
			return null;
		}

		// Token: 0x06006341 RID: 25409 RVA: 0x00020549 File Offset: 0x0001E749
		private Tween PlayHeaderTextExitAnimation()
		{
			return null;
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x0002054C File Offset: 0x0001E74C
		private Tween PlayPlayOnButtonExitAnimation()
		{
			return null;
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x0002054F File Offset: 0x0001E74F
		private Tween PlayGiveUpButtonExitAnimation()
		{
			return null;
		}

		// Token: 0x06006344 RID: 25412 RVA: 0x00020552 File Offset: 0x0001E752
		private Tween PlayBackgroundExitAnimation()
		{
			return null;
		}

		// Token: 0x06006345 RID: 25413 RVA: 0x00020555 File Offset: 0x0001E755
		private Tween PlayExitAnimation(AnimationDirection animationDirection, Transform targetTransform, AnimationModel animationModel)
		{
			return null;
		}

		// Token: 0x06006346 RID: 25414 RVA: 0x0002AA44 File Offset: 0x00028C44
		private Vector3 GetTargetPosition(AnimationDirection animationDirection, Vector3 initialPosition)
		{
			return default(Vector3);
		}

		// Token: 0x0400393C RID: 14652
		[SerializeField]
		private Transform _headerText;

		// Token: 0x0400393D RID: 14653
		[SerializeField]
		private Transform _playOnButtonTransform;

		// Token: 0x0400393E RID: 14654
		[SerializeField]
		private Transform _giveUpButtonTransform;

		// Token: 0x0400393F RID: 14655
		[SerializeField]
		private PlayOnButton _playOnButton;

		// Token: 0x04003940 RID: 14656
		[SerializeField]
		private Button _giveUpButton;
	}
}
