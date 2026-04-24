using System;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;

namespace Modules.LevelEditor.WaterSort.Common.Scripts
{
	// Token: 0x02000075 RID: 117
	public static class EditorMode
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00002947 File Offset: 0x00000B47
		public static bool IsOn { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000294F File Offset: 0x00000B4F
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00002956 File Offset: 0x00000B56
		public static string BackgroundPath { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000295E File Offset: 0x00000B5E
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00002965 File Offset: 0x00000B65
		public static LevelModel LevelModel { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000296D File Offset: 0x00000B6D
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00002974 File Offset: 0x00000B74
		public static int NonHiddenUniqColorCount { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000297C File Offset: 0x00000B7C
		// (set) Token: 0x06000226 RID: 550 RVA: 0x00002983 File Offset: 0x00000B83
		public static int TotalUniqColorCount { get; set; }
	}
}
