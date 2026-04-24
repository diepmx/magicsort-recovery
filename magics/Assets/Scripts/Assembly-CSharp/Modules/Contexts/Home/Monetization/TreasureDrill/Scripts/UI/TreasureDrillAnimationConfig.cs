using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x0200079B RID: 1947
	[CreateAssetMenu(fileName = "TreasureDrillAnimationConfig", menuName = "Configs/TreasureDrillAnimationConfig")]
	public class TreasureDrillAnimationConfig : ScriptableObject
	{
		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x000144F9 File Offset: 0x000126F9
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x00014501 File Offset: 0x00012701
		public float DrillStepSize { get; set; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x0001450A File Offset: 0x0001270A
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x00014512 File Offset: 0x00012712
		public float DelayBeforeDrillAnimation { get; set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x0001451B File Offset: 0x0001271B
		// (set) Token: 0x06003DC5 RID: 15813 RVA: 0x00014523 File Offset: 0x00012723
		public float DelayBeforeProgressBarAnimation { get; set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x0001452C File Offset: 0x0001272C
		// (set) Token: 0x06003DC7 RID: 15815 RVA: 0x00014534 File Offset: 0x00012734
		public float DrillAnimationStepPassDuration { get; set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x0001453D File Offset: 0x0001273D
		// (set) Token: 0x06003DC9 RID: 15817 RVA: 0x00014545 File Offset: 0x00012745
		public float ProgressBarAnimationDuration { get; set; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x0001454E File Offset: 0x0001274E
		// (set) Token: 0x06003DCB RID: 15819 RVA: 0x00014556 File Offset: 0x00012756
		public float ProgressBarTotalAnimationDuration { get; set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06003DCC RID: 15820 RVA: 0x0001455F File Offset: 0x0001275F
		// (set) Token: 0x06003DCD RID: 15821 RVA: 0x00014567 File Offset: 0x00012767
		public AnimationCurve ProgressBarFillCurve { get; set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x00014570 File Offset: 0x00012770
		// (set) Token: 0x06003DCF RID: 15823 RVA: 0x00014578 File Offset: 0x00012778
		public float LockAnimationStartDelay { get; set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x00014581 File Offset: 0x00012781
		// (set) Token: 0x06003DD1 RID: 15825 RVA: 0x00014589 File Offset: 0x00012789
		public float LockBounceHeight { get; set; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x00014592 File Offset: 0x00012792
		// (set) Token: 0x06003DD3 RID: 15827 RVA: 0x0001459A File Offset: 0x0001279A
		public float LockAnimationDelayAfterParticle { get; set; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x000145A3 File Offset: 0x000127A3
		// (set) Token: 0x06003DD5 RID: 15829 RVA: 0x000145AB File Offset: 0x000127AB
		public float LockBounceDuration { get; set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06003DD6 RID: 15830 RVA: 0x000145B4 File Offset: 0x000127B4
		// (set) Token: 0x06003DD7 RID: 15831 RVA: 0x000145BC File Offset: 0x000127BC
		public AnimationCurve LockBounceEase { get; set; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06003DD8 RID: 15832 RVA: 0x000145C5 File Offset: 0x000127C5
		// (set) Token: 0x06003DD9 RID: 15833 RVA: 0x000145CD File Offset: 0x000127CD
		public float LockOpenAngle { get; set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x000145D6 File Offset: 0x000127D6
		// (set) Token: 0x06003DDB RID: 15835 RVA: 0x000145DE File Offset: 0x000127DE
		public AnimationCurve LockUnLockEase { get; set; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x000145E7 File Offset: 0x000127E7
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x000145EF File Offset: 0x000127EF
		public float LockTopMoveOffsetX { get; set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x000145F8 File Offset: 0x000127F8
		// (set) Token: 0x06003DDF RID: 15839 RVA: 0x00014600 File Offset: 0x00012800
		public float LockTopMoveOffsetY { get; set; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x00014609 File Offset: 0x00012809
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x00014611 File Offset: 0x00012811
		public AnimationCurve LockTopMoveEase { get; set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x0001461A File Offset: 0x0001281A
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x00014622 File Offset: 0x00012822
		public float LockFallDistance { get; set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x0001462B File Offset: 0x0001282B
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x00014633 File Offset: 0x00012833
		public float LockFallDuration { get; set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x0001463C File Offset: 0x0001283C
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x00014644 File Offset: 0x00012844
		public AnimationCurve LockFallAnimationCurve { get; set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x0001464D File Offset: 0x0001284D
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x00014655 File Offset: 0x00012855
		public float LockParticleAnimationDelay { get; set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06003DEA RID: 15850 RVA: 0x0001465E File Offset: 0x0001285E
		// (set) Token: 0x06003DEB RID: 15851 RVA: 0x00014666 File Offset: 0x00012866
		public float LockBounceSideDistance { get; set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06003DEC RID: 15852 RVA: 0x0001466F File Offset: 0x0001286F
		// (set) Token: 0x06003DED RID: 15853 RVA: 0x00014677 File Offset: 0x00012877
		public float LockParentRotationAngle { get; set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06003DEE RID: 15854 RVA: 0x00014680 File Offset: 0x00012880
		// (set) Token: 0x06003DEF RID: 15855 RVA: 0x00014688 File Offset: 0x00012888
		public AnimationCurve LockParentRotationAngleEase { get; set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x00014691 File Offset: 0x00012891
		// (set) Token: 0x06003DF1 RID: 15857 RVA: 0x00014699 File Offset: 0x00012899
		public Vector3 TickSmallestScale { get; set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06003DF2 RID: 15858 RVA: 0x000146A2 File Offset: 0x000128A2
		// (set) Token: 0x06003DF3 RID: 15859 RVA: 0x000146AA File Offset: 0x000128AA
		public float TickScaleUpDuration { get; set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06003DF4 RID: 15860 RVA: 0x000146B3 File Offset: 0x000128B3
		// (set) Token: 0x06003DF5 RID: 15861 RVA: 0x000146BB File Offset: 0x000128BB
		public AnimationCurve TickScaleUpAnimationCurve { get; set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x000146C4 File Offset: 0x000128C4
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x000146CC File Offset: 0x000128CC
		public float TickParticleAnimationDelay { get; set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x000146D5 File Offset: 0x000128D5
		// (set) Token: 0x06003DF9 RID: 15865 RVA: 0x000146DD File Offset: 0x000128DD
		public float RevealAnimationDelay { get; set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x000146E6 File Offset: 0x000128E6
		// (set) Token: 0x06003DFB RID: 15867 RVA: 0x000146EE File Offset: 0x000128EE
		public AnimationCurve ProgressAnimationCurve { get; private set; }
	}
}
