using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008CD RID: 2253
	[CreateAssetMenu(fileName = "MagicStreakGaeMultiplierBarAnimationConfig", menuName = "Configs/MagicStreakGaeMultiplierBarAnimationConfig")]
	public class MagicStreakGaeMultiplierBarAnimationConfig : ScriptableObject
	{
		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06004A0F RID: 18959 RVA: 0x00018442 File Offset: 0x00016642
		// (set) Token: 0x06004A10 RID: 18960 RVA: 0x0001844A File Offset: 0x0001664A
		public float ShowBarMoveDuration { get; private set; }

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06004A11 RID: 18961 RVA: 0x00018453 File Offset: 0x00016653
		// (set) Token: 0x06004A12 RID: 18962 RVA: 0x0001845B File Offset: 0x0001665B
		public float DelayAfterBarSlideIn { get; private set; }

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06004A13 RID: 18963 RVA: 0x00018464 File Offset: 0x00016664
		// (set) Token: 0x06004A14 RID: 18964 RVA: 0x0001846C File Offset: 0x0001666C
		public AnimationCurve ShowBarMoveCurve { get; private set; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06004A15 RID: 18965 RVA: 0x00018475 File Offset: 0x00016675
		// (set) Token: 0x06004A16 RID: 18966 RVA: 0x0001847D File Offset: 0x0001667D
		public float HideBarMoveDuration { get; private set; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06004A17 RID: 18967 RVA: 0x00018486 File Offset: 0x00016686
		// (set) Token: 0x06004A18 RID: 18968 RVA: 0x0001848E File Offset: 0x0001668E
		public AnimationCurve HideBarMoveCurve { get; private set; }

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06004A19 RID: 18969 RVA: 0x00018497 File Offset: 0x00016697
		// (set) Token: 0x06004A1A RID: 18970 RVA: 0x0001849F File Offset: 0x0001669F
		public float MultiplierMoveDuration { get; private set; }

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06004A1B RID: 18971 RVA: 0x000184A8 File Offset: 0x000166A8
		// (set) Token: 0x06004A1C RID: 18972 RVA: 0x000184B0 File Offset: 0x000166B0
		public AnimationCurve MultiplierMoveCurve { get; private set; }

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06004A1D RID: 18973 RVA: 0x000184B9 File Offset: 0x000166B9
		// (set) Token: 0x06004A1E RID: 18974 RVA: 0x000184C1 File Offset: 0x000166C1
		public float DelayBeforeBarHide { get; private set; }

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06004A1F RID: 18975 RVA: 0x000184CA File Offset: 0x000166CA
		// (set) Token: 0x06004A20 RID: 18976 RVA: 0x000184D2 File Offset: 0x000166D2
		public float DelayBeforeTagShake { get; private set; }
	}
}
