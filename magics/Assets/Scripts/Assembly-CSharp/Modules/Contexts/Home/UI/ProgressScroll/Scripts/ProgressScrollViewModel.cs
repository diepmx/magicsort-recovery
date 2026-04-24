using System;

namespace Modules.Contexts.Home.UI.ProgressScroll.Scripts
{
	// Token: 0x020006F5 RID: 1781
	public class ProgressScrollViewModel
	{
		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600380D RID: 14349 RVA: 0x0001294F File Offset: 0x00010B4F
		// (set) Token: 0x0600380E RID: 14350 RVA: 0x00012957 File Offset: 0x00010B57
		public string Level { get; set; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600380F RID: 14351 RVA: 0x00012960 File Offset: 0x00010B60
		// (set) Token: 0x06003810 RID: 14352 RVA: 0x00012968 File Offset: 0x00010B68
		public string LevelAndMoves { get; set; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06003811 RID: 14353 RVA: 0x00012971 File Offset: 0x00010B71
		// (set) Token: 0x06003812 RID: 14354 RVA: 0x00012979 File Offset: 0x00010B79
		public string HighestScore { get; set; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06003813 RID: 14355 RVA: 0x00012982 File Offset: 0x00010B82
		// (set) Token: 0x06003814 RID: 14356 RVA: 0x0001298A File Offset: 0x00010B8A
		public bool IsUnlocked { get; set; }
	}
}
