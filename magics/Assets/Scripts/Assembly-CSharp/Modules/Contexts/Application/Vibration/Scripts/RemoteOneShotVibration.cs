using System;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B49 RID: 2889
	[Serializable]
	public class RemoteOneShotVibration
	{
		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x0600639F RID: 25503 RVA: 0x000206B9 File Offset: 0x0001E8B9
		// (set) Token: 0x060063A0 RID: 25504 RVA: 0x000206C1 File Offset: 0x0001E8C1
		public long Duration { get; set; }

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060063A1 RID: 25505 RVA: 0x000206CA File Offset: 0x0001E8CA
		// (set) Token: 0x060063A2 RID: 25506 RVA: 0x000206D2 File Offset: 0x0001E8D2
		public int Amplitude { get; set; }
	}
}
