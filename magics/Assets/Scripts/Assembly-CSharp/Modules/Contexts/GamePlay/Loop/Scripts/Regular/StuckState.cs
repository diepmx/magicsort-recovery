using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x0200036D RID: 877
	public class StuckState : IState<GamePlayStateType>
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00028444 File Offset: 0x00026644
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00006C9C File Offset: 0x00004E9C
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00006C9E File Offset: 0x00004E9E
		public void Exit()
		{
		}
	}
}
