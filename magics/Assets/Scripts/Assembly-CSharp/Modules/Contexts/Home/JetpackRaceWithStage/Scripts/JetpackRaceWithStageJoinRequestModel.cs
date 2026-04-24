using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000982 RID: 2434
	public class JetpackRaceWithStageJoinRequestModel
	{
		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x0600515C RID: 20828 RVA: 0x0001A911 File Offset: 0x00018B11
		// (set) Token: 0x0600515D RID: 20829 RVA: 0x0001A919 File Offset: 0x00018B19
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
