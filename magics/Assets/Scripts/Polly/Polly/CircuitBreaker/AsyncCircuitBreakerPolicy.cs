using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Polly.Utilities;

namespace Polly.CircuitBreaker
{
	public class AsyncCircuitBreakerPolicy : AsyncPolicy, ICircuitBreakerPolicy, IsPolicy
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass8_0<TResult>
		{
			[StructLayout((LayoutKind)3)]
			private struct _003C_003CImplementationAsync_003Eb__0_003Ed : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder<EmptyStruct> _003C_003Et__builder;

				public _003C_003Ec__DisplayClass8_0<TResult> _003C_003E4__this;

				public Context ctx;

				public CancellationToken ct;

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

			public Func<Context, CancellationToken, Task<TResult>> action;

			public bool continueOnCapturedContext;

			public TResult result;

			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_0<>._003C_003CImplementationAsync_003Eb__0_003Ed))]
			internal Task<EmptyStruct> _003CImplementationAsync_003Eb__0(Context ctx, CancellationToken ct)
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__8<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public bool continueOnCapturedContext;

			public Context context;

			public CancellationToken cancellationToken;

			public AsyncCircuitBreakerPolicy _003C_003E4__this;

			private _003C_003Ec__DisplayClass8_0<TResult> _003C_003E8__1;

			private ConfiguredTaskAwaitable<EmptyStruct>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		internal readonly ICircuitController<EmptyStruct> _breakerController;

		public CircuitState CircuitState => default(CircuitState);

		public Exception LastException => null;

		internal AsyncCircuitBreakerPolicy(PolicyBuilder policyBuilder, ICircuitController<EmptyStruct> breakerController)
			: base((ExceptionPredicates)null)
		{
		}

		public void Isolate()
		{
		}

		public void Reset()
		{
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__8<>))]
		protected override Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
	public class AsyncCircuitBreakerPolicy<TResult> : AsyncPolicy<TResult>, ICircuitBreakerPolicy<TResult>, ICircuitBreakerPolicy, IsPolicy
	{
		internal readonly ICircuitController<TResult> _breakerController;

		public CircuitState CircuitState => default(CircuitState);

		public Exception LastException => null;

		public TResult LastHandledResult => default(TResult);

		internal AsyncCircuitBreakerPolicy(PolicyBuilder<TResult> policyBuilder, ICircuitController<TResult> breakerController)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		public void Isolate()
		{
		}

		public void Reset()
		{
		}

		[DebuggerStepThrough]
		protected override Task<TResult> ImplementationAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
}
