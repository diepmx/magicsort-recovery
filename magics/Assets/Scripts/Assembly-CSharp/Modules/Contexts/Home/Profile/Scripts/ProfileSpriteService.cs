using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.Social;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000746 RID: 1862
	public class ProfileSpriteService : IService, IInitializable, IDisposable
	{
		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003A55 RID: 14933 RVA: 0x000133A0 File Offset: 0x000115A0
		// (set) Token: 0x06003A56 RID: 14934 RVA: 0x000133A8 File Offset: 0x000115A8
		public ProfileSpriteConfig ProfileSpriteConfig { get; private set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06003A57 RID: 14935 RVA: 0x000133B1 File Offset: 0x000115B1
		public string FacebookSpriteId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x000133B4 File Offset: 0x000115B4
		public ProfileSpriteService(ProfileSpriteConfig profileSpriteConfig, FacebookLoginService facebookLoginService, IPlayerService playerService)
		{
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x000133BC File Offset: 0x000115BC
		public void Initialize()
		{
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x000133BE File Offset: 0x000115BE
		public void Dispose()
		{
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x000133C0 File Offset: 0x000115C0
		public List<ProfileSprite> GetAllSprites()
		{
			return null;
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x000133C3 File Offset: 0x000115C3
		public string GetActiveProfileId()
		{
			return null;
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x000133C6 File Offset: 0x000115C6
		public ProfileSprite GetFacebookProfile()
		{
			return null;
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x000133C9 File Offset: 0x000115C9
		public Sprite GetActiveSprite()
		{
			return null;
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x000133CC File Offset: 0x000115CC
		public Sprite FindSpriteById(string id)
		{
			return null;
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x000133CF File Offset: 0x000115CF
		public Sprite FindLeaderboardSpriteById(string id)
		{
			return null;
		}

		// Token: 0x06003A61 RID: 14945 RVA: 0x000133D2 File Offset: 0x000115D2
		private void TryLoadFacebookPhoto()
		{
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x000133D4 File Offset: 0x000115D4
		public void LoadProfilePhoto()
		{
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x000133D6 File Offset: 0x000115D6
		public void DeleteProfilePhoto()
		{
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x000133D8 File Offset: 0x000115D8
		public List<ProfileTokenSprite> GetAllTokens()
		{
			return null;
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x000133DB File Offset: 0x000115DB
		public ProfileTokenSprite GetTokenSpriteById(string tokenId)
		{
			return null;
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x000133DE File Offset: 0x000115DE
		public string GetActiveTokenId()
		{
			return null;
		}

		// Token: 0x06003A67 RID: 14951 RVA: 0x000133E1 File Offset: 0x000115E1
		public ProfileTokenSprite GetActiveTokenSprite()
		{
			return null;
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x000133E4 File Offset: 0x000115E4
		public List<string> GetAllFrames()
		{
			return null;
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x000133E7 File Offset: 0x000115E7
		public string GetActiveFrameId()
		{
			return null;
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x000133EA File Offset: 0x000115EA
		public ProfileFrameInfo GetActiveFrameInfo()
		{
			return null;
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x000133ED File Offset: 0x000115ED
		public List<string> GetAllNameStyles()
		{
			return null;
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x000133F0 File Offset: 0x000115F0
		public string GetActiveNameStyleId()
		{
			return null;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x000133F3 File Offset: 0x000115F3
		public ProfileNameStyleInfo GetActiveNameStyleInfo()
		{
			return null;
		}

		// Token: 0x04002183 RID: 8579
		private IPlayerService _playerService;

		// Token: 0x04002184 RID: 8580
		private FacebookLoginService _facebookLoginService;

		// Token: 0x04002185 RID: 8581
		private Sprite facebookProfilePhoto;
	}
}
