using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B77 RID: 2935
	public class ChangeProfileRequestModel
	{
		// Token: 0x04003A74 RID: 14964
		[JsonProperty("username")]
		public string UserName;

		// Token: 0x04003A75 RID: 14965
		[JsonProperty("image_id")]
		public string ImageId;

		// Token: 0x04003A76 RID: 14966
		[JsonProperty("token_id")]
		public string TokenId;

		// Token: 0x04003A77 RID: 14967
		[JsonProperty("frame_id")]
		public string FrameId;

		// Token: 0x04003A78 RID: 14968
		[JsonProperty("name_style")]
		public string NameStyleId;

		// Token: 0x04003A79 RID: 14969
		[JsonProperty("frame_id_expires_at")]
		public long FrameIdExpireTime;

		// Token: 0x04003A7A RID: 14970
		[JsonProperty("name_style_expires_at")]
		public long NameStyleIdExpireTime;
	}
}
