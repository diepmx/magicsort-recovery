using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A6C RID: 2668
	[Serializable]
	public class CollectionData
	{
		// Token: 0x040033D7 RID: 13271
		public string Id;

		// Token: 0x040033D8 RID: 13272
		public string Name;

		// Token: 0x040033D9 RID: 13273
		public string GoldName;

		// Token: 0x040033DA RID: 13274
		public string TokenId;

		// Token: 0x040033DB RID: 13275
		public string GoldTokenId;

		// Token: 0x040033DC RID: 13276
		public string TokenName;

		// Token: 0x040033DD RID: 13277
		public string GoldTokenName;

		// Token: 0x040033DE RID: 13278
		public List<CollectionThemeData> Themes;

		// Token: 0x040033DF RID: 13279
		public List<CollectionCardPackData> Packs;
	}
}
