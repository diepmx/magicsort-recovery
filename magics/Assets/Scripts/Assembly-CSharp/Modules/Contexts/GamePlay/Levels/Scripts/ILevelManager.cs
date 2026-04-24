using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts
{
	// Token: 0x0200038D RID: 909
	public interface ILevelManager : IService, IInitializable, IDisposable
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600139B RID: 5019
		LevelState LevelState { get; }

		// Token: 0x0600139C RID: 5020
		void StartLevel();

		// Token: 0x0600139D RID: 5021
		void PauseLevel();

		// Token: 0x0600139E RID: 5022
		void ResumeLevel();

		// Token: 0x0600139F RID: 5023
		void StuckLevel(StuckType stuckType);

		// Token: 0x060013A0 RID: 5024
		void PlayOnLevel(List<PlayOnBehaviourType> behaviours);

		// Token: 0x060013A1 RID: 5025
		void LoseLevel();

		// Token: 0x060013A2 RID: 5026
		void QuitLevel();

		// Token: 0x060013A3 RID: 5027
		void WinLevel();

		// Token: 0x060013A4 RID: 5028
		void EndLevel();

		// Token: 0x060013A5 RID: 5029
		ALevel GetLevel();

		// Token: 0x060013A6 RID: 5030
		void TryIntroduceNewBlocker();

		// Token: 0x060013A7 RID: 5031
		bool HasNewBlockerToIntroduce();
	}
}
