using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A71 RID: 2673
	[Serializable]
	public class CollectionCardMultiplierModel
	{
		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06005A77 RID: 23159 RVA: 0x0001D9CE File Offset: 0x0001BBCE
		// (set) Token: 0x06005A78 RID: 23160 RVA: 0x0001D9D6 File Offset: 0x0001BBD6
		public int StarCount { get; set; }

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06005A79 RID: 23161 RVA: 0x0001D9DF File Offset: 0x0001BBDF
		// (set) Token: 0x06005A7A RID: 23162 RVA: 0x0001D9E7 File Offset: 0x0001BBE7
		public bool IsGoldCard { get; set; }

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06005A7B RID: 23163 RVA: 0x0001D9F0 File Offset: 0x0001BBF0
		// (set) Token: 0x06005A7C RID: 23164 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
		public int Multiplier { get; set; }
	}
}
