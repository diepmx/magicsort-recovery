using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet
{
	// Token: 0x0200047F RID: 1151
	[CreateAssetMenu(fileName = "CarpetSpriteLibrary", menuName = "Configs/CarpetSpriteLibrary")]
	public class CarpetSpriteLibrary : ScriptableObject
	{
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x0000AD85 File Offset: 0x00008F85
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x0000AD8D File Offset: 0x00008F8D
		public int CarpetVariantIndex { get; private set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x0000AD96 File Offset: 0x00008F96
		// (set) Token: 0x06001FAB RID: 8107 RVA: 0x0000AD9E File Offset: 0x00008F9E
		public Sprite CarpetEndSlice { get; private set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x0000ADA7 File Offset: 0x00008FA7
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x0000ADAF File Offset: 0x00008FAF
		public Sprite CarpetMiddleSlice { get; private set; }
	}
}
