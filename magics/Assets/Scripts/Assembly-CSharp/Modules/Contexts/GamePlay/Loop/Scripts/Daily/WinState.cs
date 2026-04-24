using Modules.Contexts.GamePlay.Loop.Scripts.Regular;
using Modules.Infrastructure.FiniteStateMachine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	public class WinState : IState<GamePlayStateType>
	{
		public GamePlayStateType StateType => default(GamePlayStateType);

		public void Enter(StateArguments stateArguments)
		{
		}

		private void DelayedWin()
		{
		}

		public void Exit()
		{
		}
	}
}
