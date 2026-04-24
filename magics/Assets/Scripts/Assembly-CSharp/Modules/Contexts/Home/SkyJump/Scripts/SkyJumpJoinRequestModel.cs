using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006AE RID: 1710
	public class SkyJumpJoinRequestModel
	{
		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x00011753 File Offset: 0x0000F953
		// (set) Token: 0x060034A1 RID: 13473 RVA: 0x0001175B File Offset: 0x0000F95B
		[JsonProperty("tournament_type")]
		public int TournamentType { get; set; }
	}
}
