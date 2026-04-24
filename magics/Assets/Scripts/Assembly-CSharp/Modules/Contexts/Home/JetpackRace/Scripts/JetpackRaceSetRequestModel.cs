using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B0 RID: 2480
	public class JetpackRaceSetRequestModel
	{
		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x0001B50B File Offset: 0x0001970B
		// (set) Token: 0x06005395 RID: 21397 RVA: 0x0001B513 File Offset: 0x00019713
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06005396 RID: 21398 RVA: 0x0001B51C File Offset: 0x0001971C
		// (set) Token: 0x06005397 RID: 21399 RVA: 0x0001B524 File Offset: 0x00019724
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06005398 RID: 21400 RVA: 0x0001B52D File Offset: 0x0001972D
		// (set) Token: 0x06005399 RID: 21401 RVA: 0x0001B535 File Offset: 0x00019735
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
