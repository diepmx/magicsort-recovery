using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000934 RID: 2356
	[Serializable]
	public class MagicLabTaskConfigsByType
	{
		// Token: 0x04002D28 RID: 11560
		public MagicLabTaskType MagicLabTaskType;

		// Token: 0x04002D29 RID: 11561
		public Sprite Sprite;

		// Token: 0x04002D2A RID: 11562
		public Vector2 SpriteSize;

		// Token: 0x04002D2B RID: 11563
		public string DescriptionLocalizationKey;

		// Token: 0x04002D2C RID: 11564
		public string PluralDescriptionLocalizationKey;

		// Token: 0x04002D2D RID: 11565
		public string ToolbarDescriptionLocalizationKey;

		// Token: 0x04002D2E RID: 11566
		public string PluralToolbarDescriptionLocalizationKey;
	}
}
