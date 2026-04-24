using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E8 RID: 2536
	public class SendFriendRequestModel
	{
		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060055D2 RID: 21970 RVA: 0x0001C1B8 File Offset: 0x0001A3B8
		// (set) Token: 0x060055D3 RID: 21971 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		[JsonProperty("to_user_public_id")]
		public string ToUserPublicId { get; set; }
	}
}
