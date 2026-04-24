using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A2 RID: 1442
	[Serializable]
	public class TeamQuestConfigModel
	{
		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		// (set) Token: 0x06002B65 RID: 11109 RVA: 0x0000E6BC File Offset: 0x0000C8BC
		public bool IsEnabled { get; set; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x0000E6C5 File Offset: 0x0000C8C5
		// (set) Token: 0x06002B67 RID: 11111 RVA: 0x0000E6CD File Offset: 0x0000C8CD
		public int EventType { get; set; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x0000E6D6 File Offset: 0x0000C8D6
		// (set) Token: 0x06002B69 RID: 11113 RVA: 0x0000E6DE File Offset: 0x0000C8DE
		public int FirstLevelToShow { get; set; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x0000E6E7 File Offset: 0x0000C8E7
		// (set) Token: 0x06002B6B RID: 11115 RVA: 0x0000E6EF File Offset: 0x0000C8EF
		public int NormalScore { get; set; }

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
		// (set) Token: 0x06002B6D RID: 11117 RVA: 0x0000E700 File Offset: 0x0000C900
		public int HardScore { get; set; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x0000E709 File Offset: 0x0000C909
		// (set) Token: 0x06002B6F RID: 11119 RVA: 0x0000E711 File Offset: 0x0000C911
		public int SuperHardScore { get; set; }
	}
}
