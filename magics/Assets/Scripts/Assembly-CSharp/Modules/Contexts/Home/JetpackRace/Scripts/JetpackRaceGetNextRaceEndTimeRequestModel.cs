using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B3 RID: 2483
	public class JetpackRaceGetNextRaceEndTimeRequestModel
	{
		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060053A5 RID: 21413 RVA: 0x0001B59A File Offset: 0x0001979A
		// (set) Token: 0x060053A6 RID: 21414 RVA: 0x0001B5A2 File Offset: 0x000197A2
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
