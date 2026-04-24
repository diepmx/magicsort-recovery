using System;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Home.Store.Scripts.StoreScroll;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061E RID: 1566
	public interface IStoreScrollController
	{
		// Token: 0x06002F1F RID: 12063
		void Initialize(StoreBaseViewFactory factory, IAPContext iapContext);

		// Token: 0x06002F20 RID: 12064
		void Dispose();

		// Token: 0x06002F21 RID: 12065
		void ResetCache();
	}
}
