using System;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009BE RID: 2494
	[CreateAssetMenu(fileName = "JetpackRaceAreYouSureAnimationConfig", menuName = "Configs/JetpackRaceAreYouSureAnimationConfig", order = 1)]
	public class JetpackRaceAreYouSureAnimationConfig : ScriptableObject
	{
		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06005447 RID: 21575 RVA: 0x0001B8E8 File Offset: 0x00019AE8
		// (set) Token: 0x06005448 RID: 21576 RVA: 0x0001B8F0 File Offset: 0x00019AF0
		public float AnimatorStartTime { get; private set; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06005449 RID: 21577 RVA: 0x0001B8F9 File Offset: 0x00019AF9
		// (set) Token: 0x0600544A RID: 21578 RVA: 0x0001B901 File Offset: 0x00019B01
		public float LoopStartInterval { get; private set; }

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x0600544B RID: 21579 RVA: 0x0001B90A File Offset: 0x00019B0A
		// (set) Token: 0x0600544C RID: 21580 RVA: 0x0001B912 File Offset: 0x00019B12
		public float ContinuousParticleTime { get; private set; }
	}
}
