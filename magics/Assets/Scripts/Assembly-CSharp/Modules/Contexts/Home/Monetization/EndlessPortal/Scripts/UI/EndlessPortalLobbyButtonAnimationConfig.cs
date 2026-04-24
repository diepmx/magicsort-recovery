using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000803 RID: 2051
	[CreateAssetMenu(fileName = "EndlessPortalLobbyButtonAnimationConfig", menuName = "Configs/EndlessPortalLobbyButtonAnimationConfig")]
	public class EndlessPortalLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x000158FF File Offset: 0x00013AFF
		// (set) Token: 0x0600418D RID: 16781 RVA: 0x00015907 File Offset: 0x00013B07
		public float CoinFallDuration { get; private set; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x00015910 File Offset: 0x00013B10
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x00015918 File Offset: 0x00013B18
		public AnimationCurve CoinFallCurve { get; private set; }

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x00015921 File Offset: 0x00013B21
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x00015929 File Offset: 0x00013B29
		public float CoinConsecutiveDelay { get; private set; }

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x00015932 File Offset: 0x00013B32
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x0001593A File Offset: 0x00013B3A
		public Vector3 CoinShrinkStartTarget { get; private set; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x00015943 File Offset: 0x00013B43
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x0001594B File Offset: 0x00013B4B
		public float CoinShrinkStartDuration { get; private set; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x00015954 File Offset: 0x00013B54
		// (set) Token: 0x06004197 RID: 16791 RVA: 0x0001595C File Offset: 0x00013B5C
		public AnimationCurve CoinShrinkStartCurve { get; private set; }

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x00015965 File Offset: 0x00013B65
		// (set) Token: 0x06004199 RID: 16793 RVA: 0x0001596D File Offset: 0x00013B6D
		public float CoinShrinkEndDuration { get; private set; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x00015976 File Offset: 0x00013B76
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x0001597E File Offset: 0x00013B7E
		public AnimationCurve CoinShrinkEndCurve { get; private set; }

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x00015987 File Offset: 0x00013B87
		// (set) Token: 0x0600419D RID: 16797 RVA: 0x0001598F File Offset: 0x00013B8F
		public Vector3 CoinHidePositionOffset { get; private set; }

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x00015998 File Offset: 0x00013B98
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x000159A0 File Offset: 0x00013BA0
		public float CoinFadeInDuration { get; private set; }

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x000159A9 File Offset: 0x00013BA9
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x000159B1 File Offset: 0x00013BB1
		public float SaleTextDelay { get; private set; }

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x000159BA File Offset: 0x00013BBA
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x000159C2 File Offset: 0x00013BC2
		public float CoinHideMoveDuration { get; private set; }

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x000159CB File Offset: 0x00013BCB
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x000159D3 File Offset: 0x00013BD3
		public AnimationCurve CoinHideScaleCurve { get; private set; }

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x000159DC File Offset: 0x00013BDC
		// (set) Token: 0x060041A7 RID: 16807 RVA: 0x000159E4 File Offset: 0x00013BE4
		public float CoinLoopInterval { get; private set; }

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060041A8 RID: 16808 RVA: 0x000159ED File Offset: 0x00013BED
		// (set) Token: 0x060041A9 RID: 16809 RVA: 0x000159F5 File Offset: 0x00013BF5
		public Vector2 RandomStartDelayMinMax { get; private set; }

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x000159FE File Offset: 0x00013BFE
		// (set) Token: 0x060041AB RID: 16811 RVA: 0x00015A06 File Offset: 0x00013C06
		public float CoinWaitInsideDuration { get; private set; }

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x00015A0F File Offset: 0x00013C0F
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x00015A17 File Offset: 0x00013C17
		public float InnerPortalLoopDuration { get; private set; }

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x00015A20 File Offset: 0x00013C20
		// (set) Token: 0x060041AF RID: 16815 RVA: 0x00015A28 File Offset: 0x00013C28
		public float SaleTextJumpDuration { get; private set; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x00015A31 File Offset: 0x00013C31
		// (set) Token: 0x060041B1 RID: 16817 RVA: 0x00015A39 File Offset: 0x00013C39
		public AnimationCurve SaleTextSampleYPosition { get; private set; }

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x00015A42 File Offset: 0x00013C42
		// (set) Token: 0x060041B3 RID: 16819 RVA: 0x00015A4A File Offset: 0x00013C4A
		public AnimationCurve SaleTextSampleZRotation { get; private set; }

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060041B4 RID: 16820 RVA: 0x00015A53 File Offset: 0x00013C53
		// (set) Token: 0x060041B5 RID: 16821 RVA: 0x00015A5B File Offset: 0x00013C5B
		public AnimationCurve SaleTextFirstPivotZRotation { get; private set; }

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060041B6 RID: 16822 RVA: 0x00015A64 File Offset: 0x00013C64
		// (set) Token: 0x060041B7 RID: 16823 RVA: 0x00015A6C File Offset: 0x00013C6C
		public AnimationCurve SaleTextSecondPivotZRotation { get; private set; }

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060041B8 RID: 16824 RVA: 0x00015A75 File Offset: 0x00013C75
		// (set) Token: 0x060041B9 RID: 16825 RVA: 0x00015A7D File Offset: 0x00013C7D
		public float FirstPivotRotationDuration { get; private set; }

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060041BA RID: 16826 RVA: 0x00015A86 File Offset: 0x00013C86
		// (set) Token: 0x060041BB RID: 16827 RVA: 0x00015A8E File Offset: 0x00013C8E
		public float SecondPivotRotationDuration { get; private set; }

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060041BC RID: 16828 RVA: 0x00015A97 File Offset: 0x00013C97
		// (set) Token: 0x060041BD RID: 16829 RVA: 0x00015A9F File Offset: 0x00013C9F
		public float FirstPivotRotationMultiplier { get; private set; }

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060041BE RID: 16830 RVA: 0x00015AA8 File Offset: 0x00013CA8
		// (set) Token: 0x060041BF RID: 16831 RVA: 0x00015AB0 File Offset: 0x00013CB0
		public float SecondPivotRotationMultiplier { get; private set; }

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x00015AB9 File Offset: 0x00013CB9
		// (set) Token: 0x060041C1 RID: 16833 RVA: 0x00015AC1 File Offset: 0x00013CC1
		public float CoinMoveOutwardsDuration { get; private set; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x00015ACA File Offset: 0x00013CCA
		// (set) Token: 0x060041C3 RID: 16835 RVA: 0x00015AD2 File Offset: 0x00013CD2
		public AnimationCurve CoinMoveOutwardsCurve { get; private set; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060041C4 RID: 16836 RVA: 0x00015ADB File Offset: 0x00013CDB
		// (set) Token: 0x060041C5 RID: 16837 RVA: 0x00015AE3 File Offset: 0x00013CE3
		public Vector3 MoveOutwardsTargetRotation { get; private set; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060041C6 RID: 16838 RVA: 0x00015AEC File Offset: 0x00013CEC
		// (set) Token: 0x060041C7 RID: 16839 RVA: 0x00015AF4 File Offset: 0x00013CF4
		public AnimationCurve MoveOutwardsRotationCurve { get; private set; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060041C8 RID: 16840 RVA: 0x00015AFD File Offset: 0x00013CFD
		// (set) Token: 0x060041C9 RID: 16841 RVA: 0x00015B05 File Offset: 0x00013D05
		public float MoveCoinInwardsDuration { get; private set; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x00015B0E File Offset: 0x00013D0E
		// (set) Token: 0x060041CB RID: 16843 RVA: 0x00015B16 File Offset: 0x00013D16
		public AnimationCurve MoveCoinInwardsCurve { get; private set; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x00015B1F File Offset: 0x00013D1F
		// (set) Token: 0x060041CD RID: 16845 RVA: 0x00015B27 File Offset: 0x00013D27
		public float MoveCoinOutwardsConsecutive { get; private set; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060041CE RID: 16846 RVA: 0x00015B30 File Offset: 0x00013D30
		// (set) Token: 0x060041CF RID: 16847 RVA: 0x00015B38 File Offset: 0x00013D38
		public float CoinScaleInDuration { get; private set; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060041D0 RID: 16848 RVA: 0x00015B41 File Offset: 0x00013D41
		// (set) Token: 0x060041D1 RID: 16849 RVA: 0x00015B49 File Offset: 0x00013D49
		public AnimationCurve CoinScaleInCurve { get; private set; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060041D2 RID: 16850 RVA: 0x00015B52 File Offset: 0x00013D52
		// (set) Token: 0x060041D3 RID: 16851 RVA: 0x00015B5A File Offset: 0x00013D5A
		public float CoinMoveToInitialPositionDuration { get; private set; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060041D4 RID: 16852 RVA: 0x00015B63 File Offset: 0x00013D63
		// (set) Token: 0x060041D5 RID: 16853 RVA: 0x00015B6B File Offset: 0x00013D6B
		public AnimationCurve CoinMoveToInitialPositionCurve { get; private set; }
	}
}
