using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AC RID: 1708
	public class SkyJumpGetRequestModel
	{
		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000116DD File Offset: 0x0000F8DD
		// (set) Token: 0x06003493 RID: 13459 RVA: 0x000116E5 File Offset: 0x0000F8E5
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x000116EE File Offset: 0x0000F8EE
		// (set) Token: 0x06003495 RID: 13461 RVA: 0x000116F6 File Offset: 0x0000F8F6
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x000116FF File Offset: 0x0000F8FF
		// (set) Token: 0x06003497 RID: 13463 RVA: 0x00011707 File Offset: 0x0000F907
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
