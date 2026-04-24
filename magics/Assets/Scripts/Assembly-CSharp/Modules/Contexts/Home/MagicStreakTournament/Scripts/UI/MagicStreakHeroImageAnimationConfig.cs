using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x0200088E RID: 2190
	[CreateAssetMenu(fileName = "MagicStreakHeroImageAnimationConfig", menuName = "Configs/MagicStreakHeroImageAnimationConfig")]
	public class MagicStreakHeroImageAnimationConfig : ScriptableObject
	{
		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x000172D7 File Offset: 0x000154D7
		// (set) Token: 0x060046FF RID: 18175 RVA: 0x000172DF File Offset: 0x000154DF
		public float HatConsecutiveDelay { get; private set; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x000172E8 File Offset: 0x000154E8
		// (set) Token: 0x06004701 RID: 18177 RVA: 0x000172F0 File Offset: 0x000154F0
		public float RestartDelay { get; private set; }
	}
}
