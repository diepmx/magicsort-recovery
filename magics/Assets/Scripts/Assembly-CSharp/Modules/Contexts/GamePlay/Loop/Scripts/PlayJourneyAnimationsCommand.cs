using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.Journey.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000357 RID: 855
	public class PlayJourneyAnimationsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000069E1 File Offset: 0x00004BE1
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x000069E4 File Offset: 0x00004BE4
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x000069E7 File Offset: 0x00004BE7
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x000069EF File Offset: 0x00004BEF
		public bool IsShowed { get; private set; }

		// Token: 0x0600123B RID: 4667 RVA: 0x000069F8 File Offset: 0x00004BF8
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000069FA File Offset: 0x00004BFA
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000069FD File Offset: 0x00004BFD
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00006A00 File Offset: 0x00004C00
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00006A03 File Offset: 0x00004C03
		private Task PlayJourneyRewards()
		{
			return null;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00006A06 File Offset: 0x00004C06
		public void Dispose()
		{
		}

		// Token: 0x040009F7 RID: 2551
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfigModel;

		// Token: 0x040009F8 RID: 2552
		private CancellationToken _cancellationToken;

		// Token: 0x040009F9 RID: 2553
		private JourneyService _journeyService;

		// Token: 0x040009FA RID: 2554
		private IPlayerService _playerService;
	}
}
