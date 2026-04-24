using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Polly.Wrap;

namespace Polly
{
	public abstract class AsyncPolicy : PolicyBase, IAsyncPolicy, IsPolicy
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CExecuteAndCaptureAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<PolicyResult> _003C_003Et__builder;

			public Context context;

			public AsyncPolicy _003C_003E4__this;

			public Func<Context, CancellationToken, Task> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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
		private struct _003CExecuteAndCaptureAsync_003Ed__39<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<PolicyResult<TResult>> _003C_003Et__builder;

			public Context context;

			public AsyncPolicy _003C_003E4__this;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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
		private struct _003CExecuteAsync_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Context context;

			public AsyncPolicy _003C_003E4__this;

			public Func<Context, CancellationToken, Task> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private string _003CpriorPolicyWrapKey_003E5__2;

			private string _003CpriorPolicyKey_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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
		private struct _003CExecuteAsync_003Ed__21<TResult> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public Context context;

			public AsyncPolicy _003C_003E4__this;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private string _003CpriorPolicyWrapKey_003E5__2;

			private string _003CpriorPolicyKey_003E5__3;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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

		public AsyncPolicy WithPolicyKey(string policyKey)
		{
			return null;
		}

		IAsyncPolicy IAsyncPolicy.WithPolicyKey(string policyKey)
		{
			return null;
		}

		internal AsyncPolicy(ExceptionPredicates exceptionPredicates)
			: base((ExceptionPredicates)null)
		{
		}

		protected AsyncPolicy(PolicyBuilder policyBuilder = null)
			: base((ExceptionPredicates)null)
		{
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Task> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, Task> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, Task> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, CancellationToken, Task> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, CancellationToken, Task> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__12))]
		[DebuggerStepThrough]
		public Task ExecuteAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, Task<TResult>> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, Task<TResult>> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__21<>))]
		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Task> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, Task> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, Task> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExecuteAndCaptureAsync_003Ed__30))]
		[DebuggerStepThrough]
		public Task<PolicyResult> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Task<TResult>> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, Task<TResult>> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, Task<TResult>> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		[AsyncStateMachine(typeof(_003CExecuteAndCaptureAsync_003Ed__39<>))]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		protected virtual Task ImplementationAsync(Func<Context, CancellationToken, Task> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		protected abstract Task<TResult> ImplementationAsync<TResult>(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext);

		public AsyncPolicyWrap WrapAsync(IAsyncPolicy innerPolicy)
		{
			return null;
		}

		public AsyncPolicyWrap<TResult> WrapAsync<TResult>(IAsyncPolicy<TResult> innerPolicy)
		{
			return null;
		}
	}
	public abstract class AsyncPolicy<TResult> : PolicyBase<TResult>, IAsyncPolicy<TResult>, IsPolicy
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CExecuteAndCaptureAsync_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<PolicyResult<TResult>> _003C_003Et__builder;

			public Context context;

			public AsyncPolicy<TResult> _003C_003E4__this;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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
		private struct _003CExecuteAsync_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

			public Context context;

			public AsyncPolicy<TResult> _003C_003E4__this;

			public Func<Context, CancellationToken, Task<TResult>> action;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private string _003CpriorPolicyWrapKey_003E5__2;

			private string _003CpriorPolicyKey_003E5__3;

			private ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[DebuggerStepThrough]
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

		public AsyncPolicy<TResult> WithPolicyKey(string policyKey)
		{
			return null;
		}

		IAsyncPolicy<TResult> IAsyncPolicy<TResult>.WithPolicyKey(string policyKey)
		{
			return null;
		}

		protected abstract Task<TResult> ImplementationAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext);

		internal AsyncPolicy(ExceptionPredicates exceptionPredicates, ResultPredicates<TResult> resultPredicates)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		protected AsyncPolicy(PolicyBuilder<TResult> policyBuilder = null)
			: base((ExceptionPredicates)null, (ResultPredicates<TResult>)null)
		{
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Task<TResult>> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, Task<TResult>> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, Task<TResult>> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(AsyncPolicy<>._003CExecuteAsync_003Ed__13))]
		[DebuggerStepThrough]
		public Task<TResult> ExecuteAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Task<TResult>> action)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, Task<TResult>> action, IDictionary<string, object> contextData)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, Task<TResult>> action, Context context)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task<TResult>> action, IDictionary<string, object> contextData, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		[AsyncStateMachine(typeof(AsyncPolicy<>._003CExecuteAndCaptureAsync_003Ed__22))]
		public Task<PolicyResult<TResult>> ExecuteAndCaptureAsync(Func<Context, CancellationToken, Task<TResult>> action, Context context, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		public AsyncPolicyWrap<TResult> WrapAsync(IAsyncPolicy innerPolicy)
		{
			return null;
		}

		public AsyncPolicyWrap<TResult> WrapAsync(IAsyncPolicy<TResult> innerPolicy)
		{
			return null;
		}
	}
}
