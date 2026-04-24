using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E3 RID: 2531
	public class SendFriendRequestResponse : FriendsWebResponse
	{
		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060055C3 RID: 21955 RVA: 0x0001C13B File Offset: 0x0001A33B
		// (set) Token: 0x060055C4 RID: 21956 RVA: 0x0001C143 File Offset: 0x0001A343
		[JsonProperty("request")]
		public FriendRequestData Request { get; set; }
	}
}
