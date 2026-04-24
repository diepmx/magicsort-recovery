using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A80 RID: 2688
	public class OpenedCardPackData
	{
		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06005B7F RID: 23423 RVA: 0x0001DE5B File Offset: 0x0001C05B
		// (set) Token: 0x06005B80 RID: 23424 RVA: 0x0001DE63 File Offset: 0x0001C063
		public int PackId { get; set; }

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06005B81 RID: 23425 RVA: 0x0001DE6C File Offset: 0x0001C06C
		// (set) Token: 0x06005B82 RID: 23426 RVA: 0x0001DE74 File Offset: 0x0001C074
		public List<string> Cards { get; set; }

		// Token: 0x06005B83 RID: 23427 RVA: 0x0001DE7D File Offset: 0x0001C07D
		public OpenedCardPackData(int packId, List<string> cards)
		{
		}
	}
}
