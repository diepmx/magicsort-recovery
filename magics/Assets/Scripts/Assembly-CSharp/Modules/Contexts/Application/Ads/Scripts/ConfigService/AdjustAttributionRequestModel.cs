using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.Ads.Scripts.ConfigService
{
	// Token: 0x02000C28 RID: 3112
	[Serializable]
	public class AdjustAttributionRequestModel
	{
		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06006D9A RID: 28058 RVA: 0x00023341 File Offset: 0x00021541
		// (set) Token: 0x06006D9B RID: 28059 RVA: 0x00023349 File Offset: 0x00021549
		[JsonProperty("tracker_token")]
		public string TrackerToken { get; set; }

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x06006D9C RID: 28060 RVA: 0x00023352 File Offset: 0x00021552
		// (set) Token: 0x06006D9D RID: 28061 RVA: 0x0002335A File Offset: 0x0002155A
		[JsonProperty("tracker_name")]
		public string TrackerName { get; set; }

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x06006D9E RID: 28062 RVA: 0x00023363 File Offset: 0x00021563
		// (set) Token: 0x06006D9F RID: 28063 RVA: 0x0002336B File Offset: 0x0002156B
		public string Network { get; set; }

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x06006DA0 RID: 28064 RVA: 0x00023374 File Offset: 0x00021574
		// (set) Token: 0x06006DA1 RID: 28065 RVA: 0x0002337C File Offset: 0x0002157C
		[JsonProperty("campaign")]
		public string Campaign { get; set; }

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x06006DA2 RID: 28066 RVA: 0x00023385 File Offset: 0x00021585
		// (set) Token: 0x06006DA3 RID: 28067 RVA: 0x0002338D File Offset: 0x0002158D
		[JsonProperty("adgroup")]
		public string Adgroup { get; set; }

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06006DA4 RID: 28068 RVA: 0x00023396 File Offset: 0x00021596
		// (set) Token: 0x06006DA5 RID: 28069 RVA: 0x0002339E File Offset: 0x0002159E
		[JsonProperty("creative")]
		public string Creative { get; set; }

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06006DA6 RID: 28070 RVA: 0x000233A7 File Offset: 0x000215A7
		// (set) Token: 0x06006DA7 RID: 28071 RVA: 0x000233AF File Offset: 0x000215AF
		public string ClickLabel { get; set; }

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06006DA8 RID: 28072 RVA: 0x000233B8 File Offset: 0x000215B8
		// (set) Token: 0x06006DA9 RID: 28073 RVA: 0x000233C0 File Offset: 0x000215C0
		public string CostType { get; set; }

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x06006DAA RID: 28074 RVA: 0x000233C9 File Offset: 0x000215C9
		// (set) Token: 0x06006DAB RID: 28075 RVA: 0x000233D1 File Offset: 0x000215D1
		public double CostAmount { get; set; }

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x06006DAC RID: 28076 RVA: 0x000233DA File Offset: 0x000215DA
		// (set) Token: 0x06006DAD RID: 28077 RVA: 0x000233E2 File Offset: 0x000215E2
		public string CostCurrency { get; set; }

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06006DAE RID: 28078 RVA: 0x000233EB File Offset: 0x000215EB
		// (set) Token: 0x06006DAF RID: 28079 RVA: 0x000233F3 File Offset: 0x000215F3
		public string FbInstallReferrer { get; set; }
	}
}
