using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006BE RID: 1726
	[CreateAssetMenu(fileName = "SkyJumpAreYouSureAnimationConfig", menuName = "Configs/SkyJumpAreYouSureAnimationConfig")]
	public class SkyJumpAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060035F6 RID: 13814 RVA: 0x00011FFA File Offset: 0x000101FA
		// (set) Token: 0x060035F7 RID: 13815 RVA: 0x00012002 File Offset: 0x00010202
		public float AnimationStartDelay { get; private set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060035F8 RID: 13816 RVA: 0x0001200B File Offset: 0x0001020B
		// (set) Token: 0x060035F9 RID: 13817 RVA: 0x00012013 File Offset: 0x00010213
		public float PillowFallTime { get; private set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x0001201C File Offset: 0x0001021C
		// (set) Token: 0x060035FB RID: 13819 RVA: 0x00012024 File Offset: 0x00010224
		public float JumpFallYPosition { get; private set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x0001202D File Offset: 0x0001022D
		// (set) Token: 0x060035FD RID: 13821 RVA: 0x00012035 File Offset: 0x00010235
		public float JumpFallXPosition { get; private set; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x060035FE RID: 13822 RVA: 0x0001203E File Offset: 0x0001023E
		// (set) Token: 0x060035FF RID: 13823 RVA: 0x00012046 File Offset: 0x00010246
		public float JumpScalePrepDuration { get; private set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003600 RID: 13824 RVA: 0x0001204F File Offset: 0x0001024F
		// (set) Token: 0x06003601 RID: 13825 RVA: 0x00012057 File Offset: 0x00010257
		public Vector3 JumpScalePrep { get; private set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003602 RID: 13826 RVA: 0x00012060 File Offset: 0x00010260
		// (set) Token: 0x06003603 RID: 13827 RVA: 0x00012068 File Offset: 0x00010268
		public AnimationCurve JumpScalePrepAnimationCurve { get; private set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x00012071 File Offset: 0x00010271
		// (set) Token: 0x06003605 RID: 13829 RVA: 0x00012079 File Offset: 0x00010279
		public float UserJumpDelay { get; private set; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06003606 RID: 13830 RVA: 0x00012082 File Offset: 0x00010282
		// (set) Token: 0x06003607 RID: 13831 RVA: 0x0001208A File Offset: 0x0001028A
		public float PillowJumpScalePrepDuration { get; private set; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06003608 RID: 13832 RVA: 0x00012093 File Offset: 0x00010293
		// (set) Token: 0x06003609 RID: 13833 RVA: 0x0001209B File Offset: 0x0001029B
		public Vector3 PillowJumpScalePrep { get; private set; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600360A RID: 13834 RVA: 0x000120A4 File Offset: 0x000102A4
		// (set) Token: 0x0600360B RID: 13835 RVA: 0x000120AC File Offset: 0x000102AC
		public AnimationCurve PillowJumpScalePrepAnimationCurve { get; private set; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600360C RID: 13836 RVA: 0x000120B5 File Offset: 0x000102B5
		// (set) Token: 0x0600360D RID: 13837 RVA: 0x000120BD File Offset: 0x000102BD
		public float JumpPower { get; private set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600360E RID: 13838 RVA: 0x000120C6 File Offset: 0x000102C6
		// (set) Token: 0x0600360F RID: 13839 RVA: 0x000120CE File Offset: 0x000102CE
		public float PillowFallDuration { get; private set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x000120D7 File Offset: 0x000102D7
		// (set) Token: 0x06003611 RID: 13841 RVA: 0x000120DF File Offset: 0x000102DF
		public AnimationCurve PillowFallCurve { get; private set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x000120E8 File Offset: 0x000102E8
		// (set) Token: 0x06003613 RID: 13843 RVA: 0x000120F0 File Offset: 0x000102F0
		public float PillowFallYPosition { get; private set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x000120F9 File Offset: 0x000102F9
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x00012101 File Offset: 0x00010301
		public float JumpFallDuration { get; private set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x0001210A File Offset: 0x0001030A
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x00012112 File Offset: 0x00010312
		public float MidAirRotationDuration { get; private set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x0001211B File Offset: 0x0001031B
		// (set) Token: 0x06003619 RID: 13849 RVA: 0x00012123 File Offset: 0x00010323
		public float RestartDelayTime { get; private set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x0600361A RID: 13850 RVA: 0x0001212C File Offset: 0x0001032C
		// (set) Token: 0x0600361B RID: 13851 RVA: 0x00012134 File Offset: 0x00010334
		public AnimationCurve MidAirRotationEase { get; private set; }
	}
}
