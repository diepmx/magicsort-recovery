using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.Ads.Scripts.ConfigService
{
	// Token: 0x02000C29 RID: 3113
	[Serializable]
	public class GrandAdConfigRequestModel
	{
		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06006DB1 RID: 28081 RVA: 0x00023404 File Offset: 0x00021604
		// (set) Token: 0x06006DB2 RID: 28082 RVA: 0x0002340C File Offset: 0x0002160C
		[JsonProperty("user_id")]
		public string UserId { get; set; }

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x06006DB3 RID: 28083 RVA: 0x00023415 File Offset: 0x00021615
		// (set) Token: 0x06006DB4 RID: 28084 RVA: 0x0002341D File Offset: 0x0002161D
		[JsonProperty("config_type")]
		public int ConfigType { get; set; }

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x06006DB5 RID: 28085 RVA: 0x00023426 File Offset: 0x00021626
		// (set) Token: 0x06006DB6 RID: 28086 RVA: 0x0002342E File Offset: 0x0002162E
		[JsonProperty("cpm")]
		public double FirstCpmAsDollar { get; set; }

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06006DB7 RID: 28087 RVA: 0x00023437 File Offset: 0x00021637
		// (set) Token: 0x06006DB8 RID: 28088 RVA: 0x0002343F File Offset: 0x0002163F
		[JsonProperty("adjust_attribution")]
		public AdjustAttributionRequestModel AdjustAttributionRequestModel { get; set; }

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06006DB9 RID: 28089 RVA: 0x00023448 File Offset: 0x00021648
		// (set) Token: 0x06006DBA RID: 28090 RVA: 0x00023450 File Offset: 0x00021650
		[JsonProperty("is_new_user")]
		public bool IsNewUser { get; set; }
	}
}
