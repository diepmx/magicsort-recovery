using System;

namespace Modules.Contexts.Home.MagicBottle.Scripts
{
	// Token: 0x0200093F RID: 2367
	[Serializable]
	public class MagicBottleModel
	{
		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x00019BEF File Offset: 0x00017DEF
		// (set) Token: 0x06004EEA RID: 20202 RVA: 0x00019BF7 File Offset: 0x00017DF7
		public int Progress { get; set; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06004EEB RID: 20203 RVA: 0x00019C00 File Offset: 0x00017E00
		// (set) Token: 0x06004EEC RID: 20204 RVA: 0x00019C08 File Offset: 0x00017E08
		public int LastSeenLobbyButtonProgress { get; set; }

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06004EED RID: 20205 RVA: 0x00019C11 File Offset: 0x00017E11
		// (set) Token: 0x06004EEE RID: 20206 RVA: 0x00019C19 File Offset: 0x00017E19
		public bool IsIntroduced { get; set; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06004EEF RID: 20207 RVA: 0x00019C22 File Offset: 0x00017E22
		// (set) Token: 0x06004EF0 RID: 20208 RVA: 0x00019C2A File Offset: 0x00017E2A
		public bool EventShownInLifeTime { get; set; }
	}
}
