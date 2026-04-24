using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B78 RID: 2936
	public class FacebookSyncResponse
	{
		// Token: 0x04003A7B RID: 14971
		[JsonProperty("progress")]
		public int Progress;

		// Token: 0x04003A7C RID: 14972
		[JsonProperty("username")]
		public string UserName;
	}
}
