using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000375 RID: 885
	public class WaitingForStartAfterQuitState : IState<GamePlayStateType>
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x000284EC File Offset: 0x000266EC
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00006CFC File Offset: 0x00004EFC
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00006CFE File Offset: 0x00004EFE
		public void Exit()
		{
		}
	}
}
