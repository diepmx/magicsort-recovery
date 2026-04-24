using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts.Commands
{
	public class TryPlayMagicStreakGaeProgressBarAnimationOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CExecuteAsync_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public TryPlayMagicStreakGaeProgressBarAnimationOnLobbyReturnCommand _003C_003E4__this;

			private RewardService _003CrewardService_003E5__2;

			private bool _003CshouldPlayStreakMultiplierStepAnimation_003E5__3;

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

		private bool _isDisposed;

		private MagicStreakGaeService _magicStreakGaeService;

		private MagicStreakGaeController _magicStreakGaeController;

		private Sequence _magicStreakGaeAnimationTween;

		private Sequence _magicStreakGaeMultiplierTween;

		private bool _isSkippable;

		private bool _hasRewardAnimation;

		private CancellationToken _cancellationToken;

		public bool ShouldShowForce => false;

		public bool IsShowPopup => false;

		public bool IsShowed { get; private set; }

		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		public void Dispose()
		{
		}

		[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__18))]
		public Task ExecuteAsync()
		{
			return null;
		}

		private static Tween PlayStepIncreaseAnimation(MagicStreakGaeController magicStreakGaeController, List<MagicStreakGaeStepViewModel> animationSteps, bool isAllStepsClaimed)
		{
			return null;
		}

		private static Tween PlayHatMultiplyAnimation(MagicStreakGaeController magicStreakGaeController, int lastSeenStreakMultiplier, List<int> multipliers)
		{
			return null;
		}

		private static bool CheckIsDataCorrectForPlayingAnimation(MagicStreakGaeViewCache magicStreakGaeViewCache, out List<MagicStreakGaeStepViewModel> animationSteps)
		{
			animationSteps = null;
			return false;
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
