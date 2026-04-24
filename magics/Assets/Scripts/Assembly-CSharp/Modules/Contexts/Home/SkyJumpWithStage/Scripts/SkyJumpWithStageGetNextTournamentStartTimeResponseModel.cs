using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000679 RID: 1657
	public class SkyJumpWithStageGetNextTournamentStartTimeResponseModel
	{
		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x00010700 File Offset: 0x0000E900
		// (set) Token: 0x060031C6 RID: 12742 RVA: 0x00010708 File Offset: 0x0000E908
		[JsonProperty("tournament_type")]
		public long TournamentType { get; set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x060031C7 RID: 12743 RVA: 0x00010711 File Offset: 0x0000E911
		// (set) Token: 0x060031C8 RID: 12744 RVA: 0x00010719 File Offset: 0x0000E919
		[JsonProperty("tournament_start_time")]
		public long TournamentStartTime { get; set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x00010722 File Offset: 0x0000E922
		// (set) Token: 0x060031CA RID: 12746 RVA: 0x0001072A File Offset: 0x0000E92A
		[JsonProperty("tournament_end_time")]
		public long TournamentEndTime { get; set; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x00010733 File Offset: 0x0000E933
		// (set) Token: 0x060031CC RID: 12748 RVA: 0x0001073B File Offset: 0x0000E93B
		[JsonProperty("current_stage")]
		public int CurrentStage { get; set; }
	}
}
