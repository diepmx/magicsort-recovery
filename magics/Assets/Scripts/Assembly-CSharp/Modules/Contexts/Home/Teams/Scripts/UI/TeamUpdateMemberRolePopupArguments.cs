using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200058A RID: 1418
	public class TeamUpdateMemberRolePopupArguments : PopUpArguments
	{
		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x0000E428 File Offset: 0x0000C628
		// (set) Token: 0x06002AC4 RID: 10948 RVA: 0x0000E430 File Offset: 0x0000C630
		public bool Promoting { get; set; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x0000E439 File Offset: 0x0000C639
		// (set) Token: 0x06002AC6 RID: 10950 RVA: 0x0000E441 File Offset: 0x0000C641
		public TeamMemberViewModel UserData { get; set; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x0000E44A File Offset: 0x0000C64A
		// (set) Token: 0x06002AC8 RID: 10952 RVA: 0x0000E452 File Offset: 0x0000C652
		public TaskCompletionSource<bool> Tcs { get; set; }
	}
}
