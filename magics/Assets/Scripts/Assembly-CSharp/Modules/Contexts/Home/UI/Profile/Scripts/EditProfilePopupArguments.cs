using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000723 RID: 1827
	public class EditProfilePopupArguments : PopUpArguments
	{
		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600396A RID: 14698 RVA: 0x00012FE1 File Offset: 0x000111E1
		// (set) Token: 0x0600396B RID: 14699 RVA: 0x00012FE9 File Offset: 0x000111E9
		public bool IsForceEnter { get; set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x00012FF2 File Offset: 0x000111F2
		// (set) Token: 0x0600396D RID: 14701 RVA: 0x00012FFA File Offset: 0x000111FA
		public bool IsFirstForce { get; set; }
	}
}
