using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E2 RID: 2530
	public class FriendSuggestionsResponse : FriendsWebResponse
	{
		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060055C0 RID: 21952 RVA: 0x0001C122 File Offset: 0x0001A322
		// (set) Token: 0x060055C1 RID: 21953 RVA: 0x0001C12A File Offset: 0x0001A32A
		[JsonProperty("suggestions")]
		public List<FriendSuggestionData> Suggestions { get; set; }
	}
}
