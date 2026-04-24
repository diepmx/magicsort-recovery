using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200088D RID: 2189
	public class ProfileSpritePersistenceService : IService, IInitializable, IDisposable, IFrameUpdate, ILateInitializable
	{
		// Token: 0x060046DF RID: 18143 RVA: 0x00017280 File Offset: 0x00015480
		public ProfileSpritePersistenceService(CustomUpdater customUpdater, IPlayerService playerService)
		{
		}

		// Token: 0x060046E0 RID: 18144 RVA: 0x00017288 File Offset: 0x00015488
		public void Initialize()
		{
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x0001728A File Offset: 0x0001548A
		public void LateInitialize()
		{
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x0001728C File Offset: 0x0001548C
		private Task InitializeInternal()
		{
			return null;
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x0001728F File Offset: 0x0001548F
		private void InitializeFileSystem()
		{
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x00017291 File Offset: 0x00015491
		private bool IsFileSystemInitialized()
		{
			return false;
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x00017294 File Offset: 0x00015494
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x00017296 File Offset: 0x00015496
		private Task TrySaveCatalog(bool force = false)
		{
			return null;
		}

		// Token: 0x060046E7 RID: 18151 RVA: 0x00017299 File Offset: 0x00015499
		private void RequestSaveCatalog()
		{
		}

		// Token: 0x060046E8 RID: 18152 RVA: 0x0001729B File Offset: 0x0001549B
		private void LoadCatalog()
		{
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x0001729D File Offset: 0x0001549D
		private void DeleteItemsFromCatalog(List<ProfileSpritePersistenceCatalogItem> items)
		{
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x0001729F File Offset: 0x0001549F
		public void Dispose()
		{
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x000172A1 File Offset: 0x000154A1
		public bool IsCacheExists(ProfileSpriteCacheRequest profileSpriteCacheRequest)
		{
			return false;
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x000172A4 File Offset: 0x000154A4
		public Task<ValueTuple<byte[], Texture2D>> GetImageAsync(ProfileSpriteCacheRequest profileSpriteCacheRequest)
		{
			return null;
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x000172A7 File Offset: 0x000154A7
		private Texture2D LoadImage(byte[] data)
		{
			return null;
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x000172AA File Offset: 0x000154AA
		public void Add(ProfileSpriteCacheRequest profileSpriteCacheRequest, byte[] data)
		{
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x000172AC File Offset: 0x000154AC
		public void Remove(ProfileSpriteCacheRequest request)
		{
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x000172AE File Offset: 0x000154AE
		private Task<bool> SaveCatalog()
		{
			return null;
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x000172B1 File Offset: 0x000154B1
		private bool WriteFile(string tempPath, string filePath, byte[] data)
		{
			return false;
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x000172B4 File Offset: 0x000154B4
		private bool WriteFile(string tempPath, string filePath, string[] data)
		{
			return false;
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x000172B7 File Offset: 0x000154B7
		private Task DeleteFiles(IEnumerable<string> expiredCacheFiles)
		{
			return null;
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x000172BA File Offset: 0x000154BA
		private ProfileSpritePersistenceCatalogItem GetProfileSpritePersistenceCatalogItemFromLineText(string line)
		{
			return null;
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x000172BD File Offset: 0x000154BD
		private string GetCacheFolderPath()
		{
			return null;
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x000172C0 File Offset: 0x000154C0
		private string GetCacheFilePathFromUrl(string fileName)
		{
			return null;
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x000172C3 File Offset: 0x000154C3
		private string GetCacheFileTempPathFromUrl(string fileName)
		{
			return null;
		}

		// Token: 0x060046F8 RID: 18168 RVA: 0x000172C6 File Offset: 0x000154C6
		private string GetTempPathDirectory()
		{
			return null;
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x000172C9 File Offset: 0x000154C9
		private static void CreateDirectoryIfNotExists(string filePath)
		{
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x000172CB File Offset: 0x000154CB
		private string GetCatalogFilePath()
		{
			return null;
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x000172CE File Offset: 0x000154CE
		private int GetCacheExpirationSessionCount()
		{
			return 0;
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x000172D1 File Offset: 0x000154D1
		public bool IsInitialized()
		{
			return false;
		}

		// Token: 0x04002883 RID: 10371
		private ProfileSpritePersistenceCatalog _catalogCache;

		// Token: 0x04002884 RID: 10372
		private readonly CustomUpdater _customUpdater;

		// Token: 0x04002885 RID: 10373
		private const int CacheExpirationSessionCount = 5;

		// Token: 0x04002886 RID: 10374
		private const int CatalogSaveIntervalSeconds = 3;

		// Token: 0x04002887 RID: 10375
		private const string CacheFolder = "ProfileSpriteCache";

		// Token: 0x04002888 RID: 10376
		private string _cacheFolderPath;

		// Token: 0x04002889 RID: 10377
		private string _catalogFilePath;

		// Token: 0x0400288A RID: 10378
		private string _temporaryCacheFilePath;

		// Token: 0x0400288B RID: 10379
		private string _applicationTempPath;

		// Token: 0x0400288C RID: 10380
		private int _activeSessionCount;

		// Token: 0x0400288D RID: 10381
		private int _catalogSaveRequestCount;

		// Token: 0x0400288E RID: 10382
		private DateTime _catalogSaveCooldownEndTime;

		// Token: 0x0400288F RID: 10383
		private bool _isCachePathInitialized;

		// Token: 0x04002890 RID: 10384
		private bool _isCatalogReady;

		// Token: 0x04002891 RID: 10385
		private bool _isCatalogFilePathInitialized;

		// Token: 0x04002892 RID: 10386
		private bool _isCatalogSaving;

		// Token: 0x04002893 RID: 10387
		private bool _isTemporaryPathInitialized;

		// Token: 0x04002894 RID: 10388
		private bool _isInitializationComplete;

		// Token: 0x04002895 RID: 10389
		private IPlayerService _playerService;
	}
}
