using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Caching
{
	public class AsyncSerializingCacheProvider<TSerialized> : IAsyncCacheProvider
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPutAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AsyncSerializingCacheProvider<TSerialized> _003C_003E4__this;

			public string key;

			public object value;

			public Ttl ttl;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<(bool, object)> _003C_003Et__builder;

			public AsyncSerializingCacheProvider<TSerialized> _003C_003E4__this;

			public string key;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable<(bool, TSerialized)>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IAsyncCacheProvider<TSerialized> _wrappedCacheProvider;

		private readonly ICacheItemSerializer<object, TSerialized> _serializer;

		public AsyncSerializingCacheProvider(IAsyncCacheProvider<TSerialized> wrappedCacheProvider, ICacheItemSerializer<object, TSerialized> serializer)
		{
		}

		[AsyncStateMachine(typeof(AsyncSerializingCacheProvider<>._003CTryGetAsync_003Ed__3))]
		public Task<(bool, object)> TryGetAsync(string key, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(AsyncSerializingCacheProvider<>._003CPutAsync_003Ed__4))]
		public Task PutAsync(string key, object value, Ttl ttl, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
	public class AsyncSerializingCacheProvider<TResult, TSerialized> : IAsyncCacheProvider<TResult>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPutAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AsyncSerializingCacheProvider<TResult, TSerialized> _003C_003E4__this;

			public string key;

			public TResult value;

			public Ttl ttl;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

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

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<(bool, TResult)> _003C_003Et__builder;

			public AsyncSerializingCacheProvider<TResult, TSerialized> _003C_003E4__this;

			public string key;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable<(bool, TSerialized)>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IAsyncCacheProvider<TSerialized> _wrappedCacheProvider;

		private readonly ICacheItemSerializer<TResult, TSerialized> _serializer;

		public AsyncSerializingCacheProvider(IAsyncCacheProvider<TSerialized> wrappedCacheProvider, ICacheItemSerializer<TResult, TSerialized> serializer)
		{
		}

		[AsyncStateMachine(typeof(AsyncSerializingCacheProvider<, >._003CTryGetAsync_003Ed__3))]
		public Task<(bool, TResult)> TryGetAsync(string key, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		[AsyncStateMachine(typeof(AsyncSerializingCacheProvider<, >._003CPutAsync_003Ed__4))]
		public Task PutAsync(string key, TResult value, Ttl ttl, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
}
