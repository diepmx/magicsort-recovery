using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Polly.Caching
{
	internal class AsyncGenericCacheProvider<TCacheFormat> : IAsyncCacheProvider<TCacheFormat>
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CPolly_002DCaching_002DIAsyncCacheProvider_003CTCacheFormat_003E_002DTryGetAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<(bool, TCacheFormat)> _003C_003Et__builder;

			public AsyncGenericCacheProvider<TCacheFormat> _003C_003E4__this;

			public string key;

			public CancellationToken cancellationToken;

			public bool continueOnCapturedContext;

			private ConfiguredTaskAwaitable<(bool, object)>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IAsyncCacheProvider _wrappedCacheProvider;

		internal AsyncGenericCacheProvider(IAsyncCacheProvider nonGenericCacheProvider)
		{
		}

		[AsyncStateMachine(typeof(AsyncGenericCacheProvider<>._003CPolly_002DCaching_002DIAsyncCacheProvider_003CTCacheFormat_003E_002DTryGetAsync_003Ed__2))]
		Task<(bool, TCacheFormat)> IAsyncCacheProvider<TCacheFormat>.TryGetAsync(string key, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}

		Task IAsyncCacheProvider<TCacheFormat>.PutAsync(string key, TCacheFormat value, Ttl ttl, CancellationToken cancellationToken, bool continueOnCapturedContext)
		{
			return null;
		}
	}
}
