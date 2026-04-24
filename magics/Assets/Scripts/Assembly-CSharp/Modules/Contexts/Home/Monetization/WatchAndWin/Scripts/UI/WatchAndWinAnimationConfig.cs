using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x0200077E RID: 1918
	[CreateAssetMenu(fileName = "WatchAndWinAnimationConfig", menuName = "Configs/WatchAndWinAnimationConfig")]
	public class WatchAndWinAnimationConfig : ScriptableObject
	{
		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x00013E59 File Offset: 0x00012059
		// (set) Token: 0x06003C89 RID: 15497 RVA: 0x00013E61 File Offset: 0x00012061
		public float ProgressMoveDuration { get; private set; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x00013E6A File Offset: 0x0001206A
		// (set) Token: 0x06003C8B RID: 15499 RVA: 0x00013E72 File Offset: 0x00012072
		public AnimationCurve ProgressMoveCurve { get; private set; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06003C8C RID: 15500 RVA: 0x00013E7B File Offset: 0x0001207B
		// (set) Token: 0x06003C8D RID: 15501 RVA: 0x00013E83 File Offset: 0x00012083
		public float ProgressStartTime { get; private set; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06003C8E RID: 15502 RVA: 0x00013E8C File Offset: 0x0001208C
		// (set) Token: 0x06003C8F RID: 15503 RVA: 0x00013E94 File Offset: 0x00012094
		public float GreenTickStartTime { get; private set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06003C90 RID: 15504 RVA: 0x00013E9D File Offset: 0x0001209D
		// (set) Token: 0x06003C91 RID: 15505 RVA: 0x00013EA5 File Offset: 0x000120A5
		public float GreenTickScaleDuration { get; private set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06003C92 RID: 15506 RVA: 0x00013EAE File Offset: 0x000120AE
		// (set) Token: 0x06003C93 RID: 15507 RVA: 0x00013EB6 File Offset: 0x000120B6
		public AnimationCurve GreenTickScaleCurve { get; private set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06003C94 RID: 15508 RVA: 0x00013EBF File Offset: 0x000120BF
		// (set) Token: 0x06003C95 RID: 15509 RVA: 0x00013EC7 File Offset: 0x000120C7
		public float GreenTickStartScale { get; private set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x00013ED0 File Offset: 0x000120D0
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x00013ED8 File Offset: 0x000120D8
		public List<float> MainStepPositions { get; private set; }

		// Token: 0x06003C98 RID: 15512 RVA: 0x00013EE1 File Offset: 0x000120E1
		public float GetStepPosition(int progress, List<int> intervals)
		{
			return 0f;
		}
	}
}
