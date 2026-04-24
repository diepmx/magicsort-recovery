using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B6E RID: 2926
	public class SegmentResponse
	{
		// Token: 0x04003A64 RID: 14948
		[JsonProperty("segment")]
		public string Segment;

		// Token: 0x04003A65 RID: 14949
		[JsonProperty("is_ads_disabled")]
		public bool IsAdsDisabled;
	}
}
