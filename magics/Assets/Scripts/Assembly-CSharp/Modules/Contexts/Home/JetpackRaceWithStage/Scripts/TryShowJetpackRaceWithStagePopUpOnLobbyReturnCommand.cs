using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200098C RID: 2444
	public class TryShowJetpackRaceWithStagePopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060051DB RID: 20955 RVA: 0x0001AAFA File Offset: 0x00018CFA
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060051DC RID: 20956 RVA: 0x0001AAFD File Offset: 0x00018CFD
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060051DD RID: 20957 RVA: 0x0001AB00 File Offset: 0x00018D00
		// (set) Token: 0x060051DE RID: 20958 RVA: 0x0001AB08 File Offset: 0x00018D08
		public bool IsShowed { get; private set; }

		// Token: 0x060051DF RID: 20959 RVA: 0x0001AB11 File Offset: 0x00018D11
		public TryShowJetpackRaceWithStagePopUpOnLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x0001AB19 File Offset: 0x00018D19
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x0001AB1B File Offset: 0x00018D1B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x0001AB1E File Offset: 0x00018D1E
		public void Dispose()
		{
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x0001AB20 File Offset: 0x00018D20
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x0001AB23 File Offset: 0x00018D23
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04002F02 RID: 12034
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
