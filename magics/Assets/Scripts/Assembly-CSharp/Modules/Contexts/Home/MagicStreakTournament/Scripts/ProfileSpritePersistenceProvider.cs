using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200088A RID: 2186
	public class ProfileSpritePersistenceProvider : IProfileSpriteProvider, IDisposable, ILateInitializable, IFrameUpdate
	{
		// Token: 0x060046CB RID: 18123 RVA: 0x0001723F File Offset: 0x0001543F
		public void Initialize(ProfileSpriteCacheService profileSpriteCacheService, CustomUpdater customUpdater, IPlayerService playerService)
		{
		}

		// Token: 0x060046CC RID: 18124 RVA: 0x00017241 File Offset: 0x00015441
		public bool IsInitialized()
		{
			return false;
		}

		// Token: 0x060046CD RID: 18125 RVA: 0x00017244 File Offset: 0x00015444
		public void TryLoadRequestedSprites(List<ProfileSpriteCacheRequest> profileSpriteCacheRequests)
		{
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x00017246 File Offset: 0x00015446
		public bool CanProvide(ProfileSpriteCacheRequest cacheRequest)
		{
			return false;
		}

		// Token: 0x060046CF RID: 18127 RVA: 0x00017249 File Offset: 0x00015449
		public void Dispose()
		{
		}

		// Token: 0x060046D0 RID: 18128 RVA: 0x0001724B File Offset: 0x0001544B
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x060046D1 RID: 18129 RVA: 0x0001724D File Offset: 0x0001544D
		private void CheckSpriteRequests()
		{
		}

		// Token: 0x060046D2 RID: 18130 RVA: 0x0001724F File Offset: 0x0001544F
		public void AddToCache(ProfileSpriteCacheRequest profileSpriteCacheRequest, byte[] data)
		{
		}

		// Token: 0x060046D3 RID: 18131 RVA: 0x00017251 File Offset: 0x00015451
		public void RemoveFromCache(ProfileSpriteCacheRequest profileSpriteCacheRequests)
		{
		}

		// Token: 0x060046D4 RID: 18132 RVA: 0x00017253 File Offset: 0x00015453
		public void LateInitialize()
		{
		}

		// Token: 0x0400287B RID: 10363
		private ProfileSpritePersistenceService _profileSpritePersistenceService;

		// Token: 0x0400287C RID: 10364
		private readonly List<(Task<(byte[] data, Texture2D texture)> task, ProfileSpriteCacheRequest request)> _loadingProcesses;

		// Token: 0x0400287D RID: 10365
		private ProfileSpriteCacheService _profileSpriteCacheService;

		// Token: 0x0400287E RID: 10366
		private const int MaxLoadingTasks = 3;

		// Token: 0x0400287F RID: 10367
		private int _activeProcessCount;
	}
}
