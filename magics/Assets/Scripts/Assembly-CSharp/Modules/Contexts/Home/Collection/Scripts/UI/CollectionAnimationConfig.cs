using System;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A84 RID: 2692
	[CreateAssetMenu(fileName = "CollectionAnimationConfig", menuName = "Configs/Collection Animation Config")]
	public class CollectionAnimationConfig : ScriptableObject
	{
		// Token: 0x0400345A RID: 13402
		[Header("Pack Opening Sequence")]
		public Vector3 OpeningPosition;

		// Token: 0x0400345B RID: 13403
		public float OpeningPositionMoveDuration;

		// Token: 0x0400345C RID: 13404
		public AnimationCurve OpeningPositionMoveCurve;

		// Token: 0x0400345D RID: 13405
		public float OpeningScale;

		// Token: 0x0400345E RID: 13406
		public float OpeningScaleDuration;

		// Token: 0x0400345F RID: 13407
		public AnimationCurve OpeningScaleEase;

		// Token: 0x04003460 RID: 13408
		public float OpeningBottomMoveDuration;

		// Token: 0x04003461 RID: 13409
		public AnimationCurve OpeningBottomMoveCurve;

		// Token: 0x04003462 RID: 13410
		public float OpeningCapMoveY;

		// Token: 0x04003463 RID: 13411
		public float OpeningCapMoveDuration;

		// Token: 0x04003464 RID: 13412
		public AnimationCurve OpeningCapMoveCurve;

		// Token: 0x04003465 RID: 13413
		public float OpeningBaseMoveY;

		// Token: 0x04003466 RID: 13414
		public float OpeningCardMoveInterval;

		// Token: 0x04003467 RID: 13415
		public float OpeningBaseExitMoveY;

		// Token: 0x04003468 RID: 13416
		public float OpeningBaseExitDuration;

		// Token: 0x04003469 RID: 13417
		public float OpeningCardMoveDuration;

		// Token: 0x0400346A RID: 13418
		public AnimationCurve OpeningCardMoveCurve;

		// Token: 0x0400346B RID: 13419
		public float OpeningCardScale;

		// Token: 0x0400346C RID: 13420
		public float OpeningTitleHideDelay;

		// Token: 0x0400346D RID: 13421
		public Vector3 OpeningOtherPackMoveStartPosition;

		// Token: 0x0400346E RID: 13422
		public float CardRevealAnimationDelay;

		// Token: 0x0400346F RID: 13423
		public float CardRevealAnimationStartScale;

		// Token: 0x04003470 RID: 13424
		[Header("Claim Sequence - New Cards")]
		public float NewCardScaleOutDuration;

		// Token: 0x04003471 RID: 13425
		public AnimationCurve NewCardScaleOutCurve;

		// Token: 0x04003472 RID: 13426
		public float NewCardParticleDelay;

		// Token: 0x04003473 RID: 13427
		public float NewCardParticleStopDelay;

		// Token: 0x04003474 RID: 13428
		public float NewCardDuplicatedWaitDuration;

		// Token: 0x04003475 RID: 13429
		[Header("Claim Sequence - Duplicate Cards")]
		public float DuplicateCardScaleOutDuration;

		// Token: 0x04003476 RID: 13430
		public AnimationCurve DuplicateCardScaleOutCurve;

		// Token: 0x04003477 RID: 13431
		public float DuplicateCardParticleDelay;

		// Token: 0x04003478 RID: 13432
		public float DuplicateCardParticleStopDelay;

		// Token: 0x04003479 RID: 13433
		public float DuplicateStarsCreateDelay;

		// Token: 0x0400347A RID: 13434
		public float DuplicateStarsMoveDelay;

		// Token: 0x0400347B RID: 13435
		[Header("Claim Sequence - Bonus Chest")]
		public float BonusChestShowDelay;

		// Token: 0x0400347C RID: 13436
		public float BonusChestShowDuration;

		// Token: 0x0400347D RID: 13437
		public float BonusChestHideMoveDelay;

		// Token: 0x0400347E RID: 13438
		public float BonusChestDisableDelay;

		// Token: 0x0400347F RID: 13439
		public float BonusChestEndDelay;

		// Token: 0x04003480 RID: 13440
		public Vector3 BonusChestHideMovePosition;

		// Token: 0x04003481 RID: 13441
		[Header("Complete Sequence")]
		public Vector3 CompleteChestInitialPosition;

		// Token: 0x04003482 RID: 13442
		public Vector3 CompleteChestInitialScale;

		// Token: 0x04003483 RID: 13443
		public Vector3 CompleteChestTargetPosition;

		// Token: 0x04003484 RID: 13444
		public Vector3 CompleteChestTargetScale;

		// Token: 0x04003485 RID: 13445
		public AnimationCurve CompleteChestMoveCurve;

		// Token: 0x04003486 RID: 13446
		public AnimationCurve CompleteChestScaleCurve;

		// Token: 0x04003487 RID: 13447
		public float CompleteChestMoveDuration;

		// Token: 0x04003488 RID: 13448
		public float CompleteChestScaleDuration;

		// Token: 0x04003489 RID: 13449
		public float CompleteBottomTextScaleInTime;

		// Token: 0x0400348A RID: 13450
		public float CompleteBottomTextScaleInDuration;

		// Token: 0x0400348B RID: 13451
		public AnimationCurve CompleteBottomTextScaleInCurve;

		// Token: 0x0400348C RID: 13452
		public AnimationCurve CompleteBottomTextScaleOutCurve;

		// Token: 0x0400348D RID: 13453
		public float CompleteBottomTextScaleOutDuration;

		// Token: 0x0400348E RID: 13454
		public AnimationCurve CompleteBackgroundFadeInCurve;

		// Token: 0x0400348F RID: 13455
		public float CompleteBackgroundFadeInDuration;

		// Token: 0x04003490 RID: 13456
		public float CompleteBackgroundFadeInValue;

		// Token: 0x04003491 RID: 13457
		public float CompleteBackgroundFadeOutDuration;

		// Token: 0x04003492 RID: 13458
		public AnimationCurve CompleteBackgroundFadeOutCurve;

		// Token: 0x04003493 RID: 13459
		public float CompleteTokenCurrencyMoveDelay;

		// Token: 0x04003494 RID: 13460
		public float CompleteTokenCurrencyMoveDuration;

		// Token: 0x04003495 RID: 13461
		public AnimationCurve CompleteTokenCurrencyMoveCurve;

		// Token: 0x04003496 RID: 13462
		public float CompleteTokenCurrencyScaleDelay;

		// Token: 0x04003497 RID: 13463
		public float CompleteTokenCurrencyScaleDuration;

		// Token: 0x04003498 RID: 13464
		public AnimationCurve CompleteTokenCurrencyScaleCurve;

		// Token: 0x04003499 RID: 13465
		public Vector3 CompleteTokenTargetRotation;

		// Token: 0x0400349A RID: 13466
		public float CompleteTokenRotationDuration;

		// Token: 0x0400349B RID: 13467
		public float CompleteTokenRotationLoopDuration;

		// Token: 0x0400349C RID: 13468
		public Vector3 CompleteTokenTargetLoopRotation;

		// Token: 0x0400349D RID: 13469
		public Vector3 CompleteTokenPositionOffset;

		// Token: 0x0400349E RID: 13470
		public float CompleteCurrencyMoveDelay;

		// Token: 0x0400349F RID: 13471
		public float CompleteCurrencyMoveDuration;

		// Token: 0x040034A0 RID: 13472
		public AnimationCurve CompleteCurrencyMoveCurve;

		// Token: 0x040034A1 RID: 13473
		public float CompleteCurrencyScaleDelay;

		// Token: 0x040034A2 RID: 13474
		public float CompleteCurrencyScaleDuration;

		// Token: 0x040034A3 RID: 13475
		public AnimationCurve CompleteCurrencyScaleCurve;

		// Token: 0x040034A4 RID: 13476
		public float CompleteCurrencyMoveInterval;

		// Token: 0x040034A5 RID: 13477
		public float CompleteTokenMoveDelay;

		// Token: 0x040034A6 RID: 13478
		public float CompleteTokenMoveDuration;

		// Token: 0x040034A7 RID: 13479
		public AnimationCurve CompleteTokenMoveCurve;

		// Token: 0x040034A8 RID: 13480
		public float CompleteTokenScale;

		// Token: 0x040034A9 RID: 13481
		public float CompleteTokenScaleDuration;

		// Token: 0x040034AA RID: 13482
		public AnimationCurve CompleteTokenScaleCurve;

		// Token: 0x040034AB RID: 13483
		public float CompleteChestScaleOutDuration;

		// Token: 0x040034AC RID: 13484
		public float CompleteInfoTextScaleInDelay;

		// Token: 0x040034AD RID: 13485
		public float CompleteInfoTextScaleInDuration;

		// Token: 0x040034AE RID: 13486
		public AnimationCurve CompleteInfoTextScaleInCurve;

		// Token: 0x040034AF RID: 13487
		public float CompleteProfileInfoScaleInDelay;

		// Token: 0x040034B0 RID: 13488
		public float CompleteProfileInfoScaleInDuration;

		// Token: 0x040034B1 RID: 13489
		public AnimationCurve CompleteProfileInfoScaleInCurve;

		// Token: 0x040034B2 RID: 13490
		public float CompleteEquipButtonScaleInDelay;

		// Token: 0x040034B3 RID: 13491
		public float CompleteEquipButtonScaleInDuration;

		// Token: 0x040034B4 RID: 13492
		public AnimationCurve CompleteEquipButtonScaleInCurve;

		// Token: 0x040034B5 RID: 13493
		public Vector3 CompleteTokenSpotlightOffset;

		// Token: 0x040034B6 RID: 13494
		[Header("Themes Popup - Card Select")]
		public AnimationCurve CardSelectMoveCurve;

		// Token: 0x040034B7 RID: 13495
		public float CardSelectMoveDuration;

		// Token: 0x040034B8 RID: 13496
		public float CardSelectScaleAmount;
	}
}
