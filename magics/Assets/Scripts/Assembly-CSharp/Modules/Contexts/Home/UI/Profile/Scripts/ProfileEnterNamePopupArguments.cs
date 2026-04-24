using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000726 RID: 1830
	public class ProfileEnterNamePopupArguments : PopUpArguments
	{
		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600397F RID: 14719 RVA: 0x0001304A File Offset: 0x0001124A
		// (set) Token: 0x06003980 RID: 14720 RVA: 0x00013052 File Offset: 0x00011252
		public bool IsForceEnter { get; set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06003981 RID: 14721 RVA: 0x0001305B File Offset: 0x0001125B
		// (set) Token: 0x06003982 RID: 14722 RVA: 0x00013063 File Offset: 0x00011263
		public bool IsFirstForce { get; set; }
	}
}
