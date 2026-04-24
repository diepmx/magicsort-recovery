using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E7 RID: 2535
	public class AutoAddFriendRequestModel
	{
		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060055CF RID: 21967 RVA: 0x0001C19F File Offset: 0x0001A39F
		// (set) Token: 0x060055D0 RID: 21968 RVA: 0x0001C1A7 File Offset: 0x0001A3A7
		[JsonProperty("target_user_public_id")]
		public string TargetUserPublicId { get; set; }
	}
}
