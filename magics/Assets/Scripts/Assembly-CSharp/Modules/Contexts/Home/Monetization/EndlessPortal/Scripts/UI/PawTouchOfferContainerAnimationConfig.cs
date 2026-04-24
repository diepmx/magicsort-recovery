using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x0200080D RID: 2061
	[CreateAssetMenu(fileName = "PawTouchOfferContainerAnimationConfig", menuName = "Configs/PawTouchOfferContainerAnimationConfig")]
	public class PawTouchOfferContainerAnimationConfig : ScriptableObject
	{
		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x0600421C RID: 16924 RVA: 0x00015C67 File Offset: 0x00013E67
		// (set) Token: 0x0600421D RID: 16925 RVA: 0x00015C6F File Offset: 0x00013E6F
		public float ButtonScaleStart { get; set; }

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x00015C78 File Offset: 0x00013E78
		// (set) Token: 0x0600421F RID: 16927 RVA: 0x00015C80 File Offset: 0x00013E80
		public float ButtonScaleDuration { get; set; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x00015C89 File Offset: 0x00013E89
		// (set) Token: 0x06004221 RID: 16929 RVA: 0x00015C91 File Offset: 0x00013E91
		public AnimationCurve ButtonScaleCurve { get; set; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x00015C9A File Offset: 0x00013E9A
		// (set) Token: 0x06004223 RID: 16931 RVA: 0x00015CA2 File Offset: 0x00013EA2
		public Vector3 ButtonFromScale { get; set; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06004224 RID: 16932 RVA: 0x00015CAB File Offset: 0x00013EAB
		// (set) Token: 0x06004225 RID: 16933 RVA: 0x00015CB3 File Offset: 0x00013EB3
		public Vector3 ButtonToScale { get; set; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06004226 RID: 16934 RVA: 0x00015CBC File Offset: 0x00013EBC
		// (set) Token: 0x06004227 RID: 16935 RVA: 0x00015CC4 File Offset: 0x00013EC4
		public float TickScaleStart { get; set; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x00015CCD File Offset: 0x00013ECD
		// (set) Token: 0x06004229 RID: 16937 RVA: 0x00015CD5 File Offset: 0x00013ED5
		public float TickScaleDuration { get; set; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x0600422A RID: 16938 RVA: 0x00015CDE File Offset: 0x00013EDE
		// (set) Token: 0x0600422B RID: 16939 RVA: 0x00015CE6 File Offset: 0x00013EE6
		public AnimationCurve TickScaleCurve { get; set; }

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x0600422C RID: 16940 RVA: 0x00015CEF File Offset: 0x00013EEF
		// (set) Token: 0x0600422D RID: 16941 RVA: 0x00015CF7 File Offset: 0x00013EF7
		public Vector3 TickFromScale { get; set; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x0600422E RID: 16942 RVA: 0x00015D00 File Offset: 0x00013F00
		// (set) Token: 0x0600422F RID: 16943 RVA: 0x00015D08 File Offset: 0x00013F08
		public Vector3 TickToScale { get; set; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06004230 RID: 16944 RVA: 0x00015D11 File Offset: 0x00013F11
		// (set) Token: 0x06004231 RID: 16945 RVA: 0x00015D19 File Offset: 0x00013F19
		public float TickParticleDelay { get; set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06004232 RID: 16946 RVA: 0x00015D22 File Offset: 0x00013F22
		// (set) Token: 0x06004233 RID: 16947 RVA: 0x00015D2A File Offset: 0x00013F2A
		public float ContainerScaleDelay { get; set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06004234 RID: 16948 RVA: 0x00015D33 File Offset: 0x00013F33
		// (set) Token: 0x06004235 RID: 16949 RVA: 0x00015D3B File Offset: 0x00013F3B
		public float ContainerScaleDuration { get; set; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06004236 RID: 16950 RVA: 0x00015D44 File Offset: 0x00013F44
		// (set) Token: 0x06004237 RID: 16951 RVA: 0x00015D4C File Offset: 0x00013F4C
		public AnimationCurve ContainerScaleCurve { get; set; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06004238 RID: 16952 RVA: 0x00015D55 File Offset: 0x00013F55
		// (set) Token: 0x06004239 RID: 16953 RVA: 0x00015D5D File Offset: 0x00013F5D
		public Vector3 ContainerFromScale { get; set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x0600423A RID: 16954 RVA: 0x00015D66 File Offset: 0x00013F66
		// (set) Token: 0x0600423B RID: 16955 RVA: 0x00015D6E File Offset: 0x00013F6E
		public Vector3 ContainerToScale { get; set; }
	}
}
