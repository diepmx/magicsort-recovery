using System;
using Modules.Contexts.Application.IAP.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000625 RID: 1573
	[Serializable]
	public class StoreBundleModel
	{
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x0000F956 File Offset: 0x0000DB56
		// (set) Token: 0x06002F48 RID: 12104 RVA: 0x0000F95E File Offset: 0x0000DB5E
		[JsonProperty("IAPModel")]
		public IAPConfigModel IAPConfigModel { get; set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x0000F967 File Offset: 0x0000DB67
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x0000F96F File Offset: 0x0000DB6F
		public int CoinAmount { get; set; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x0000F978 File Offset: 0x0000DB78
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x0000F980 File Offset: 0x0000DB80
		public int PictureId { get; set; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x0000F989 File Offset: 0x0000DB89
		// (set) Token: 0x06002F4E RID: 12110 RVA: 0x0000F991 File Offset: 0x0000DB91
		public bool ShouldCloseAds { get; set; }
	}
}
