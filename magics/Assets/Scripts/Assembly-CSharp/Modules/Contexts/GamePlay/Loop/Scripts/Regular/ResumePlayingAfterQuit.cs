using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x0200036C RID: 876
	public class ResumePlayingAfterQuit : IState<GamePlayStateType>
	{
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0002842C File Offset: 0x0002662C
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00006C90 File Offset: 0x00004E90
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00006C92 File Offset: 0x00004E92
		public void Exit()
		{
		}
	}
}
