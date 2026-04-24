using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008DB RID: 2267
	[CreateAssetMenu(fileName = "MagicStreakGaeSpriteConfig", menuName = "Configs/MagicStreakGaeSpriteConfig")]
	public class MagicStreakGaeSpriteConfig : ScriptableObject
	{
		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06004AAD RID: 19117 RVA: 0x000186FE File Offset: 0x000168FE
		// (set) Token: 0x06004AAE RID: 19118 RVA: 0x00018706 File Offset: 0x00016906
		public Sprite MagicStreakGaeLockedBackground { get; private set; }

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06004AAF RID: 19119 RVA: 0x0001870F File Offset: 0x0001690F
		// (set) Token: 0x06004AB0 RID: 19120 RVA: 0x00018717 File Offset: 0x00016917
		public Sprite MagicStreakGaeUnlockedBackground { get; private set; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x00018720 File Offset: 0x00016920
		// (set) Token: 0x06004AB2 RID: 19122 RVA: 0x00018728 File Offset: 0x00016928
		public Sprite MagicStreakGaeLockedRankBackground { get; private set; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06004AB3 RID: 19123 RVA: 0x00018731 File Offset: 0x00016931
		// (set) Token: 0x06004AB4 RID: 19124 RVA: 0x00018739 File Offset: 0x00016939
		public Sprite MagicStreakGaeUnlockedRankBackground { get; private set; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06004AB5 RID: 19125 RVA: 0x00018742 File Offset: 0x00016942
		// (set) Token: 0x06004AB6 RID: 19126 RVA: 0x0001874A File Offset: 0x0001694A
		public Sprite MagicStreakGaeUnlockedTip { get; private set; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06004AB7 RID: 19127 RVA: 0x00018753 File Offset: 0x00016953
		// (set) Token: 0x06004AB8 RID: 19128 RVA: 0x0001875B File Offset: 0x0001695B
		public Sprite MagicStreakGaeLockedTip { get; private set; }
	}
}
