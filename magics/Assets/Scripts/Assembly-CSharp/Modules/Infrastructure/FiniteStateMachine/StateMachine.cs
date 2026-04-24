using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.FiniteStateMachine
{
	// Token: 0x02000123 RID: 291
	public class StateMachine<T>
	{
		// Token: 0x06000777 RID: 1911 RVA: 0x00003BE4 File Offset: 0x00001DE4
		public IState<T> GetState()
		{
			return null;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00003BE7 File Offset: 0x00001DE7
		public void AddState(IState<T> state)
		{
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00003BE9 File Offset: 0x00001DE9
		public void ChangeState(T stateType, StateArguments stateArguments = null)
		{
		}

		// Token: 0x04000416 RID: 1046
		private readonly Dictionary<T, IState<T>> _states;

		// Token: 0x04000417 RID: 1047
		private IState<T> _currentState;

		// Token: 0x04000418 RID: 1048
		private Queue<IState<T>> _queue;

		// Token: 0x04000419 RID: 1049
		private bool _isChangingState;
	}
}
