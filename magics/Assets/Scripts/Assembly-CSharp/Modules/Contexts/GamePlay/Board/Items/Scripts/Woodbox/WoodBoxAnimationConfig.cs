using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x0200042B RID: 1067
	[CreateAssetMenu(fileName = "WoodBoxAnimationConfig", menuName = "Configs/WoodBoxAnimationConfig")]
	public class WoodBoxAnimationConfig : ScriptableObject
	{
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x00008F5D File Offset: 0x0000715D
		// (set) Token: 0x06001A30 RID: 6704 RVA: 0x00008F65 File Offset: 0x00007165
		public float WoodBoxRevealTime { get; private set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00008F6E File Offset: 0x0000716E
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x00008F76 File Offset: 0x00007176
		public float AnimationLockRemoveTime { get; private set; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x00008F7F File Offset: 0x0000717F
		// (set) Token: 0x06001A34 RID: 6708 RVA: 0x00008F87 File Offset: 0x00007187
		public float WoodBoxBottleAnimationTime { get; private set; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x00008F90 File Offset: 0x00007190
		// (set) Token: 0x06001A36 RID: 6710 RVA: 0x00008F98 File Offset: 0x00007198
		public float BottleScaleDuration { get; private set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x00008FA1 File Offset: 0x000071A1
		// (set) Token: 0x06001A38 RID: 6712 RVA: 0x00008FA9 File Offset: 0x000071A9
		public AnimationCurve BottleScaleCurve { get; private set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x00008FB2 File Offset: 0x000071B2
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x00008FBA File Offset: 0x000071BA
		public Vector3 BottleStartScale { get; private set; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x00008FC3 File Offset: 0x000071C3
		// (set) Token: 0x06001A3C RID: 6716 RVA: 0x00008FCB File Offset: 0x000071CB
		public Vector3 BottlePunchRotationTarget { get; private set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x00008FD4 File Offset: 0x000071D4
		// (set) Token: 0x06001A3E RID: 6718 RVA: 0x00008FDC File Offset: 0x000071DC
		public float BottlePunchRotationDuration { get; private set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x00008FE5 File Offset: 0x000071E5
		// (set) Token: 0x06001A40 RID: 6720 RVA: 0x00008FED File Offset: 0x000071ED
		public int BottlePunchRotationVibrato { get; private set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001A41 RID: 6721 RVA: 0x00008FF6 File Offset: 0x000071F6
		// (set) Token: 0x06001A42 RID: 6722 RVA: 0x00008FFE File Offset: 0x000071FE
		public float BottlePunchRotationElasticity { get; private set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00009007 File Offset: 0x00007207
		// (set) Token: 0x06001A44 RID: 6724 RVA: 0x0000900F File Offset: 0x0000720F
		public float DoorTargetXScale { get; private set; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x00009018 File Offset: 0x00007218
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x00009020 File Offset: 0x00007220
		public float DoorScaleDuration { get; private set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x00009029 File Offset: 0x00007229
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x00009031 File Offset: 0x00007231
		public AnimationCurve DoorScaleCurve { get; private set; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x0000903A File Offset: 0x0000723A
		// (set) Token: 0x06001A4A RID: 6730 RVA: 0x00009042 File Offset: 0x00007242
		public float WoodBoxBreakTime { get; private set; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x0000904B File Offset: 0x0000724B
		// (set) Token: 0x06001A4C RID: 6732 RVA: 0x00009053 File Offset: 0x00007253
		public float WoodBoxBottomPivotAnimationTime { get; private set; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x0000905C File Offset: 0x0000725C
		// (set) Token: 0x06001A4E RID: 6734 RVA: 0x00009064 File Offset: 0x00007264
		public Vector3 BottomPivotTargetRotation { get; private set; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x0000906D File Offset: 0x0000726D
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x00009075 File Offset: 0x00007275
		public float BottomPivotRotationDuration { get; private set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0000907E File Offset: 0x0000727E
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x00009086 File Offset: 0x00007286
		public AnimationCurve BottomPivotRotationCurve { get; private set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x0000908F File Offset: 0x0000728F
		// (set) Token: 0x06001A54 RID: 6740 RVA: 0x00009097 File Offset: 0x00007297
		public Vector3 BottomPivotTargetScale { get; private set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x000090A0 File Offset: 0x000072A0
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x000090A8 File Offset: 0x000072A8
		public float BottomPivotScaleDuration { get; private set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x000090B1 File Offset: 0x000072B1
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x000090B9 File Offset: 0x000072B9
		public AnimationCurve BottomPivotScaleCurve { get; private set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x000090C2 File Offset: 0x000072C2
		// (set) Token: 0x06001A5A RID: 6746 RVA: 0x000090CA File Offset: 0x000072CA
		public float BottomPivotTargetYPosition { get; private set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000090D3 File Offset: 0x000072D3
		// (set) Token: 0x06001A5C RID: 6748 RVA: 0x000090DB File Offset: 0x000072DB
		public float BottomPivotMoveDuration { get; private set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x000090E4 File Offset: 0x000072E4
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x000090EC File Offset: 0x000072EC
		public AnimationCurve BottomPivotMoveCurve { get; private set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x000090F5 File Offset: 0x000072F5
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x000090FD File Offset: 0x000072FD
		public float RandomOffsetTimeBetweenBottles { get; private set; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x00009106 File Offset: 0x00007306
		// (set) Token: 0x06001A62 RID: 6754 RVA: 0x0000910E File Offset: 0x0000730E
		public float BottleWaterShakeDelay { get; private set; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x00009117 File Offset: 0x00007317
		// (set) Token: 0x06001A64 RID: 6756 RVA: 0x0000911F File Offset: 0x0000731F
		public float BackgroundFadeTime { get; set; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x00009128 File Offset: 0x00007328
		// (set) Token: 0x06001A66 RID: 6758 RVA: 0x00009130 File Offset: 0x00007330
		public float BackgroundFadeDuration { get; set; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x00009139 File Offset: 0x00007339
		// (set) Token: 0x06001A68 RID: 6760 RVA: 0x00009141 File Offset: 0x00007341
		public float BottleYMoveTarget { get; set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x0000914A File Offset: 0x0000734A
		// (set) Token: 0x06001A6A RID: 6762 RVA: 0x00009152 File Offset: 0x00007352
		public float BottleYMoveDuration { get; set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0000915B File Offset: 0x0000735B
		// (set) Token: 0x06001A6C RID: 6764 RVA: 0x00009163 File Offset: 0x00007363
		public AnimationCurve BottleMoveYCurve { get; set; }

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0000916C File Offset: 0x0000736C
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x00009174 File Offset: 0x00007374
		public float WoodBoxHideTime { get; set; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x0000917D File Offset: 0x0000737D
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x00009185 File Offset: 0x00007385
		public List<WoodBoxConfigsForSize> WoodBoxConfigs { get; set; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0000918E File Offset: 0x0000738E
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x00009196 File Offset: 0x00007396
		public List<WoodBoxRevealAnimationForBlocker> WoodBoxRevealAnimationForBlockers { get; set; }

		// Token: 0x06001A73 RID: 6771 RVA: 0x0000919F File Offset: 0x0000739F
		public WoodBoxConfigsForSize GetWoodBoxConfigsForSize(int size)
		{
			return null;
		}
	}
}
