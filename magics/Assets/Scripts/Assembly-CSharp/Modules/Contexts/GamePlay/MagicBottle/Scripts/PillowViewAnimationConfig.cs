using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x0200034D RID: 845
	[CreateAssetMenu(fileName = "PillowViewAnimationConfig", menuName = "Configs/PillowViewAnimationConfig")]
	public class PillowViewAnimationConfig : ScriptableObject
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00006784 File Offset: 0x00004984
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x0000678C File Offset: 0x0000498C
		public Vector3 EnterAnimationStartRotation { get; private set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x00006795 File Offset: 0x00004995
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x0000679D File Offset: 0x0000499D
		public Vector3 EnterAnimationEndRotation { get; private set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x000067A6 File Offset: 0x000049A6
		// (set) Token: 0x060011C2 RID: 4546 RVA: 0x000067AE File Offset: 0x000049AE
		public float EnterAnimationRotationDuration { get; private set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000067B7 File Offset: 0x000049B7
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x000067BF File Offset: 0x000049BF
		public AnimationCurve EnterAnimationRotationCurve { get; private set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x000067C8 File Offset: 0x000049C8
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x000067D0 File Offset: 0x000049D0
		public float EnterAnimationDuration { get; private set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x000067D9 File Offset: 0x000049D9
		// (set) Token: 0x060011C8 RID: 4552 RVA: 0x000067E1 File Offset: 0x000049E1
		public AnimationCurve EnterAnimationCurve { get; private set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x000067EA File Offset: 0x000049EA
		// (set) Token: 0x060011CA RID: 4554 RVA: 0x000067F2 File Offset: 0x000049F2
		public float LeaveAnimationDuration { get; private set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x000067FB File Offset: 0x000049FB
		// (set) Token: 0x060011CC RID: 4556 RVA: 0x00006803 File Offset: 0x00004A03
		public AnimationCurve LeaveAnimationCurve { get; private set; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x0000680C File Offset: 0x00004A0C
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x00006814 File Offset: 0x00004A14
		public Vector3 LeaveAnimationEndRotation { get; private set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x0000681D File Offset: 0x00004A1D
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00006825 File Offset: 0x00004A25
		public float LeaveAnimationRotationDuration { get; private set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0000682E File Offset: 0x00004A2E
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00006836 File Offset: 0x00004A36
		public AnimationCurve LeaveAnimationRotationCurve { get; private set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0000683F File Offset: 0x00004A3F
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x00006847 File Offset: 0x00004A47
		public float BottleJumpTime { get; private set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00006850 File Offset: 0x00004A50
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00006858 File Offset: 0x00004A58
		public float PillowMoveOutTime { get; private set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x00006861 File Offset: 0x00004A61
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x00006869 File Offset: 0x00004A69
		public float CloseFirstTrailParticleTime { get; private set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x00006872 File Offset: 0x00004A72
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0000687A File Offset: 0x00004A7A
		public Vector3 BottleRow3PillowCenterPosition { get; private set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x00006883 File Offset: 0x00004A83
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x0000688B File Offset: 0x00004A8B
		public Vector3 BottleRow3PillowOffset { get; private set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00006894 File Offset: 0x00004A94
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x0000689C File Offset: 0x00004A9C
		public List<PillowPositionValues> PillowPositionValues { get; private set; }

		// Token: 0x060011DF RID: 4575 RVA: 0x000283CC File Offset: 0x000265CC
		public PillowPositionValues GetPillowOffsetForBottleCountInRow(int highestBottleCountInRow)
		{
			return default(PillowPositionValues);
		}
	}
}
