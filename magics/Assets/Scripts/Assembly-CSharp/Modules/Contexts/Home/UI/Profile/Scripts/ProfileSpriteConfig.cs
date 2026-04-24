using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000732 RID: 1842
	[CreateAssetMenu(fileName = "ProfileSpriteConfig", menuName = "Configs/ProfileSpriteConfig")]
	public class ProfileSpriteConfig : ScriptableObject
	{
		// Token: 0x060039D0 RID: 14800 RVA: 0x000131A4 File Offset: 0x000113A4
		public GameObject InstantiateAndGetTokenUIPart(string tokenId, Transform parent)
		{
			return null;
		}

		// Token: 0x04002106 RID: 8454
		public List<ProfileSprite> images;

		// Token: 0x04002107 RID: 8455
		public ProfileSprite FacebookSprite;

		// Token: 0x04002108 RID: 8456
		public ProfileSprite FacebookDefaultSprite;

		// Token: 0x04002109 RID: 8457
		public ProfileSprite DefaultSprite;

		// Token: 0x0400210A RID: 8458
		public List<ProfileTokenSprite> tokens;

		// Token: 0x0400210B RID: 8459
		public List<string> frames;

		// Token: 0x0400210C RID: 8460
		public List<string> nameStyles;
	}
}
