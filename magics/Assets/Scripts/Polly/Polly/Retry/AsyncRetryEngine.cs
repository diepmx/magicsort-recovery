using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Retry
{
	internal static class AsyncRetryEngine
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__0<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public IEnumerable<TimeSpan> sleepDurationsEnumerable;

			public CancellationToken cancellationToken;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public Context context;

			public bool continueOnCapturedContext;

			public ResultPredicates<TResult> shouldRetryResultPredicates;

			public int permittedRetryCount;

			public ExceptionPredicates shouldRetryExceptionPredicates;

			public Func<int, DelegateResult<TResult>, Context, TimeSpan> sleepDurationProvider;

			public Func<DelegateResult<TResult>, TimeSpan, int, Context, Task> onRetryAsync;

			private int _003CtryCount_003E5__2;

			private IEnumerator<TimeSpan> _003CsleepDurationsEnumerator_003E5__3;

			private TimeSpan _003CwaitDuration_003E5__4;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, ExceptionPredicates shouldRetryExceptionPredicates, ResultPredicates<TResult> shouldRetryResultPredicates, Func<DelegateResult<TResult>, TimeSpan, int, Context, Task> onRetryAsync, int permittedRetryCount = int.MaxValue, IEnumerable<TimeSpan> sleepDurationsEnumerable = null, Func<int, DelegateResult<TResult>, Context, TimeSpan> sleepDurationProvider = null, bool continueOnCapturedContext = false)
		{
			return null;
		}
	}
}
