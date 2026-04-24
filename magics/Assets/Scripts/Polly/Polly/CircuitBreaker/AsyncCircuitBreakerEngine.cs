using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.CircuitBreaker
{
	internal class AsyncCircuitBreakerEngine
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__0<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public ICircuitController<TResult> breakerController;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public Context context;

			public bool continueOnCapturedContext;

			public ResultPredicates<TResult> shouldHandleResultPredicates;

			public ExceptionPredicates shouldHandleExceptionPredicates;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__0<>))]
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, ExceptionPredicates shouldHandleExceptionPredicates, ResultPredicates<TResult> shouldHandleResultPredicates, ICircuitController<TResult> breakerController)
		{
			return null;
		}
	}
}
