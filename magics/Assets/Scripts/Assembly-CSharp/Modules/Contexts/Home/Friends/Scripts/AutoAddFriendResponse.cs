using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E6 RID: 2534
	public class AutoAddFriendResponse : FriendsWebResponse
	{
		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060055CC RID: 21964 RVA: 0x0001C186 File Offset: 0x0001A386
		// (set) Token: 0x060055CD RID: 21965 RVA: 0x0001C18E File Offset: 0x0001A38E
		[JsonProperty("added_friend")]
		public FriendUserData AddedFriend { get; set; }
	}
}
