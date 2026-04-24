using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000806 RID: 2054
	public class EndlessPortalPopupArguments : PopUpArguments
	{
		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x00015BD1 File Offset: 0x00013DD1
		// (set) Token: 0x060041F6 RID: 16886 RVA: 0x00015BD9 File Offset: 0x00013DD9
		public EndlessPortalPopupImpressionSource ImpressionSource { get; private set; }

		// Token: 0x060041F7 RID: 16887 RVA: 0x00015BE2 File Offset: 0x00013DE2
		public EndlessPortalPopupArguments(EndlessPortalPopupImpressionSource impressionSource)
		{
		}
	}
}
