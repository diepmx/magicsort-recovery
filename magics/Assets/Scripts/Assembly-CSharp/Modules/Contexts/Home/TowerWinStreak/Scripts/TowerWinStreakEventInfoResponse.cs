using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F6 RID: 1270
	public class TowerWinStreakEventInfoResponse
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x0000CADA File Offset: 0x0000ACDA
		[JsonProperty("tournamentID")]
		public string EventId { get; set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x0000CAE3 File Offset: 0x0000ACE3
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x0000CAEB File Offset: 0x0000ACEB
		[JsonProperty("tournamentType")]
		public int TournamentType { get; set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x0000CAF4 File Offset: 0x0000ACF4
		// (set) Token: 0x0600255D RID: 9565 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x0000CB05 File Offset: 0x0000AD05
		// (set) Token: 0x0600255F RID: 9567 RVA: 0x0000CB0D File Offset: 0x0000AD0D
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }
	}
}
