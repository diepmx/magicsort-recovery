using System;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Store.Scripts.V2
{
	// Token: 0x0200063D RID: 1597
	public static class StorePopupHelper
	{
		// Token: 0x0600300C RID: 12300 RVA: 0x00029784 File Offset: 0x00027984
		public static IAPReason GetIAPReason()
		{
			return IAPReason.None;
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x0000FDF5 File Offset: 0x0000DFF5
		public static bool IsStorePopupOpen()
		{
			return false;
		}
	}
}
