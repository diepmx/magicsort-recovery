using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.Network.Http;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000889 RID: 2185
	public class ProfileSpriteHttpProvider : IProfileSpriteProvider, IDisposable
	{
		// Token: 0x060046C2 RID: 18114 RVA: 0x00017222 File Offset: 0x00015422
		public ProfileSpriteHttpProvider(HttpProxy httpProxy)
		{
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x0001722A File Offset: 0x0001542A
		public void Initialize(ProfileSpriteCacheService profileSpriteCacheService, CustomUpdater customUpdater, IPlayerService playerService)
		{
		}

		// Token: 0x060046C4 RID: 18116 RVA: 0x0001722C File Offset: 0x0001542C
		public bool IsInitialized()
		{
			return false;
		}

		// Token: 0x060046C5 RID: 18117 RVA: 0x0001722F File Offset: 0x0001542F
		public void TryLoadRequestedSprites(List<ProfileSpriteCacheRequest> profileSpriteCacheRequests)
		{
		}

		// Token: 0x060046C6 RID: 18118 RVA: 0x00017231 File Offset: 0x00015431
		private Task LoadSpritesAsync(ProfileSpriteCacheRequest profileSpriteCacheRequest)
		{
			return null;
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x00017234 File Offset: 0x00015434
		private Texture2D LoadImage(byte[] data)
		{
			return null;
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x00017237 File Offset: 0x00015437
		public bool CanProvide(ProfileSpriteCacheRequest cacheRequest)
		{
			return false;
		}

		// Token: 0x060046C9 RID: 18121 RVA: 0x0001723A File Offset: 0x0001543A
		private Task<byte[]> LoadImageDataHttpAsync(string url)
		{
			return null;
		}

		// Token: 0x060046CA RID: 18122 RVA: 0x0001723D File Offset: 0x0001543D
		public void Dispose()
		{
		}

		// Token: 0x04002873 RID: 10355
		private float _coolDownDurationBetweenDownloadAsSeconds;

		// Token: 0x04002874 RID: 10356
		private float _coolDownDurationAsSeconds;

		// Token: 0x04002875 RID: 10357
		private float _maxCoolDownDurationAsSeconds;

		// Token: 0x04002876 RID: 10358
		private DateTime _coolDownEndTime;

		// Token: 0x04002877 RID: 10359
		private bool _isAnyRequestFailed;

		// Token: 0x04002878 RID: 10360
		private readonly HttpProxy _httpProxy;

		// Token: 0x04002879 RID: 10361
		private CancellationTokenSource _cancellationTokenSource;

		// Token: 0x0400287A RID: 10362
		private ProfileSpriteCacheService _profileSpriteCacheService;
	}
}
