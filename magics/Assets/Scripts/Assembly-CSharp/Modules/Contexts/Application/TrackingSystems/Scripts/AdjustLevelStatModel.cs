using System;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B56 RID: 2902
	[Serializable]
	public class AdjustLevelStatModel
	{
		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x060063D5 RID: 25557 RVA: 0x00020794 File Offset: 0x0001E994
		// (set) Token: 0x060063D6 RID: 25558 RVA: 0x0002079C File Offset: 0x0001E99C
		public int ReachedLevel { get; set; }

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x060063D7 RID: 25559 RVA: 0x000207A5 File Offset: 0x0001E9A5
		// (set) Token: 0x060063D8 RID: 25560 RVA: 0x000207AD File Offset: 0x0001E9AD
		public string EventToken { get; set; }
	}
}
