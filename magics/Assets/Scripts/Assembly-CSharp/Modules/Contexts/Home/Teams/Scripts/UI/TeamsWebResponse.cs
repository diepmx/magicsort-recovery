using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000524 RID: 1316
	public class TeamsWebResponse
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x0000D66A File Offset: 0x0000B86A
		// (set) Token: 0x060027A0 RID: 10144 RVA: 0x0000D672 File Offset: 0x0000B872
		[JsonProperty("custom_error")]
		public int ErrorCode { get; set; }

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x0000D67B File Offset: 0x0000B87B
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x0000D683 File Offset: 0x0000B883
		[JsonProperty("message")]
		public string ErrorMessage { get; set; }

		// Token: 0x0400154A RID: 5450
		[JsonIgnore]
		public static TeamsWebResponse UnkownFail;
	}
}
