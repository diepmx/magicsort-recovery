using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BEF RID: 3055
	[Serializable]
	public class GrandEventSenderRequestModel
	{
		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06006B2C RID: 27436 RVA: 0x0002297F File Offset: 0x00020B7F
		// (set) Token: 0x06006B2D RID: 27437 RVA: 0x00022987 File Offset: 0x00020B87
		[JsonProperty("client_id")]
		public string ClientId { get; set; }

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x06006B2E RID: 27438 RVA: 0x00022990 File Offset: 0x00020B90
		// (set) Token: 0x06006B2F RID: 27439 RVA: 0x00022998 File Offset: 0x00020B98
		[JsonProperty("event_name")]
		public string EventName { get; set; }
	}
}
