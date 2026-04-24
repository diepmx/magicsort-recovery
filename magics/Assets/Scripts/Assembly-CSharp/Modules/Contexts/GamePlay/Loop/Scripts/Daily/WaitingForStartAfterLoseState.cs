using Modules.Contexts.GamePlay.Loop.Scripts.Regular;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	public class WaitingForStartAfterLoseState : IState<GamePlayStateType>
	{
		public GamePlayStateType StateType => default(GamePlayStateType);

		public void Enter(StateArguments stateArguments)
		{
		}

		public void Exit()
		{
		}
	}
}
