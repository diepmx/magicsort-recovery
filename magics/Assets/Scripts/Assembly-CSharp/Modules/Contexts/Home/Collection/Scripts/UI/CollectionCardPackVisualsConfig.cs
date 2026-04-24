using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A89 RID: 2697
	[CreateAssetMenu(fileName = "CollectionCardPackVisualsConfig", menuName = "Configs/CollectionCardPackVisualsConfig")]
	public class CollectionCardPackVisualsConfig : ScriptableObject
	{
		// Token: 0x06005B9D RID: 23453 RVA: 0x0001DEE3 File Offset: 0x0001C0E3
		public CollectionCardPackVisualsConfig.CollectionCardPackVisual GetVisual(int packId)
		{
			return null;
		}

		// Token: 0x040034C6 RID: 13510
		public List<CollectionCardPackVisualsConfig.CollectionCardPackVisual> Visuals;

		// Token: 0x040034C7 RID: 13511
		private Dictionary<int, CollectionCardPackVisualsConfig.CollectionCardPackVisual> _visualMap;

		// Token: 0x02001170 RID: 4464
		[Serializable]
		public class CollectionCardPackVisual
		{
			// Token: 0x040050D7 RID: 20695
			public int PackId;

			// Token: 0x040050D8 RID: 20696
			public Sprite PackIcon;

			// Token: 0x040050D9 RID: 20697
			public Sprite PackBase;

			// Token: 0x040050DA RID: 20698
			public Sprite PackBaseBack;

			// Token: 0x040050DB RID: 20699
			public Sprite PackCap;

			// Token: 0x040050DC RID: 20700
			public Sprite PackShadow;

			// Token: 0x040050DD RID: 20701
			public int CardCount;

			// Token: 0x040050DE RID: 20702
			public bool IsNewCardPack;
		}
	}
}
