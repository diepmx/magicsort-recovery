using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B75 RID: 2933
	public class SyncRequestModel
	{
		// Token: 0x04003A71 RID: 14961
		[JsonProperty("progress")]
		public int Progress;

		// Token: 0x04003A72 RID: 14962
		[JsonProperty("data")]
		public JRaw Data;
	}
}
