using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009ED RID: 2541
	public class FindFriendRequestModel
	{
		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060055E3 RID: 21987 RVA: 0x0001C246 File Offset: 0x0001A446
		// (set) Token: 0x060055E4 RID: 21988 RVA: 0x0001C24E File Offset: 0x0001A44E
		[JsonProperty("user_public_id")]
		public string UserPublicId { get; set; }
	}
}
