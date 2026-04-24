using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AD RID: 1709
	public class SkyJumpClaimRequestModel
	{
		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x00011718 File Offset: 0x0000F918
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x00011720 File Offset: 0x0000F920
		[JsonProperty("tournament_id")]
		public string TournamentId { get; set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x00011729 File Offset: 0x0000F929
		// (set) Token: 0x0600349C RID: 13468 RVA: 0x00011731 File Offset: 0x0000F931
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x0001173A File Offset: 0x0000F93A
		// (set) Token: 0x0600349E RID: 13470 RVA: 0x00011742 File Offset: 0x0000F942
		[JsonProperty("score")]
		public int Score { get; set; }
	}
}
