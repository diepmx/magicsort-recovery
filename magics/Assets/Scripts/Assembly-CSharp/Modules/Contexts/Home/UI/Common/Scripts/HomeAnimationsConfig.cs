using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006F7 RID: 1783
	[CreateAssetMenu(fileName = "HomeAnimationsConfig", menuName = "Configs/HomeAnimationsConfig")]
	public class HomeAnimationsConfig : ScriptableObject
	{
		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06003818 RID: 14360 RVA: 0x000129A5 File Offset: 0x00010BA5
		// (set) Token: 0x06003819 RID: 14361 RVA: 0x000129AD File Offset: 0x00010BAD
		public float UIOutsideOffset { get; private set; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x0600381A RID: 14362 RVA: 0x000129B6 File Offset: 0x00010BB6
		// (set) Token: 0x0600381B RID: 14363 RVA: 0x000129BE File Offset: 0x00010BBE
		public float UIHideDuration { get; private set; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x0600381C RID: 14364 RVA: 0x000129C7 File Offset: 0x00010BC7
		// (set) Token: 0x0600381D RID: 14365 RVA: 0x000129CF File Offset: 0x00010BCF
		public AnimationCurve UIHideCurve { get; private set; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x0600381E RID: 14366 RVA: 0x000129D8 File Offset: 0x00010BD8
		// (set) Token: 0x0600381F RID: 14367 RVA: 0x000129E0 File Offset: 0x00010BE0
		public float UIShowDuration { get; private set; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06003820 RID: 14368 RVA: 0x000129E9 File Offset: 0x00010BE9
		// (set) Token: 0x06003821 RID: 14369 RVA: 0x000129F1 File Offset: 0x00010BF1
		public AnimationCurve UIShowCurve { get; private set; }

		// Token: 0x04001F9B RID: 8091
		public float AfterSuperHardSmokeDelay;

		// Token: 0x04001F9C RID: 8092
		public float IntervalBeforeSmokeParticles;

		// Token: 0x04001F9D RID: 8093
		public float OnRegularLevelWinsLevelTextChangeDelay;

		// Token: 0x04001F9E RID: 8094
		public float OnHardLevelWinsLevelTextChangeDelay;
	}
}
