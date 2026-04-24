using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C14 RID: 3092
	public class GetBanStateRequestModel
	{
		// Token: 0x04003E21 RID: 15905
		[JsonProperty("user_id")]
		public string UserId;
	}
}
