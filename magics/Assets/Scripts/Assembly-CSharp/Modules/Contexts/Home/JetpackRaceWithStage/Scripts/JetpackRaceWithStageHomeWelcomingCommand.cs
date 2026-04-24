using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200097C RID: 2428
	public class JetpackRaceWithStageHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x0600511B RID: 20763 RVA: 0x0001A70E File Offset: 0x0001890E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x0600511C RID: 20764 RVA: 0x0001A711 File Offset: 0x00018911
		// (set) Token: 0x0600511D RID: 20765 RVA: 0x0001A719 File Offset: 0x00018919
		public bool IsShowed { get; private set; }

		// Token: 0x0600511E RID: 20766 RVA: 0x0001A722 File Offset: 0x00018922
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x0001A725 File Offset: 0x00018925
		public void Dispose()
		{
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0001A727 File Offset: 0x00018927
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x0001A729 File Offset: 0x00018929
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x0001A72C File Offset: 0x0001892C
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
