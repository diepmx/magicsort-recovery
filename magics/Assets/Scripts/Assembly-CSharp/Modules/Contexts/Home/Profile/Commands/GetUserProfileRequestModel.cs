using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Profile.Commands
{
	// Token: 0x0200074A RID: 1866
	public class GetUserProfileRequestModel
	{
		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003A84 RID: 14980 RVA: 0x00013447 File Offset: 0x00011647
		// (set) Token: 0x06003A85 RID: 14981 RVA: 0x0001344F File Offset: 0x0001164F
		[JsonProperty("user_public_id")]
		public string UserId { get; set; }
	}
}
