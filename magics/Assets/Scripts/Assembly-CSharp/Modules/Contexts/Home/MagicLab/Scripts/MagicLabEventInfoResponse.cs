using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200091F RID: 2335
	public class MagicLabEventInfoResponse
	{
		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06004DDB RID: 19931 RVA: 0x0001970B File Offset: 0x0001790B
		// (set) Token: 0x06004DDC RID: 19932 RVA: 0x00019713 File Offset: 0x00017913
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06004DDD RID: 19933 RVA: 0x0001971C File Offset: 0x0001791C
		// (set) Token: 0x06004DDE RID: 19934 RVA: 0x00019724 File Offset: 0x00017924
		[JsonProperty("eventType")]
		public int TournamentType { get; set; }

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06004DDF RID: 19935 RVA: 0x0001972D File Offset: 0x0001792D
		// (set) Token: 0x06004DE0 RID: 19936 RVA: 0x00019735 File Offset: 0x00017935
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06004DE1 RID: 19937 RVA: 0x0001973E File Offset: 0x0001793E
		// (set) Token: 0x06004DE2 RID: 19938 RVA: 0x00019746 File Offset: 0x00017946
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06004DE3 RID: 19939 RVA: 0x0001974F File Offset: 0x0001794F
		// (set) Token: 0x06004DE4 RID: 19940 RVA: 0x00019757 File Offset: 0x00017957
		[JsonProperty("segment")]
		public string Segment { get; set; }

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06004DE5 RID: 19941 RVA: 0x00019760 File Offset: 0x00017960
		// (set) Token: 0x06004DE6 RID: 19942 RVA: 0x00019768 File Offset: 0x00017968
		[JsonProperty("stages")]
		public List<MagicLabRemoteStageModel> Stages { get; set; }
	}
}
