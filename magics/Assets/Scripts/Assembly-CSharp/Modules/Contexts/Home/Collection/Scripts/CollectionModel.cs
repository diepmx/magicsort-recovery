using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A74 RID: 2676
	[Serializable]
	public class CollectionModel
	{
		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06005A8A RID: 23178 RVA: 0x0001DA6E File Offset: 0x0001BC6E
		// (set) Token: 0x06005A8B RID: 23179 RVA: 0x0001DA76 File Offset: 0x0001BC76
		public bool IsIntroducedInLifeTime { get; set; }

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06005A8C RID: 23180 RVA: 0x0001DA7F File Offset: 0x0001BC7F
		// (set) Token: 0x06005A8D RID: 23181 RVA: 0x0001DA87 File Offset: 0x0001BC87
		public CollectionCacheModel CacheModel { get; set; }
	}
}
