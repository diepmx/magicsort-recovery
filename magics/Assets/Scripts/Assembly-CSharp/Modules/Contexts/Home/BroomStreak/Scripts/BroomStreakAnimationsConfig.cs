using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AED RID: 2797
	[CreateAssetMenu(fileName = "BroomStreakAnimationsConfig", menuName = "Configs/BroomStreakAnimationsConfig")]
	public class BroomStreakAnimationsConfig : ScriptableObject
	{
		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06005F19 RID: 24345 RVA: 0x0001EE5E File Offset: 0x0001D05E
		// (set) Token: 0x06005F1A RID: 24346 RVA: 0x0001EE66 File Offset: 0x0001D066
		public AnimationCurve CatMoveCurve { get; private set; }

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06005F1B RID: 24347 RVA: 0x0001EE6F File Offset: 0x0001D06F
		// (set) Token: 0x06005F1C RID: 24348 RVA: 0x0001EE77 File Offset: 0x0001D077
		public float CatMoveDuration { get; private set; }

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06005F1D RID: 24349 RVA: 0x0001EE80 File Offset: 0x0001D080
		// (set) Token: 0x06005F1E RID: 24350 RVA: 0x0001EE88 File Offset: 0x0001D088
		public float RiseDelayAfterStart { get; private set; }

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06005F1F RID: 24351 RVA: 0x0001EE91 File Offset: 0x0001D091
		// (set) Token: 0x06005F20 RID: 24352 RVA: 0x0001EE99 File Offset: 0x0001D099
		public Vector3 CatStartRotation { get; private set; }

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06005F21 RID: 24353 RVA: 0x0001EEA2 File Offset: 0x0001D0A2
		// (set) Token: 0x06005F22 RID: 24354 RVA: 0x0001EEAA File Offset: 0x0001D0AA
		public Vector3 CatEndRotation { get; private set; }

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06005F23 RID: 24355 RVA: 0x0001EEB3 File Offset: 0x0001D0B3
		// (set) Token: 0x06005F24 RID: 24356 RVA: 0x0001EEBB File Offset: 0x0001D0BB
		public float CatStartRotationDuration { get; private set; }

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06005F25 RID: 24357 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
		// (set) Token: 0x06005F26 RID: 24358 RVA: 0x0001EECC File Offset: 0x0001D0CC
		public float CatEndRotationDuration { get; private set; }

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06005F27 RID: 24359 RVA: 0x0001EED5 File Offset: 0x0001D0D5
		// (set) Token: 0x06005F28 RID: 24360 RVA: 0x0001EEDD File Offset: 0x0001D0DD
		public AnimationCurve CatStartRotationCurve { get; private set; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06005F29 RID: 24361 RVA: 0x0001EEE6 File Offset: 0x0001D0E6
		// (set) Token: 0x06005F2A RID: 24362 RVA: 0x0001EEEE File Offset: 0x0001D0EE
		public AnimationCurve CatEndRotationCurve { get; private set; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06005F2B RID: 24363 RVA: 0x0001EEF7 File Offset: 0x0001D0F7
		// (set) Token: 0x06005F2C RID: 24364 RVA: 0x0001EEFF File Offset: 0x0001D0FF
		public AnimationCurve ProgressCurve { get; private set; }

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06005F2D RID: 24365 RVA: 0x0001EF08 File Offset: 0x0001D108
		// (set) Token: 0x06005F2E RID: 24366 RVA: 0x0001EF10 File Offset: 0x0001D110
		public float ProgressDuration { get; private set; }

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06005F2F RID: 24367 RVA: 0x0001EF19 File Offset: 0x0001D119
		// (set) Token: 0x06005F30 RID: 24368 RVA: 0x0001EF21 File Offset: 0x0001D121
		public AnimationCurve ScrollTweenCurve { get; private set; }

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06005F31 RID: 24369 RVA: 0x0001EF2A File Offset: 0x0001D12A
		// (set) Token: 0x06005F32 RID: 24370 RVA: 0x0001EF32 File Offset: 0x0001D132
		public float ScrollTweenDuration { get; private set; }

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06005F33 RID: 24371 RVA: 0x0001EF3B File Offset: 0x0001D13B
		// (set) Token: 0x06005F34 RID: 24372 RVA: 0x0001EF43 File Offset: 0x0001D143
		public float ScrollBarMaxSize { get; private set; }

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06005F35 RID: 24373 RVA: 0x0001EF4C File Offset: 0x0001D14C
		// (set) Token: 0x06005F36 RID: 24374 RVA: 0x0001EF54 File Offset: 0x0001D154
		public float ScrollBarMinSize { get; private set; }

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06005F37 RID: 24375 RVA: 0x0001EF5D File Offset: 0x0001D15D
		// (set) Token: 0x06005F38 RID: 24376 RVA: 0x0001EF65 File Offset: 0x0001D165
		public float ParallaxYPosition { get; private set; }

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06005F39 RID: 24377 RVA: 0x0001EF6E File Offset: 0x0001D16E
		// (set) Token: 0x06005F3A RID: 24378 RVA: 0x0001EF76 File Offset: 0x0001D176
		public float RewardsRevealDelay { get; private set; }

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06005F3B RID: 24379 RVA: 0x0001EF7F File Offset: 0x0001D17F
		// (set) Token: 0x06005F3C RID: 24380 RVA: 0x0001EF87 File Offset: 0x0001D187
		public float HorizontalOffset { get; private set; }

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06005F3D RID: 24381 RVA: 0x0001EF90 File Offset: 0x0001D190
		// (set) Token: 0x06005F3E RID: 24382 RVA: 0x0001EF98 File Offset: 0x0001D198
		public float VerticalOffset { get; private set; }

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06005F3F RID: 24383 RVA: 0x0001EFA1 File Offset: 0x0001D1A1
		// (set) Token: 0x06005F40 RID: 24384 RVA: 0x0001EFA9 File Offset: 0x0001D1A9
		public float RevealAnimationChestOffset { get; private set; }

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06005F41 RID: 24385 RVA: 0x0001EFB2 File Offset: 0x0001D1B2
		// (set) Token: 0x06005F42 RID: 24386 RVA: 0x0001EFBA File Offset: 0x0001D1BA
		public float DelayBetweenReveals { get; set; }

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06005F43 RID: 24387 RVA: 0x0001EFC3 File Offset: 0x0001D1C3
		// (set) Token: 0x06005F44 RID: 24388 RVA: 0x0001EFCB File Offset: 0x0001D1CB
		public Vector3 PivotOffset { get; private set; }

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06005F45 RID: 24389 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		// (set) Token: 0x06005F46 RID: 24390 RVA: 0x0001EFDC File Offset: 0x0001D1DC
		public Sprite IntermediateGreenSprite { get; private set; }

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06005F47 RID: 24391 RVA: 0x0001EFE5 File Offset: 0x0001D1E5
		// (set) Token: 0x06005F48 RID: 24392 RVA: 0x0001EFED File Offset: 0x0001D1ED
		public Sprite IntermediatePurpleSprite { get; private set; }

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06005F49 RID: 24393 RVA: 0x0001EFF6 File Offset: 0x0001D1F6
		// (set) Token: 0x06005F4A RID: 24394 RVA: 0x0001EFFE File Offset: 0x0001D1FE
		public Sprite MainStepUnlockedSprite { get; private set; }

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06005F4B RID: 24395 RVA: 0x0001F007 File Offset: 0x0001D207
		// (set) Token: 0x06005F4C RID: 24396 RVA: 0x0001F00F File Offset: 0x0001D20F
		public Sprite MainStepLockedSprite { get; private set; }

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06005F4D RID: 24397 RVA: 0x0001F018 File Offset: 0x0001D218
		// (set) Token: 0x06005F4E RID: 24398 RVA: 0x0001F020 File Offset: 0x0001D220
		public Vector3 MainStepUnlockScale { get; private set; }

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06005F4F RID: 24399 RVA: 0x0001F029 File Offset: 0x0001D229
		// (set) Token: 0x06005F50 RID: 24400 RVA: 0x0001F031 File Offset: 0x0001D231
		public float MainStepFirstScaleDuration { get; private set; }

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06005F51 RID: 24401 RVA: 0x0001F03A File Offset: 0x0001D23A
		// (set) Token: 0x06005F52 RID: 24402 RVA: 0x0001F042 File Offset: 0x0001D242
		public float MainStepSecondScaleDuration { get; private set; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06005F53 RID: 24403 RVA: 0x0001F04B File Offset: 0x0001D24B
		// (set) Token: 0x06005F54 RID: 24404 RVA: 0x0001F053 File Offset: 0x0001D253
		public float MainStepParticleHitStartTime { get; private set; }

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06005F55 RID: 24405 RVA: 0x0001F05C File Offset: 0x0001D25C
		// (set) Token: 0x06005F56 RID: 24406 RVA: 0x0001F064 File Offset: 0x0001D264
		public AnimationCurve MainStepFirstScaleCurve { get; private set; }

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06005F57 RID: 24407 RVA: 0x0001F06D File Offset: 0x0001D26D
		// (set) Token: 0x06005F58 RID: 24408 RVA: 0x0001F075 File Offset: 0x0001D275
		public AnimationCurve MainStepSecondScaleCurve { get; private set; }

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06005F59 RID: 24409 RVA: 0x0001F07E File Offset: 0x0001D27E
		// (set) Token: 0x06005F5A RID: 24410 RVA: 0x0001F086 File Offset: 0x0001D286
		public float ChestGreenTickStartTime { get; private set; }

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06005F5B RID: 24411 RVA: 0x0001F08F File Offset: 0x0001D28F
		// (set) Token: 0x06005F5C RID: 24412 RVA: 0x0001F097 File Offset: 0x0001D297
		public float ChestParticleStartTime { get; private set; }

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06005F5D RID: 24413 RVA: 0x0001F0A0 File Offset: 0x0001D2A0
		// (set) Token: 0x06005F5E RID: 24414 RVA: 0x0001F0A8 File Offset: 0x0001D2A8
		public float ChestOpenAnimationTime { get; private set; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06005F5F RID: 24415 RVA: 0x0001F0B1 File Offset: 0x0001D2B1
		// (set) Token: 0x06005F60 RID: 24416 RVA: 0x0001F0B9 File Offset: 0x0001D2B9
		public Vector3 GreenTickStartScale { get; private set; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06005F61 RID: 24417 RVA: 0x0001F0C2 File Offset: 0x0001D2C2
		// (set) Token: 0x06005F62 RID: 24418 RVA: 0x0001F0CA File Offset: 0x0001D2CA
		public Vector3 GreenTickEndScale { get; private set; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06005F63 RID: 24419 RVA: 0x0001F0D3 File Offset: 0x0001D2D3
		// (set) Token: 0x06005F64 RID: 24420 RVA: 0x0001F0DB File Offset: 0x0001D2DB
		public float GreenTickDuration { get; private set; }

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06005F65 RID: 24421 RVA: 0x0001F0E4 File Offset: 0x0001D2E4
		// (set) Token: 0x06005F66 RID: 24422 RVA: 0x0001F0EC File Offset: 0x0001D2EC
		public AnimationCurve GreenTickCurve { get; private set; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06005F67 RID: 24423 RVA: 0x0001F0F5 File Offset: 0x0001D2F5
		// (set) Token: 0x06005F68 RID: 24424 RVA: 0x0001F0FD File Offset: 0x0001D2FD
		public float FallProgressBarDelayForFirstEverShow { get; private set; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06005F69 RID: 24425 RVA: 0x0001F106 File Offset: 0x0001D306
		// (set) Token: 0x06005F6A RID: 24426 RVA: 0x0001F10E File Offset: 0x0001D30E
		public float FallProgressBarDurationForFirstEverShow { get; private set; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06005F6B RID: 24427 RVA: 0x0001F117 File Offset: 0x0001D317
		// (set) Token: 0x06005F6C RID: 24428 RVA: 0x0001F11F File Offset: 0x0001D31F
		public AnimationCurve FallAnimationCurveForFirstEverShow { get; private set; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06005F6D RID: 24429 RVA: 0x0001F128 File Offset: 0x0001D328
		// (set) Token: 0x06005F6E RID: 24430 RVA: 0x0001F130 File Offset: 0x0001D330
		public float FallEndWaitDurationFirstEverShow { get; private set; }

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06005F6F RID: 24431 RVA: 0x0001F139 File Offset: 0x0001D339
		// (set) Token: 0x06005F70 RID: 24432 RVA: 0x0001F141 File Offset: 0x0001D341
		public float EnableInputTime { get; private set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06005F71 RID: 24433 RVA: 0x0001F14A File Offset: 0x0001D34A
		// (set) Token: 0x06005F72 RID: 24434 RVA: 0x0001F152 File Offset: 0x0001D352
		public float CatFallDurationMultiplier { get; private set; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06005F73 RID: 24435 RVA: 0x0001F15B File Offset: 0x0001D35B
		// (set) Token: 0x06005F74 RID: 24436 RVA: 0x0001F163 File Offset: 0x0001D363
		public Vector2 CatFallDurationMinMax { get; private set; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06005F75 RID: 24437 RVA: 0x0001F16C File Offset: 0x0001D36C
		// (set) Token: 0x06005F76 RID: 24438 RVA: 0x0001F174 File Offset: 0x0001D374
		public AnimationCurve CatFallCurve { get; private set; }

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06005F77 RID: 24439 RVA: 0x0001F17D File Offset: 0x0001D37D
		// (set) Token: 0x06005F78 RID: 24440 RVA: 0x0001F185 File Offset: 0x0001D385
		public AnimationCurve CatFallProgressCurve { get; private set; }

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06005F79 RID: 24441 RVA: 0x0001F18E File Offset: 0x0001D38E
		// (set) Token: 0x06005F7A RID: 24442 RVA: 0x0001F196 File Offset: 0x0001D396
		public AnimationCurve CatFallSampleCurve { get; private set; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06005F7B RID: 24443 RVA: 0x0001F19F File Offset: 0x0001D39F
		// (set) Token: 0x06005F7C RID: 24444 RVA: 0x0001F1A7 File Offset: 0x0001D3A7
		public float CatFallDelay { get; private set; }

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06005F7D RID: 24445 RVA: 0x0001F1B0 File Offset: 0x0001D3B0
		// (set) Token: 0x06005F7E RID: 24446 RVA: 0x0001F1B8 File Offset: 0x0001D3B8
		public float CatFallGroundOffset { get; private set; }

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06005F7F RID: 24447 RVA: 0x0001F1C1 File Offset: 0x0001D3C1
		// (set) Token: 0x06005F80 RID: 24448 RVA: 0x0001F1C9 File Offset: 0x0001D3C9
		public Sprite CheckPointPlatformSprite { get; private set; }

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06005F81 RID: 24449 RVA: 0x0001F1D2 File Offset: 0x0001D3D2
		// (set) Token: 0x06005F82 RID: 24450 RVA: 0x0001F1DA File Offset: 0x0001D3DA
		public Sprite DefaultPlatformSprite { get; private set; }

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06005F83 RID: 24451 RVA: 0x0001F1E3 File Offset: 0x0001D3E3
		// (set) Token: 0x06005F84 RID: 24452 RVA: 0x0001F1EB File Offset: 0x0001D3EB
		public Sprite CheckPointIconRedSprite { get; private set; }

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06005F85 RID: 24453 RVA: 0x0001F1F4 File Offset: 0x0001D3F4
		// (set) Token: 0x06005F86 RID: 24454 RVA: 0x0001F1FC File Offset: 0x0001D3FC
		public Sprite CheckPointIconGreenSprite { get; private set; }

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06005F87 RID: 24455 RVA: 0x0001F205 File Offset: 0x0001D405
		// (set) Token: 0x06005F88 RID: 24456 RVA: 0x0001F20D File Offset: 0x0001D40D
		public Sprite DefaultIconSprite { get; private set; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06005F89 RID: 24457 RVA: 0x0001F216 File Offset: 0x0001D416
		// (set) Token: 0x06005F8A RID: 24458 RVA: 0x0001F21E File Offset: 0x0001D41E
		public float CheckPointUnlockAnimationTime { get; private set; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06005F8B RID: 24459 RVA: 0x0001F227 File Offset: 0x0001D427
		// (set) Token: 0x06005F8C RID: 24460 RVA: 0x0001F22F File Offset: 0x0001D42F
		public float ScrollBarConstantMargin { get; private set; }

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06005F8D RID: 24461 RVA: 0x0001F238 File Offset: 0x0001D438
		// (set) Token: 0x06005F8E RID: 24462 RVA: 0x0001F240 File Offset: 0x0001D440
		public float MoveToNextCheckPointIntervalTime { get; private set; }

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06005F8F RID: 24463 RVA: 0x0001F249 File Offset: 0x0001D449
		// (set) Token: 0x06005F90 RID: 24464 RVA: 0x0001F251 File Offset: 0x0001D451
		public float MoveToNextCheckPointIntervalDuration { get; private set; }

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06005F91 RID: 24465 RVA: 0x0001F25A File Offset: 0x0001D45A
		// (set) Token: 0x06005F92 RID: 24466 RVA: 0x0001F262 File Offset: 0x0001D462
		public AnimationCurve MoveToNextCheckPointIntervalCurve { get; private set; }

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06005F93 RID: 24467 RVA: 0x0001F26B File Offset: 0x0001D46B
		// (set) Token: 0x06005F94 RID: 24468 RVA: 0x0001F273 File Offset: 0x0001D473
		public float FirstSplitConstantMargin { get; private set; }

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06005F95 RID: 24469 RVA: 0x0001F27C File Offset: 0x0001D47C
		// (set) Token: 0x06005F96 RID: 24470 RVA: 0x0001F284 File Offset: 0x0001D484
		public float LastStepConstantMargin { get; private set; }

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06005F97 RID: 24471 RVA: 0x0001F28D File Offset: 0x0001D48D
		// (set) Token: 0x06005F98 RID: 24472 RVA: 0x0001F295 File Offset: 0x0001D495
		public float ResultsViewMargin { get; private set; }

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06005F99 RID: 24473 RVA: 0x0001F29E File Offset: 0x0001D49E
		// (set) Token: 0x06005F9A RID: 24474 RVA: 0x0001F2A6 File Offset: 0x0001D4A6
		public Vector3 PlatformLeftPivotTargetScale { get; private set; }

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06005F9B RID: 24475 RVA: 0x0001F2AF File Offset: 0x0001D4AF
		// (set) Token: 0x06005F9C RID: 24476 RVA: 0x0001F2B7 File Offset: 0x0001D4B7
		public float PlatformLeftPivotTargetScaleDuration { get; private set; }

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06005F9D RID: 24477 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		// (set) Token: 0x06005F9E RID: 24478 RVA: 0x0001F2C8 File Offset: 0x0001D4C8
		public AnimationCurve PlatformLeftPivotTargetScaleCurve { get; private set; }

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06005F9F RID: 24479 RVA: 0x0001F2D1 File Offset: 0x0001D4D1
		// (set) Token: 0x06005FA0 RID: 24480 RVA: 0x0001F2D9 File Offset: 0x0001D4D9
		public float PlatformLeftPivotTargetScaleTime { get; private set; }

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06005FA1 RID: 24481 RVA: 0x0001F2E2 File Offset: 0x0001D4E2
		// (set) Token: 0x06005FA2 RID: 24482 RVA: 0x0001F2EA File Offset: 0x0001D4EA
		public float CatCheckPointPlatformOffset { get; private set; }

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06005FA3 RID: 24483 RVA: 0x0001F2F3 File Offset: 0x0001D4F3
		// (set) Token: 0x06005FA4 RID: 24484 RVA: 0x0001F2FB File Offset: 0x0001D4FB
		public float CatRiseFromCheckPointPlatformOffset { get; private set; }

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06005FA5 RID: 24485 RVA: 0x0001F304 File Offset: 0x0001D504
		// (set) Token: 0x06005FA6 RID: 24486 RVA: 0x0001F30C File Offset: 0x0001D50C
		public float BroomStreakCatFallDuration { get; set; }
	}
}
