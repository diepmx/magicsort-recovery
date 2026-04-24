using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E9 RID: 2537
	public class AnswerFriendRequestModel
	{
		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060055D5 RID: 21973 RVA: 0x0001C1D1 File Offset: 0x0001A3D1
		// (set) Token: 0x060055D6 RID: 21974 RVA: 0x0001C1D9 File Offset: 0x0001A3D9
		[JsonProperty("from_user_public_id")]
		public string FromUserPublicId { get; set; }

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060055D7 RID: 21975 RVA: 0x0001C1E2 File Offset: 0x0001A3E2
		// (set) Token: 0x060055D8 RID: 21976 RVA: 0x0001C1EA File Offset: 0x0001A3EA
		[JsonProperty("is_accepted")]
		public bool IsAccepted { get; set; }
	}
}
