using System;
using Firebase.Analytics;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BED RID: 3053
	public class FirebaseEventSender : IEventSender
	{
		// Token: 0x06006AE3 RID: 27363 RVA: 0x000228D3 File Offset: 0x00020AD3
		public FirebaseEventSender(FirebaseInitializer firebaseInitializer)
		{
		}

		// Token: 0x06006AE4 RID: 27364 RVA: 0x000228DB File Offset: 0x00020ADB
		public void SetInventoryService(InventoryService inventoryService)
		{
		}

		// Token: 0x06006AE5 RID: 27365 RVA: 0x000228DD File Offset: 0x00020ADD
		public void SendEvent(Event eventToSend)
		{
		}

		// Token: 0x06006AE6 RID: 27366 RVA: 0x000228DF File Offset: 0x00020ADF
		public void SendEventWithoutExtraParameter(Event eventToSend)
		{
		}

		// Token: 0x06006AE7 RID: 27367 RVA: 0x000228E1 File Offset: 0x00020AE1
		private void AddParameter(ref Parameter[] parameters, int index, string key, object value)
		{
		}

		// Token: 0x04003D99 RID: 15769
		private InventoryParametersProvider _inventoryParametersProvider;

		// Token: 0x04003D9A RID: 15770
		private FirebaseInitializer _firebaseInitializer;
	}
}
