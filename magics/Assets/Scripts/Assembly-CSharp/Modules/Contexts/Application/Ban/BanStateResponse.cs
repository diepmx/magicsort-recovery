using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C15 RID: 3093
	public class BanStateResponse
	{
		// Token: 0x04003E22 RID: 15906
		[JsonProperty("is_user_banned")]
		public bool IsUserBanned;
	}
}
