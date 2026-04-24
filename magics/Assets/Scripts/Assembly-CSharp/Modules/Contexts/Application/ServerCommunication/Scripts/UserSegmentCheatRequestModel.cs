using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B6F RID: 2927
	public class UserSegmentCheatRequestModel
	{
		// Token: 0x04003A66 RID: 14950
		[JsonProperty("campaign_name")]
		public string UserType;

		// Token: 0x04003A67 RID: 14951
		[JsonProperty("segment")]
		public string Segment;
	}
}
