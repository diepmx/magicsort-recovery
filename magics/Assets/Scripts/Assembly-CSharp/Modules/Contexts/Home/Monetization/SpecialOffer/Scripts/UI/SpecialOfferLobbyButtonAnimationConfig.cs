using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D4 RID: 2004
	[CreateAssetMenu(fileName = "SpecialOfferLobbyButtonAnimationConfig", menuName = "Configs/SpecialOfferLobbyButtonAnimationConfig")]
	public class SpecialOfferLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06003FF3 RID: 16371 RVA: 0x0001504D File Offset: 0x0001324D
		// (set) Token: 0x06003FF4 RID: 16372 RVA: 0x00015055 File Offset: 0x00013255
		public float SaleTextJumpDuration { get; private set; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06003FF5 RID: 16373 RVA: 0x0001505E File Offset: 0x0001325E
		// (set) Token: 0x06003FF6 RID: 16374 RVA: 0x00015066 File Offset: 0x00013266
		public AnimationCurve SaleTextSampleYPosition { get; private set; }

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x0001506F File Offset: 0x0001326F
		// (set) Token: 0x06003FF8 RID: 16376 RVA: 0x00015077 File Offset: 0x00013277
		public AnimationCurve SaleTextSampleZRotation { get; private set; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06003FF9 RID: 16377 RVA: 0x00015080 File Offset: 0x00013280
		// (set) Token: 0x06003FFA RID: 16378 RVA: 0x00015088 File Offset: 0x00013288
		public AnimationCurve SaleTextFirstPivotZRotation { get; private set; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06003FFB RID: 16379 RVA: 0x00015091 File Offset: 0x00013291
		// (set) Token: 0x06003FFC RID: 16380 RVA: 0x00015099 File Offset: 0x00013299
		public AnimationCurve SaleTextSecondPivotZRotation { get; private set; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06003FFD RID: 16381 RVA: 0x000150A2 File Offset: 0x000132A2
		// (set) Token: 0x06003FFE RID: 16382 RVA: 0x000150AA File Offset: 0x000132AA
		public float FirstPivotRotationDuration { get; private set; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06003FFF RID: 16383 RVA: 0x000150B3 File Offset: 0x000132B3
		// (set) Token: 0x06004000 RID: 16384 RVA: 0x000150BB File Offset: 0x000132BB
		public float SecondPivotRotationDuration { get; private set; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06004001 RID: 16385 RVA: 0x000150C4 File Offset: 0x000132C4
		// (set) Token: 0x06004002 RID: 16386 RVA: 0x000150CC File Offset: 0x000132CC
		public float FirstPivotRotationMultiplier { get; private set; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06004003 RID: 16387 RVA: 0x000150D5 File Offset: 0x000132D5
		// (set) Token: 0x06004004 RID: 16388 RVA: 0x000150DD File Offset: 0x000132DD
		public float SecondPivotRotationMultiplier { get; private set; }

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06004005 RID: 16389 RVA: 0x000150E6 File Offset: 0x000132E6
		// (set) Token: 0x06004006 RID: 16390 RVA: 0x000150EE File Offset: 0x000132EE
		public float MainLoopIntervalDuration { get; private set; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06004007 RID: 16391 RVA: 0x000150F7 File Offset: 0x000132F7
		// (set) Token: 0x06004008 RID: 16392 RVA: 0x000150FF File Offset: 0x000132FF
		public Vector2 RandomStartDelayMinMax { get; private set; }

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06004009 RID: 16393 RVA: 0x00015108 File Offset: 0x00013308
		// (set) Token: 0x0600400A RID: 16394 RVA: 0x00015110 File Offset: 0x00013310
		public float IconScaleDuration { get; private set; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600400B RID: 16395 RVA: 0x00015119 File Offset: 0x00013319
		// (set) Token: 0x0600400C RID: 16396 RVA: 0x00015121 File Offset: 0x00013321
		public AnimationCurve IconScaleCurve { get; private set; }
	}
}
