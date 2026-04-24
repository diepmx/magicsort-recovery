using System;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200091C RID: 2332
	[Serializable]
	public class MagicLabTaskModel
	{
		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06004DA3 RID: 19875 RVA: 0x00019625 File Offset: 0x00017825
		// (set) Token: 0x06004DA4 RID: 19876 RVA: 0x0001962D File Offset: 0x0001782D
		public MagicLabTaskType MagicLabTaskType { get; set; }

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06004DA5 RID: 19877 RVA: 0x00019636 File Offset: 0x00017836
		// (set) Token: 0x06004DA6 RID: 19878 RVA: 0x0001963E File Offset: 0x0001783E
		public int RequiredAmount { get; set; }

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x00019647 File Offset: 0x00017847
		// (set) Token: 0x06004DA8 RID: 19880 RVA: 0x0001964F File Offset: 0x0001784F
		public int CurrentAmount { get; set; }

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06004DA9 RID: 19881 RVA: 0x00019658 File Offset: 0x00017858
		// (set) Token: 0x06004DAA RID: 19882 RVA: 0x00019660 File Offset: 0x00017860
		public bool CompletedSeen { get; set; }
	}
}
