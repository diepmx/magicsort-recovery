using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009EB RID: 2539
	public class DeleteFriendRequestModel
	{
		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060055DD RID: 21981 RVA: 0x0001C214 File Offset: 0x0001A414
		// (set) Token: 0x060055DE RID: 21982 RVA: 0x0001C21C File Offset: 0x0001A41C
		[JsonProperty("friend_user_public_id")]
		public string FriendUserPublicId { get; set; }
	}
}
