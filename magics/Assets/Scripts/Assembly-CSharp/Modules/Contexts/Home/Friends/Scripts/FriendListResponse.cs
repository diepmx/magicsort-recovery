using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E1 RID: 2529
	public class FriendListResponse : FriendsWebResponse
	{
		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x060055BD RID: 21949 RVA: 0x0001C109 File Offset: 0x0001A309
		// (set) Token: 0x060055BE RID: 21950 RVA: 0x0001C111 File Offset: 0x0001A311
		[JsonProperty("friends")]
		public List<FriendUserData> Friends { get; set; }
	}
}
