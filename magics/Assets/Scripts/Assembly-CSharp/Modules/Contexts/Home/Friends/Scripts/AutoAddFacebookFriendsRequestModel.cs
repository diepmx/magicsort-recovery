using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E5 RID: 2533
	public class AutoAddFacebookFriendsRequestModel
	{
		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060055C9 RID: 21961 RVA: 0x0001C16D File Offset: 0x0001A36D
		// (set) Token: 0x060055CA RID: 21962 RVA: 0x0001C175 File Offset: 0x0001A375
		[JsonProperty("facebook_ids")]
		public List<string> FacebookIds { get; set; }
	}
}
