using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B2 RID: 2482
	public class JetpackRaceJoinRequestModel
	{
		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060053A2 RID: 21410 RVA: 0x0001B581 File Offset: 0x00019781
		// (set) Token: 0x060053A3 RID: 21411 RVA: 0x0001B589 File Offset: 0x00019789
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
