using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts.Login
{
	// Token: 0x02000B81 RID: 2945
	public class LoginRequestModel
	{
		// Token: 0x04003A9F RID: 15007
		[JsonProperty("user_id")]
		public string UserId;

		// Token: 0x04003AA0 RID: 15008
		[JsonProperty("facebook_id")]
		public string FacebookId;
	}
}
