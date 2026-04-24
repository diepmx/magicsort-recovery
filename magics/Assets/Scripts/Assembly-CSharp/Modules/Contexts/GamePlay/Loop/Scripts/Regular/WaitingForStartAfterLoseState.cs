using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000371 RID: 881
	public class WaitingForStartAfterLoseState : IState<GamePlayStateType>
	{
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0002848C File Offset: 0x0002668C
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x00006CC8 File Offset: 0x00004EC8
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00006CCA File Offset: 0x00004ECA
		public void Exit()
		{
		}
	}
}
