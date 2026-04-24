using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000AA1 RID: 2721
	[CreateAssetMenu(fileName = "CollectionThemeVisualsConfig", menuName = "Configs/CollectionThemeVisualsConfig")]
	public class CollectionThemeVisualsConfig : ScriptableObject
	{
		// Token: 0x06005C82 RID: 23682 RVA: 0x0001E1FA File Offset: 0x0001C3FA
		public CollectionThemeVisual GetVisual(string themeId)
		{
			return null;
		}

		// Token: 0x040035B7 RID: 13751
		public List<CollectionThemeVisual> Visuals;

		// Token: 0x040035B8 RID: 13752
		private Dictionary<string, CollectionThemeVisual> _visualMap;
	}
}
