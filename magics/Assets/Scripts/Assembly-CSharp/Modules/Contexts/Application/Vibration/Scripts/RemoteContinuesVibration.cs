using System;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B48 RID: 2888
	[Serializable]
	public class RemoteContinuesVibration
	{
		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x0600639A RID: 25498 RVA: 0x0002068F File Offset: 0x0001E88F
		// (set) Token: 0x0600639B RID: 25499 RVA: 0x00020697 File Offset: 0x0001E897
		public long[] Durations { get; set; }

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x0600639C RID: 25500 RVA: 0x000206A0 File Offset: 0x0001E8A0
		// (set) Token: 0x0600639D RID: 25501 RVA: 0x000206A8 File Offset: 0x0001E8A8
		public int[] Amplitudes { get; set; }
	}
}
