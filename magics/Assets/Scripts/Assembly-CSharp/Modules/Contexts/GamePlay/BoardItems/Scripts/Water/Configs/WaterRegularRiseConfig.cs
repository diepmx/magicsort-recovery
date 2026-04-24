using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003D1 RID: 977
	[CreateAssetMenu(fileName = "WaterRegularRiseConfig", menuName = "Configs/WaterRegularRiseConfig")]
	public class WaterRegularRiseConfig : ScriptableObject
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x00007CF6 File Offset: 0x00005EF6
		// (set) Token: 0x06001667 RID: 5735 RVA: 0x00007CFE File Offset: 0x00005EFE
		public List<DurationsByHeight> DurationsByHeights { get; private set; }
	}
}
