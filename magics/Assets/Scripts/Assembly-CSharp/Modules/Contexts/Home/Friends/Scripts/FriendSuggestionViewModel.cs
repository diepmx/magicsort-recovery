using System;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009FF RID: 2559
	public class FriendSuggestionViewModel : IFriendScrollElementViewModel, IFriendsUserViewModel
	{
		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x0001C54B File Offset: 0x0001A74B
		// (set) Token: 0x06005673 RID: 22131 RVA: 0x0001C553 File Offset: 0x0001A753
		public FriendUserViewModel UserViewModel { get; set; }

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06005674 RID: 22132 RVA: 0x0001C55C File Offset: 0x0001A75C
		// (set) Token: 0x06005675 RID: 22133 RVA: 0x0001C564 File Offset: 0x0001A764
		public string SuggestionReason { get; set; }

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x0001C56D File Offset: 0x0001A76D
		public string UserId
		{
			get
			{
				return null;
			}
		}
	}
}
