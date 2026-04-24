using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E4 RID: 228
	public class ReferralWebResponse
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0000363A File Offset: 0x0000183A
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00003642 File Offset: 0x00001842
		[JsonProperty("custom_error")]
		public int ErrorCode { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0000364B File Offset: 0x0000184B
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00003653 File Offset: 0x00001853
		[JsonProperty("message")]
		public string Message { get; set; }
	}
}
