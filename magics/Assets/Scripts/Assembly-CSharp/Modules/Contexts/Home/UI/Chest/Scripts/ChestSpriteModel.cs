using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x02000719 RID: 1817
	[Serializable]
	public class ChestSpriteModel
	{
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x0600391B RID: 14619 RVA: 0x00012E8F File Offset: 0x0001108F
		// (set) Token: 0x0600391C RID: 14620 RVA: 0x00012E97 File Offset: 0x00011097
		public int ChestId { get; set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600391D RID: 14621 RVA: 0x00012EA0 File Offset: 0x000110A0
		// (set) Token: 0x0600391E RID: 14622 RVA: 0x00012EA8 File Offset: 0x000110A8
		public Sprite Sprite { get; set; }
	}
}
