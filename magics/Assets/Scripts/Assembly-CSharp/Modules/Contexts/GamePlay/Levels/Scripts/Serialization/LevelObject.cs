using System;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000398 RID: 920
	[Serializable]
	public class LevelObject
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0000712D File Offset: 0x0000532D
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x00007135 File Offset: 0x00005335
		public EditorBottleCollection EditorBottleCollection { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0000713E File Offset: 0x0000533E
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x00007146 File Offset: 0x00005346
		public int ColorCount { get; set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0000714F File Offset: 0x0000534F
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x00007157 File Offset: 0x00005357
		public int UniqueCurtainColorCount { get; set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x00007160 File Offset: 0x00005360
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x00007168 File Offset: 0x00005368
		public string LevelId { get; set; }
	}
}
