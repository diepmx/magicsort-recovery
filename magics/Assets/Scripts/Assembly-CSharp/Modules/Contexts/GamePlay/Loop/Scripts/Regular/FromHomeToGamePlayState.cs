using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000369 RID: 873
	public class FromHomeToGamePlayState : IState<GamePlayStateType>
	{
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x000283E4 File Offset: 0x000265E4
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00006C6C File Offset: 0x00004E6C
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00006C6E File Offset: 0x00004E6E
		public void Exit()
		{
		}
	}
}
