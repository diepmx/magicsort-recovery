using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048B RID: 1163
	public class DuckHouseKeyPair
	{
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0000AF95 File Offset: 0x00009195
		public List<DuckInfo> DuckInfos { get; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0000AF9D File Offset: 0x0000919D
		public List<BottleItem> BottlesOfDuckHouses { get; }
	}
}
