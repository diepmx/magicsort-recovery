using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Difficulty
{
	// Token: 0x020003B1 RID: 945
	[CreateAssetMenu(fileName = "DifficultySpriteConfig", menuName = "Configs/DifficultySpriteConfig")]
	public class DifficultySpriteConfig : ScriptableObject
	{
		// Token: 0x060014DF RID: 5343 RVA: 0x000075D6 File Offset: 0x000057D6
		public Sprite GetButtonSprite(LevelDifficultyType difficulty)
		{
			return null;
		}

		// Token: 0x04000B29 RID: 2857
		public Sprite DefaultStuckAreYouSureBackground;

		// Token: 0x04000B2A RID: 2858
		public Sprite DefaultBackground;

		// Token: 0x04000B2B RID: 2859
		public Sprite DefaultHeaderBackground;

		// Token: 0x04000B2C RID: 2860
		public Sprite DefaultPlayButton;

		// Token: 0x04000B2D RID: 2861
		public Sprite DefaultPlayButtonFrame;

		// Token: 0x04000B2E RID: 2862
		public Sprite _defaultTextBackground;

		// Token: 0x04000B2F RID: 2863
		public Sprite _defaultPlatform;

		// Token: 0x04000B30 RID: 2864
		public Sprite _defaultShine;

		// Token: 0x04000B31 RID: 2865
		public Sprite _defaultShadow;

		// Token: 0x04000B32 RID: 2866
		public Material _defaultTextMaterial;

		// Token: 0x04000B33 RID: 2867
		public Material _defaultHeaderTextMaterial;

		// Token: 0x04000B34 RID: 2868
		public Material _defaultPlayButtonTextMaterial;

		// Token: 0x04000B35 RID: 2869
		public Sprite HardStuckAreYouSureBackground;

		// Token: 0x04000B36 RID: 2870
		public Sprite HardBackground;

		// Token: 0x04000B37 RID: 2871
		public Sprite HardHeaderBackground;

		// Token: 0x04000B38 RID: 2872
		public Sprite HardPlayButton;

		// Token: 0x04000B39 RID: 2873
		public Sprite HardPlayButtonFrame;

		// Token: 0x04000B3A RID: 2874
		public Sprite _hardTextBackground;

		// Token: 0x04000B3B RID: 2875
		public Sprite _hardPlatform;

		// Token: 0x04000B3C RID: 2876
		public Sprite _hardShine;

		// Token: 0x04000B3D RID: 2877
		public Sprite _hardShadow;

		// Token: 0x04000B3E RID: 2878
		public Sprite _hardTag;

		// Token: 0x04000B3F RID: 2879
		public Material _hardTextMaterial;

		// Token: 0x04000B40 RID: 2880
		public Material _hardHeaderTextMaterial;

		// Token: 0x04000B41 RID: 2881
		public Material _hardPlayButtonTextMaterial;

		// Token: 0x04000B42 RID: 2882
		public Sprite SuperHardStuckAreYouSureBackground;

		// Token: 0x04000B43 RID: 2883
		public Sprite SuperHardBackground;

		// Token: 0x04000B44 RID: 2884
		public Sprite SuperHardHeaderBackground;

		// Token: 0x04000B45 RID: 2885
		public Sprite SuperHardPlayButton;

		// Token: 0x04000B46 RID: 2886
		public Sprite SuperHardPlayButtonFrame;

		// Token: 0x04000B47 RID: 2887
		public Sprite _superHardTextBackground;

		// Token: 0x04000B48 RID: 2888
		public Sprite _superHardPlatform;

		// Token: 0x04000B49 RID: 2889
		public Sprite _superHardShine;

		// Token: 0x04000B4A RID: 2890
		public Sprite _superHardShadow;

		// Token: 0x04000B4B RID: 2891
		public Sprite _superHardTag;

		// Token: 0x04000B4C RID: 2892
		public Material _superHardTextMaterial;

		// Token: 0x04000B4D RID: 2893
		public Material _superHardHeaderTextMaterial;

		// Token: 0x04000B4E RID: 2894
		public Material _superHardPlayButtonTextMaterial;
	}
}
