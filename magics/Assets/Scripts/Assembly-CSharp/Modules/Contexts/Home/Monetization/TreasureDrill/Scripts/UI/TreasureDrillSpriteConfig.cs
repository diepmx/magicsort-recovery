using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007AB RID: 1963
	[CreateAssetMenu(fileName = "TreasureDrillSpriteConfig", menuName = "Configs/TreasureDrillSpriteConfig")]
	public class TreasureDrillSpriteConfig : ScriptableObject
	{
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06003E73 RID: 15987 RVA: 0x000148B1 File Offset: 0x00012AB1
		// (set) Token: 0x06003E74 RID: 15988 RVA: 0x000148B9 File Offset: 0x00012AB9
		public Sprite TreasureDrillLockedBackground { get; private set; }

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06003E75 RID: 15989 RVA: 0x000148C2 File Offset: 0x00012AC2
		// (set) Token: 0x06003E76 RID: 15990 RVA: 0x000148CA File Offset: 0x00012ACA
		public Sprite TreasureDrillUnlockedBackground { get; private set; }
	}
}
