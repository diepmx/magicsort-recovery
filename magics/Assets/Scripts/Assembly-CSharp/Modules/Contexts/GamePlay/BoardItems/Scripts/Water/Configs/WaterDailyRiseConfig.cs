using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003CF RID: 975
	[CreateAssetMenu(fileName = "WaterDailyRiseConfig", menuName = "Configs/WaterDailyRiseConfig")]
	public class WaterDailyRiseConfig : ScriptableObject
	{
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x00007C80 File Offset: 0x00005E80
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x00007C88 File Offset: 0x00005E88
		public AnimationCurve DailyWaterRiseCurve { get; private set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x00007C91 File Offset: 0x00005E91
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x00007C99 File Offset: 0x00005E99
		public Vector2 DailyRiseMinMaxDuration { get; private set; }
	}
}
