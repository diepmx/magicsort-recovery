using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Timeout
{
	internal static class AsyncTimeoutEngine
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__0<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public Func<Context, TimeSpan> timeoutProvider;

			public Context context;

			public TimeoutStrategy timeoutStrategy;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public bool continueOnCapturedContext;

			public Func<Context, TimeSpan, Task, Exception, Task> onTimeoutAsync;

			private TimeSpan _003Ctimeout_003E5__2;

			private CancellationTokenSource _003CtimeoutCancellationTokenSource_003E5__3;

			private CancellationTokenSource _003CcombinedTokenSource_003E5__4;

			private Task<TResult> _003CactionTask_003E5__5;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<Task<TResult>>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private Exception _003Cex_003E5__6;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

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
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, Func<Context, TimeSpan> timeoutProvider, TimeoutStrategy timeoutStrategy, Func<Context, TimeSpan, Task, Exception, Task> onTimeoutAsync, bool continueOnCapturedContext)
		{
			return null;
		}

		private static Task<TResult> AsTask<TResult>(this CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
