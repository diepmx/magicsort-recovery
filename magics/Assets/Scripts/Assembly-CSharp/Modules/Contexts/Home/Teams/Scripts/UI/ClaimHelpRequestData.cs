using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000533 RID: 1331
	public class ClaimHelpRequestData
	{
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x0000D959 File Offset: 0x0000BB59
		// (set) Token: 0x060027FA RID: 10234 RVA: 0x0000D961 File Offset: 0x0000BB61
		[JsonProperty("helper_id")]
		public string UserPublicId { get; set; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x0000D96A File Offset: 0x0000BB6A
		// (set) Token: 0x060027FC RID: 10236 RVA: 0x0000D972 File Offset: 0x0000BB72
		[JsonProperty("message_id")]
		public string MessageId { get; set; }
	}
}
