using System;

namespace Modules.Contexts.Home.MagicBottle.Scripts
{
	// Token: 0x0200093E RID: 2366
	[Serializable]
	public class MagicBottleConfigModel
	{
		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06004EE2 RID: 20194 RVA: 0x00019BB4 File Offset: 0x00017DB4
		// (set) Token: 0x06004EE3 RID: 20195 RVA: 0x00019BBC File Offset: 0x00017DBC
		public bool IsEnable { get; set; }

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06004EE4 RID: 20196 RVA: 0x00019BC5 File Offset: 0x00017DC5
		// (set) Token: 0x06004EE5 RID: 20197 RVA: 0x00019BCD File Offset: 0x00017DCD
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x00019BD6 File Offset: 0x00017DD6
		// (set) Token: 0x06004EE7 RID: 20199 RVA: 0x00019BDE File Offset: 0x00017DDE
		public int NeededProgress { get; set; }
	}
}
