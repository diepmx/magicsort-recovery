using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.FreeLives
{
	// Token: 0x02000590 RID: 1424
	public class FreeLivePopUpArguments : PopUpArguments
	{
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
		// (set) Token: 0x06002AF4 RID: 10996 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
		public List<FreeLiveViewModel> FreeLives { get; set; }
	}
}
