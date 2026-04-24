using System;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A76 RID: 2678
	[Serializable]
	public class CardInventoryDataModel
	{
		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06005AA8 RID: 23208 RVA: 0x0001DB6C File Offset: 0x0001BD6C
		// (set) Token: 0x06005AA9 RID: 23209 RVA: 0x0001DB74 File Offset: 0x0001BD74
		public string CardId { get; set; }

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06005AAA RID: 23210 RVA: 0x0001DB7D File Offset: 0x0001BD7D
		// (set) Token: 0x06005AAB RID: 23211 RVA: 0x0001DB85 File Offset: 0x0001BD85
		public int CardCount { get; set; }

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06005AAC RID: 23212 RVA: 0x0001DB8E File Offset: 0x0001BD8E
		// (set) Token: 0x06005AAD RID: 23213 RVA: 0x0001DB96 File Offset: 0x0001BD96
		public bool IsNewCard { get; set; }
	}
}
