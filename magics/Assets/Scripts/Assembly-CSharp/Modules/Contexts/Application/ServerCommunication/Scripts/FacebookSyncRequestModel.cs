using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B79 RID: 2937
	public class FacebookSyncRequestModel
	{
		// Token: 0x04003A7D RID: 14973
		[JsonProperty("fb_id")]
		public string FacebookId;

		// Token: 0x04003A7E RID: 14974
		[JsonProperty("fb_image_url")]
		public string FacebookImageUrl;

		// Token: 0x04003A7F RID: 14975
		[JsonProperty("fb_name")]
		public string FacebookName;

		// Token: 0x04003A80 RID: 14976
		[JsonProperty("fb_friends_ids")]
		public List<string> FriendsList;
	}
}
