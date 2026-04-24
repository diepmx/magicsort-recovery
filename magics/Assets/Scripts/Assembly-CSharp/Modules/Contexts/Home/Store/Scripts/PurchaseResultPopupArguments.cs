using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000622 RID: 1570
	public class PurchaseResultPopupArguments : PopUpArguments
	{
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x0000F91B File Offset: 0x0000DB1B
		// (set) Token: 0x06002F3A RID: 12090 RVA: 0x0000F923 File Offset: 0x0000DB23
		public PurchaseResultPopupKind PurchaseResultPopupKind { get; private set; }

		// Token: 0x06002F3B RID: 12091 RVA: 0x0000F92C File Offset: 0x0000DB2C
		public PurchaseResultPopupArguments(PurchaseResultPopupKind kind)
		{
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x0000F934 File Offset: 0x0000DB34
		public static PurchaseResultPopupArguments CreateSuccessPopup()
		{
			return null;
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x0000F937 File Offset: 0x0000DB37
		public static PurchaseResultPopupArguments CreateFailPopup()
		{
			return null;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x0000F93A File Offset: 0x0000DB3A
		public static PurchaseResultPopupArguments CreateCancelPopup()
		{
			return null;
		}
	}
}
