using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B1 RID: 2481
	public class JetpackRaceClaimRequestModel
	{
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x0600539B RID: 21403 RVA: 0x0001B546 File Offset: 0x00019746
		// (set) Token: 0x0600539C RID: 21404 RVA: 0x0001B54E File Offset: 0x0001974E
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x0600539D RID: 21405 RVA: 0x0001B557 File Offset: 0x00019757
		// (set) Token: 0x0600539E RID: 21406 RVA: 0x0001B55F File Offset: 0x0001975F
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x0600539F RID: 21407 RVA: 0x0001B568 File Offset: 0x00019768
		// (set) Token: 0x060053A0 RID: 21408 RVA: 0x0001B570 File Offset: 0x00019770
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
