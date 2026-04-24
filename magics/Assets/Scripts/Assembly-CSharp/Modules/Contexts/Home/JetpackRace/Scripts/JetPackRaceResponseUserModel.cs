using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009AE RID: 2478
	public class JetPackRaceResponseUserModel
	{
		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x0600537C RID: 21372 RVA: 0x0001B440 File Offset: 0x00019640
		// (set) Token: 0x0600537D RID: 21373 RVA: 0x0001B448 File Offset: 0x00019648
		[JsonProperty("publicId")]
		public string PublicID { get; set; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x0600537E RID: 21374 RVA: 0x0001B451 File Offset: 0x00019651
		// (set) Token: 0x0600537F RID: 21375 RVA: 0x0001B459 File Offset: 0x00019659
		[JsonProperty("nickName")]
		public string Nickname { get; set; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06005380 RID: 21376 RVA: 0x0001B462 File Offset: 0x00019662
		// (set) Token: 0x06005381 RID: 21377 RVA: 0x0001B46A File Offset: 0x0001966A
		[JsonProperty("score")]
		public int Score { get; set; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06005382 RID: 21378 RVA: 0x0001B473 File Offset: 0x00019673
		// (set) Token: 0x06005383 RID: 21379 RVA: 0x0001B47B File Offset: 0x0001967B
		[JsonProperty("rank")]
		public int Rank { get; set; }

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x0001B484 File Offset: 0x00019684
		// (set) Token: 0x06005385 RID: 21381 RVA: 0x0001B48C File Offset: 0x0001968C
		[JsonProperty("isMe")]
		public bool IsMe { get; set; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x0001B495 File Offset: 0x00019695
		// (set) Token: 0x06005387 RID: 21383 RVA: 0x0001B49D File Offset: 0x0001969D
		[JsonProperty("isBot")]
		public bool IsBot { get; set; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x0001B4A6 File Offset: 0x000196A6
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x0001B4AE File Offset: 0x000196AE
		[JsonProperty("imageUrl")]
		public string ImageUrl { get; set; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x0001B4B7 File Offset: 0x000196B7
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x0001B4BF File Offset: 0x000196BF
		[JsonProperty("imageId")]
		public string ImageID { get; set; }
	}
}
