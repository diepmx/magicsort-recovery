using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200052E RID: 1326
	public class TeamChatHistoryRequestModel
	{
		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x0000D854 File Offset: 0x0000BA54
		// (set) Token: 0x060027DB RID: 10203 RVA: 0x0000D85C File Offset: 0x0000BA5C
		[JsonProperty("chat_id")]
		public string TeamId { get; set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x0000D865 File Offset: 0x0000BA65
		// (set) Token: 0x060027DD RID: 10205 RVA: 0x0000D86D File Offset: 0x0000BA6D
		[JsonProperty("user_public_id")]
		public string UserPublicId { get; set; }
	}
}
