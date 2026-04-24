using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x0200078B RID: 1931
	[Serializable]
	public class TreasureDrillConfigModel
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06003CFB RID: 15611 RVA: 0x000140EE File Offset: 0x000122EE
		// (set) Token: 0x06003CFC RID: 15612 RVA: 0x000140F6 File Offset: 0x000122F6
		public bool IsEnabled { get; set; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06003CFD RID: 15613 RVA: 0x000140FF File Offset: 0x000122FF
		// (set) Token: 0x06003CFE RID: 15614 RVA: 0x00014107 File Offset: 0x00012307
		public int EventType { get; set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06003CFF RID: 15615 RVA: 0x00014110 File Offset: 0x00012310
		// (set) Token: 0x06003D00 RID: 15616 RVA: 0x00014118 File Offset: 0x00012318
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06003D01 RID: 15617 RVA: 0x00014121 File Offset: 0x00012321
		// (set) Token: 0x06003D02 RID: 15618 RVA: 0x00014129 File Offset: 0x00012329
		public Dictionary<string, IAPConfigModel> SegmentedIAPModel { get; set; }
	}
}
