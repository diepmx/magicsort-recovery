using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C0 RID: 2240
	[CreateAssetMenu(fileName = "MagicStreakGaeAreYouSureAnimationConfig", menuName = "Configs/MagicStreakGaeAreYouSureAnimationConfig")]
	public class MagicStreakGaeAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x0600492F RID: 18735 RVA: 0x00017EE3 File Offset: 0x000160E3
		// (set) Token: 0x06004930 RID: 18736 RVA: 0x00017EEB File Offset: 0x000160EB
		public float MovePivotDuration { get; private set; }

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06004931 RID: 18737 RVA: 0x00017EF4 File Offset: 0x000160F4
		// (set) Token: 0x06004932 RID: 18738 RVA: 0x00017EFC File Offset: 0x000160FC
		public AnimationCurve MovePivotCurve { get; private set; }

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06004933 RID: 18739 RVA: 0x00017F05 File Offset: 0x00016105
		// (set) Token: 0x06004934 RID: 18740 RVA: 0x00017F0D File Offset: 0x0001610D
		public float DelayBeforeRestart { get; private set; }

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06004935 RID: 18741 RVA: 0x00017F16 File Offset: 0x00016116
		// (set) Token: 0x06004936 RID: 18742 RVA: 0x00017F1E File Offset: 0x0001611E
		public float WarningFlashDuration { get; private set; }

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06004937 RID: 18743 RVA: 0x00017F27 File Offset: 0x00016127
		// (set) Token: 0x06004938 RID: 18744 RVA: 0x00017F2F File Offset: 0x0001612F
		public int FlashLoopCount { get; private set; }

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06004939 RID: 18745 RVA: 0x00017F38 File Offset: 0x00016138
		// (set) Token: 0x0600493A RID: 18746 RVA: 0x00017F40 File Offset: 0x00016140
		public float CurrentStepFlashTime { get; private set; }

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x0600493B RID: 18747 RVA: 0x00017F49 File Offset: 0x00016149
		// (set) Token: 0x0600493C RID: 18748 RVA: 0x00017F51 File Offset: 0x00016151
		public float TargetStepFlashTime { get; private set; }

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x0600493D RID: 18749 RVA: 0x00017F5A File Offset: 0x0001615A
		// (set) Token: 0x0600493E RID: 18750 RVA: 0x00017F62 File Offset: 0x00016162
		public float MovePivotTime { get; private set; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x0600493F RID: 18751 RVA: 0x00017F6B File Offset: 0x0001616B
		// (set) Token: 0x06004940 RID: 18752 RVA: 0x00017F73 File Offset: 0x00016173
		public float AnimationPlayTime { get; private set; }
	}
}
