using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200057C RID: 1404
	public class TeamLeavePopupArguments : PopUpArguments
	{
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x0000E2D1 File Offset: 0x0000C4D1
		// (set) Token: 0x06002A68 RID: 10856 RVA: 0x0000E2D9 File Offset: 0x0000C4D9
		public Sprite TeamBadge { get; set; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002A69 RID: 10857 RVA: 0x0000E2E2 File Offset: 0x0000C4E2
		// (set) Token: 0x06002A6A RID: 10858 RVA: 0x0000E2EA File Offset: 0x0000C4EA
		public Action OnClickedLeaveButton { get; set; }
	}
}
