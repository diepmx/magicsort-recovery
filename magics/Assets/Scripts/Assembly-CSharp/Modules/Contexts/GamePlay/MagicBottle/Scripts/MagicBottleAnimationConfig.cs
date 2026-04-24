using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x02000349 RID: 841
	[CreateAssetMenu(fileName = "MagicBottleAnimationConfig", menuName = "Configs/MagicBottleAnimationConfig")]
	public class MagicBottleAnimationConfig : ScriptableObject
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x000064AA File Offset: 0x000046AA
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x000064B2 File Offset: 0x000046B2
		public Vector3 EnterAnimationStartRotation { get; private set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x000064BB File Offset: 0x000046BB
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x000064C3 File Offset: 0x000046C3
		public Vector3 EnterAnimationEndRotation { get; private set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x000064CC File Offset: 0x000046CC
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x000064D4 File Offset: 0x000046D4
		public float EnterAnimationRotationDuration { get; private set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000064DD File Offset: 0x000046DD
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x000064E5 File Offset: 0x000046E5
		public AnimationCurve EnterAnimationRotationCurve { get; private set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x000064EE File Offset: 0x000046EE
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x000064F6 File Offset: 0x000046F6
		public Vector3 StartControlPointOffset { get; private set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x000064FF File Offset: 0x000046FF
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x00006507 File Offset: 0x00004707
		public Vector3 StartControlPointOffset3Row { get; private set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x00006510 File Offset: 0x00004710
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x00006518 File Offset: 0x00004718
		public Vector3 EndControlPointOffset { get; private set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x00006521 File Offset: 0x00004721
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x00006529 File Offset: 0x00004729
		public Vector3 EndControlPointOffset3Row { get; private set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x00006532 File Offset: 0x00004732
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x0000653A File Offset: 0x0000473A
		public float GoToTargetAnimationDuration { get; private set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00006543 File Offset: 0x00004743
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0000654B File Offset: 0x0000474B
		public AnimationCurve GoToTargetAnimationCurve { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x00006554 File Offset: 0x00004754
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0000655C File Offset: 0x0000475C
		public float JumpDuration { get; private set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x00006565 File Offset: 0x00004765
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0000656D File Offset: 0x0000476D
		public Vector3 JumpHeight { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x00006576 File Offset: 0x00004776
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0000657E File Offset: 0x0000477E
		public AnimationCurve JumpCurve { get; private set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x00006587 File Offset: 0x00004787
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0000658F File Offset: 0x0000478F
		public float BottleSpritesFadeOutDuration { get; private set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x00006598 File Offset: 0x00004798
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x000065A0 File Offset: 0x000047A0
		public float BottleDarkBackSpritesFadeDuration { get; private set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x000065A9 File Offset: 0x000047A9
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x000065B1 File Offset: 0x000047B1
		public float BottleDarkBackSpritesFadeEndValue { get; private set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000065BA File Offset: 0x000047BA
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x000065C2 File Offset: 0x000047C2
		public float SilhouetteSpriteFadeOutDuration { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x000065CB File Offset: 0x000047CB
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x000065D3 File Offset: 0x000047D3
		public Vector3 BottleTargetPositionOffset { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x000065DC File Offset: 0x000047DC
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x000065E4 File Offset: 0x000047E4
		public float BottleMoveDownToSitPositionDuration { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x000065ED File Offset: 0x000047ED
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x000065F5 File Offset: 0x000047F5
		public AnimationCurve BottleMoveDownToSitPositionCurve { get; private set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000065FE File Offset: 0x000047FE
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x00006606 File Offset: 0x00004806
		public float FirstMoveTime { get; private set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0000660F File Offset: 0x0000480F
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x00006617 File Offset: 0x00004817
		public float SecondMoveTime { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00006620 File Offset: 0x00004820
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x00006628 File Offset: 0x00004828
		public float CloseMagicBottleTime { get; private set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x00006631 File Offset: 0x00004831
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x00006639 File Offset: 0x00004839
		public float SitParticleTime { get; private set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x00006642 File Offset: 0x00004842
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0000664A File Offset: 0x0000484A
		public Vector3 SitParticleOffset { get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x00006653 File Offset: 0x00004853
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0000665B File Offset: 0x0000485B
		public float ScaleDuration { get; private set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00006664 File Offset: 0x00004864
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0000666C File Offset: 0x0000486C
		public AnimationCurve ScaleXCurve { get; private set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00006675 File Offset: 0x00004875
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x0000667D File Offset: 0x0000487D
		public AnimationCurve ScaleYCurve { get; private set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00006686 File Offset: 0x00004886
		// (set) Token: 0x06001196 RID: 4502 RVA: 0x0000668E File Offset: 0x0000488E
		public float EndScaleForBottleSitXY { get; private set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00006697 File Offset: 0x00004897
		// (set) Token: 0x06001198 RID: 4504 RVA: 0x0000669F File Offset: 0x0000489F
		public float ShineDuration { get; private set; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x000066A8 File Offset: 0x000048A8
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x000066B0 File Offset: 0x000048B0
		public float ShineStartValue { get; private set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x000066B9 File Offset: 0x000048B9
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x000066C1 File Offset: 0x000048C1
		public float ShineEndValue { get; private set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x000066CA File Offset: 0x000048CA
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x000066D2 File Offset: 0x000048D2
		public AnimationCurve ShineCurve { get; private set; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x000066DB File Offset: 0x000048DB
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x000066E3 File Offset: 0x000048E3
		public float ShineTime { get; private set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x000066EC File Offset: 0x000048EC
		// (set) Token: 0x060011A2 RID: 4514 RVA: 0x000066F4 File Offset: 0x000048F4
		public float BottleJumpRotationDuration { get; private set; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x000066FD File Offset: 0x000048FD
		// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00006705 File Offset: 0x00004905
		public AnimationCurve BottleJumpRotationCurve { get; private set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0000670E File Offset: 0x0000490E
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00006716 File Offset: 0x00004916
		public float OpenTrailParticleTime { get; private set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0000671F File Offset: 0x0000491F
		// (set) Token: 0x060011A8 RID: 4520 RVA: 0x00006727 File Offset: 0x00004927
		public float DeParentTrailParticleTime { get; private set; }
	}
}
