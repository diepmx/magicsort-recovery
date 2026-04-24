using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.Commands
{
	// Token: 0x0200080F RID: 2063
	public class TryToShowEndlessPortalLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06004246 RID: 16966 RVA: 0x00015DA8 File Offset: 0x00013FA8
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06004247 RID: 16967 RVA: 0x00015DAB File Offset: 0x00013FAB
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06004248 RID: 16968 RVA: 0x00015DAE File Offset: 0x00013FAE
		// (set) Token: 0x06004249 RID: 16969 RVA: 0x00015DB6 File Offset: 0x00013FB6
		public bool IsShowed { get; private set; }

		// Token: 0x0600424A RID: 16970 RVA: 0x00015DBF File Offset: 0x00013FBF
		public TryToShowEndlessPortalLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x00015DC7 File Offset: 0x00013FC7
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x00015DC9 File Offset: 0x00013FC9
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x00015DCC File Offset: 0x00013FCC
		public void Dispose()
		{
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x00015DCE File Offset: 0x00013FCE
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x00015DD1 File Offset: 0x00013FD1
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040025CC RID: 9676
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
