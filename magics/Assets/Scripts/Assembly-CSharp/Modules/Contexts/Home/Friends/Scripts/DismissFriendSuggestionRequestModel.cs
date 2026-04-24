using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009EC RID: 2540
	public class DismissFriendSuggestionRequestModel
	{
		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060055E0 RID: 21984 RVA: 0x0001C22D File Offset: 0x0001A42D
		// (set) Token: 0x060055E1 RID: 21985 RVA: 0x0001C235 File Offset: 0x0001A435
		[JsonProperty("user_public_id")]
		public string UserPublicId { get; set; }
	}
}
