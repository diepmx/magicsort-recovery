using System;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009FD RID: 2557
	public class FriendElementViewModel : IFriendScrollElementViewModel, IFriendsUserViewModel
	{
		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06005666 RID: 22118 RVA: 0x0001C4F1 File Offset: 0x0001A6F1
		// (set) Token: 0x06005667 RID: 22119 RVA: 0x0001C4F9 File Offset: 0x0001A6F9
		public FriendUserViewModel UserViewModel { get; set; }

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06005668 RID: 22120 RVA: 0x0001C502 File Offset: 0x0001A702
		// (set) Token: 0x06005669 RID: 22121 RVA: 0x0001C50A File Offset: 0x0001A70A
		public int Rank { get; set; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x0600566A RID: 22122 RVA: 0x0001C513 File Offset: 0x0001A713
		public string UserId
		{
			get
			{
				return null;
			}
		}
	}
}
