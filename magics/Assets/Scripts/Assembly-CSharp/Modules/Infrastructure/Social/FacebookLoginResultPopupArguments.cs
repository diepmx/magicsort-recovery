using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000DA RID: 218
	public class FacebookLoginResultPopupArguments : PopUpArguments
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00003469 File Offset: 0x00001669
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x00003471 File Offset: 0x00001671
		public FacebookLoginResultPopupKind FacebookLoginResultPopupKind { get; private set; }

		// Token: 0x0600059E RID: 1438 RVA: 0x0000347A File Offset: 0x0000167A
		public FacebookLoginResultPopupArguments(FacebookLoginResultPopupKind kind)
		{
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00003482 File Offset: 0x00001682
		public static FacebookLoginResultPopupArguments CreateSuccessPopup()
		{
			return null;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00003485 File Offset: 0x00001685
		public static FacebookLoginResultPopupArguments CreateFailPopup()
		{
			return null;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00003488 File Offset: 0x00001688
		public static FacebookLoginResultPopupArguments CreateCancelPopup()
		{
			return null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0000348B File Offset: 0x0000168B
		public static PopUpArguments CreateDisconnectedPopup()
		{
			return null;
		}
	}
}
