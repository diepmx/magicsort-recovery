using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004EB RID: 1259
	[CreateAssetMenu(fileName = "TowerAnimationsConfig", menuName = "Configs/TowerAnimationsConfig")]
	public class TowerAnimationsConfig : ScriptableObject
	{
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x0000C509 File Offset: 0x0000A709
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x0000C511 File Offset: 0x0000A711
		public AnimationCurve CatMoveCurve { get; private set; }

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x0000C51A File Offset: 0x0000A71A
		// (set) Token: 0x0600248A RID: 9354 RVA: 0x0000C522 File Offset: 0x0000A722
		public float CatMoveDuration { get; private set; }

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x0000C52B File Offset: 0x0000A72B
		// (set) Token: 0x0600248C RID: 9356 RVA: 0x0000C533 File Offset: 0x0000A733
		public float RiseDelayAfterStart { get; private set; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x0000C53C File Offset: 0x0000A73C
		// (set) Token: 0x0600248E RID: 9358 RVA: 0x0000C544 File Offset: 0x0000A744
		public Vector3 CatStartRotation { get; private set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x0000C54D File Offset: 0x0000A74D
		// (set) Token: 0x06002490 RID: 9360 RVA: 0x0000C555 File Offset: 0x0000A755
		public Vector3 CatEndRotation { get; private set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x0000C55E File Offset: 0x0000A75E
		// (set) Token: 0x06002492 RID: 9362 RVA: 0x0000C566 File Offset: 0x0000A766
		public float CatStartRotationDuration { get; private set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x0000C56F File Offset: 0x0000A76F
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x0000C577 File Offset: 0x0000A777
		public float CatEndRotationDuration { get; private set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x0000C580 File Offset: 0x0000A780
		// (set) Token: 0x06002496 RID: 9366 RVA: 0x0000C588 File Offset: 0x0000A788
		public AnimationCurve CatStartRotationCurve { get; private set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x0000C591 File Offset: 0x0000A791
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x0000C599 File Offset: 0x0000A799
		public AnimationCurve CatEndRotationCurve { get; private set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x0000C5A2 File Offset: 0x0000A7A2
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x0000C5AA File Offset: 0x0000A7AA
		public AnimationCurve ProgressCurve { get; private set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x0000C5BB File Offset: 0x0000A7BB
		public float ProgressDuration { get; private set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x0000C5CC File Offset: 0x0000A7CC
		public AnimationCurve ScrollTweenCurve { get; private set; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x0000C5D5 File Offset: 0x0000A7D5
		// (set) Token: 0x060024A0 RID: 9376 RVA: 0x0000C5DD File Offset: 0x0000A7DD
		public float ScrollTweenDuration { get; private set; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x0000C5E6 File Offset: 0x0000A7E6
		// (set) Token: 0x060024A2 RID: 9378 RVA: 0x0000C5EE File Offset: 0x0000A7EE
		public float ScrollBarMaxSize { get; private set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x0000C5F7 File Offset: 0x0000A7F7
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x0000C5FF File Offset: 0x0000A7FF
		public float ScrollBarMinSize { get; private set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x0000C608 File Offset: 0x0000A808
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x0000C610 File Offset: 0x0000A810
		public float ParallaxYPosition { get; private set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x0000C619 File Offset: 0x0000A819
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x0000C621 File Offset: 0x0000A821
		public float RewardsRevealDelay { get; private set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060024A9 RID: 9385 RVA: 0x0000C62A File Offset: 0x0000A82A
		// (set) Token: 0x060024AA RID: 9386 RVA: 0x0000C632 File Offset: 0x0000A832
		public float HorizontalOffset { get; private set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060024AB RID: 9387 RVA: 0x0000C63B File Offset: 0x0000A83B
		// (set) Token: 0x060024AC RID: 9388 RVA: 0x0000C643 File Offset: 0x0000A843
		public float VerticalOffset { get; private set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x0000C64C File Offset: 0x0000A84C
		// (set) Token: 0x060024AE RID: 9390 RVA: 0x0000C654 File Offset: 0x0000A854
		public float RevealAnimationChestOffset { get; private set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x0000C65D File Offset: 0x0000A85D
		// (set) Token: 0x060024B0 RID: 9392 RVA: 0x0000C665 File Offset: 0x0000A865
		public float DelayBetweenReveals { get; set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060024B1 RID: 9393 RVA: 0x0000C66E File Offset: 0x0000A86E
		// (set) Token: 0x060024B2 RID: 9394 RVA: 0x0000C676 File Offset: 0x0000A876
		public Vector3 PivotOffset { get; private set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060024B3 RID: 9395 RVA: 0x0000C67F File Offset: 0x0000A87F
		// (set) Token: 0x060024B4 RID: 9396 RVA: 0x0000C687 File Offset: 0x0000A887
		public Sprite IntermediateGreenSprite { get; private set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x0000C690 File Offset: 0x0000A890
		// (set) Token: 0x060024B6 RID: 9398 RVA: 0x0000C698 File Offset: 0x0000A898
		public Sprite IntermediatePurpleSprite { get; private set; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060024B7 RID: 9399 RVA: 0x0000C6A1 File Offset: 0x0000A8A1
		// (set) Token: 0x060024B8 RID: 9400 RVA: 0x0000C6A9 File Offset: 0x0000A8A9
		public Sprite MainStepUnlockedSprite { get; private set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x0000C6B2 File Offset: 0x0000A8B2
		// (set) Token: 0x060024BA RID: 9402 RVA: 0x0000C6BA File Offset: 0x0000A8BA
		public Sprite MainStepLockedSprite { get; private set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x0000C6C3 File Offset: 0x0000A8C3
		// (set) Token: 0x060024BC RID: 9404 RVA: 0x0000C6CB File Offset: 0x0000A8CB
		public Vector3 MainStepUnlockScale { get; private set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x0000C6D4 File Offset: 0x0000A8D4
		// (set) Token: 0x060024BE RID: 9406 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public float MainStepFirstScaleDuration { get; private set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x0000C6E5 File Offset: 0x0000A8E5
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x0000C6ED File Offset: 0x0000A8ED
		public float MainStepSecondScaleDuration { get; private set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x0000C6F6 File Offset: 0x0000A8F6
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x0000C6FE File Offset: 0x0000A8FE
		public float MainStepParticleHitStartTime { get; private set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x0000C707 File Offset: 0x0000A907
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x0000C70F File Offset: 0x0000A90F
		public AnimationCurve MainStepFirstScaleCurve { get; private set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x0000C718 File Offset: 0x0000A918
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x0000C720 File Offset: 0x0000A920
		public AnimationCurve MainStepSecondScaleCurve { get; private set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x0000C729 File Offset: 0x0000A929
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x0000C731 File Offset: 0x0000A931
		public float ChestGreenTickStartTime { get; private set; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x0000C73A File Offset: 0x0000A93A
		// (set) Token: 0x060024CA RID: 9418 RVA: 0x0000C742 File Offset: 0x0000A942
		public float ChestParticleStartTime { get; private set; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x0000C74B File Offset: 0x0000A94B
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x0000C753 File Offset: 0x0000A953
		public float ChestOpenAnimationTime { get; private set; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x0000C75C File Offset: 0x0000A95C
		// (set) Token: 0x060024CE RID: 9422 RVA: 0x0000C764 File Offset: 0x0000A964
		public Vector3 GreenTickStartScale { get; private set; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x0000C76D File Offset: 0x0000A96D
		// (set) Token: 0x060024D0 RID: 9424 RVA: 0x0000C775 File Offset: 0x0000A975
		public Vector3 GreenTickEndScale { get; private set; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x0000C77E File Offset: 0x0000A97E
		// (set) Token: 0x060024D2 RID: 9426 RVA: 0x0000C786 File Offset: 0x0000A986
		public float GreenTickDuration { get; private set; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x0000C78F File Offset: 0x0000A98F
		// (set) Token: 0x060024D4 RID: 9428 RVA: 0x0000C797 File Offset: 0x0000A997
		public AnimationCurve GreenTickCurve { get; private set; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x0000C7A0 File Offset: 0x0000A9A0
		// (set) Token: 0x060024D6 RID: 9430 RVA: 0x0000C7A8 File Offset: 0x0000A9A8
		public float FallProgressBarDelayForFirstEverShow { get; private set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x0000C7B1 File Offset: 0x0000A9B1
		// (set) Token: 0x060024D8 RID: 9432 RVA: 0x0000C7B9 File Offset: 0x0000A9B9
		public float FallProgressBarDurationForFirstEverShow { get; private set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x0000C7C2 File Offset: 0x0000A9C2
		// (set) Token: 0x060024DA RID: 9434 RVA: 0x0000C7CA File Offset: 0x0000A9CA
		public AnimationCurve FallAnimationCurveForFirstEverShow { get; private set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x0000C7D3 File Offset: 0x0000A9D3
		// (set) Token: 0x060024DC RID: 9436 RVA: 0x0000C7DB File Offset: 0x0000A9DB
		public float FallEndWaitDurationFirstEverShow { get; private set; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		// (set) Token: 0x060024DE RID: 9438 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		public float EnableInputTime { get; private set; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x0000C7F5 File Offset: 0x0000A9F5
		// (set) Token: 0x060024E0 RID: 9440 RVA: 0x0000C7FD File Offset: 0x0000A9FD
		public float CatFallDurationMultiplier { get; private set; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x0000C806 File Offset: 0x0000AA06
		// (set) Token: 0x060024E2 RID: 9442 RVA: 0x0000C80E File Offset: 0x0000AA0E
		public Vector2 CatFallDurationMinMax { get; private set; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x0000C817 File Offset: 0x0000AA17
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x0000C81F File Offset: 0x0000AA1F
		public AnimationCurve CatFallCurve { get; private set; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x0000C828 File Offset: 0x0000AA28
		// (set) Token: 0x060024E6 RID: 9446 RVA: 0x0000C830 File Offset: 0x0000AA30
		public AnimationCurve CatFallProgressCurve { get; private set; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x0000C839 File Offset: 0x0000AA39
		// (set) Token: 0x060024E8 RID: 9448 RVA: 0x0000C841 File Offset: 0x0000AA41
		public AnimationCurve CatFallSampleCurve { get; private set; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x0000C84A File Offset: 0x0000AA4A
		// (set) Token: 0x060024EA RID: 9450 RVA: 0x0000C852 File Offset: 0x0000AA52
		public float CatFallDelay { get; private set; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060024EB RID: 9451 RVA: 0x0000C85B File Offset: 0x0000AA5B
		// (set) Token: 0x060024EC RID: 9452 RVA: 0x0000C863 File Offset: 0x0000AA63
		public float CatFallGroundOffset { get; private set; }
	}
}
