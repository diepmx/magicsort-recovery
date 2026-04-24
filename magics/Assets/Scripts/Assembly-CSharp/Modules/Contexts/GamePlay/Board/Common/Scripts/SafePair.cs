using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048C RID: 1164
	public class SafePair
	{
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x0000AFAD File Offset: 0x000091AD
		// (set) Token: 0x06002047 RID: 8263 RVA: 0x0000AFB5 File Offset: 0x000091B5
		public int RequiredAmount { get; set; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0000AFBE File Offset: 0x000091BE
		public List<BottleItem> BottlesOfSafe { get; }
	}
}
