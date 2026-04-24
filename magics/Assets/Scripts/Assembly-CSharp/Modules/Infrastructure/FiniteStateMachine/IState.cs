using System;

namespace Modules.Infrastructure.FiniteStateMachine
{
	// Token: 0x02000121 RID: 289
	public interface IState<T>
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000772 RID: 1906
		T StateType { get; }

		// Token: 0x06000773 RID: 1907
		void Enter(StateArguments stateArguments);

		// Token: 0x06000774 RID: 1908
		void Exit();
	}
}
