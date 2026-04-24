using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch
{
	// Token: 0x02000442 RID: 1090
	[Serializable]
	public class ExternalSnitchObject
	{
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x00009A42 File Offset: 0x00007C42
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x00009A4A File Offset: 0x00007C4A
		[JsonProperty("SNT")]
		public SnitchItemType SnitchType { get; set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00009A53 File Offset: 0x00007C53
		// (set) Token: 0x06001C06 RID: 7174 RVA: 0x00009A5B File Offset: 0x00007C5B
		[JsonProperty("Id")]
		public int SnitchID { get; set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x00009A64 File Offset: 0x00007C64
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x00009A6C File Offset: 0x00007C6C
		[JsonProperty("TC")]
		public List<int> TargetCells { get; set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x00009A75 File Offset: 0x00007C75
		// (set) Token: 0x06001C0A RID: 7178 RVA: 0x00009A7D File Offset: 0x00007C7D
		[JsonProperty("TB")]
		public List<int> TargetBottles { get; set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001C0B RID: 7179 RVA: 0x00009A86 File Offset: 0x00007C86
		// (set) Token: 0x06001C0C RID: 7180 RVA: 0x00009A8E File Offset: 0x00007C8E
		[JsonProperty("IsOVBIMRemover")]
		public bool IsOVBIMRemover { get; set; }
	}
}
