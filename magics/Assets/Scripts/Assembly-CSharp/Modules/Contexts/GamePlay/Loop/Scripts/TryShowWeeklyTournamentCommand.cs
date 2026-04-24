using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035F RID: 863
	public class TryShowWeeklyTournamentCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00006B7E File Offset: 0x00004D7E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00006B81 File Offset: 0x00004D81
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x00006B84 File Offset: 0x00004D84
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x00006B8C File Offset: 0x00004D8C
		public bool IsShowed { get; private set; }

		// Token: 0x060012A0 RID: 4768 RVA: 0x00006B95 File Offset: 0x00004D95
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00006B97 File Offset: 0x00004D97
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00006B9A File Offset: 0x00004D9A
		private bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00006B9D File Offset: 0x00004D9D
		public void Dispose()
		{
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00006B9F File Offset: 0x00004D9F
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00006BA2 File Offset: 0x00004DA2
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
