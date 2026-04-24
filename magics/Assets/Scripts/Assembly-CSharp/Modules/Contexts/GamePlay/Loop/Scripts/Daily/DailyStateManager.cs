using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.Loop.Scripts.Regular;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000378 RID: 888
	public class DailyStateManager : IGamePlayStateManager, IInitializable
	{
		// Token: 0x06001314 RID: 4884 RVA: 0x00006D23 File Offset: 0x00004F23
		public void Initialize()
		{
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00006D25 File Offset: 0x00004F25
		public void FromHomeToGamePlay()
		{
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00006D27 File Offset: 0x00004F27
		public void Playing()
		{
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00006D29 File Offset: 0x00004F29
		public void QuitPressedState()
		{
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00006D2B File Offset: 0x00004F2B
		public void ResumePlayingAfterQuit()
		{
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00006D2D File Offset: 0x00004F2D
		public void Stuck(StuckType stuckType)
		{
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00006D2F File Offset: 0x00004F2F
		public void PlayOn(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00006D31 File Offset: 0x00004F31
		public void Lose()
		{
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00006D33 File Offset: 0x00004F33
		public void WaitingForStartAfterLoseState()
		{
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00006D35 File Offset: 0x00004F35
		public void Win()
		{
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00006D37 File Offset: 0x00004F37
		public void GamePlaySceneToHomeSceneState()
		{
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00006D39 File Offset: 0x00004F39
		public void Quit()
		{
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x00006D3B File Offset: 0x00004F3B
		public void WaitingForStartAfterQuitState()
		{
		}

		// Token: 0x04000A4F RID: 2639
		private StateMachine<GamePlayStateType> _stateMachine;
	}
}
