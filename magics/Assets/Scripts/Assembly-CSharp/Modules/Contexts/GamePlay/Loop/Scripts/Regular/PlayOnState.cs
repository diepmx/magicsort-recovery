using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x0200036F RID: 879
	public class PlayOnState : IState<GamePlayStateType>
	{
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0002845C File Offset: 0x0002665C
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00006CB0 File Offset: 0x00004EB0
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x00006CB2 File Offset: 0x00004EB2
		public void Exit()
		{
		}
	}
}
