using System;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Safe
{
	// Token: 0x0200044C RID: 1100
	[Serializable]
	public class SafeConfigsForSize
	{
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x00009D65 File Offset: 0x00007F65
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x00009D6D File Offset: 0x00007F6D
		public float SafeBreakTime { get; private set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x00009D76 File Offset: 0x00007F76
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x00009D7E File Offset: 0x00007F7E
		public float BottleAnimationsStartTime { get; private set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x00009D87 File Offset: 0x00007F87
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x00009D8F File Offset: 0x00007F8F
		public float AnimationLockRemoveTime { get; private set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x00009D98 File Offset: 0x00007F98
		// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public float SafeRevealTime { get; private set; }

		// Token: 0x04000F7F RID: 3967
		public float LockHandleScale;
	}
}
