using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000CF RID: 207
	public class AppleLoginResultPopupArguments : PopUpArguments
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00003331 File Offset: 0x00001531
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x00003339 File Offset: 0x00001539
		public AppleLoginResultPopupKind AppleLoginResultPopupKind { get; private set; }

		// Token: 0x0600054E RID: 1358 RVA: 0x00003342 File Offset: 0x00001542
		public AppleLoginResultPopupArguments(AppleLoginResultPopupKind kind)
		{
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000334A File Offset: 0x0000154A
		public static AppleLoginResultPopupArguments CreateSuccessPopup()
		{
			return null;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0000334D File Offset: 0x0000154D
		public static AppleLoginResultPopupArguments CreateFailPopup()
		{
			return null;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00003350 File Offset: 0x00001550
		public static AppleLoginResultPopupArguments CreateCancelPopup()
		{
			return null;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00003353 File Offset: 0x00001553
		public static PopUpArguments CreateDisconnectedPopup()
		{
			return null;
		}
	}
}
