using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B9 RID: 2233
	[CreateAssetMenu(fileName = "MagicStreakTournamentSpriteConfig", menuName = "Configs/MagicStreakTournamentSpriteConfig", order = 1)]
	public class MagicStreakTournamentSpriteConfig : ScriptableObject
	{
		// Token: 0x040029CE RID: 10702
		public Sprite RowGoldenMedal;

		// Token: 0x040029CF RID: 10703
		public Sprite RowSilverMedal;

		// Token: 0x040029D0 RID: 10704
		public Sprite RowBronzeMedal;

		// Token: 0x040029D1 RID: 10705
		public Material shineMaterial;

		// Token: 0x040029D2 RID: 10706
		public Material defaultSpriteMaterial;
	}
}
