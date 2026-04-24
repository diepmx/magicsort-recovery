using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000983 RID: 2435
	public class JetpackRaceWithStageGetNextRaceEndTimeRequestModel
	{
		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x0600515F RID: 20831 RVA: 0x0001A92A File Offset: 0x00018B2A
		// (set) Token: 0x06005160 RID: 20832 RVA: 0x0001A932 File Offset: 0x00018B32
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
