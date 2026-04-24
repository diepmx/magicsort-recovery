using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.Commands
{
	// Token: 0x020007E1 RID: 2017
	public class TryToShowSpecialOfferLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600405C RID: 16476 RVA: 0x00015267 File Offset: 0x00013467
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600405D RID: 16477 RVA: 0x0001526A File Offset: 0x0001346A
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600405E RID: 16478 RVA: 0x0001526D File Offset: 0x0001346D
		// (set) Token: 0x0600405F RID: 16479 RVA: 0x00015275 File Offset: 0x00013475
		public bool IsShowed { get; private set; }

		// Token: 0x06004060 RID: 16480 RVA: 0x0001527E File Offset: 0x0001347E
		public TryToShowSpecialOfferLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x00015286 File Offset: 0x00013486
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x00015288 File Offset: 0x00013488
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x0001528B File Offset: 0x0001348B
		public void Dispose()
		{
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x0001528D File Offset: 0x0001348D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x00015290 File Offset: 0x00013490
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040024AD RID: 9389
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
