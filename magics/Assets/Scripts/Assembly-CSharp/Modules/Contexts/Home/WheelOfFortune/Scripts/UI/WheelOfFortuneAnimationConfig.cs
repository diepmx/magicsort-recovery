using System;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004A7 RID: 1191
	[CreateAssetMenu(fileName = "WheelOfFortuneAnimationConfig", menuName = "Configs/WheelOfFortuneAnimationConfig")]
	public class WheelOfFortuneAnimationConfig : ScriptableObject
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0000B643 File Offset: 0x00009843
		// (set) Token: 0x0600219D RID: 8605 RVA: 0x0000B64B File Offset: 0x0000984B
		public float ProgressBarFillDuration { get; private set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x0000B654 File Offset: 0x00009854
		// (set) Token: 0x0600219F RID: 8607 RVA: 0x0000B65C File Offset: 0x0000985C
		public float ProgressDelayDuration { get; private set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x0000B665 File Offset: 0x00009865
		// (set) Token: 0x060021A1 RID: 8609 RVA: 0x0000B66D File Offset: 0x0000986D
		public float DelayAfterUnlockedStageDuration { get; private set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060021A2 RID: 8610 RVA: 0x0000B676 File Offset: 0x00009876
		// (set) Token: 0x060021A3 RID: 8611 RVA: 0x0000B67E File Offset: 0x0000987E
		public float DelayBeforeScrollNextStageOnCollectionReturn { get; private set; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x0000B687 File Offset: 0x00009887
		// (set) Token: 0x060021A5 RID: 8613 RVA: 0x0000B68F File Offset: 0x0000988F
		public float ScrollBarMaxSize { get; private set; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x0000B698 File Offset: 0x00009898
		// (set) Token: 0x060021A7 RID: 8615 RVA: 0x0000B6A0 File Offset: 0x000098A0
		public float ScrollBarMinSize { get; private set; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x0000B6A9 File Offset: 0x000098A9
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x0000B6B1 File Offset: 0x000098B1
		public float ScrollCompleteThreshold { get; private set; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x0000B6BA File Offset: 0x000098BA
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x0000B6C2 File Offset: 0x000098C2
		public float DelayBeforeStageButtonClaimed { get; private set; }

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x0000B6CB File Offset: 0x000098CB
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x0000B6D3 File Offset: 0x000098D3
		public float ScrollToNextStageTime { get; private set; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x0000B6DC File Offset: 0x000098DC
		// (set) Token: 0x060021AF RID: 8623 RVA: 0x0000B6E4 File Offset: 0x000098E4
		public float PlayWatchButtonTime { get; private set; }

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x0000B6ED File Offset: 0x000098ED
		// (set) Token: 0x060021B1 RID: 8625 RVA: 0x0000B6F5 File Offset: 0x000098F5
		public Vector3 TickScaleOnClaim { get; private set; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060021B2 RID: 8626 RVA: 0x0000B6FE File Offset: 0x000098FE
		// (set) Token: 0x060021B3 RID: 8627 RVA: 0x0000B706 File Offset: 0x00009906
		public float TickScaleDuration { get; private set; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x0000B70F File Offset: 0x0000990F
		// (set) Token: 0x060021B5 RID: 8629 RVA: 0x0000B717 File Offset: 0x00009917
		public float LockBackgroundTargetFade { get; private set; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x0000B720 File Offset: 0x00009920
		// (set) Token: 0x060021B7 RID: 8631 RVA: 0x0000B728 File Offset: 0x00009928
		public float LockBackgroundTargetFadeDuration { get; private set; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x0000B731 File Offset: 0x00009931
		// (set) Token: 0x060021B9 RID: 8633 RVA: 0x0000B739 File Offset: 0x00009939
		public float DragEndJumpDuration { get; private set; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x0000B742 File Offset: 0x00009942
		// (set) Token: 0x060021BB RID: 8635 RVA: 0x0000B74A File Offset: 0x0000994A
		public float NextStageJumpDuration { get; private set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x0000B753 File Offset: 0x00009953
		// (set) Token: 0x060021BD RID: 8637 RVA: 0x0000B75B File Offset: 0x0000995B
		public float WaitAfterScrollDuration { get; private set; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x0000B764 File Offset: 0x00009964
		// (set) Token: 0x060021BF RID: 8639 RVA: 0x0000B76C File Offset: 0x0000996C
		public float SpinAnimationStartTime { get; private set; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x0000B775 File Offset: 0x00009975
		// (set) Token: 0x060021C1 RID: 8641 RVA: 0x0000B77D File Offset: 0x0000997D
		public int RewardRevealAnimationSortOrder { get; private set; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x0000B786 File Offset: 0x00009986
		// (set) Token: 0x060021C3 RID: 8643 RVA: 0x0000B78E File Offset: 0x0000998E
		public float RewardMoveDuration { get; private set; }

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x0000B797 File Offset: 0x00009997
		// (set) Token: 0x060021C5 RID: 8645 RVA: 0x0000B79F File Offset: 0x0000999F
		public float RewardScaleDuration { get; private set; }

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x0000B7A8 File Offset: 0x000099A8
		// (set) Token: 0x060021C7 RID: 8647 RVA: 0x0000B7B0 File Offset: 0x000099B0
		public AnimationCurve RewardScaleAnimationCurve { get; private set; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x0000B7B9 File Offset: 0x000099B9
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x0000B7C1 File Offset: 0x000099C1
		public AnimationCurve RewardMoveAnimationCurve { get; private set; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x0000B7CA File Offset: 0x000099CA
		// (set) Token: 0x060021CB RID: 8651 RVA: 0x0000B7D2 File Offset: 0x000099D2
		public Vector3 InitialRewardScale { get; private set; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x0000B7DB File Offset: 0x000099DB
		// (set) Token: 0x060021CD RID: 8653 RVA: 0x0000B7E3 File Offset: 0x000099E3
		public Vector3 RewardFirstMoveScale { get; private set; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x0000B7EC File Offset: 0x000099EC
		// (set) Token: 0x060021CF RID: 8655 RVA: 0x0000B7F4 File Offset: 0x000099F4
		public Vector3 RewardArrivedShrinkScale { get; private set; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x0000B7FD File Offset: 0x000099FD
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x0000B805 File Offset: 0x00009A05
		public float RewardArrivedShrinkDuration { get; private set; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x0000B80E File Offset: 0x00009A0E
		// (set) Token: 0x060021D3 RID: 8659 RVA: 0x0000B816 File Offset: 0x00009A16
		public AnimationCurve RewardArrivedShrinkCurve { get; private set; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x0000B81F File Offset: 0x00009A1F
		// (set) Token: 0x060021D5 RID: 8661 RVA: 0x0000B827 File Offset: 0x00009A27
		public Vector3 RewardArrivedZoomScale { get; private set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x0000B830 File Offset: 0x00009A30
		// (set) Token: 0x060021D7 RID: 8663 RVA: 0x0000B838 File Offset: 0x00009A38
		public float RewardArrivedZoomDuration { get; private set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x0000B841 File Offset: 0x00009A41
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x0000B849 File Offset: 0x00009A49
		public AnimationCurve RewardArrivedZoomCurve { get; private set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x0000B852 File Offset: 0x00009A52
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x0000B85A File Offset: 0x00009A5A
		public float RewardBackgroundFadeInDuration { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x0000B863 File Offset: 0x00009A63
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x0000B86B File Offset: 0x00009A6B
		public float RewardBackgroundFadeInTarget { get; private set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x0000B874 File Offset: 0x00009A74
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x0000B87C File Offset: 0x00009A7C
		public float TextScaleAnimationDuration { get; private set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x0000B885 File Offset: 0x00009A85
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x0000B88D File Offset: 0x00009A8D
		public AnimationCurve TextAnimationScaleCurve { get; private set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x0000B896 File Offset: 0x00009A96
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x0000B89E File Offset: 0x00009A9E
		public float AccelerationDuration { get; private set; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x0000B8A7 File Offset: 0x00009AA7
		// (set) Token: 0x060021E5 RID: 8677 RVA: 0x0000B8AF File Offset: 0x00009AAF
		public float ConstantVelocityDuration { get; private set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x0000B8C0 File Offset: 0x00009AC0
		public float DecelerationDuration { get; private set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x0000B8C9 File Offset: 0x00009AC9
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x0000B8D1 File Offset: 0x00009AD1
		public int FullRotationCount { get; private set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x0000B8DA File Offset: 0x00009ADA
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x0000B8E2 File Offset: 0x00009AE2
		public float MovementDurationWithoutFinalStrategyBehavior { get; private set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x0000B8EB File Offset: 0x00009AEB
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x0000B8F3 File Offset: 0x00009AF3
		public float FinalStrategyDuration { get; private set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x0000B8FC File Offset: 0x00009AFC
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x0000B904 File Offset: 0x00009B04
		public float FinalStrategyRewardSoundProgress { get; private set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x0000B90D File Offset: 0x00009B0D
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x0000B915 File Offset: 0x00009B15
		public float LightBlinkDuration { get; private set; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x0000B91E File Offset: 0x00009B1E
		// (set) Token: 0x060021F3 RID: 8691 RVA: 0x0000B926 File Offset: 0x00009B26
		public float LightBlinkInterval { get; private set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x0000B92F File Offset: 0x00009B2F
		// (set) Token: 0x060021F5 RID: 8693 RVA: 0x0000B937 File Offset: 0x00009B37
		public AnimationCurve FallBackCurve { get; private set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x0000B940 File Offset: 0x00009B40
		// (set) Token: 0x060021F7 RID: 8695 RVA: 0x0000B948 File Offset: 0x00009B48
		public AnimationCurve OvershootCurve { get; private set; }
	}
}
