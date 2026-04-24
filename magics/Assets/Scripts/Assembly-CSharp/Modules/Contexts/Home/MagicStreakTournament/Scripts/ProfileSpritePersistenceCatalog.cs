using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200088B RID: 2187
	internal class ProfileSpritePersistenceCatalog
	{
		// Token: 0x060046D6 RID: 18134 RVA: 0x0001725D File Offset: 0x0001545D
		public ProfileSpritePersistenceCatalog(int itemLength)
		{
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x00017265 File Offset: 0x00015465
		public void Add(ProfileSpritePersistenceCatalogItem catalog)
		{
		}

		// Token: 0x060046D8 RID: 18136 RVA: 0x00017267 File Offset: 0x00015467
		public bool Contains(string url)
		{
			return false;
		}

		// Token: 0x060046D9 RID: 18137 RVA: 0x0001726A File Offset: 0x0001546A
		public ProfileSpritePersistenceCatalogItem Get(string url)
		{
			return null;
		}

		// Token: 0x060046DA RID: 18138 RVA: 0x0001726D File Offset: 0x0001546D
		public string[] GetCatalogAsText()
		{
			return null;
		}

		// Token: 0x060046DB RID: 18139 RVA: 0x00017270 File Offset: 0x00015470
		private string GetLineTextFrom(ProfileSpritePersistenceCatalogItem profileSpritePersistenceCatalogItem)
		{
			return null;
		}

		// Token: 0x060046DC RID: 18140 RVA: 0x00017273 File Offset: 0x00015473
		public List<ProfileSpritePersistenceCatalogItem> GetOutdatedItems(int activeSessionCount)
		{
			return null;
		}

		// Token: 0x060046DD RID: 18141 RVA: 0x00017276 File Offset: 0x00015476
		public void Remove(string url)
		{
		}

		// Token: 0x04002880 RID: 10368
		private readonly Dictionary<int, ProfileSpritePersistenceCatalogItem> _items;
	}
}
