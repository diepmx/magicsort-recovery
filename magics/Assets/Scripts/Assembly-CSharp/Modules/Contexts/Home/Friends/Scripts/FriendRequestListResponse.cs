using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009DD RID: 2525
	public class FriendRequestListResponse : FriendsWebResponse
	{
		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06005575 RID: 21877 RVA: 0x0001BEA7 File Offset: 0x0001A0A7
		// (set) Token: 0x06005576 RID: 21878 RVA: 0x0001BEAF File Offset: 0x0001A0AF
		[JsonProperty("requests")]
		public List<FriendRequestData> Requests { get; set; }
	}
}
