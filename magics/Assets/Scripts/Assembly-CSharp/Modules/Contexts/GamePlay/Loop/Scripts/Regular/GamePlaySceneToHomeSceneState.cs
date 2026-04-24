using System;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000373 RID: 883
	public class GamePlaySceneToHomeSceneState : IState<GamePlayStateType>
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x000284BC File Offset: 0x000266BC
		public GamePlayStateType StateType
		{
			get
			{
				return GamePlayStateType.None;
			}
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00006CE4 File Offset: 0x00004EE4
		public void Enter(StateArguments stateArguments)
		{
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00006CE6 File Offset: 0x00004EE6
		public void Exit()
		{
		}
	}
}
