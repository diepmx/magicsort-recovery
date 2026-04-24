using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E4 RID: 2532
	public class AutoAddFacebookFriendsResponse : FriendsWebResponse
	{
		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060055C6 RID: 21958 RVA: 0x0001C154 File Offset: 0x0001A354
		// (set) Token: 0x060055C7 RID: 21959 RVA: 0x0001C15C File Offset: 0x0001A35C
		[JsonProperty("added_friends")]
		public List<AutoAddedFriendData> AddedFriends { get; set; }
	}
}
