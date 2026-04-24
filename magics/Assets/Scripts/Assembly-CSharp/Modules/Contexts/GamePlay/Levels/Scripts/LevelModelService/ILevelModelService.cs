using System;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.Daily.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x0200039E RID: 926
	public interface ILevelModelService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06001445 RID: 5189
		LevelAndLevelConfigModel GetRegularLevelAndLevelConfigModel(int level);

		// Token: 0x06001446 RID: 5190
		LevelAndLevelConfigModel GetDailyLevelAndLevelConfigModel(DailyLevelInfo dailyLevelInfo);

		// Token: 0x06001447 RID: 5191
		LevelAndLevelConfigModel GetDailyTutorialLevelAndLevelConfigModel(DailyLevelInfo dailyLevelInfo);

		// Token: 0x06001448 RID: 5192
		LevelConfigModel GetLevelConfigModel(int level);

		// Token: 0x06001449 RID: 5193
		LevelDifficultyType GetLevelDifficulty(int level);
	}
}
