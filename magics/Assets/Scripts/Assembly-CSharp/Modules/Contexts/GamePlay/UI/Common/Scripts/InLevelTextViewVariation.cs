using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000322 RID: 802
	[Serializable]
	public class InLevelTextViewVariation
	{
		// Token: 0x04000836 RID: 2102
		public GameObject parentObject;

		// Token: 0x04000837 RID: 2103
		public TextMeshPro levelId;

		// Token: 0x04000838 RID: 2104
		public TextMeshPro levelName;

		// Token: 0x04000839 RID: 2105
		[Header("Background Sprites")]
		public Sprite defaultLevelSprite;

		// Token: 0x0400083A RID: 2106
		public Sprite hardLevelSprite;

		// Token: 0x0400083B RID: 2107
		public Sprite superHardLevelSprite;

		// Token: 0x0400083C RID: 2108
		public SpriteRenderer background;

		// Token: 0x0400083D RID: 2109
		[Header("Skull Sprites")]
		public Sprite hardSkullsSprite;

		// Token: 0x0400083E RID: 2110
		public Sprite superHardSkullsSprite;

		// Token: 0x0400083F RID: 2111
		public SpriteRenderer skullsRenderer;

		// Token: 0x04000840 RID: 2112
		public GameObject flagHard;

		// Token: 0x04000841 RID: 2113
		public GameObject flagSuperHard;
	}
}
