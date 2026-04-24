using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000368 RID: 872
	public class RegularGamePlayStateManager : IGamePlayStateManager, IInitializable
	{
		// Token: 0x060012CC RID: 4812 RVA: 0x00006C4A File Offset: 0x00004E4A
		public void Initialize()
		{
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00006C4C File Offset: 0x00004E4C
		public void FromHomeToGamePlay()
		{
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00006C4E File Offset: 0x00004E4E
		public void Playing()
		{
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00006C50 File Offset: 0x00004E50
		public void QuitPressedState()
		{
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00006C52 File Offset: 0x00004E52
		public void ResumePlayingAfterQuit()
		{
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00006C54 File Offset: 0x00004E54
		public void Stuck(StuckType stuckType)
		{
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00006C56 File Offset: 0x00004E56
		public void PlayOn(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00006C58 File Offset: 0x00004E58
		public void Lose()
		{
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00006C5A File Offset: 0x00004E5A
		public void WaitingForStartAfterLoseState()
		{
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00006C5C File Offset: 0x00004E5C
		public void Win()
		{
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00006C5E File Offset: 0x00004E5E
		public void GamePlaySceneToHomeSceneState()
		{
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00006C60 File Offset: 0x00004E60
		public void Quit()
		{
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00006C62 File Offset: 0x00004E62
		public void WaitingForStartAfterQuitState()
		{
		}

		// Token: 0x04000A42 RID: 2626
		private StateMachine<GamePlayStateType> _stateMachine;
	}
}
