using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.BroomStreak.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035A RID: 858
	public class TryShowBroomStreakCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00006A88 File Offset: 0x00004C88
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x00006A8B File Offset: 0x00004C8B
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x00006A8E File Offset: 0x00004C8E
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x00006A96 File Offset: 0x00004C96
		public bool IsShowed { get; private set; }

		// Token: 0x0600126A RID: 4714 RVA: 0x00006A9F File Offset: 0x00004C9F
		public TryShowBroomStreakCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00006AA7 File Offset: 0x00004CA7
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public void Dispose()
		{
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00006AAB File Offset: 0x00004CAB
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00006AAE File Offset: 0x00004CAE
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00006AB1 File Offset: 0x00004CB1
		private bool ShouldOpenAutomaticallyOnLobbyReturn(out BroomStreakSource broomStreakSource)
		{
			broomStreakSource = BroomStreakSource.None;
			return false;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00006ABB File Offset: 0x00004CBB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04000A15 RID: 2581
		private BroomStreakService _service;

		// Token: 0x04000A16 RID: 2582
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
