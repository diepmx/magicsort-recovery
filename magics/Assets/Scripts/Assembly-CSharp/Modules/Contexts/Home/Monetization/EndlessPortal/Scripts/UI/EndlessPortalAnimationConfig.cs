using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x020007FF RID: 2047
	[CreateAssetMenu(fileName = "EndlessPortalAnimationConfig", menuName = "Configs/EndlessPortalAnimationConfig")]
	public class EndlessPortalAnimationConfig : ScriptableObject
	{
		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x000155D9 File Offset: 0x000137D9
		// (set) Token: 0x06004125 RID: 16677 RVA: 0x000155E1 File Offset: 0x000137E1
		public AnimationCurve CardMoveAnimationCurve { get; set; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x000155EA File Offset: 0x000137EA
		// (set) Token: 0x06004127 RID: 16679 RVA: 0x000155F2 File Offset: 0x000137F2
		public AnimationCurve LastCardMoveAnimationCurve { get; set; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x000155FB File Offset: 0x000137FB
		// (set) Token: 0x06004129 RID: 16681 RVA: 0x00015603 File Offset: 0x00013803
		public AnimationCurve LastCardScaleUpAnimationCurve { get; set; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x0001560C File Offset: 0x0001380C
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x00015614 File Offset: 0x00013814
		public float CardDisappearDuration { get; set; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x0001561D File Offset: 0x0001381D
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x00015625 File Offset: 0x00013825
		public Vector3 CardDisappearOffset { get; set; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x0001562E File Offset: 0x0001382E
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x00015636 File Offset: 0x00013836
		public float CardMoveDuration { get; set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06004130 RID: 16688 RVA: 0x0001563F File Offset: 0x0001383F
		// (set) Token: 0x06004131 RID: 16689 RVA: 0x00015647 File Offset: 0x00013847
		public float FirstCardMoveDelayDuration { get; set; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x00015650 File Offset: 0x00013850
		// (set) Token: 0x06004133 RID: 16691 RVA: 0x00015658 File Offset: 0x00013858
		public float CardMoveDelayDuration { get; set; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x00015661 File Offset: 0x00013861
		// (set) Token: 0x06004135 RID: 16693 RVA: 0x00015669 File Offset: 0x00013869
		public float LastCardShowDelayDuration { get; set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x00015672 File Offset: 0x00013872
		// (set) Token: 0x06004137 RID: 16695 RVA: 0x0001567A File Offset: 0x0001387A
		public float LastCardMoveDuration { get; set; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x00015683 File Offset: 0x00013883
		// (set) Token: 0x06004139 RID: 16697 RVA: 0x0001568B File Offset: 0x0001388B
		public float LastCardScaleUpDuration { get; set; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x00015694 File Offset: 0x00013894
		// (set) Token: 0x0600413B RID: 16699 RVA: 0x0001569C File Offset: 0x0001389C
		public float LastCardScaleUpDelayDuration { get; set; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x000156A5 File Offset: 0x000138A5
		// (set) Token: 0x0600413D RID: 16701 RVA: 0x000156AD File Offset: 0x000138AD
		public float MoveAnimationDelayForChestReward { get; set; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x0600413E RID: 16702 RVA: 0x000156B6 File Offset: 0x000138B6
		// (set) Token: 0x0600413F RID: 16703 RVA: 0x000156BE File Offset: 0x000138BE
		public float MoveAnimationDelayForOneReward { get; set; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x000156C7 File Offset: 0x000138C7
		// (set) Token: 0x06004141 RID: 16705 RVA: 0x000156CF File Offset: 0x000138CF
		public Vector3 CardInitialScale { get; set; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x000156D8 File Offset: 0x000138D8
		// (set) Token: 0x06004143 RID: 16707 RVA: 0x000156E0 File Offset: 0x000138E0
		public float LockAnimationStartDelay { get; set; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06004144 RID: 16708 RVA: 0x000156E9 File Offset: 0x000138E9
		// (set) Token: 0x06004145 RID: 16709 RVA: 0x000156F1 File Offset: 0x000138F1
		public AnimationCurve LockFallAnimationCurve { get; set; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06004146 RID: 16710 RVA: 0x000156FA File Offset: 0x000138FA
		// (set) Token: 0x06004147 RID: 16711 RVA: 0x00015702 File Offset: 0x00013902
		public AnimationCurve LockBounceEase { get; set; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x0001570B File Offset: 0x0001390B
		// (set) Token: 0x06004149 RID: 16713 RVA: 0x00015713 File Offset: 0x00013913
		public AnimationCurve LockUnLockEase { get; set; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x0001571C File Offset: 0x0001391C
		// (set) Token: 0x0600414B RID: 16715 RVA: 0x00015724 File Offset: 0x00013924
		public AnimationCurve LockRotateEase { get; set; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x0600414C RID: 16716 RVA: 0x0001572D File Offset: 0x0001392D
		// (set) Token: 0x0600414D RID: 16717 RVA: 0x00015735 File Offset: 0x00013935
		public AnimationCurve LockTopMoveEase { get; set; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x0001573E File Offset: 0x0001393E
		// (set) Token: 0x0600414F RID: 16719 RVA: 0x00015746 File Offset: 0x00013946
		public AnimationCurve LockParentRotationAngleEase { get; set; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x0001574F File Offset: 0x0001394F
		// (set) Token: 0x06004151 RID: 16721 RVA: 0x00015757 File Offset: 0x00013957
		public float LockFallDistance { get; set; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x00015760 File Offset: 0x00013960
		// (set) Token: 0x06004153 RID: 16723 RVA: 0x00015768 File Offset: 0x00013968
		public float LockFallSideDistance { get; set; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x00015771 File Offset: 0x00013971
		// (set) Token: 0x06004155 RID: 16725 RVA: 0x00015779 File Offset: 0x00013979
		public float LockFallDuration { get; set; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06004156 RID: 16726 RVA: 0x00015782 File Offset: 0x00013982
		// (set) Token: 0x06004157 RID: 16727 RVA: 0x0001578A File Offset: 0x0001398A
		public float LockParticleAnimationDelay { get; set; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06004158 RID: 16728 RVA: 0x00015793 File Offset: 0x00013993
		// (set) Token: 0x06004159 RID: 16729 RVA: 0x0001579B File Offset: 0x0001399B
		public float LockBounceHeight { get; set; }

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x0600415A RID: 16730 RVA: 0x000157A4 File Offset: 0x000139A4
		// (set) Token: 0x0600415B RID: 16731 RVA: 0x000157AC File Offset: 0x000139AC
		public float LockBounceSideDistance { get; set; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x0600415C RID: 16732 RVA: 0x000157B5 File Offset: 0x000139B5
		// (set) Token: 0x0600415D RID: 16733 RVA: 0x000157BD File Offset: 0x000139BD
		public float LockBounceDuration { get; set; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x000157C6 File Offset: 0x000139C6
		// (set) Token: 0x0600415F RID: 16735 RVA: 0x000157CE File Offset: 0x000139CE
		public float LockOpenAngle { get; set; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06004160 RID: 16736 RVA: 0x000157D7 File Offset: 0x000139D7
		// (set) Token: 0x06004161 RID: 16737 RVA: 0x000157DF File Offset: 0x000139DF
		public float LockTopMoveOffsetX { get; set; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06004162 RID: 16738 RVA: 0x000157E8 File Offset: 0x000139E8
		// (set) Token: 0x06004163 RID: 16739 RVA: 0x000157F0 File Offset: 0x000139F0
		public float LockTopMoveOffsetY { get; set; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06004164 RID: 16740 RVA: 0x000157F9 File Offset: 0x000139F9
		// (set) Token: 0x06004165 RID: 16741 RVA: 0x00015801 File Offset: 0x00013A01
		public float LockAnimationDelayAfterParticle { get; set; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06004166 RID: 16742 RVA: 0x0001580A File Offset: 0x00013A0A
		// (set) Token: 0x06004167 RID: 16743 RVA: 0x00015812 File Offset: 0x00013A12
		public float LockParentRotationAngle { get; set; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06004168 RID: 16744 RVA: 0x0001581B File Offset: 0x00013A1B
		// (set) Token: 0x06004169 RID: 16745 RVA: 0x00015823 File Offset: 0x00013A23
		public Vector3 ButtonSmallestScale { get; set; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600416A RID: 16746 RVA: 0x0001582C File Offset: 0x00013A2C
		// (set) Token: 0x0600416B RID: 16747 RVA: 0x00015834 File Offset: 0x00013A34
		public Vector3 TickSmallestScale { get; set; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x0600416C RID: 16748 RVA: 0x0001583D File Offset: 0x00013A3D
		// (set) Token: 0x0600416D RID: 16749 RVA: 0x00015845 File Offset: 0x00013A45
		public float ButtonScaleDownDuration { get; set; }

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x0600416E RID: 16750 RVA: 0x0001584E File Offset: 0x00013A4E
		// (set) Token: 0x0600416F RID: 16751 RVA: 0x00015856 File Offset: 0x00013A56
		public float TickScaleUpDuration { get; set; }

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06004170 RID: 16752 RVA: 0x0001585F File Offset: 0x00013A5F
		// (set) Token: 0x06004171 RID: 16753 RVA: 0x00015867 File Offset: 0x00013A67
		public AnimationCurve ButtonScaleDownAnimationCurve { get; set; }

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x00015870 File Offset: 0x00013A70
		// (set) Token: 0x06004173 RID: 16755 RVA: 0x00015878 File Offset: 0x00013A78
		public AnimationCurve TickScaleUpAnimationCurve { get; set; }

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x00015881 File Offset: 0x00013A81
		// (set) Token: 0x06004175 RID: 16757 RVA: 0x00015889 File Offset: 0x00013A89
		public float RevealAnimationDelay { get; set; }

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06004176 RID: 16758 RVA: 0x00015892 File Offset: 0x00013A92
		// (set) Token: 0x06004177 RID: 16759 RVA: 0x0001589A File Offset: 0x00013A9A
		public float TickParticleAnimationDelay { get; set; }

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x000158A3 File Offset: 0x00013AA3
		// (set) Token: 0x06004179 RID: 16761 RVA: 0x000158AB File Offset: 0x00013AAB
		public float PriceMoveDuration { get; set; }

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x000158B4 File Offset: 0x00013AB4
		// (set) Token: 0x0600417B RID: 16763 RVA: 0x000158BC File Offset: 0x00013ABC
		public float PriceMoveDelay { get; set; }
	}
}
