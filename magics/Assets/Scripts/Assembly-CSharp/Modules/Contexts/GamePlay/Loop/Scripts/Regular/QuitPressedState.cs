using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x0200036B RID: 875
	public class QuitPressedState : IState<GamePlayStateType>
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x00028414 File Offset: 0x00026614
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00006C84 File Offset: 0x00004E84
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00006C86 File Offset: 0x00004E86
		public void Exit()
		{
		}
	}
}
