using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009AF RID: 2479
	public class JetpackRaceGetRequestModel
	{
		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x0600538D RID: 21389 RVA: 0x0001B4D0 File Offset: 0x000196D0
		// (set) Token: 0x0600538E RID: 21390 RVA: 0x0001B4D8 File Offset: 0x000196D8
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x0001B4E1 File Offset: 0x000196E1
		// (set) Token: 0x06005390 RID: 21392 RVA: 0x0001B4E9 File Offset: 0x000196E9
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06005391 RID: 21393 RVA: 0x0001B4F2 File Offset: 0x000196F2
		// (set) Token: 0x06005392 RID: 21394 RVA: 0x0001B4FA File Offset: 0x000196FA
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
