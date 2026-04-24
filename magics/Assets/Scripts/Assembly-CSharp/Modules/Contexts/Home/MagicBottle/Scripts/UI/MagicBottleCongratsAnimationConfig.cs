using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000943 RID: 2371
	[CreateAssetMenu(fileName = "MagicBottleCongratsAnimationConfig", menuName = "Configs/MagicBottleCongratsAnimationConfig")]
	public class MagicBottleCongratsAnimationConfig : ScriptableObject
	{
		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06004F25 RID: 20261 RVA: 0x00019CCE File Offset: 0x00017ECE
		// (set) Token: 0x06004F26 RID: 20262 RVA: 0x00019CD6 File Offset: 0x00017ED6
		public float BottleEnlargeDuration { get; private set; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06004F27 RID: 20263 RVA: 0x00019CDF File Offset: 0x00017EDF
		// (set) Token: 0x06004F28 RID: 20264 RVA: 0x00019CE7 File Offset: 0x00017EE7
		public float FirstPathEndParticleTime { get; private set; }

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06004F29 RID: 20265 RVA: 0x00019CF0 File Offset: 0x00017EF0
		// (set) Token: 0x06004F2A RID: 20266 RVA: 0x00019CF8 File Offset: 0x00017EF8
		public float BottleEnlargeStartScale { get; private set; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06004F2B RID: 20267 RVA: 0x00019D01 File Offset: 0x00017F01
		// (set) Token: 0x06004F2C RID: 20268 RVA: 0x00019D09 File Offset: 0x00017F09
		public float BottleEnlargeEndScale { get; private set; }

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06004F2D RID: 20269 RVA: 0x00019D12 File Offset: 0x00017F12
		// (set) Token: 0x06004F2E RID: 20270 RVA: 0x00019D1A File Offset: 0x00017F1A
		public AnimationCurve BottleEnlargeScaleCurve { get; private set; }

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004F2F RID: 20271 RVA: 0x00019D23 File Offset: 0x00017F23
		// (set) Token: 0x06004F30 RID: 20272 RVA: 0x00019D2B File Offset: 0x00017F2B
		public Vector3 BezierAOffset { get; private set; }

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06004F31 RID: 20273 RVA: 0x00019D34 File Offset: 0x00017F34
		// (set) Token: 0x06004F32 RID: 20274 RVA: 0x00019D3C File Offset: 0x00017F3C
		public Vector3 BezierBOffset { get; private set; }

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06004F33 RID: 20275 RVA: 0x00019D45 File Offset: 0x00017F45
		// (set) Token: 0x06004F34 RID: 20276 RVA: 0x00019D4D File Offset: 0x00017F4D
		public Vector3 BezierEndPosition { get; private set; }

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06004F35 RID: 20277 RVA: 0x00019D56 File Offset: 0x00017F56
		// (set) Token: 0x06004F36 RID: 20278 RVA: 0x00019D5E File Offset: 0x00017F5E
		public AnimationCurve BezierCurve { get; private set; }

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06004F37 RID: 20279 RVA: 0x00019D67 File Offset: 0x00017F67
		// (set) Token: 0x06004F38 RID: 20280 RVA: 0x00019D6F File Offset: 0x00017F6F
		public float BezierDuration { get; private set; }

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06004F39 RID: 20281 RVA: 0x00019D78 File Offset: 0x00017F78
		// (set) Token: 0x06004F3A RID: 20282 RVA: 0x00019D80 File Offset: 0x00017F80
		public float BackgroundStartAlpha { get; private set; }

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06004F3B RID: 20283 RVA: 0x00019D89 File Offset: 0x00017F89
		// (set) Token: 0x06004F3C RID: 20284 RVA: 0x00019D91 File Offset: 0x00017F91
		public float BackgroundEndAlpha { get; private set; }

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06004F3D RID: 20285 RVA: 0x00019D9A File Offset: 0x00017F9A
		// (set) Token: 0x06004F3E RID: 20286 RVA: 0x00019DA2 File Offset: 0x00017FA2
		public float BackgroundFadeDuration { get; private set; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06004F3F RID: 20287 RVA: 0x00019DAB File Offset: 0x00017FAB
		// (set) Token: 0x06004F40 RID: 20288 RVA: 0x00019DB3 File Offset: 0x00017FB3
		public AnimationCurve BackgroundFadeCurve { get; private set; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06004F41 RID: 20289 RVA: 0x00019DBC File Offset: 0x00017FBC
		// (set) Token: 0x06004F42 RID: 20290 RVA: 0x00019DC4 File Offset: 0x00017FC4
		public float TextSequenceTime { get; private set; }

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06004F43 RID: 20291 RVA: 0x00019DCD File Offset: 0x00017FCD
		// (set) Token: 0x06004F44 RID: 20292 RVA: 0x00019DD5 File Offset: 0x00017FD5
		public float DescriptionTextTime { get; private set; }

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06004F45 RID: 20293 RVA: 0x00019DDE File Offset: 0x00017FDE
		// (set) Token: 0x06004F46 RID: 20294 RVA: 0x00019DE6 File Offset: 0x00017FE6
		public float TapToContinueTextTime { get; private set; }

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06004F47 RID: 20295 RVA: 0x00019DEF File Offset: 0x00017FEF
		// (set) Token: 0x06004F48 RID: 20296 RVA: 0x00019DF7 File Offset: 0x00017FF7
		public float TextScaleDuration { get; private set; }

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06004F49 RID: 20297 RVA: 0x00019E00 File Offset: 0x00018000
		// (set) Token: 0x06004F4A RID: 20298 RVA: 0x00019E08 File Offset: 0x00018008
		public AnimationCurve TextScaleCurve { get; private set; }

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06004F4B RID: 20299 RVA: 0x00019E11 File Offset: 0x00018011
		// (set) Token: 0x06004F4C RID: 20300 RVA: 0x00019E19 File Offset: 0x00018019
		public float EnableInputTime { get; private set; }

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06004F4D RID: 20301 RVA: 0x00019E22 File Offset: 0x00018022
		// (set) Token: 0x06004F4E RID: 20302 RVA: 0x00019E2A File Offset: 0x0001802A
		public float SecondPartBottleMoveDuration { get; private set; }

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06004F4F RID: 20303 RVA: 0x00019E33 File Offset: 0x00018033
		// (set) Token: 0x06004F50 RID: 20304 RVA: 0x00019E3B File Offset: 0x0001803B
		public AnimationCurve SecondPartBottleMoveCurve { get; private set; }

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06004F51 RID: 20305 RVA: 0x00019E44 File Offset: 0x00018044
		// (set) Token: 0x06004F52 RID: 20306 RVA: 0x00019E4C File Offset: 0x0001804C
		public float SecondPartTextScaleOutDuration { get; private set; }

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06004F53 RID: 20307 RVA: 0x00019E55 File Offset: 0x00018055
		// (set) Token: 0x06004F54 RID: 20308 RVA: 0x00019E5D File Offset: 0x0001805D
		public AnimationCurve SecondPartTextScaleOutCurve { get; private set; }

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06004F55 RID: 20309 RVA: 0x00019E66 File Offset: 0x00018066
		// (set) Token: 0x06004F56 RID: 20310 RVA: 0x00019E6E File Offset: 0x0001806E
		public float ClosePopupTime { get; private set; }

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06004F57 RID: 20311 RVA: 0x00019E77 File Offset: 0x00018077
		// (set) Token: 0x06004F58 RID: 20312 RVA: 0x00019E7F File Offset: 0x0001807F
		public AnimationCurve BottleScaleOutCurve { get; private set; }

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06004F59 RID: 20313 RVA: 0x00019E88 File Offset: 0x00018088
		// (set) Token: 0x06004F5A RID: 20314 RVA: 0x00019E90 File Offset: 0x00018090
		public Vector3 MagicBottleScaleOutTarget { get; private set; }

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06004F5B RID: 20315 RVA: 0x00019E99 File Offset: 0x00018099
		// (set) Token: 0x06004F5C RID: 20316 RVA: 0x00019EA1 File Offset: 0x000180A1
		public float PlayButtonMagicBottlePlayTime { get; private set; }
	}
}
