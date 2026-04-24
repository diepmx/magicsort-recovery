using System;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B57 RID: 2903
	[Serializable]
	public class AdjustIAPStatModel
	{
		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x060063DA RID: 25562 RVA: 0x000207BE File Offset: 0x0001E9BE
		// (set) Token: 0x060063DB RID: 25563 RVA: 0x000207C6 File Offset: 0x0001E9C6
		public string ProductId { get; set; }

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x060063DC RID: 25564 RVA: 0x000207CF File Offset: 0x0001E9CF
		// (set) Token: 0x060063DD RID: 25565 RVA: 0x000207D7 File Offset: 0x0001E9D7
		public string EventToken { get; set; }
	}
}
