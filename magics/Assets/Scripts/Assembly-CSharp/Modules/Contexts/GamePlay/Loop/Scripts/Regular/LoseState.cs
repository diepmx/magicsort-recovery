using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000370 RID: 880
	public class LoseState : IState<GamePlayStateType>
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00028474 File Offset: 0x00026674
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00006CBC File Offset: 0x00004EBC
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00006CBE File Offset: 0x00004EBE
		public void Exit()
		{
		}
	}
}
