using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B7A RID: 2938
	public class AppleSyncResponse
	{
		// Token: 0x04003A81 RID: 14977
		[JsonProperty("user_id")]
		public string UserId;

		// Token: 0x04003A82 RID: 14978
		[JsonProperty("username")]
		public string UserName;

		// Token: 0x04003A83 RID: 14979
		[JsonProperty("progress")]
		public int Progress;

		// Token: 0x04003A84 RID: 14980
		[JsonProperty("segment")]
		public string Segment;
	}
}
