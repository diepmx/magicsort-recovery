using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts.Login
{
	// Token: 0x02000B80 RID: 2944
	public class LoginResponse
	{
		// Token: 0x04003A99 RID: 15001
		[JsonProperty("user_id")]
		public string UserId;

		// Token: 0x04003A9A RID: 15002
		[JsonProperty("user_public_id")]
		public string UserPublicId;

		// Token: 0x04003A9B RID: 15003
		[JsonProperty("user_name")]
		public string UserName;

		// Token: 0x04003A9C RID: 15004
		[JsonProperty("token")]
		public string Token;

		// Token: 0x04003A9D RID: 15005
		[JsonProperty("progress")]
		public int Progress;

		// Token: 0x04003A9E RID: 15006
		[JsonProperty("force_fetch")]
		public bool ForceFetch;
	}
}
