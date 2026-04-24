using System;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000626 RID: 1574
	[Serializable]
	public class StoreSpecialBundleModel : StoreBundleModel
	{
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002F50 RID: 12112 RVA: 0x0000F9A2 File Offset: 0x0000DBA2
		// (set) Token: 0x06002F51 RID: 12113 RVA: 0x0000F9AA File Offset: 0x0000DBAA
		public int Rank { get; set; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x0000F9B3 File Offset: 0x0000DBB3
		// (set) Token: 0x06002F53 RID: 12115 RVA: 0x0000F9BB File Offset: 0x0000DBBB
		public string DiscountText { get; set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		// (set) Token: 0x06002F55 RID: 12117 RVA: 0x0000F9CC File Offset: 0x0000DBCC
		public int LifeDurationInHours { get; set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0000F9D5 File Offset: 0x0000DBD5
		// (set) Token: 0x06002F57 RID: 12119 RVA: 0x0000F9DD File Offset: 0x0000DBDD
		public int ShuffleAmount { get; set; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x0000F9E6 File Offset: 0x0000DBE6
		// (set) Token: 0x06002F59 RID: 12121 RVA: 0x0000F9EE File Offset: 0x0000DBEE
		public int ExtraBottleAmount { get; set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x0000F9F7 File Offset: 0x0000DBF7
		// (set) Token: 0x06002F5B RID: 12123 RVA: 0x0000F9FF File Offset: 0x0000DBFF
		public int UndoAmount { get; set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x0000FA08 File Offset: 0x0000DC08
		// (set) Token: 0x06002F5D RID: 12125 RVA: 0x0000FA10 File Offset: 0x0000DC10
		public string HeaderText { get; set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x0000FA19 File Offset: 0x0000DC19
		// (set) Token: 0x06002F5F RID: 12127 RVA: 0x0000FA21 File Offset: 0x0000DC21
		public string HeaderKey { get; set; }
	}
}
