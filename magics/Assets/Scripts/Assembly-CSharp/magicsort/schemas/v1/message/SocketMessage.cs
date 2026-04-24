using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Network.Socketv2
{
	// Token: 0x02000106 RID: 262
	public class SocketMessage<T>
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x0000393B File Offset: 0x00001B3B
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040003A7 RID: 935
		[JsonProperty("action")]
		public string Action;

		// Token: 0x040003A8 RID: 936
		[JsonProperty("connection_id")]
		public string ConnectionId;

		// Token: 0x040003A9 RID: 937
		[JsonProperty("chat_id")]
		public string ChatId;

		// Token: 0x040003AA RID: 938
		[JsonProperty("message_id")]
		public string MessageId;

		// Token: 0x040003AB RID: 939
		[JsonProperty("channel")]
		public string Channel;

		// Token: 0x040003AC RID: 940
		[JsonProperty("order_id")]
		public long Order;

		// Token: 0x040003AD RID: 941
		[JsonProperty("timestamp")]
		public long CreatedAt;

		// Token: 0x040003AE RID: 942
		[JsonProperty("content")]
		public T Content;
	}
}
