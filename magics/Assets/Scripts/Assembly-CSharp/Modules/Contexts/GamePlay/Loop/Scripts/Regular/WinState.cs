using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000372 RID: 882
	public class WinState : IState<GamePlayStateType>
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x000284A4 File Offset: 0x000266A4
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00006CD4 File Offset: 0x00004ED4
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00006CD6 File Offset: 0x00004ED6
		private void DelayedWin()
		{
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00006CD8 File Offset: 0x00004ED8
		private void SendLevelWinAnalytics()
		{
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00006CDA File Offset: 0x00004EDA
		public void Exit()
		{
		}
	}
}
