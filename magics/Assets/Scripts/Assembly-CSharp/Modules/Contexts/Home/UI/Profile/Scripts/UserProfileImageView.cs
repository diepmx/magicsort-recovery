using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200073D RID: 1853
	public class UserProfileImageView : MonoBehaviour
	{
		// Token: 0x06003A19 RID: 14873 RVA: 0x000132D0 File Offset: 0x000114D0
		private void Awake()
		{
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x000132D2 File Offset: 0x000114D2
		private void OnDestroy()
		{
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x000132D4 File Offset: 0x000114D4
		private void OnEnable()
		{
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x000132D6 File Offset: 0x000114D6
		private void FetchProfileSprite()
		{
		}

		// Token: 0x04002143 RID: 8515
		[SerializeField]
		private SpriteRenderer SpriteRenderer;

		// Token: 0x04002144 RID: 8516
		[SerializeField]
		private SpriteRenderer TokenSpriteRenderer;

		// Token: 0x04002145 RID: 8517
		[SerializeField]
		private ProfileFrameView FrameView;
	}
}
