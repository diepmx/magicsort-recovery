using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class WebRequest
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__15<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public WebRequest _003C_003E4__this;

			private TaskAwaiter<string> _003C_003Eu__1;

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

		private readonly WebRequestVerb m_Verb;

		private readonly string m_Url;

		private readonly IDictionary<string, string> m_Headers;

		private readonly string m_Payload;

		private readonly string m_PayloadContentType;

		private readonly JsonSerializerSettings m_JsonSerializerSettings;

		internal INetworkConfiguration Configuration { get; }

		internal int Retries { get; private set; }

		internal WebRequest(INetworkConfiguration configuration, WebRequestVerb verb, string url, IDictionary<string, string> headers, string payload, string payloadContentType)
		{
		}

		internal Task SendAsync()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendAsync_003Ed__15<>))]
		internal Task<T> SendAsync<T>()
		{
			return null;
		}

		private Task<string> SendAttemptAsync(TaskCompletionSource<string> tcs)
		{
			return null;
		}

		internal UnityWebRequest Build()
		{
			return null;
		}

		internal void RequestCompleted(TaskCompletionSource<string> tcs, long responseCode, bool isNetworkError, bool isServerError, string errorText, string bodyText, IDictionary<string, string> headers)
		{
		}

		private bool RequestHasServerError(UnityWebRequest request)
		{
			return false;
		}

		private bool RequestHasNetworkError(UnityWebRequest request)
		{
			return false;
		}
	}
}
