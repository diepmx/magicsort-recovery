using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BF4 RID: 3060
	public class InventoryParametersProvider
	{
		// Token: 0x06006B3D RID: 27453 RVA: 0x000229D2 File Offset: 0x00020BD2
		public void SetInventoryService(InventoryService inventoryService)
		{
		}

		// Token: 0x06006B3E RID: 27454 RVA: 0x000229D4 File Offset: 0x00020BD4
		public Dictionary<string, object> GetInventoryParameters()
		{
			return null;
		}

		// Token: 0x06006B3F RID: 27455 RVA: 0x000229D7 File Offset: 0x00020BD7
		private int GetLifeAmount()
		{
			return 0;
		}

		// Token: 0x06006B40 RID: 27456 RVA: 0x000229DA File Offset: 0x00020BDA
		private int GetLimitlessLifeDuration()
		{
			return 0;
		}

		// Token: 0x06006B41 RID: 27457 RVA: 0x000229DD File Offset: 0x00020BDD
		public int GetParameterCount()
		{
			return 0;
		}

		// Token: 0x04003DB2 RID: 15794
		private InventoryService _inventoryService;
	}
}
