using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000749 RID: 1865
	public class TryShowForceNameChangeCommand : IReturnToHomeSequenceCommand, ICommand, IHomeWelcomingSequenceCommand
	{
		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06003A78 RID: 14968 RVA: 0x00013416 File Offset: 0x00011616
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06003A79 RID: 14969 RVA: 0x00013419 File Offset: 0x00011619
		// (set) Token: 0x06003A7A RID: 14970 RVA: 0x00013421 File Offset: 0x00011621
		public bool IsShowed { get; private set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003A7B RID: 14971 RVA: 0x0001342A File Offset: 0x0001162A
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x0001342D File Offset: 0x0001162D
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003A7D RID: 14973 RVA: 0x0001342F File Offset: 0x0001162F
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00013431 File Offset: 0x00011631
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00013434 File Offset: 0x00011634
		private Task Open()
		{
			return null;
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x00013437 File Offset: 0x00011637
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x0001343A File Offset: 0x0001163A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x0001343D File Offset: 0x0001163D
		public void Dispose()
		{
		}

		// Token: 0x04002191 RID: 8593
		private SyncService _syncService;

		// Token: 0x04002192 RID: 8594
		private bool _isSkippable;
	}
}
