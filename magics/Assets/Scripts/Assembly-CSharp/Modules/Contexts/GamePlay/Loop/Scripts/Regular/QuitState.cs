using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000374 RID: 884
	public class QuitState : IState<GamePlayStateType>
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x000284D4 File Offset: 0x000266D4
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00006CF0 File Offset: 0x00004EF0
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00006CF2 File Offset: 0x00004EF2
		public void Exit()
		{
		}
	}
}
