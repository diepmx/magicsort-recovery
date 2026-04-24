using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common.Objective
{
	// Token: 0x0200041B RID: 1051
	[Serializable]
	public class ObjectiveModel
	{
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00008C30 File Offset: 0x00006E30
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x00008C38 File Offset: 0x00006E38
		[JsonProperty("CI")]
		public ColorId ColorId { get; set; }
	}
}
