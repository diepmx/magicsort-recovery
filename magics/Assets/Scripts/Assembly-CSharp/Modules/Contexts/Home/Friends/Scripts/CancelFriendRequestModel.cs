using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009EA RID: 2538
	public class CancelFriendRequestModel
	{
		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060055DA RID: 21978 RVA: 0x0001C1FB File Offset: 0x0001A3FB
		// (set) Token: 0x060055DB RID: 21979 RVA: 0x0001C203 File Offset: 0x0001A403
		[JsonProperty("to_user_public_id")]
		public string ToUserPublicId { get; set; }
	}
}
