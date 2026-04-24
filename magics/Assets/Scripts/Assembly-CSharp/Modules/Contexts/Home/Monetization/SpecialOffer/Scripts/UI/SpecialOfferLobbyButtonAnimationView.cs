using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D5 RID: 2005
	public class SpecialOfferLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x0600400E RID: 16398 RVA: 0x00015132 File Offset: 0x00013332
		private void Awake()
		{
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x00015134 File Offset: 0x00013334
		private void OnEnable()
		{
		}

		// Token: 0x06004010 RID: 16400 RVA: 0x00015136 File Offset: 0x00013336
		private void MainLoop()
		{
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x00015138 File Offset: 0x00013338
		private Tween IconScale()
		{
			return null;
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x0001513B File Offset: 0x0001333B
		private Sequence SaleTextSequence()
		{
			return null;
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x0001513E File Offset: 0x0001333E
		private Tween SampleSaleTextRotation()
		{
			return null;
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x00015141 File Offset: 0x00013341
		private Tween SamplePivotRotation(Transform target, float duration, AnimationCurve curve, float multiplier)
		{
			return null;
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x00015144 File Offset: 0x00013344
		private Tween SampleSaleTextPosition()
		{
			return null;
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x00015147 File Offset: 0x00013347
		private void ResetSaleTextTransform()
		{
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x00015149 File Offset: 0x00013349
		private void OnDestroy()
		{
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x0001514B File Offset: 0x0001334B
		private void OnDisable()
		{
		}

		// Token: 0x04002486 RID: 9350
		[SerializeField]
		private Transform _saleTextCenterTransform;

		// Token: 0x04002487 RID: 9351
		[SerializeField]
		private Transform _saleTextLeftPivot;

		// Token: 0x04002488 RID: 9352
		[SerializeField]
		private Transform _saleTextRightPivot;

		// Token: 0x04002489 RID: 9353
		[SerializeField]
		private SpecialOfferLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x0400248A RID: 9354
		[SerializeField]
		private Transform _mainIconTransform;

		// Token: 0x0400248B RID: 9355
		private Vector3 _saleTextStartPosition;

		// Token: 0x0400248C RID: 9356
		private Sequence _mainSequence;
	}
}
