using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x02000400 RID: 1024
	[CreateAssetMenu(fileName = "DailyBottleStretchAnimationConfig", menuName = "Configs/DailyBottleStretchAnimationConfig")]
	public class DailyBottleStretchAnimationConfig : ScriptableObject
	{
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x000088EB File Offset: 0x00006AEB
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x000088F3 File Offset: 0x00006AF3
		public float StretchInDuration { get; private set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000088FC File Offset: 0x00006AFC
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x00008904 File Offset: 0x00006B04
		public float StretchOutDuration { get; private set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x0000890D File Offset: 0x00006B0D
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x00008915 File Offset: 0x00006B15
		public AnimationCurve StretchInValueCurveY { get; private set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0000891E File Offset: 0x00006B1E
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x00008926 File Offset: 0x00006B26
		public AnimationCurve StretchInValueCurveX { get; private set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0000892F File Offset: 0x00006B2F
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x00008937 File Offset: 0x00006B37
		public AnimationCurve StretchOutValueCurveY { get; private set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x00008940 File Offset: 0x00006B40
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x00008948 File Offset: 0x00006B48
		public AnimationCurve StretchOutValueCurveX { get; private set; }
	}
}
