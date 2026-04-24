using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x02000779 RID: 1913
	public class WatchAndWinResponse
	{
		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06003C4C RID: 15436 RVA: 0x00013D72 File Offset: 0x00011F72
		// (set) Token: 0x06003C4D RID: 15437 RVA: 0x00013D7A File Offset: 0x00011F7A
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x00013D83 File Offset: 0x00011F83
		// (set) Token: 0x06003C4F RID: 15439 RVA: 0x00013D8B File Offset: 0x00011F8B
		[JsonProperty("eventType")]
		public int EventType { get; set; }

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06003C50 RID: 15440 RVA: 0x00013D94 File Offset: 0x00011F94
		// (set) Token: 0x06003C51 RID: 15441 RVA: 0x00013D9C File Offset: 0x00011F9C
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06003C52 RID: 15442 RVA: 0x00013DA5 File Offset: 0x00011FA5
		// (set) Token: 0x06003C53 RID: 15443 RVA: 0x00013DAD File Offset: 0x00011FAD
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06003C54 RID: 15444 RVA: 0x00013DB6 File Offset: 0x00011FB6
		// (set) Token: 0x06003C55 RID: 15445 RVA: 0x00013DBE File Offset: 0x00011FBE
		[JsonProperty("segment")]
		public string Segment { get; set; }
	}
}
