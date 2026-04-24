using System;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009FE RID: 2558
	public class FriendRequestElementViewModel : IFriendScrollElementViewModel, IFriendsUserViewModel
	{
		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x0600566C RID: 22124 RVA: 0x0001C51E File Offset: 0x0001A71E
		// (set) Token: 0x0600566D RID: 22125 RVA: 0x0001C526 File Offset: 0x0001A726
		public FriendUserViewModel UserViewModel { get; set; }

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x0001C52F File Offset: 0x0001A72F
		// (set) Token: 0x0600566F RID: 22127 RVA: 0x0001C537 File Offset: 0x0001A737
		public string ToUserPublicId { get; set; }

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06005670 RID: 22128 RVA: 0x0001C540 File Offset: 0x0001A740
		public string UserId
		{
			get
			{
				return null;
			}
		}
	}
}
