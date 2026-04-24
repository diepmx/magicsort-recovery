using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Contexts.Application.GrandConfig.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.Daily.Scripts;
using Modules.Contexts.Home.Snitch.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003B0 RID: 944
	public class LevelModelService : ILevelModelService, IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0000756E File Offset: 0x0000576E
		private GrandRemoteRegularLevelsConfigs FallBackRegularLevelsConfigs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x00007571 File Offset: 0x00005771
		private GrandRemoteDailyLevelsConfig FallBackDailyLevelsConfigs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00007574 File Offset: 0x00005774
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0000757C File Offset: 0x0000577C
		public int ForceSeedIndex { get; set; }

		// Token: 0x060014C6 RID: 5318 RVA: 0x00007585 File Offset: 0x00005785
		public LevelModelService(RemoteConfigs remoteConfigs, IPlayerService playerService, LevelModelPersistenceService levelModelPersistenceService, GrandConfigPersistenceService grandConfigPersistenceService, SnitchService snitchService)
		{
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0000758D File Offset: 0x0000578D
		public void Initialize()
		{
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0000758F File Offset: 0x0000578F
		public LevelAndLevelConfigModel GetRegularLevelAndLevelConfigModel(int level)
		{
			return null;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00007592 File Offset: 0x00005792
		private LevelAndLevelConfigModel GetEditorLevelAndLevelConfigModel()
		{
			return null;
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00007595 File Offset: 0x00005795
		public LevelConfigModel GetLevelConfigModel(int level)
		{
			return null;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00007598 File Offset: 0x00005798
		private LevelConfigModel GetLevelConfigModelWhenCheatNotEnabled(int level)
		{
			return null;
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0000759B File Offset: 0x0000579B
		private LevelConfigModel GetTutorialLevelConfigModel(int level)
		{
			return null;
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0000759E File Offset: 0x0000579E
		private LevelConfigModel GetRegularLevelConfigModel(int level)
		{
			return null;
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x000075A1 File Offset: 0x000057A1
		private LevelAndLevelConfigModel GetLevelAndLevelConfigModelWhenCheatNotEnabled(int level)
		{
			return null;
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x000075A4 File Offset: 0x000057A4
		private LevelAndLevelConfigModel GetTutorialLevelAndLevelConfigModel(int level)
		{
			return null;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x000075A7 File Offset: 0x000057A7
		private LevelAndLevelConfigModel GetRegularLevelAndLevelConfigModelInternal(int level)
		{
			return null;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000075AA File Offset: 0x000057AA
		private bool TryGetCachedSeed(int level, out string seed)
		{
			seed = null;
			return false;
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x000075B0 File Offset: 0x000057B0
		private string GetSeedIdFromConfig(LevelConfigModel levelConfigModel)
		{
			return null;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x000075B3 File Offset: 0x000057B3
		private string GetSeedIdFromConfig(List<string> dlbSeeds, List<string> seeds, int dlbCap, string slSeed)
		{
			return null;
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x000075B6 File Offset: 0x000057B6
		private LevelConfigModel GetLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x000075B9 File Offset: 0x000057B9
		private LevelConfigModel GetRegularLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000075BC File Offset: 0x000057BC
		private LevelConfigModel GetLoopLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000075BF File Offset: 0x000057BF
		private bool TryGetLevelModelBySeedFromPersistentPath(string seed, out LevelModel levelModel)
		{
			levelModel = null;
			return false;
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x000075C5 File Offset: 0x000057C5
		private LevelModel GetLevelModelBySeedFromResources(string seed)
		{
			return null;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0002869C File Offset: 0x0002689C
		public LevelDifficultyType GetLevelDifficulty(int level)
		{
			return LevelDifficultyType.Regular;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000075C8 File Offset: 0x000057C8
		public LevelAndLevelConfigModel GetDailyTutorialLevelAndLevelConfigModel(DailyLevelInfo dailyLevelInfo)
		{
			return null;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x000075CB File Offset: 0x000057CB
		public LevelAndLevelConfigModel GetDailyLevelAndLevelConfigModel(DailyLevelInfo dailyLevelInfo)
		{
			return null;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x000075CE File Offset: 0x000057CE
		[CanBeNull]
		private DailyLevelConfigModel GetDailyLevelConfigModel(GrandRemoteDailyLevelsConfig configModels, DateTime dateTime, bool shouldFallback = false)
		{
			return null;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x000075D1 File Offset: 0x000057D1
		private string GetDailySeedIdFromConfig(DailyLevelConfigModel dailyLevelConfigModel)
		{
			return null;
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000075D4 File Offset: 0x000057D4
		public void Dispose()
		{
		}

		// Token: 0x04000B23 RID: 2851
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04000B24 RID: 2852
		private IPlayerService _playerService;

		// Token: 0x04000B25 RID: 2853
		private LevelModelPersistenceService _levelModelPersistenceService;

		// Token: 0x04000B26 RID: 2854
		private GrandConfigPersistenceService _grandConfigPersistenceService;

		// Token: 0x04000B27 RID: 2855
		private SnitchService _snitchService;
	}
}
