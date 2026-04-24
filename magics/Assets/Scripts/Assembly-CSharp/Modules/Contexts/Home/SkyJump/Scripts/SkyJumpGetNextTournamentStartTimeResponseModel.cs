using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B0 RID: 1712
	public class SkyJumpGetNextTournamentStartTimeResponseModel
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060034A6 RID: 13478 RVA: 0x00011785 File Offset: 0x0000F985
		// (set) Token: 0x060034A7 RID: 13479 RVA: 0x0001178D File Offset: 0x0000F98D
		[JsonProperty("tournament_type")]
		public long TournamentType { get; set; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060034A8 RID: 13480 RVA: 0x00011796 File Offset: 0x0000F996
		// (set) Token: 0x060034A9 RID: 13481 RVA: 0x0001179E File Offset: 0x0000F99E
		[JsonProperty("tournament_start_time")]
		public long TournamentStartTime { get; set; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060034AA RID: 13482 RVA: 0x000117A7 File Offset: 0x0000F9A7
		// (set) Token: 0x060034AB RID: 13483 RVA: 0x000117AF File Offset: 0x0000F9AF
		[JsonProperty("tournament_end_time")]
		public long TournamentEndTime { get; set; }
	}
}
