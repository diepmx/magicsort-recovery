using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006BC RID: 1724
	[CreateAssetMenu(fileName = "SkyJumpAnimationConfig", menuName = "Configs/SkyJumpAnimationConfig")]
	public class SkyJumpAnimationConfig : ScriptableObject
	{
		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x000119E7 File Offset: 0x0000FBE7
		// (set) Token: 0x06003540 RID: 13632 RVA: 0x000119EF File Offset: 0x0000FBEF
		public int MostFrontUserSortOrder { get; private set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x000119F8 File Offset: 0x0000FBF8
		// (set) Token: 0x06003542 RID: 13634 RVA: 0x00011A00 File Offset: 0x0000FC00
		public int FallingUserSortOrderIncreaseAmount { get; private set; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x00011A09 File Offset: 0x0000FC09
		// (set) Token: 0x06003544 RID: 13636 RVA: 0x00011A11 File Offset: 0x0000FC11
		public List<Vector3> AnchorOffsets { get; private set; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x00011A1A File Offset: 0x0000FC1A
		// (set) Token: 0x06003546 RID: 13638 RVA: 0x00011A22 File Offset: 0x0000FC22
		public float JumpPower { get; private set; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x00011A2B File Offset: 0x0000FC2B
		// (set) Token: 0x06003548 RID: 13640 RVA: 0x00011A33 File Offset: 0x0000FC33
		public float JumpDuration { get; private set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06003549 RID: 13641 RVA: 0x00011A3C File Offset: 0x0000FC3C
		// (set) Token: 0x0600354A RID: 13642 RVA: 0x00011A44 File Offset: 0x0000FC44
		public int JumpCount { get; private set; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x00011A4D File Offset: 0x0000FC4D
		// (set) Token: 0x0600354C RID: 13644 RVA: 0x00011A55 File Offset: 0x0000FC55
		public float ShrinkScaleDuration { get; private set; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x0600354D RID: 13645 RVA: 0x00011A5E File Offset: 0x0000FC5E
		// (set) Token: 0x0600354E RID: 13646 RVA: 0x00011A66 File Offset: 0x0000FC66
		public Vector3 ShrinkStartScale { get; private set; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x0600354F RID: 13647 RVA: 0x00011A6F File Offset: 0x0000FC6F
		// (set) Token: 0x06003550 RID: 13648 RVA: 0x00011A77 File Offset: 0x0000FC77
		public AnimationCurve ShrinkScaleEase { get; private set; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06003551 RID: 13649 RVA: 0x00011A80 File Offset: 0x0000FC80
		// (set) Token: 0x06003552 RID: 13650 RVA: 0x00011A88 File Offset: 0x0000FC88
		public float DelayAfterMyJump { get; private set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06003553 RID: 13651 RVA: 0x00011A91 File Offset: 0x0000FC91
		// (set) Token: 0x06003554 RID: 13652 RVA: 0x00011A99 File Offset: 0x0000FC99
		public float DelayAfterMyJumpFall { get; private set; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06003555 RID: 13653 RVA: 0x00011AA2 File Offset: 0x0000FCA2
		// (set) Token: 0x06003556 RID: 13654 RVA: 0x00011AAA File Offset: 0x0000FCAA
		public float ConsecutiveDelay { get; private set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x00011AB3 File Offset: 0x0000FCB3
		// (set) Token: 0x06003558 RID: 13656 RVA: 0x00011ABB File Offset: 0x0000FCBB
		public float ConsecutiveDelayForLosers { get; private set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		// (set) Token: 0x0600355A RID: 13658 RVA: 0x00011ACC File Offset: 0x0000FCCC
		public float DelayForLoserAnimation { get; private set; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x00011AD5 File Offset: 0x0000FCD5
		// (set) Token: 0x0600355C RID: 13660 RVA: 0x00011ADD File Offset: 0x0000FCDD
		public float StartDelay { get; private set; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600355D RID: 13661 RVA: 0x00011AE6 File Offset: 0x0000FCE6
		// (set) Token: 0x0600355E RID: 13662 RVA: 0x00011AEE File Offset: 0x0000FCEE
		public float StepFallDelay { get; private set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x0600355F RID: 13663 RVA: 0x00011AF7 File Offset: 0x0000FCF7
		// (set) Token: 0x06003560 RID: 13664 RVA: 0x00011AFF File Offset: 0x0000FCFF
		public float UserCountTextAnimDelay { get; private set; }

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06003561 RID: 13665 RVA: 0x00011B08 File Offset: 0x0000FD08
		// (set) Token: 0x06003562 RID: 13666 RVA: 0x00011B10 File Offset: 0x0000FD10
		public float FirstShowTooltipsConsecutiveDelay { get; private set; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06003563 RID: 13667 RVA: 0x00011B19 File Offset: 0x0000FD19
		// (set) Token: 0x06003564 RID: 13668 RVA: 0x00011B21 File Offset: 0x0000FD21
		public float MidAirRotationDuration { get; private set; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06003565 RID: 13669 RVA: 0x00011B2A File Offset: 0x0000FD2A
		// (set) Token: 0x06003566 RID: 13670 RVA: 0x00011B32 File Offset: 0x0000FD32
		public AnimationCurve MidAirRotationEase { get; private set; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06003567 RID: 13671 RVA: 0x00011B3B File Offset: 0x0000FD3B
		// (set) Token: 0x06003568 RID: 13672 RVA: 0x00011B43 File Offset: 0x0000FD43
		public float RollSpinDuration { get; private set; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06003569 RID: 13673 RVA: 0x00011B4C File Offset: 0x0000FD4C
		// (set) Token: 0x0600356A RID: 13674 RVA: 0x00011B54 File Offset: 0x0000FD54
		public AnimationCurve RollSpinCurve { get; private set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x0600356B RID: 13675 RVA: 0x00011B5D File Offset: 0x0000FD5D
		// (set) Token: 0x0600356C RID: 13676 RVA: 0x00011B65 File Offset: 0x0000FD65
		public float FirstBounceDuration { get; private set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x0600356D RID: 13677 RVA: 0x00011B6E File Offset: 0x0000FD6E
		// (set) Token: 0x0600356E RID: 13678 RVA: 0x00011B76 File Offset: 0x0000FD76
		public AnimationCurve FirstBounceRotationEase { get; private set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x0600356F RID: 13679 RVA: 0x00011B7F File Offset: 0x0000FD7F
		// (set) Token: 0x06003570 RID: 13680 RVA: 0x00011B87 File Offset: 0x0000FD87
		public float SecondBounceDuration { get; private set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06003571 RID: 13681 RVA: 0x00011B90 File Offset: 0x0000FD90
		// (set) Token: 0x06003572 RID: 13682 RVA: 0x00011B98 File Offset: 0x0000FD98
		public AnimationCurve SecondBounceRotationEase { get; private set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06003573 RID: 13683 RVA: 0x00011BA1 File Offset: 0x0000FDA1
		// (set) Token: 0x06003574 RID: 13684 RVA: 0x00011BA9 File Offset: 0x0000FDA9
		public float MidAirScaleDuration { get; private set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x00011BB2 File Offset: 0x0000FDB2
		// (set) Token: 0x06003576 RID: 13686 RVA: 0x00011BBA File Offset: 0x0000FDBA
		public AnimationCurve XScaleCurve { get; private set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06003577 RID: 13687 RVA: 0x00011BC3 File Offset: 0x0000FDC3
		// (set) Token: 0x06003578 RID: 13688 RVA: 0x00011BCB File Offset: 0x0000FDCB
		public AnimationCurve YScaleCurve { get; private set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x00011BD4 File Offset: 0x0000FDD4
		// (set) Token: 0x0600357A RID: 13690 RVA: 0x00011BDC File Offset: 0x0000FDDC
		public float StepLoopedMoveSpeed { get; private set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x0600357B RID: 13691 RVA: 0x00011BE5 File Offset: 0x0000FDE5
		// (set) Token: 0x0600357C RID: 13692 RVA: 0x00011BED File Offset: 0x0000FDED
		public float StepMoveOffset { get; private set; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600357D RID: 13693 RVA: 0x00011BF6 File Offset: 0x0000FDF6
		// (set) Token: 0x0600357E RID: 13694 RVA: 0x00011BFE File Offset: 0x0000FDFE
		public float StepApplyForceDuration { get; private set; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600357F RID: 13695 RVA: 0x00011C07 File Offset: 0x0000FE07
		// (set) Token: 0x06003580 RID: 13696 RVA: 0x00011C0F File Offset: 0x0000FE0F
		public float StepApplyForceAmountJump { get; private set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x00011C18 File Offset: 0x0000FE18
		// (set) Token: 0x06003582 RID: 13698 RVA: 0x00011C20 File Offset: 0x0000FE20
		public float StepApplyForceAmountSit { get; private set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06003583 RID: 13699 RVA: 0x00011C29 File Offset: 0x0000FE29
		// (set) Token: 0x06003584 RID: 13700 RVA: 0x00011C31 File Offset: 0x0000FE31
		public float StepDecreaseCumulativeForceAmount { get; private set; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06003585 RID: 13701 RVA: 0x00011C3A File Offset: 0x0000FE3A
		// (set) Token: 0x06003586 RID: 13702 RVA: 0x00011C42 File Offset: 0x0000FE42
		public float StepForceCap { get; private set; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06003587 RID: 13703 RVA: 0x00011C4B File Offset: 0x0000FE4B
		// (set) Token: 0x06003588 RID: 13704 RVA: 0x00011C53 File Offset: 0x0000FE53
		public float ForceRecoverySpeed { get; private set; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06003589 RID: 13705 RVA: 0x00011C5C File Offset: 0x0000FE5C
		// (set) Token: 0x0600358A RID: 13706 RVA: 0x00011C64 File Offset: 0x0000FE64
		public float StepFallDuration { get; private set; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600358B RID: 13707 RVA: 0x00011C6D File Offset: 0x0000FE6D
		// (set) Token: 0x0600358C RID: 13708 RVA: 0x00011C75 File Offset: 0x0000FE75
		public AnimationCurve StepFallCurve { get; private set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600358D RID: 13709 RVA: 0x00011C7E File Offset: 0x0000FE7E
		// (set) Token: 0x0600358E RID: 13710 RVA: 0x00011C86 File Offset: 0x0000FE86
		public float StepFallHidePosition { get; private set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600358F RID: 13711 RVA: 0x00011C8F File Offset: 0x0000FE8F
		// (set) Token: 0x06003590 RID: 13712 RVA: 0x00011C97 File Offset: 0x0000FE97
		public Vector2 StepFallRotationMinMax { get; private set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06003591 RID: 13713 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		// (set) Token: 0x06003592 RID: 13714 RVA: 0x00011CA8 File Offset: 0x0000FEA8
		public AnimationCurve StepFallRotationCurve { get; private set; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06003593 RID: 13715 RVA: 0x00011CB1 File Offset: 0x0000FEB1
		// (set) Token: 0x06003594 RID: 13716 RVA: 0x00011CB9 File Offset: 0x0000FEB9
		public float StepFallRotationDuration { get; private set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06003595 RID: 13717 RVA: 0x00011CC2 File Offset: 0x0000FEC2
		// (set) Token: 0x06003596 RID: 13718 RVA: 0x00011CCA File Offset: 0x0000FECA
		public float StepMaxPillowForce { get; private set; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06003597 RID: 13719 RVA: 0x00011CD3 File Offset: 0x0000FED3
		// (set) Token: 0x06003598 RID: 13720 RVA: 0x00011CDB File Offset: 0x0000FEDB
		public Vector3 StepPillowSquishedLocalPosition { get; private set; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06003599 RID: 13721 RVA: 0x00011CE4 File Offset: 0x0000FEE4
		// (set) Token: 0x0600359A RID: 13722 RVA: 0x00011CEC File Offset: 0x0000FEEC
		public Vector3 StepPillowSquishedScale { get; private set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x0600359B RID: 13723 RVA: 0x00011CF5 File Offset: 0x0000FEF5
		// (set) Token: 0x0600359C RID: 13724 RVA: 0x00011CFD File Offset: 0x0000FEFD
		public float StepPillowForceRecoverySpeed { get; private set; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600359D RID: 13725 RVA: 0x00011D06 File Offset: 0x0000FF06
		// (set) Token: 0x0600359E RID: 13726 RVA: 0x00011D0E File Offset: 0x0000FF0E
		public float StepPillowApplyForceAmount { get; private set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600359F RID: 13727 RVA: 0x00011D17 File Offset: 0x0000FF17
		// (set) Token: 0x060035A0 RID: 13728 RVA: 0x00011D1F File Offset: 0x0000FF1F
		public float StepPositionSmoothTime { get; private set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060035A1 RID: 13729 RVA: 0x00011D28 File Offset: 0x0000FF28
		// (set) Token: 0x060035A2 RID: 13730 RVA: 0x00011D30 File Offset: 0x0000FF30
		public float StepScaleSmoothTime { get; private set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x00011D39 File Offset: 0x0000FF39
		// (set) Token: 0x060035A4 RID: 13732 RVA: 0x00011D41 File Offset: 0x0000FF41
		public float RelocateDuration { get; private set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x00011D4A File Offset: 0x0000FF4A
		// (set) Token: 0x060035A6 RID: 13734 RVA: 0x00011D52 File Offset: 0x0000FF52
		public AnimationCurve RelocateCurve { get; private set; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x00011D5B File Offset: 0x0000FF5B
		// (set) Token: 0x060035A8 RID: 13736 RVA: 0x00011D63 File Offset: 0x0000FF63
		public float JumpFallDuration { get; private set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x00011D6C File Offset: 0x0000FF6C
		// (set) Token: 0x060035AA RID: 13738 RVA: 0x00011D74 File Offset: 0x0000FF74
		public float MinJumpFallPower { get; private set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060035AB RID: 13739 RVA: 0x00011D7D File Offset: 0x0000FF7D
		// (set) Token: 0x060035AC RID: 13740 RVA: 0x00011D85 File Offset: 0x0000FF85
		public float MaxJumpFallPower { get; private set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x00011D8E File Offset: 0x0000FF8E
		// (set) Token: 0x060035AE RID: 13742 RVA: 0x00011D96 File Offset: 0x0000FF96
		public float MinJumpYDifference { get; private set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x00011D9F File Offset: 0x0000FF9F
		// (set) Token: 0x060035B0 RID: 13744 RVA: 0x00011DA7 File Offset: 0x0000FFA7
		public float MaxJumpYDifference { get; private set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x00011DB0 File Offset: 0x0000FFB0
		// (set) Token: 0x060035B2 RID: 13746 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		public Vector2 RandomJumpFallOffsetX { get; private set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060035B3 RID: 13747 RVA: 0x00011DC1 File Offset: 0x0000FFC1
		// (set) Token: 0x060035B4 RID: 13748 RVA: 0x00011DC9 File Offset: 0x0000FFC9
		public float JumpFallYPositionOffset { get; private set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060035B5 RID: 13749 RVA: 0x00011DD2 File Offset: 0x0000FFD2
		// (set) Token: 0x060035B6 RID: 13750 RVA: 0x00011DDA File Offset: 0x0000FFDA
		public Vector2 JumpFallYPositionMinMaxOffset { get; private set; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x00011DE3 File Offset: 0x0000FFE3
		// (set) Token: 0x060035B8 RID: 13752 RVA: 0x00011DEB File Offset: 0x0000FFEB
		public float FallScaleDuration { get; private set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060035B9 RID: 13753 RVA: 0x00011DF4 File Offset: 0x0000FFF4
		// (set) Token: 0x060035BA RID: 13754 RVA: 0x00011DFC File Offset: 0x0000FFFC
		public AnimationCurve FallScaleCurveX { get; private set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060035BB RID: 13755 RVA: 0x00011E05 File Offset: 0x00010005
		// (set) Token: 0x060035BC RID: 13756 RVA: 0x00011E0D File Offset: 0x0001000D
		public AnimationCurve FallScaleCurveY { get; private set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060035BD RID: 13757 RVA: 0x00011E16 File Offset: 0x00010016
		// (set) Token: 0x060035BE RID: 13758 RVA: 0x00011E1E File Offset: 0x0001001E
		public float UserFadeOutDuration { get; private set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060035BF RID: 13759 RVA: 0x00011E27 File Offset: 0x00010027
		// (set) Token: 0x060035C0 RID: 13760 RVA: 0x00011E2F File Offset: 0x0001002F
		public AnimationCurve UserFadeOutCurve { get; private set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x00011E38 File Offset: 0x00010038
		// (set) Token: 0x060035C2 RID: 13762 RVA: 0x00011E40 File Offset: 0x00010040
		public float UserFadeOutDelay { get; private set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x00011E49 File Offset: 0x00010049
		// (set) Token: 0x060035C4 RID: 13764 RVA: 0x00011E51 File Offset: 0x00010051
		public AnimationCurve SearchUserViewAnimationStartCurve { get; private set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x00011E5A File Offset: 0x0001005A
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x00011E62 File Offset: 0x00010062
		public float SearchUserViewAnimationStartDelay { get; private set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x00011E6B File Offset: 0x0001006B
		// (set) Token: 0x060035C8 RID: 13768 RVA: 0x00011E73 File Offset: 0x00010073
		public float SearchUserViewAnimationInitialScale { get; private set; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060035C9 RID: 13769 RVA: 0x00011E7C File Offset: 0x0001007C
		// (set) Token: 0x060035CA RID: 13770 RVA: 0x00011E84 File Offset: 0x00010084
		public float SearchUserViewScaleAnimationDuration { get; private set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060035CB RID: 13771 RVA: 0x00011E8D File Offset: 0x0001008D
		// (set) Token: 0x060035CC RID: 13772 RVA: 0x00011E95 File Offset: 0x00010095
		public Vector3 SearchUserViewAnimationInitialPositionOffset { get; private set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060035CD RID: 13773 RVA: 0x00011E9E File Offset: 0x0001009E
		// (set) Token: 0x060035CE RID: 13774 RVA: 0x00011EA6 File Offset: 0x000100A6
		public AnimationCurve SearchUserViewAnimationScaleCurve { get; private set; }

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x00011EAF File Offset: 0x000100AF
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x00011EB7 File Offset: 0x000100B7
		public float SearchUserViewPositionAnimationDuration { get; private set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060035D1 RID: 13777 RVA: 0x00011EC0 File Offset: 0x000100C0
		// (set) Token: 0x060035D2 RID: 13778 RVA: 0x00011EC8 File Offset: 0x000100C8
		public AnimationCurve SearchUserViewAnimationPositionCurve { get; private set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060035D3 RID: 13779 RVA: 0x00011ED1 File Offset: 0x000100D1
		// (set) Token: 0x060035D4 RID: 13780 RVA: 0x00011ED9 File Offset: 0x000100D9
		public float SearchTextDuration { get; private set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060035D5 RID: 13781 RVA: 0x00011EE2 File Offset: 0x000100E2
		// (set) Token: 0x060035D6 RID: 13782 RVA: 0x00011EEA File Offset: 0x000100EA
		public float SearchTextScale { get; private set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x00011EF3 File Offset: 0x000100F3
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x00011EFB File Offset: 0x000100FB
		public AnimationCurve SearchTextAnimationCurve { get; private set; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x00011F04 File Offset: 0x00010104
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x00011F0C File Offset: 0x0001010C
		public Vector3 UserCountScaleInTarget { get; private set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x00011F15 File Offset: 0x00010115
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x00011F1D File Offset: 0x0001011D
		public float UserCountScaleInDuration { get; private set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x00011F26 File Offset: 0x00010126
		// (set) Token: 0x060035DE RID: 13790 RVA: 0x00011F2E File Offset: 0x0001012E
		public AnimationCurve UserCountScaleInCurve { get; private set; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x00011F37 File Offset: 0x00010137
		// (set) Token: 0x060035E0 RID: 13792 RVA: 0x00011F3F File Offset: 0x0001013F
		public float UserCountScaleOutDuration { get; private set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x00011F48 File Offset: 0x00010148
		// (set) Token: 0x060035E2 RID: 13794 RVA: 0x00011F50 File Offset: 0x00010150
		public AnimationCurve UserCountScaleOutCurve { get; private set; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x00011F59 File Offset: 0x00010159
		// (set) Token: 0x060035E4 RID: 13796 RVA: 0x00011F61 File Offset: 0x00010161
		public AnimationCurve UserCountTextChangeCurve { get; private set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x00011F6A File Offset: 0x0001016A
		// (set) Token: 0x060035E6 RID: 13798 RVA: 0x00011F72 File Offset: 0x00010172
		public float UserCountTextChangeDuration { get; private set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x00011F7B File Offset: 0x0001017B
		// (set) Token: 0x060035E8 RID: 13800 RVA: 0x00011F83 File Offset: 0x00010183
		public float UserCountTextHitParticleTime { get; private set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x060035E9 RID: 13801 RVA: 0x00011F8C File Offset: 0x0001018C
		// (set) Token: 0x060035EA RID: 13802 RVA: 0x00011F94 File Offset: 0x00010194
		public float StepCountTextHitParticleTime { get; private set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x00011F9D File Offset: 0x0001019D
		// (set) Token: 0x060035EC RID: 13804 RVA: 0x00011FA5 File Offset: 0x000101A5
		public Vector3 UserStartScale { get; private set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x00011FAE File Offset: 0x000101AE
		// (set) Token: 0x060035EE RID: 13806 RVA: 0x00011FB6 File Offset: 0x000101B6
		public float JumpXPosCutIntervalLength { get; private set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x00011FBF File Offset: 0x000101BF
		// (set) Token: 0x060035F0 RID: 13808 RVA: 0x00011FC7 File Offset: 0x000101C7
		public List<UserJumpValues> UserJumpValues { get; private set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x00011FD0 File Offset: 0x000101D0
		// (set) Token: 0x060035F2 RID: 13810 RVA: 0x00011FD8 File Offset: 0x000101D8
		public float JumpSfxDelay { get; private set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x00011FE1 File Offset: 0x000101E1
		// (set) Token: 0x060035F4 RID: 13812 RVA: 0x00011FE9 File Offset: 0x000101E9
		public float FallSfxDelay { get; private set; }
	}
}
