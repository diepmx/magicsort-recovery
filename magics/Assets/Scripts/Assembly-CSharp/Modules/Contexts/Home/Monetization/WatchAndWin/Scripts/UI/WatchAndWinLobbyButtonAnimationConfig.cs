using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000780 RID: 1920
	[CreateAssetMenu(fileName = "WatchAndWinLobbyButtonAnimationConfig", menuName = "Configs/WatchAndWinLobbyButtonAnimationConfig")]
	public class WatchAndWinLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x00013F04 File Offset: 0x00012104
		// (set) Token: 0x06003CA2 RID: 15522 RVA: 0x00013F0C File Offset: 0x0001210C
		public float SaleTextJumpDuration { get; private set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x00013F15 File Offset: 0x00012115
		// (set) Token: 0x06003CA4 RID: 15524 RVA: 0x00013F1D File Offset: 0x0001211D
		public AnimationCurve SaleTextSampleYPosition { get; private set; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x00013F26 File Offset: 0x00012126
		// (set) Token: 0x06003CA6 RID: 15526 RVA: 0x00013F2E File Offset: 0x0001212E
		public AnimationCurve SaleTextSampleZRotation { get; private set; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x00013F37 File Offset: 0x00012137
		// (set) Token: 0x06003CA8 RID: 15528 RVA: 0x00013F3F File Offset: 0x0001213F
		public AnimationCurve SaleTextFirstPivotZRotation { get; private set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x00013F48 File Offset: 0x00012148
		// (set) Token: 0x06003CAA RID: 15530 RVA: 0x00013F50 File Offset: 0x00012150
		public AnimationCurve SaleTextSecondPivotZRotation { get; private set; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x00013F59 File Offset: 0x00012159
		// (set) Token: 0x06003CAC RID: 15532 RVA: 0x00013F61 File Offset: 0x00012161
		public float FirstPivotRotationDuration { get; private set; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06003CAD RID: 15533 RVA: 0x00013F6A File Offset: 0x0001216A
		// (set) Token: 0x06003CAE RID: 15534 RVA: 0x00013F72 File Offset: 0x00012172
		public float SecondPivotRotationDuration { get; private set; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06003CAF RID: 15535 RVA: 0x00013F7B File Offset: 0x0001217B
		// (set) Token: 0x06003CB0 RID: 15536 RVA: 0x00013F83 File Offset: 0x00012183
		public float FirstPivotRotationMultiplier { get; private set; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003CB1 RID: 15537 RVA: 0x00013F8C File Offset: 0x0001218C
		// (set) Token: 0x06003CB2 RID: 15538 RVA: 0x00013F94 File Offset: 0x00012194
		public float SecondPivotRotationMultiplier { get; private set; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x00013F9D File Offset: 0x0001219D
		// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x00013FA5 File Offset: 0x000121A5
		public float MainLoopIntervalDuration { get; private set; }

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x00013FAE File Offset: 0x000121AE
		// (set) Token: 0x06003CB6 RID: 15542 RVA: 0x00013FB6 File Offset: 0x000121B6
		public Vector2 RandomStartDelayMinMax { get; private set; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x00013FBF File Offset: 0x000121BF
		// (set) Token: 0x06003CB8 RID: 15544 RVA: 0x00013FC7 File Offset: 0x000121C7
		public float IconScaleDuration { get; private set; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x00013FD0 File Offset: 0x000121D0
		// (set) Token: 0x06003CBA RID: 15546 RVA: 0x00013FD8 File Offset: 0x000121D8
		public AnimationCurve IconScaleCurve { get; private set; }
	}
}
