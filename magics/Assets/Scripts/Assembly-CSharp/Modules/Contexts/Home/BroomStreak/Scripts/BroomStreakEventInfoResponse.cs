using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AFA RID: 2810
	public class BroomStreakEventInfoResponse
	{
		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06006048 RID: 24648 RVA: 0x0001F6EF File Offset: 0x0001D8EF
		// (set) Token: 0x06006049 RID: 24649 RVA: 0x0001F6F7 File Offset: 0x0001D8F7
		[JsonProperty("tournamentID")]
		public string EventId { get; set; }

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x0600604A RID: 24650 RVA: 0x0001F700 File Offset: 0x0001D900
		// (set) Token: 0x0600604B RID: 24651 RVA: 0x0001F708 File Offset: 0x0001D908
		[JsonProperty("tournamentType")]
		public int TournamentType { get; set; }

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x0600604C RID: 24652 RVA: 0x0001F711 File Offset: 0x0001D911
		// (set) Token: 0x0600604D RID: 24653 RVA: 0x0001F719 File Offset: 0x0001D919
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x0600604E RID: 24654 RVA: 0x0001F722 File Offset: 0x0001D922
		// (set) Token: 0x0600604F RID: 24655 RVA: 0x0001F72A File Offset: 0x0001D92A
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }
	}
}
