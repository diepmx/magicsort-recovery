using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Wrap
{
	internal static class AsyncPolicyWrapEngine
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__0<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public IAsyncPolicy<TResult> innerPolicy;

			public Func<Context, CancellationToken, Task<TResult>> func;

			public bool continueOnCapturedContext;

			public IAsyncPolicy<TResult> outerPolicy;

			public Context context;

			public CancellationToken cancellationToken;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__1<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public IAsyncPolicy innerPolicy;

			public Func<Context, CancellationToken, Task<TResult>> func;

			public bool continueOnCapturedContext;

			public IAsyncPolicy<TResult> outerPolicy;

			public Context context;

			public CancellationToken cancellationToken;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__2<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public IAsyncPolicy<TResult> innerPolicy;

			public Func<Context, CancellationToken, Task<TResult>> func;

			public bool continueOnCapturedContext;

			public IAsyncPolicy outerPolicy;

			public Context context;

			public CancellationToken cancellationToken;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__3<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public IAsyncPolicy innerPolicy;

			public Func<Context, CancellationToken, Task<TResult>> func;

			public bool continueOnCapturedContext;

			public IAsyncPolicy outerPolicy;

			public Context context;

			public CancellationToken cancellationToken;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CImplementationAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public IAsyncPolicy innerPolicy;

			public Func<Context, CancellationToken, Task> action;

			public bool continueOnCapturedContext;

			public IAsyncPolicy outerPolicy;

			public Context context;

			public CancellationToken cancellationToken;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> func, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, IAsyncPolicy<TResult> outerPolicy, IAsyncPolicy<TResult> innerPolicy)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__1<>))]
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> func, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, IAsyncPolicy<TResult> outerPolicy, IAsyncPolicy innerPolicy)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__2<>))]
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> func, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, IAsyncPolicy outerPolicy, IAsyncPolicy<TResult> innerPolicy)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__3<>))]
		internal static Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> func, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, IAsyncPolicy outerPolicy, IAsyncPolicy innerPolicy)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CImplementationAsync_003Ed__4))]
		internal static Task ImplementationAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext, IAsyncPolicy outerPolicy, IAsyncPolicy innerPolicy)
		{
			return null;
		}
	}
}
