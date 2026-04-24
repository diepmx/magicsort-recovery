using System;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C1C RID: 3100
	[Serializable]
	public class AdConfigModelFromBackend
	{
		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06006D04 RID: 27908 RVA: 0x0002302A File Offset: 0x0002122A
		// (set) Token: 0x06006D05 RID: 27909 RVA: 0x00023032 File Offset: 0x00021232
		public bool IsEnabled { get; set; }

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06006D06 RID: 27910 RVA: 0x0002303B File Offset: 0x0002123B
		// (set) Token: 0x06006D07 RID: 27911 RVA: 0x00023043 File Offset: 0x00021243
		public int ConfigType { get; set; }
	}
}
