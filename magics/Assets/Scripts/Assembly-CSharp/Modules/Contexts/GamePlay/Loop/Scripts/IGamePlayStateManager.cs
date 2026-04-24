using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000350 RID: 848
	public interface IGamePlayStateManager : IInitializable
	{
		// Token: 0x060011EF RID: 4591
		void FromHomeToGamePlay();

		// Token: 0x060011F0 RID: 4592
		void Playing();

		// Token: 0x060011F1 RID: 4593
		void QuitPressedState();

		// Token: 0x060011F2 RID: 4594
		void ResumePlayingAfterQuit();

		// Token: 0x060011F3 RID: 4595
		void Stuck(StuckType stuckType);

		// Token: 0x060011F4 RID: 4596
		void PlayOn(List<PlayOnBehaviourType> behaviours);

		// Token: 0x060011F5 RID: 4597
		void Lose();

		// Token: 0x060011F6 RID: 4598
		void WaitingForStartAfterLoseState();

		// Token: 0x060011F7 RID: 4599
		void Win();

		// Token: 0x060011F8 RID: 4600
		void GamePlaySceneToHomeSceneState();

		// Token: 0x060011F9 RID: 4601
		void Quit();

		// Token: 0x060011FA RID: 4602
		void WaitingForStartAfterQuitState();
	}
}
