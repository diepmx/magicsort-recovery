using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob
{
	// Token: 0x02000426 RID: 1062
	[CreateAssetMenu(fileName = "BlobAnimationConfig", menuName = "Configs/BlobAnimationConfig")]
	public class BlobAnimationConfig : ScriptableObject
	{
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x00008CCC File Offset: 0x00006ECC
		// (set) Token: 0x060019C1 RID: 6593 RVA: 0x00008CD4 File Offset: 0x00006ED4
		public float BlobMoveUpDuration { get; private set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x00008CDD File Offset: 0x00006EDD
		// (set) Token: 0x060019C3 RID: 6595 RVA: 0x00008CE5 File Offset: 0x00006EE5
		public AnimationCurve BlobMoveUpCurve { get; private set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x00008CEE File Offset: 0x00006EEE
		// (set) Token: 0x060019C5 RID: 6597 RVA: 0x00008CF6 File Offset: 0x00006EF6
		public int BezierResolution { get; private set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x00008CFF File Offset: 0x00006EFF
		// (set) Token: 0x060019C7 RID: 6599 RVA: 0x00008D07 File Offset: 0x00006F07
		public AnimationCurve BezierMoveCurve { get; private set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x00008D10 File Offset: 0x00006F10
		// (set) Token: 0x060019C9 RID: 6601 RVA: 0x00008D18 File Offset: 0x00006F18
		public Vector2 BlobEnterBottleBezierNodeOffset { get; private set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x00008D21 File Offset: 0x00006F21
		// (set) Token: 0x060019CB RID: 6603 RVA: 0x00008D29 File Offset: 0x00006F29
		public Vector2 BlobStartBezierNodeOffset { get; private set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x00008D32 File Offset: 0x00006F32
		// (set) Token: 0x060019CD RID: 6605 RVA: 0x00008D3A File Offset: 0x00006F3A
		public AnimationCurve BlobInsideBottleCurve { get; private set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x00008D43 File Offset: 0x00006F43
		// (set) Token: 0x060019CF RID: 6607 RVA: 0x00008D4B File Offset: 0x00006F4B
		public Vector3 BottleTopEntranceOffset { get; private set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x00008D54 File Offset: 0x00006F54
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x00008D5C File Offset: 0x00006F5C
		public float BlobTopPositionOffset { get; private set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x00008D65 File Offset: 0x00006F65
		// (set) Token: 0x060019D3 RID: 6611 RVA: 0x00008D6D File Offset: 0x00006F6D
		public float BezierShortDuration { get; private set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x00008D76 File Offset: 0x00006F76
		// (set) Token: 0x060019D5 RID: 6613 RVA: 0x00008D7E File Offset: 0x00006F7E
		public float BezierLongDuration { get; private set; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x00008D87 File Offset: 0x00006F87
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x00008D8F File Offset: 0x00006F8F
		public float BezierShortDistanceThreshold { get; private set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x00008D98 File Offset: 0x00006F98
		// (set) Token: 0x060019D9 RID: 6617 RVA: 0x00008DA0 File Offset: 0x00006FA0
		public Vector2 BlobMoveToBottomMinMaxDuration { get; private set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x00008DA9 File Offset: 0x00006FA9
		// (set) Token: 0x060019DB RID: 6619 RVA: 0x00008DB1 File Offset: 0x00006FB1
		public Vector2 BlobInsideMinMaxDistance { get; private set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x00008DBA File Offset: 0x00006FBA
		// (set) Token: 0x060019DD RID: 6621 RVA: 0x00008DC2 File Offset: 0x00006FC2
		public float BlobPathDurationSubtracted { get; private set; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060019DE RID: 6622 RVA: 0x00008DCB File Offset: 0x00006FCB
		// (set) Token: 0x060019DF RID: 6623 RVA: 0x00008DD3 File Offset: 0x00006FD3
		public List<Vector2> BlobXYSizeForHeight { get; private set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060019E0 RID: 6624 RVA: 0x00008DDC File Offset: 0x00006FDC
		// (set) Token: 0x060019E1 RID: 6625 RVA: 0x00008DE4 File Offset: 0x00006FE4
		public float BlobSizeChangeDuration { get; private set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060019E2 RID: 6626 RVA: 0x00008DED File Offset: 0x00006FED
		// (set) Token: 0x060019E3 RID: 6627 RVA: 0x00008DF5 File Offset: 0x00006FF5
		public Vector2 BlobEndSize { get; private set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x00008DFE File Offset: 0x00006FFE
		// (set) Token: 0x060019E5 RID: 6629 RVA: 0x00008E06 File Offset: 0x00007006
		public float BlobHeightToScaleMultiplier { get; private set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x00008E0F File Offset: 0x0000700F
		// (set) Token: 0x060019E7 RID: 6631 RVA: 0x00008E17 File Offset: 0x00007017
		public float BlobScaleDuration { get; private set; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x00008E20 File Offset: 0x00007020
		// (set) Token: 0x060019E9 RID: 6633 RVA: 0x00008E28 File Offset: 0x00007028
		public AnimationCurve BlobScaleCurve { get; private set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x00008E31 File Offset: 0x00007031
		// (set) Token: 0x060019EB RID: 6635 RVA: 0x00008E39 File Offset: 0x00007039
		public float BlobScaleTime { get; private set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x00008E42 File Offset: 0x00007042
		// (set) Token: 0x060019ED RID: 6637 RVA: 0x00008E4A File Offset: 0x0000704A
		public float BlobMaxScale { get; private set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x00008E53 File Offset: 0x00007053
		// (set) Token: 0x060019EF RID: 6639 RVA: 0x00008E5B File Offset: 0x0000705B
		public float BlobDeselectMoveDuration { get; private set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x00008E64 File Offset: 0x00007064
		// (set) Token: 0x060019F1 RID: 6641 RVA: 0x00008E6C File Offset: 0x0000706C
		public AnimationCurve BlobDeselectMoveCurve { get; private set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00008E75 File Offset: 0x00007075
		// (set) Token: 0x060019F3 RID: 6643 RVA: 0x00008E7D File Offset: 0x0000707D
		public float BlobResetScaleDuration { get; private set; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x00008E86 File Offset: 0x00007086
		// (set) Token: 0x060019F5 RID: 6645 RVA: 0x00008E8E File Offset: 0x0000708E
		public List<BlobBezierControlPoints> BlobBezierControlPointsByBottleDistance { get; private set; }

		// Token: 0x060019F6 RID: 6646 RVA: 0x00028B34 File Offset: 0x00026D34
		public BlobBezierControlPoints GetBlobBezierControlPointsByBottleDistance(int distance)
		{
			return default(BlobBezierControlPoints);
		}
	}
}
