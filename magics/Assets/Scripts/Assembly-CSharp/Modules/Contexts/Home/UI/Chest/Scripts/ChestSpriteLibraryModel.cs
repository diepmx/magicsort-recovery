using System;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x0200071A RID: 1818
	[Serializable]
	public class ChestSpriteLibraryModel
	{
		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06003920 RID: 14624 RVA: 0x00012EB9 File Offset: 0x000110B9
		// (set) Token: 0x06003921 RID: 14625 RVA: 0x00012EC1 File Offset: 0x000110C1
		public int ChestId { get; set; }

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x00012ECA File Offset: 0x000110CA
		// (set) Token: 0x06003923 RID: 14627 RVA: 0x00012ED2 File Offset: 0x000110D2
		public SpriteLibraryAsset SpriteLibraryAsset { get; set; }
	}
}
