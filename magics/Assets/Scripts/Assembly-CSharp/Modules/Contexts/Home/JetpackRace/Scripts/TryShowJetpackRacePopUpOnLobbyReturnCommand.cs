using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009BB RID: 2491
	public class TryShowJetpackRacePopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x0600540C RID: 21516 RVA: 0x0001B72E File Offset: 0x0001992E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x0600540D RID: 21517 RVA: 0x0001B731 File Offset: 0x00019931
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x0600540E RID: 21518 RVA: 0x0001B734 File Offset: 0x00019934
		// (set) Token: 0x0600540F RID: 21519 RVA: 0x0001B73C File Offset: 0x0001993C
		public bool IsShowed { get; private set; }

		// Token: 0x06005410 RID: 21520 RVA: 0x0001B745 File Offset: 0x00019945
		public TryShowJetpackRacePopUpOnLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x0001B74D File Offset: 0x0001994D
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x0001B74F File Offset: 0x0001994F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005413 RID: 21523 RVA: 0x0001B752 File Offset: 0x00019952
		public void Dispose()
		{
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x0001B754 File Offset: 0x00019954
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x0001B757 File Offset: 0x00019957
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04003038 RID: 12344
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
