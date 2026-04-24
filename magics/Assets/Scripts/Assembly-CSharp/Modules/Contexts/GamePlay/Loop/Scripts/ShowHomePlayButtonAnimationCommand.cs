using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.MagicStreakGAE.Scripts.Commands;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000360 RID: 864
	public class ShowHomePlayButtonAnimationCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00006BAD File Offset: 0x00004DAD
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00006BB0 File Offset: 0x00004DB0
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00006BB3 File Offset: 0x00004DB3
		// (set) Token: 0x060012AA RID: 4778 RVA: 0x00006BBB File Offset: 0x00004DBB
		public bool IsShowed { get; private set; }

		// Token: 0x060012AB RID: 4779 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public ShowHomePlayButtonAnimationCommand(TryPlayMagicStreakGaeProgressBarAnimationOnLobbyReturnCommand tryPlayMagicStreakGaeProgressBarAnimationOnLobbyReturnCommand)
		{
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00006BCC File Offset: 0x00004DCC
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00006BCE File Offset: 0x00004DCE
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00006BD1 File Offset: 0x00004DD1
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00006BD4 File Offset: 0x00004DD4
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00006BD7 File Offset: 0x00004DD7
		public void Dispose()
		{
		}

		// Token: 0x04000A20 RID: 2592
		private CancellationToken _cancellationToken;

		// Token: 0x04000A21 RID: 2593
		private Sequence _sequence;

		// Token: 0x04000A22 RID: 2594
		private TryPlayMagicStreakGaeProgressBarAnimationOnLobbyReturnCommand _gaeAnimationsCommand;
	}
}
