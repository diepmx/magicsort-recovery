using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI;
using Modules.Contexts.Home.Profile.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000887 RID: 2183
	public class ProfileSpriteCacheService : IService, IInitializable, IDisposable, IFrameUpdate, ILateInitializable
	{
		// Token: 0x060046B4 RID: 18100 RVA: 0x000171FF File Offset: 0x000153FF
		public ProfileSpriteCacheService(ProfileSpriteService profileSpriteService, CustomUpdater customUpdater, HttpProxy httpProxy, IPlayerService playerService)
		{
		}

		// Token: 0x060046B5 RID: 18101 RVA: 0x00017207 File Offset: 0x00015407
		public void Initialize()
		{
		}

		// Token: 0x060046B6 RID: 18102 RVA: 0x00017209 File Offset: 0x00015409
		public void LateInitialize()
		{
		}

		// Token: 0x060046B7 RID: 18103 RVA: 0x0001720B File Offset: 0x0001540B
		public void Dispose()
		{
		}

		// Token: 0x060046B8 RID: 18104 RVA: 0x0001720D File Offset: 0x0001540D
		public void RequestCacheSprite(string imageId, string imageUrl, string publicId)
		{
		}

		// Token: 0x060046B9 RID: 18105 RVA: 0x0001720F File Offset: 0x0001540F
		public void RequestCacheSprites(List<WeeklyLeaderBoardPlayer> players)
		{
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x00017211 File Offset: 0x00015411
		public void RequestCacheSprites(List<PermanentLeaderboardPlayerViewModel> players)
		{
		}

		// Token: 0x060046BB RID: 18107 RVA: 0x00017213 File Offset: 0x00015413
		private void RequestCacheSpriteInternal(ProfileSpriteCacheRequest profileSpriteCacheRequest)
		{
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x00017215 File Offset: 0x00015415
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x060046BD RID: 18109 RVA: 0x00017217 File Offset: 0x00015417
		private void CheckProfileSpriteCacheRequests()
		{
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x00017219 File Offset: 0x00015419
		private void AssignProviderTypeTo(ProfileSpriteCacheRequest cacheRequest)
		{
		}

		// Token: 0x060046BF RID: 18111 RVA: 0x0001721B File Offset: 0x0001541B
		public void OnProfileSpriteLoadSuccess(ProfileSpriteCacheRequest profileSpriteCacheRequest, Texture2D texture, byte[] data)
		{
		}

		// Token: 0x060046C0 RID: 18112 RVA: 0x0001721D File Offset: 0x0001541D
		public void OnProfileSpriteLoadFail(ProfileSpriteCacheRequest profileSpriteCacheRequest)
		{
		}

		// Token: 0x060046C1 RID: 18113 RVA: 0x0001721F File Offset: 0x0001541F
		public Sprite GetSprite(string profileId, string pictureId)
		{
			return null;
		}

		// Token: 0x04002864 RID: 10340
		private Dictionary<string, Sprite> _profileSpriteDictionary;

		// Token: 0x04002865 RID: 10341
		private ProfileSpriteService _profileSpriteService;

		// Token: 0x04002866 RID: 10342
		private CustomUpdater _customUpdater;

		// Token: 0x04002867 RID: 10343
		private List<ProfileSpriteCacheRequest> _profileSpriteCacheRequests;

		// Token: 0x04002868 RID: 10344
		private List<ProfileSpriteCacheRequest> _retryProfileSpriteCacheRequests;

		// Token: 0x04002869 RID: 10345
		private HashSet<string> _profileSpriteCacheRequestsPublicIds;

		// Token: 0x0400286A RID: 10346
		private ProfileSpriteHttpProvider _profileSpriteHttpProvider;

		// Token: 0x0400286B RID: 10347
		private ProfileSpritePersistenceProvider _profileSpritePersistenceProvider;

		// Token: 0x0400286C RID: 10348
		private bool _isTryingLoadSprites;

		// Token: 0x0400286D RID: 10349
		private bool _isRequestListChanged;

		// Token: 0x0400286E RID: 10350
		private readonly HttpProxy _httpProxy;

		// Token: 0x0400286F RID: 10351
		private IPlayerService _playerService;
	}
}
