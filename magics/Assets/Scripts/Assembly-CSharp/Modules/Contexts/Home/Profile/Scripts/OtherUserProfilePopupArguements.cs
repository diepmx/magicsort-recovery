using System;
using Modules.Contexts.Home.Profile.Commands;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000740 RID: 1856
	public class OtherUserProfilePopupArguements : PopUpArguments
	{
		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003A2B RID: 14891 RVA: 0x00013307 File Offset: 0x00011507
		// (set) Token: 0x06003A2C RID: 14892 RVA: 0x0001330F File Offset: 0x0001150F
		public UserProfileModel UserProfile { get; set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003A2D RID: 14893 RVA: 0x00013318 File Offset: 0x00011518
		// (set) Token: 0x06003A2E RID: 14894 RVA: 0x00013320 File Offset: 0x00011520
		public int Directory { get; set; }
	}
}
