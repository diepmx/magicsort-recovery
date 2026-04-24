using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI.Leaderboard
{
	public class TryShowChampionsLeagueLeaderboardPopupClaimHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CExecuteAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public TryShowChampionsLeagueLeaderboardPopupClaimHomeWelcomingCommand _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003COpen_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public TryShowChampionsLeagueLeaderboardPopupClaimHomeWelcomingCommand _003C_003E4__this;

			private ChampionsLeagueSessionCacheModel _003CsessionCacheModel_003E5__2;

			private TaskAwaiter _003C_003Eu__1;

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

		private ChampionsLeagueService _championsLeagueService;

		public bool ShouldShowForce => false;

		public bool IsShowed { get; private set; }

		public bool IsShowPopup => false;

		public void Initialize(CancellationToken cancellationToken)
		{
		}

		[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__2))]
		public Task ExecuteAsync()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003COpen_003Ed__3))]
		private Task Open()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public bool IsSkippable()
		{
			return false;
		}

		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
