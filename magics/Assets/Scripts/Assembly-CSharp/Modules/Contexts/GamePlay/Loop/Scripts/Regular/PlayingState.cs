using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x0200036A RID: 874
	public class PlayingState : IState<GamePlayStateType>
	{
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x000283FC File Offset: 0x000265FC
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00006C78 File Offset: 0x00004E78
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00006C7A File Offset: 0x00004E7A
		public void Exit()
		{
		}
	}
}
