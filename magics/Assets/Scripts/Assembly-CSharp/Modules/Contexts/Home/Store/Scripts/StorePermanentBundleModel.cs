using System;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000627 RID: 1575
	[Serializable]
	public class StorePermanentBundleModel : StoreBundleModel
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002F61 RID: 12129 RVA: 0x0000FA32 File Offset: 0x0000DC32
		// (set) Token: 0x06002F62 RID: 12130 RVA: 0x0000FA3A File Offset: 0x0000DC3A
		public bool IsPopular { get; set; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x0000FA43 File Offset: 0x0000DC43
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x0000FA4B File Offset: 0x0000DC4B
		public bool IsBest { get; set; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x0000FA54 File Offset: 0x0000DC54
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public string DiscountText { get; set; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x0000FA65 File Offset: 0x0000DC65
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x0000FA6D File Offset: 0x0000DC6D
		public int LifeDurationInHours { get; set; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x0000FA76 File Offset: 0x0000DC76
		// (set) Token: 0x06002F6A RID: 12138 RVA: 0x0000FA7E File Offset: 0x0000DC7E
		public int ShuffleAmount { get; set; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x0000FA87 File Offset: 0x0000DC87
		// (set) Token: 0x06002F6C RID: 12140 RVA: 0x0000FA8F File Offset: 0x0000DC8F
		public int ExtraBottleAmount { get; set; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x0000FA98 File Offset: 0x0000DC98
		// (set) Token: 0x06002F6E RID: 12142 RVA: 0x0000FAA0 File Offset: 0x0000DCA0
		public int UndoAmount { get; set; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x0000FAA9 File Offset: 0x0000DCA9
		// (set) Token: 0x06002F70 RID: 12144 RVA: 0x0000FAB1 File Offset: 0x0000DCB1
		public string HeaderText { get; set; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x0000FABA File Offset: 0x0000DCBA
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x0000FAC2 File Offset: 0x0000DCC2
		public string HeaderKey { get; set; }
	}
}
